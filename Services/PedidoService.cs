using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Models;
using Models.Deudas;
using Models.Enums;
using Models.Facturas;
using Models.Pedidos;
using Models.Usuarios;

namespace Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;
        private readonly IProgramacionService _programacionService;
        private readonly IUsuarioService _usuarioService;
        private readonly IPdfService _pdfService;

        public PedidoService(IAromaseoLimpiezClient aromaseoLimpiezClient, IProgramacionService programacionService, IUsuarioService usuarioService, IPdfService pdfService)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
            _programacionService = programacionService;
            _usuarioService = usuarioService;
            _pdfService = pdfService;
        }

        /// <summary>
        /// Crea deuda para una factura a partir de un pedido. Si el pedido no existe devuelve un error.
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearPedido(int pedidoId, CrearPedido crearPedido)
        {
            // Await correcto, sin .Result
            var datosPedidoResult = await _programacionService.ObtenerProgramacion(pedidoId);
            if (!datosPedidoResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo obtener el pedido", StatusCodes.Status404NotFound);

            var datosClienteResult = await _usuarioService.ObtenerUsuarioId(datosPedidoResult.Value.UsuarioId);
            if (!datosClienteResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo obtener el cliente", StatusCodes.Status404NotFound);

            var nuevoNumeroFacturaResult = await _pdfService.ObtenerNumeroSiguienteFactura();
            if (!nuevoNumeroFacturaResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo obtener el número de factura", StatusCodes.Status500InternalServerError);

            var datosPedido = datosPedidoResult.Value;
            var datosCliente = datosClienteResult.Value;
            var nuevoNumeroFactura = nuevoNumeroFacturaResult.Value;

            var valorTotal = datosPedido.Productos.Sum(x => x.Cantidad * x.PrecioUnitario);

            var objetoCrearFacturaResult =  CrearObjetoParaNuevaPedido(datosCliente, crearPedido, valorTotal, datosPedido, nuevoNumeroFactura);

            var nuevaFacturaResult = await _pdfService.GenerarPdfPedidoAsync(objetoCrearFacturaResult);
            if (!nuevaFacturaResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo generar el PDF", StatusCodes.Status500InternalServerError);

            var crearNuevaFacturaResult = await _pdfService.CrearPdf(nuevaFacturaResult.Value, nuevoNumeroFactura);
            if (!crearNuevaFacturaResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo guardar el PDF", StatusCodes.Status500InternalServerError);

            using var transaction = await _aromaseoLimpiezClient.connection.BeginTransactionAsync();

            try
            {
                const string queryNuevaDeuda = """

                                                   INSERT INTO deuda (usuario_id, fecha, estado, pedido_id, total, factura_id) 
                                                   VALUES (@UsuarioId, @Fecha, @Estado, @PedidoId, @Total, @FacturaId) 
                                                   RETURNING id
                                                               
                                               """;

                var deudaId = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(
                    queryNuevaDeuda,
                    new
                    {
                        UsuarioId = datosCliente.Id,
                        Fecha = DateTime.UtcNow,
                        Estado = EstadoPedido.NO_PAGADO.ToString(),
                        PedidoId = pedidoId,
                        Total = valorTotal,
                        FacturaId = crearNuevaFacturaResult.Value
                    },
                    transaction: transaction
                );

                if (deudaId == 0)
                {
                    await transaction.RollbackAsync();
                    return Result<string, int>.Failure("No se pudo crear la deuda", StatusCodes.Status500InternalServerError);
                }

                string queryNuevoDetalleDeuda = @"
                    INSERT INTO detalle_deuda (deuda_id, producto_id, precio, cantidad) 
                    VALUES (@DeudaId, @ProductoId, @Precio, @Cantidad)
                ";

                foreach (var producto in datosPedido.Productos)
                {
                    await _aromaseoLimpiezClient.connection.ExecuteAsync(
                        queryNuevoDetalleDeuda,
                        new
                        {
                            DeudaId = deudaId,
                            ProductoId = producto.ProductoId,
                            Precio = producto.PrecioUnitario,
                            Cantidad = producto.Cantidad
                        },
                        transaction: transaction
                    );
                }

                await transaction.CommitAsync();

                await _programacionService.CambiarEstadoProgramacion(pedidoId);
                return Result<string, int>.Success("Deuda creada exitosamente", StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Result<string, int>.Failure($"Error al crear la deuda: {ex.Message}", StatusCodes.Status500InternalServerError);
            }
        }

        public NuevaFactura CrearObjetoParaNuevaPedido(Usuario usuario, CrearPedido crearPedido, decimal valorTotal, ProgramacionDetalle programacionDetalle, int numeroFactura)
        {
            return new NuevaFactura
            {
                NombreEmpresa = usuario.Empresa ?? string.Empty,
                CelularCliente = usuario.Telefono,
                DocumentoCliente = usuario.Documento ?? "No tiene documento",
                UbicacionCliente = crearPedido.Ubicacion,
                DireeCliente = usuario.Ubicacion,
                PrecioTotal = valorTotal,
                Pedidos = programacionDetalle.Productos,
                Observaciones = crearPedido.Observacion,
                NombreCliente = $"{usuario.Nombres} {usuario.Apellidos}",
                NumeroFactura = numeroFactura.ToString()
            };
        }

        public async Task<List<Pedido>> PaginarPedido(int pagina, int cantidad)
        {
            const string query = """
                                    SELECT 
                                         d.id,
                                         u.nombres || ' ' || u.apellidos AS NombreCliente,
                                         u.empresa as EmpresaCliente,
                                         dd.deuda_id AS DeudaId,
                                         p.nombre || ' ' || p.presentacion AS NombreProducto,
                                         dd.cantidad,
                                         p.precio_unitario AS Precio
                                     FROM deuda d
                                     INNER JOIN usuario u ON u.id = d.usuario_id
                                     LEFT JOIN detalle_deuda dd ON dd.deuda_id = d.id
                                     LEFT JOIN producto p ON p.id = dd.producto_id
                                     ORDER BY  (d.id) desc
                                     LIMIT @Cantidad OFFSET @Offset;
                                             
                                 """;

            var dict = new Dictionary<int, Pedido>();

            var data = await _aromaseoLimpiezClient.connection.QueryAsync<Pedido, Detalle_Pedido, Pedido>(
                query,
                (deuda, detalle) =>
                {
                    if (!dict.TryGetValue(deuda.Id, out var actual))
                    {
                        actual = deuda;
                        actual.Detalles = new List<Detalle_Pedido>();
                        dict.Add(actual.Id, actual);
                    }

                    if (detalle != null && detalle.NombreProducto != null)
                    {
                        actual.Detalles.Add(detalle);
                    }

                    return actual;
                },
                new { Cantidad = cantidad, Offset = (pagina - 1) * cantidad },
                splitOn: "DeudaId"
            );

            return dict.Values.ToList();
        }

        public async Task<Result<ObtenerPedido, int>> ObtenerPedido(int pedidoId)
        {
            const string obtener = """
                                   select 
                                       d.id as Id,
                                       d.usuario_id as UsuarioId,
                                       d.fecha as Fecha,
                                       d.estado as Estado,
                                       d.total as Total,
                                       d.factura_id as FacturaId
                                   from deuda d 
                                   where d.id = @Id;
                                   """;

            var result = await _aromaseoLimpiezClient.connection
                .QueryFirstOrDefaultAsync<ObtenerPedido>(obtener, new { Id = pedidoId });

            if (result == null)
                return Result<ObtenerPedido, int>.Failure("error al obtener pedido", 404);

            const string detallesPedido = """
                                          select 
                                              dd.deuda_id as DeudaId,
                                              dd.precio as Precio,
                                              dd.cantidad as Cantidad
                                          from detalle_deuda dd 
                                          where dd.deuda_id = @Id;
                                          """;

            var detalles = (await _aromaseoLimpiezClient.connection
                    .QueryAsync<Detalle_Pedido>(detallesPedido, new { Id = pedidoId }))
                .ToList();

            result.DetallePedidos = detalles;

            return Result<ObtenerPedido, int>.Success(result, 200);
        }
    }
}
