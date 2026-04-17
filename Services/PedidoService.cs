using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Models;
using Models.Enums;
using Models.Pedidos;
using Models.Usuarios;

namespace Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;

        public PedidoService(IAromaseoLimpiezClient aromaseoLimpiezClient)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
        }

        /// <summary>
        /// Crea un pedido con segun el usuario, el producto y la cantidad
        /// </summary>
        /// <param name="crearPedido"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearPedido(RU_Pedido crearPedido)
        {
            string query = @"
                insert into pedido (usuario_id, estado) values (@UsuarioId, @Estado) RETURNING id;
            ";

            var result = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(query, new
            {
                UsuarioId = crearPedido.UsuarioId,
                Estado = EstadoPedido.NO_FACTURADO.ToString()
            });

            if(result == 0)
                return Result<string, int>.Failure("Error al crear el pedido", StatusCodes.Status500InternalServerError);
            
            await CrearDetallePedido(result, crearPedido.DetallesPedidos);

            return Result<string, int>.Success("Pedido creado exitosamente", StatusCodes.Status201Created);
        }

        /// <summary>
        /// Crea el detalle del pedido con el id del pedido, el producto y la cantidad
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <param name="DetallesPedidos">lista de los pedidos con cantidad</param>
        /// <returns></returns>
        public async Task CrearDetallePedido(int pedidoId, List<DetallePedido> DetallesPedidos)
        {
            string query = @"
                insert into detalle_pedido (pedido_id, producto_id, cantidad) values (@PedidoId, @ProductoId, @Cantidad);
            ";
    
                foreach (var detalle in DetallesPedidos)
                {
                    await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
                    {
                        PedidoId = pedidoId,
                        ProductoId = detalle.PedidoId,
                        Cantidad = detalle.Cantidad
                    });
                }
        }

        /// <summary>
        /// Actualiza el pedido con el id del pedido, el producto y la cantidad, ademas de actualizar el estado del pedido
        /// </summary>
        /// <param name="pedidoId">identificador del id</param>
        /// <param name="crearPedido"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> ActualizarPedido(int pedidoId, RU_Pedido crearPedido)
        {
            string query = @"
                update pedido set 
                    usuario_id = @UsuarioId,
                    estado = @Estado
            ";

            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                UsuarioId = crearPedido.UsuarioId,
                Estado = EstadoPedido.NO_FACTURADO.ToString()
            });

            if (result == 0)
                return Result<string, int>.Failure("Error al actualizar el pedido", StatusCodes.Status500InternalServerError);

            await ActualizarDetallePedido(pedidoId, crearPedido.DetallesPedidos);

            return Result<string, int>.Success("Pedido actualizado exitosamente", StatusCodes.Status200OK);

        }

        /// <summary>
        /// Actuliza el detalle del pedido con el id del pedido, el producto y la cantidad, ademas de actualizar el estado del pedido
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <param name="DetallesPedidos"></param>
        /// <returns></returns>
        public async Task ActualizarDetallePedido(int pedidoId, List<DetallePedido> DetallesPedidos)
        {
            string queryDelete = @"
                delete from detalle_pedido where pedido_id = @PedidoId;
            ";

            var resultDelete = await _aromaseoLimpiezClient.connection.ExecuteAsync(queryDelete, new
            {
                PedidoId = pedidoId
            });

            string query = @"
                update detalle_pedido 
                set 
                    producto_id = @ProductoId,
                    cantidad  = @Cantidad
                where  pedido_id = @PedidoId;
            ";

            foreach (var detalle in DetallesPedidos)
            {
                await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
                {
                    PedidoId = pedidoId,
                    ProductoId = detalle.PedidoId,
                    Cantidad = detalle.Cantidad
                });
            }
        }

        /// <summary>
        /// obtiene toda la informacion del pedido segun el Id
        /// </summary>
        /// <param name="pedidoId">identificador del id</param>
        /// <returns></returns>
        public async Task<Result<PedidoDetalle, int>> ObtenerPedido(int pedidoId)
        {
            string consultaPersonaPerdido = @"
                select 
                    p.id as PedidoId,
                    u.nombres as Nombres,
                    u.apellidos as Apellidos,
                    p.usuario_id as UsuarioId
                from pedido p 
                inner join usuario u on u.id = p.usuario_id 
                where p.id = @Id
            ";

            var personaPedido = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<PedidoDetalle>(consultaPersonaPerdido, new 
                { 
                    Id = pedidoId 
                }
            );

            string query = @"
                select 
                    pd.id as ProductoId,
                    pd.nombre as NombreProducto,
                    pd.presentacion as Presentacion,
                    dp.cantidad as Cantidad,
                    p.estado as Estado,
                    pd.precio_unitario as PrecioUnitario
                from pedido p 
                inner join detalle_pedido dp on dp.pedido_id = p.id 
                inner join producto pd on pd.id = dp.producto_id 
                where p.id = @Id
            ";

            var pedidoDetalle = await _aromaseoLimpiezClient.connection.QueryAsync<ProductoDetalle>(query, new 
                { 
                    Id = pedidoId 
                }
            );

            var pedido = new PedidoDetalle
            {
                PedidoId = personaPedido.PedidoId,
                Nombres = personaPedido.Nombres,
                Apellidos = personaPedido.Apellidos,
                UsuarioId = personaPedido.UsuarioId,
                Productos = pedidoDetalle.ToList()
            };

            if (pedidoDetalle == null)
                return Result<PedidoDetalle, int>.Failure("Pedido no encontrado", StatusCodes.Status404NotFound);

            return Result<PedidoDetalle, int>.Success(pedido, StatusCodes.Status200OK);
        }

        /// <summary>
        /// Obuene los registros de pedidos paginados
        /// </summary>
        /// <param name="pagina">numero de pagina</param>
        /// <param name="cantidad">cantidad de registros en esa pagina</param>
        /// <returns></returns>
        public async Task<Result<IList<PedidoPaginado>, int>> ObtenerPedidosPaginados(int pagina, int cantidad)
        {
            string query = @"
               SELECT 
                    p.id AS PedidoId,
                    u.id AS UsuarioId,
                    u.nombres AS Nombres,
                    u.apellidos AS Apellidos,
                    u.empresa as Empresa,
                    pd.id AS ProductoId,
                    pd.nombre AS NombreProducto,
                    pd.presentacion AS Presentacion,
                    p.estado AS EstadoPedido,
                    dp.cantidad AS Cantidad,
                    pd.precio_unitario AS PrecioUnitario
                FROM pedido p 
                INNER JOIN usuario u ON u.id = p.usuario_id 
                INNER JOIN detalle_pedido dp ON dp.pedido_id = p.id 
                INNER JOIN producto pd ON pd.id = dp.producto_id
                WHERE p.estado = 'NO_FACTURADO'
                ORDER BY p.id
                LIMIT @Cantidad OFFSET @Offset;
            ";

            var resultadoPlano = await _aromaseoLimpiezClient.connection.QueryAsync<dynamic>(query, new
            {
                Cantidad = cantidad,
                Offset = (pagina - 1) * cantidad
            });

            var pedidosAgrupados = resultadoPlano
                .GroupBy(p => p.pedidoid) 
                .Select(grupo => new PedidoPaginado
                {
                    PedidoId = grupo.Key,
                    UsuarioId = grupo.First().usuarioid,
                    Nombres = grupo.First().nombres,
                    Apellidos = grupo.First().apellidos,
                    Empresa = grupo.First().empresa,
                    Productos = grupo.Select(p => new ProductoDetalle
                    {
                        ProductoId = p.productoid,
                        NombreProducto = p.nombreproducto,
                        Presentacion = p.presentacion,
                        Estado = p.estadopedido,
                        Cantidad = p.cantidad,
                        PrecioUnitario = p.preciounitario
                    }).ToList()
                }).ToList();


            if (resultadoPlano == null || !resultadoPlano.Any())
                return Result<IList<PedidoPaginado>, int>.Failure("No se encontraron pedidos", StatusCodes.Status404NotFound);

            return Result<IList<PedidoPaginado>, int>.Success(pedidosAgrupados, StatusCodes.Status200OK);
        }

        /// <summary>
        /// Cambia el estado de la factura en FACTURADO
        /// </summary>
        /// <param name="pedidoId"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> CambiarEstadoPedido(int pedidoId)
        {
            string query = @"
                update pedido set estado = @Estado where id = @Id;
            ";
            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Id = pedidoId,
                Estado = EstadoPedido.FACTURADO.ToString()
            });
            if (result == 0)
                return Result<string, int>.Failure("Error al cambiar el estado del pedido", StatusCodes.Status500InternalServerError);

            return Result<string, int>.Success("Estado del pedido cambiado exitosamente", StatusCodes.Status200OK);
        }
    }
}
