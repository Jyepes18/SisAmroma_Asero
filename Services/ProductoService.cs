using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Models;
using Models.Productos;

namespace Services
{
    public class ProductoService : IProductoService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;

        public ProductoService(IAromaseoLimpiezClient aromaseoLimpiezClient)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
        }


        /// <summary>
        /// Este metodo sirve para crear un nuevo producto en la base de datos.
        /// </summary>
        /// <param name="producto">Modelo con los datos para crear producto</param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearProducto(CUProducto producto)
        {
            string query = @"
                insert into producto (nombre, presentacion, precio_unitario) values (@Nombre, @Presentacion, @PrecioUnitario);
            ";

            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Nombre = producto.Nombre,
                Presentacion = producto.Presentacion,
                PrecioUnitario = producto.PrecioUnitario
            });

            if (result == 0)
                 return Result<string, int>.Failure("Error al crear el producto", StatusCodes.Status500InternalServerError);

            return Result<string, int>.Success("Producto creado exitosamente", StatusCodes.Status201Created);
        }

        /// <summary>
        /// Este metodo sirve para actualizar un producto existente en la base de datos, 
        /// se requiere el identificador del producto a actualizar y los nuevos datos del producto.
        /// </summary>
        /// <param name="productoId">identificador del producto</param>
        /// <param name="producto">datos del nuevo producto</param>
        /// <returns></returns>
        public async Task<Result<string, int>> ActualizarProducto(int productoId, CUProducto producto)
        {
            string query = @"
                update producto set nombre = @Nombre, presentacion = @Presentacion, precio_unitario = @PrecioUnitario where id = @ProductoId;
            ";
            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Nombre = producto.Nombre,
                Presentacion = producto.Presentacion,
                PrecioUnitario = producto.PrecioUnitario,
                ProductoId = productoId
            });
            if (result == 0)
                 return Result<string, int>.Failure("Error al actualizar el producto", StatusCodes.Status500InternalServerError);

            return Result<string, int>.Success("Producto actualizado exitosamente", StatusCodes.Status200OK);
        }

        /// <summary>
        /// Otiene producto por su identificador, si el producto no existe se retorna un error 404, de lo contrario se retorna el producto encontrado.
        /// </summary>
        /// <param name="productoId">identificador del producto</param>
        /// <returns></returns>
        public async Task<Result<Producto, int>> ObtenerProducto(int productoId)
        {
            string query = @"
                select 
                    id as Id, 
                    nombre as Nombre, 
                    presentacion as Presentacion, 
                    precio_unitario as PrecioUnitario 
                from producto where id = @ProductoId;
            ";
            var producto = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<Producto>(query, new
            {
                ProductoId = productoId
            });
            if (producto == null)
                return Result<Producto, int>.Failure("Producto no encontrado", StatusCodes.Status404NotFound);

            return Result<Producto, int>.Success(producto, StatusCodes.Status200OK);
        }

        public async Task<Result<IList<Producto>, int>> ObtenerProductosPaginados(int pagina, int cantidad)
        {
            string query = @"
                select 
                    id as Id, 
                    nombre as Nombre, 
                    presentacion as Presentacion, 
                    precio_unitario as PrecioUnitario 
                from producto
                order by producto.id
                offset @Offset rows
                fetch next @Cantidad rows only
            ";
            var productos = await _aromaseoLimpiezClient.connection.QueryAsync<Producto>(query, new
            {
                Offset = (pagina - 1) * cantidad,
                Cantidad = cantidad
            });
            return Result<IList<Producto>, int>.Success(productos.ToList(), StatusCodes.Status200OK);
        }

        /// <summary>
        /// Otiene todos los productos
        /// </summary>
        /// <returns></returns>
        public async Task<Result<List<Producto>, int>> ObtenerProductos()
        {
            string query = @"
                select 
                    id as Id, 
                    nombre as Nombre, 
                    presentacion as Presentacion, 
                    precio_unitario as PrecioUnitario 
                 from producto
            ";
            var producto = await _aromaseoLimpiezClient.connection.QueryAsync<Producto>(query);

            if (producto == null)
                return Result<List<Producto>, int>.Failure("Producto no encontrado", StatusCodes.Status404NotFound);

            return Result<List<Producto>, int>.Success(producto.ToList(), StatusCodes.Status200OK);
        }
    }
}
