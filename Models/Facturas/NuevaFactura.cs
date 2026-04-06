using Models.Pedidos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Facturas
{
    public class NuevaFactura
    {
        public string NombreEmpresa { get; set; }
        public string CelularCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public string UbicacionCliente { get; set; }
        public string DireeCliente { get; set; }
        public decimal PrecioTotal { get; set; }
        public List<ProductoDetalle> Pedidos { get; set; }
        public string Observaciones { get; set; }
        public string NombreCliente { get; set; }
        public string NumeroFactura { get; set; }
    }
}
