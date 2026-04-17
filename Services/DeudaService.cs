using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Models;
using Models.Deudas;
using Models.Enums;
using Models.Facturas;
using Models.Pedidos;
using Models.Usuarios;
using static QuestPDF.Helpers.Colors;

namespace Services
{
    public class DeudaService : IDeudaService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;
        private readonly IPedidoService _pedidoService;
        private readonly IUsuarioService _usuarioService;
        private readonly IPdfService _pdfService;

        public DeudaService(IAromaseoLimpiezClient aromaseoLimpiezClient, IPedidoService pedidoService, IUsuarioService usuarioService, IPdfService pdfService)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
            _pedidoService = pedidoService;
            _usuarioService = usuarioService;
            _pdfService = pdfService;
        }

        /// <summary>
        /// Crea deuda para una factura a partir de un pedido. Si el pedido no existe devuelve un error.
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearDeudaFactura(int pedidoId, CrearDeuda crearDeuda)
        {
            // Await correcto, sin .Result
            var datosPedidoResult = await _pedidoService.ObtenerPedido(pedidoId);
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

            var objetoCrearFacturaResult =  CrearObjetoParaNuevaFactura(datosCliente, crearDeuda, valorTotal, datosPedido, nuevoNumeroFactura);

            var nuevaFacturaResult = await _pdfService.GenerarPdfPedidoAsync(objetoCrearFacturaResult);
            if (!nuevaFacturaResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo generar el PDF", StatusCodes.Status500InternalServerError);

            var crearNuevaFacturaResult = await _pdfService.CrearPdf(nuevaFacturaResult.Value, nuevoNumeroFactura);
            if (!crearNuevaFacturaResult.IsSuccess)
                return Result<string, int>.Failure("No se pudo guardar el PDF", StatusCodes.Status500InternalServerError);

            using var transaction = await _aromaseoLimpiezClient.connection.BeginTransactionAsync();

            try
            {
                string queryNuevaDeuda = @"
                    INSERT INTO deuda (usuario_id, fecha, estado, pedido_id, total, factura_id) 
                    VALUES (@UsuarioId, @Fecha, @Estado, @PedidoId, @Total, @FacturaId) 
                    RETURNING id
                ";

                var deudaId = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(
                    queryNuevaDeuda,
                    new
                    {
                        UsuarioId = datosCliente.Id,
                        Fecha = DateTime.UtcNow,
                        Estado = EstadoDeuda.NO_PAGADO.ToString(),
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

                await _pedidoService.CambiarEstadoPedido(pedidoId);
                return Result<string, int>.Success("Deuda creada exitosamente", StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Result<string, int>.Failure($"Error al crear la deuda: {ex.Message}", StatusCodes.Status500InternalServerError);
            }
        }

        public NuevaFactura CrearObjetoParaNuevaFactura(Usuario usuario, CrearDeuda crearDeuda, decimal valorTotal, PedidoDetalle pedidoDetalle, int numeroFactura)
        {
            return new NuevaFactura
            {
                NombreEmpresa = usuario.Empresa ?? string.Empty,
                CelularCliente = usuario.Telefono,
                DocumentoCliente = usuario.Documento ?? "No tiene documento",
                UbicacionCliente = crearDeuda.Ubicacion,
                DireeCliente = usuario.Ubicacion,
                PrecioTotal = valorTotal,
                Pedidos = pedidoDetalle.Productos,
                Observaciones = crearDeuda.Observacion,
                NombreCliente = $"{usuario.Nombres} {usuario.Apellidos}",
                NumeroFactura = numeroFactura.ToString()
            };
        }

        public async Task<List<Deuda>> PaginarDeudas(int pagina, int cantidad)
        {
            string query = @"SELECT 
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
            ";

            var dict = new Dictionary<int, Deuda>();

            var data = await _aromaseoLimpiezClient.connection.QueryAsync<Deuda, Detalle_Deuda, Deuda>(
                query,
                (deuda, detalle) =>
                {
                    if (!dict.TryGetValue(deuda.Id, out var actual))
                    {
                        actual = deuda;
                        actual.Detalles = new List<Detalle_Deuda>();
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
    }
}
