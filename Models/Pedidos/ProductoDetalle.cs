using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Pedidos
{
    public class ProductoDetalle
    {
        public string NombreProducto { get; set; }
        public string Presentacion { get; set; }
        public string Estado { get; set; }
        public int Cantidad { get; set; }
    }
}
