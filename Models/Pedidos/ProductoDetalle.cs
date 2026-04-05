using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Pedidos
{
    public class ProductoDetalle
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public string Presentacion { get; set; }
        public string Estado { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
