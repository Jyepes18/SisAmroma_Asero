using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Models;
using Models.Enums;
using Models.Pedidos;

namespace Services
{
    public class ProgramacionService : IProgramacionService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;

        public ProgramacionService(IAromaseoLimpiezClient aromaseoLimpiezClient)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
        }

        /// <summary>
        /// Crea un pedido con segun el usuario, el producto y la cantidad
        /// </summary>
        /// <param name="crearProgramacion"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearProgramacion(RU_Programacion crearProgramacion)
        {
            const string query = """

                                    insert into pedido (usuario_id, estado, fecha_pedido) values (@UsuarioId, @Estado, @Fecha) RETURNING id;
                                             
                                 """;

            var result = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(query, new
            {
                crearProgramacion.UsuarioId,
                Estado = EstadoProgramacion.NO_FACTURADO.ToString(),
                Fecha = crearProgramacion.Fecha.ToDateTime(TimeOnly.MinValue)
            });

            if(result == 0)
                return Result<string, int>.Failure("Error al crear el pedido", StatusCodes.Status500InternalServerError);
            
            await CrearDetalleProgramacion(result, crearProgramacion.DetallesPedidos);

            return Result<string, int>.Success("Pedido creado exitosamente", StatusCodes.Status201Created);
        }

        /// <summary>
        /// Crea el detalle del pedido con el id del pedido, el producto y la cantidad
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <param name="DetallesPedidos">lista de los pedidos con cantidad</param>
        /// <returns></returns>
        public async Task CrearDetalleProgramacion(int pedidoId, List<DetalleProgramacion> DetallesPedidos)
        {
            const string query = """

                                    insert into detalle_pedido (pedido_id, producto_id, cantidad) values (@PedidoId, @ProductoId, @Cantidad);
                                             
                                 """;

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
        /// <param name="crearProgramacion"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> ActualizarProgramacion(int pedidoId, RU_Programacion crearProgramacion)
        {
            const string query = $"""

                                      update pedido set 
                                          usuario_id = @UsuarioId,
                                          estado = @Estado,
                                          fecha_pedido = @Fecha
                                              
                                  """;

            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                UsuarioId = crearProgramacion.UsuarioId,
                Estado = EstadoProgramacion.NO_FACTURADO.ToString(),
                Fecha = crearProgramacion.Fecha.ToDateTime(TimeOnly.MinValue)
            });

            if (result == 0)
                return Result<string, int>.Failure("Error al actualizar el pedido", StatusCodes.Status500InternalServerError);

            await ActualizarDetalleProgramacion(pedidoId, crearProgramacion.DetallesPedidos);

            return Result<string, int>.Success("Pedido actualizado exitosamente", StatusCodes.Status200OK);

        }

        /// <summary>
        /// Actuliza el detalle del pedido con el id del pedido, el producto y la cantidad, ademas de actualizar el estado del pedido
        /// </summary>
        /// <param name="pedidoId">identificador del pedido</param>
        /// <param name="DetallesPedidos"></param>
        /// <returns></returns>
        public async Task ActualizarDetalleProgramacion(int pedidoId, List<DetalleProgramacion> DetallesPedidos)
        {
            const string queryDelete = $"""

                                        delete from detalle_pedido where pedido_id = @PedidoId;
                                                   
                                       """;

            var resultDelete = await _aromaseoLimpiezClient.connection.ExecuteAsync(queryDelete, new
            {
                PedidoId = pedidoId
            });

            const string query = """
                                     update detalle_pedido 
                                     set 
                                         producto_id = @ProductoId,
                                         cantidad  = @Cantidad
                                     where  pedido_id = @PedidoId;
                                             
                                 """;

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
        public async Task<Result<ProgramacionDetalle, int>> ObtenerProgramacion(int pedidoId)
        {
            const string consultaPersonaPerdido = """

                                                      select 
                                                          p.id as PedidoId,
                                                          u.nombres as Nombres,
                                                          u.apellidos as Apellidos,
                                                          p.usuario_id as UsuarioId,
                                                          p.fecha_pedido as Fecha
                                                      from pedido p 
                                                      inner join usuario u on u.id = p.usuario_id 
                                                      where p.id = @Id
                                                              
                                                  """;

            var personaPedido = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<ProgramacionDetalle>(consultaPersonaPerdido, new 
                { 
                    Id = pedidoId 
                }
            );

            const string query = """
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
                                             
                                 """;

            var pedidoDetalle = await _aromaseoLimpiezClient.connection.QueryAsync<ProductoDetalle>(query, new 
                { 
                    Id = pedidoId 
                }
            );

            var pedido = new ProgramacionDetalle
            {
                PedidoId = personaPedido.PedidoId,
                Nombres = personaPedido.Nombres,
                Apellidos = personaPedido.Apellidos,
                UsuarioId = personaPedido.UsuarioId,
                Fecha = personaPedido.Fecha,
                Productos = pedidoDetalle.ToList()
            };

            if (pedidoDetalle == null)
                return Result<ProgramacionDetalle, int>.Failure("Pedido no encontrado", StatusCodes.Status404NotFound);

            return Result<ProgramacionDetalle, int>.Success(pedido, StatusCodes.Status200OK);
        }

        /// <summary>
        /// Obuene los registros de pedidos paginados
        /// </summary>
        /// <param name="pagina">numero de pagina</param>
        /// <param name="cantidad">cantidad de registros en esa pagina</param>
        /// <returns></returns>
        public async Task<Result<PagedResponse<ProgramacionPaginado>, int>> ObtenerProgramacionPaginados(int pagina, int cantidad, ProgramacionFilter filter)
        {
            var where = """
                            WHERE p.estado = 'NO_FACTURADO'
                        """;
            
            var parametros = new DynamicParameters();
            
            if (!string.IsNullOrWhiteSpace(filter.Empresa))
            {
                where += " AND u.empresa ILIKE @Empresa";
                parametros.Add("Empresa", $"%{filter.Empresa}%");
            }
            
            if (!string.IsNullOrWhiteSpace(filter.NombreCliente))
            {
                where += """
                             AND (
                                 u.nombres ILIKE @NombreCliente
                                 OR u.apellidos ILIKE @NombreCliente
                             )
                         """;

                parametros.Add(
                    "NombreCliente",
                    $"%{filter.NombreCliente}%");
            }

            parametros.Add("Cantidad", cantidad);
            parametros.Add(
                "Offset",
                (pagina - 1) * cantidad);
            
            var totalQuery = $"""
                                  SELECT COUNT(*)
                                  FROM pedido p
                                  INNER JOIN usuario u
                                      ON u.id = p.usuario_id
                                  {where}
                              """;

            var total = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(
                totalQuery,
                parametros);
            
            var pedidosQuery = $"""
                                    SELECT p.id
                                    FROM pedido p
                                    INNER JOIN usuario u
                                        ON u.id = p.usuario_id
                                    {where}
                                    ORDER BY p.id
                                    LIMIT @Cantidad
                                    OFFSET @Offset
                                """;

            var pedidoIds = (
                    await _aromaseoLimpiezClient.connection.QueryAsync<int>(
                        pedidosQuery,
                        parametros))
                .ToList();
            
            if (!pedidoIds.Any())
            {
                return Result<PagedResponse<ProgramacionPaginado>, int>.Success(
                    new PagedResponse<ProgramacionPaginado>
                    {
                        Data = [],
                        Total = total
                    },
                    StatusCodes.Status200OK);
            }
            
            const string detalleQuery = """
                                            SELECT
                                                p.id AS PedidoId,
                                                u.id AS UsuarioId,
                                                u.nombres AS Nombres,
                                                u.apellidos AS Apellidos,
                                                u.empresa AS Empresa,
                                                pd.id AS ProductoId,
                                                pd.nombre AS NombreProducto,
                                                pd.presentacion AS Presentacion,
                                                p.estado AS EstadoPedido,
                                                p.fecha_pedido AS FechaPedido,
                                                dp.cantidad AS Cantidad,
                                                pd.precio_unitario AS PrecioUnitario
                                            FROM pedido p
                                            INNER JOIN usuario u
                                                ON u.id = p.usuario_id
                                            INNER JOIN detalle_pedido dp
                                                ON dp.pedido_id = p.id
                                            INNER JOIN producto pd
                                                ON pd.id = dp.producto_id
                                            WHERE p.id = ANY(@PedidoIds)
                                            ORDER BY p.id
                                        """;

            var detalles = await _aromaseoLimpiezClient.connection.QueryAsync<ProgramacionPlano>(
                detalleQuery,
                new { PedidoIds = pedidoIds });
            
            var data = detalles
                .GroupBy(x => x.PedidoId)
                .Select(grupo =>
                {
                    var first = grupo.First();
                    var fecha = first.FechaPedido;

                    return new ProgramacionPaginado
                    {
                        PedidoId = grupo.Key,
                        UsuarioId = first.UsuarioId,
                        Nombres = first.Nombres,
                        Apellidos = first.Apellidos,
                        Empresa = first.Empresa,

                        Fecha = fecha == default(DateOnly)
                            ? "No tiene Fecha"
                            : fecha.ToString("dd-MM-yyyy"),

                        Productos = grupo.Select(x => new ProductoDetalle
                        {
                            ProductoId = x.ProductoId,
                            NombreProducto = x.NombreProducto,
                            Presentacion = x.Presentacion,
                            Estado = x.EstadoPedido,
                            Cantidad = x.Cantidad,
                            PrecioUnitario = x.PrecioUnitario
                        }).ToList()
                    };
                })
                .ToList();
            
            var response = new PagedResponse<ProgramacionPaginado>
            {
                Data = data,
                Total = total,
            };

            return Result<PagedResponse<ProgramacionPaginado>, int>.Success(
                response,
                StatusCodes.Status200OK);
        }
        
        /// <summary>
        /// Cambia el estado de la factura en FACTURADO
        /// </summary>
        /// <param name="pedidoId"></param>
        /// <returns></returns>
        public async Task<Result<string, int>> CambiarEstadoProgramacion(int pedidoId)
        {
            const string query = """

                                    update pedido set estado = @Estado where id = @Id;
                                             
                                 """;
            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Id = pedidoId,
                Estado = EstadoProgramacion.FACTURADO.ToString()
            });
            if (result == 0)
                return Result<string, int>.Failure("Error al cambiar el estado del pedido", StatusCodes.Status500InternalServerError);

            return Result<string, int>.Success("Estado del pedido cambiado exitosamente", StatusCodes.Status200OK);
        }
    }
}
