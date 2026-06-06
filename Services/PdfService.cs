using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Models;
using Models.Facturas;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Services
{
    public class PdfService : IPdfService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;
        private readonly IConfiguration _configuration;

        public PdfService(IAromaseoLimpiezClient aromaseoLimpiezClient, IConfiguration configuration)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
            _configuration = configuration;
        }

        /// <summary>
        /// Crea una factura en formato PDF a partir de los datos proporcionados en el objeto NuevaFactura.
        /// El PDF se genera utilizando la biblioteca QuestPDF, con un diseño personalizado que incluye el logo de la empresa,
        /// información del cliente, detalles de los productos y un resumen del total a pagar. El método devuelve el PDF generado como un arreglo de bytes,
        /// junto con un código de estado HTTP que indica el resultado de la operación. En caso de éxito, se devuelve el PDF con un código 200 OK; 
        /// si ocurre un error durante la generación del PDF, se captura la excepción y se devuelve un mensaje de error con un código 500 Internal Server Error.
        /// </summary>
        /// <param name="nuevaFactura">Objeto con los datos para crear nueva factura</param>
        /// <returns></returns>
        public async Task<Result<byte[], int>> GenerarPdfPedidoAsync(NuevaFactura nuevaFactura)
        {
            try
            {
                var cultura = new System.Globalization.CultureInfo("es-CO");
                cultura.NumberFormat.CurrencyDecimalDigits = 0;

                var base64LogoDog = _configuration["IMGs:LogoDog"];
                var LogoDog = Convert.FromBase64String(base64LogoDog);

                var base64Firma = _configuration["IMGs:Firma"];
                var Firma = Convert.FromBase64String(base64Firma);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(new PageSize(396, 612));
                        page.Margin(1, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Black));

                        page.Header().Row(row =>
                        {
                            row.ConstantItem(90)
                                .AlignMiddle()
                                .Image(LogoDog);

                            row.RelativeItem()
                                .AlignMiddle()
                                .PaddingLeft(30)
                                .Column(col =>
                                {
                                    col.Item().Text("Aromaseo Limpieza")
                                        .Bold()
                                        .FontSize(22);

                                    col.Item().Text("Pedro Pablo Yepes Lara");
                                    col.Item().Text("Nit 79357965-2");
                                    col.Item().Text("Regimen: Simplificado");
                                    col.Item().Text("Celular: 3106736672 - 3057981186");
                                    col.Item().Text("Correo: aromaseolimpieza@gmail.com");
                                });
                        });

                        page.Content().Column(column =>
                        {
                            column.Item()
                                .PaddingVertical(10)
                                .LineHorizontal(2)
                                .LineColor("F9EBFF");

                            column.Item().Row(row =>
                            {
                                row.RelativeItem()
                                .AlignLeft()
                                .Column(col =>
                                {
                                    col.Item().Text($"Fecha: {DateTime.Now:dd-MM-yyyy}");
                                });

                                row.RelativeItem()
                                .AlignRight()
                                .Column(col =>
                                {
                                    col.Item().Text($"Factura No: {nuevaFactura.NumeroFactura}");
                                });
                            });

                            column.Item().Row(row =>
                            {
                                row.ConstantItem(200)
                                .AlignLeft()
                                .Column(col =>
                                {
                                    col.Item().Text($"Cliente: {nuevaFactura.NombreEmpresa ?? nuevaFactura.NombreCliente}");
                                });

                                row.RelativeItem()
                                .AlignRight()
                                .Column(col =>
                                {
                                    col.Item().Text($"Nit-CC: {nuevaFactura.DocumentoCliente}");
                                });
                            });

                            column.Item().Row(row =>
                            {
                                row.RelativeItem()
                                .AlignLeft()
                                .Column(col =>
                                {
                                    col.Item().Text($"Celular: {nuevaFactura.CelularCliente}");
                                });

                                row.RelativeItem()
                                .AlignRight()
                                .Column(col =>
                                {
                                    col.Item().Text($"Ubicacion: {nuevaFactura.UbicacionCliente}");
                                });
                            });

                            column.Item()
                                .AlignLeft()
                                .Text($"Direccion: {nuevaFactura.DireeCliente}");

                            column.Item()
                                .PaddingTop(10);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(56);
                                    columns.ConstantColumn(70);
                                    columns.ConstantColumn(70);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Color.FromHex("#F9EBFF")).Padding(8).Text("Producto");
                                    header.Cell().Background(Color.FromHex("#F9EBFF")).Padding(8).AlignCenter().Text("Cantidad");
                                    header.Cell().Background(Color.FromHex("#F9EBFF")).Padding(8).AlignLeft().Text("VR.Unitario");
                                    header.Cell().Background(Color.FromHex("#F9EBFF")).Padding(8).AlignLeft().Text("VR.Total");
                                });

                                foreach (var pedido in nuevaFactura.Pedidos)
                                {
                                    table.Cell().Padding(8).Text($"{pedido.NombreProducto} {pedido.Presentacion}");
                                    table.Cell().Padding(8).AlignCenter().Text($"{pedido.Cantidad}");
                                    table.Cell().Padding(8).AlignLeft().Text(pedido.PrecioUnitario.ToString("N0", cultura));
                                    table.Cell().Padding(8).AlignLeft().Text((pedido.PrecioUnitario * pedido.Cantidad).ToString("N0", cultura));
                                }

                                table.Cell()
                                    .ColumnSpan(4)
                                    .Padding(4)
                                    .AlignRight()
                                    .Column(column =>
                                    {
                                        column.Item()
                                            .Text("Total")
                                            .Bold()
                                            .FontSize(11);

                                        column.Item()
                                            .Text(nuevaFactura.PrecioTotal.ToString("N0", cultura))
                                            .Bold()
                                            .FontSize(11);
                                    });
                            });

                          

                            column.Item()
                                .PaddingVertical(10)
                                .LineHorizontal(2)
                                .LineColor("F9EBFF");

                            page.Footer().Column(column =>
                            {
                                column.Item().Text("Observaciones:").Bold();
                                column.Item().Text($"{nuevaFactura.Observaciones}");

                                column.Item().PaddingVertical(10);

                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().AlignCenter().Text("Vendedor").Bold();
                                        col.Item().AlignCenter().Element(container =>
                                        {
                                            container
                                                .Width(70)
                                                .Height(40)
                                                .Image(Firma, ImageScaling.FitArea);
                                        });
                                        col.Item().Width(150).AlignCenter().LineHorizontal(1);
                                        col.Item().AlignCenter().Text("Pedro Pablo Yepes Lara");
                                    });

                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().AlignCenter().Text("Cliente").Bold();
                                        col.Item().Height(40);
                                        col.Item().Width(150).AlignCenter().LineHorizontal(1);
                                        col.Item().AlignCenter().Text($"{nuevaFactura.NombreCliente ?? nuevaFactura.NombreEmpresa ?? ""}");
                                    });
                                });
                            });
                        });
                    });
                }).GeneratePdf();

                return Result<byte[], int>.Success(document, StatusCodes.Status200OK);

            }
            catch (Exception ex)
            {
                return Result<byte[], int>.Failure($"Error al generar el PDF: {ex.Message}", StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Otiene el número de factura siguiente a partir del número máximo de secuencia registrado en la tabla "factura" de la base de datos.
        /// </summary>
        /// <returns></returns>
        public async Task<Result<int, int>> ObtenerNumeroSiguienteFactura()
        {
            const string query = """

                                     SELECT COALESCE(MAX(Secuencia), 4406) + 1
                                     FROM factura;
                                             
                                 """;

            var nuevoNumero = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(query);
            return Result<int, int>.Success(nuevoNumero, StatusCodes.Status200OK);
        }

        /// <summary>
        /// Crea un nuevo registro en la tabla "factura" de la base de datos, utilizando el número de factura proporcionado y el PDF generado en formato de bytes.
        /// </summary>
        /// <param name="pdf">pfd en bytes</param>
        /// <param name="numeroFactura">numero de la factura</param>
        /// <returns></returns>
        public async Task<Result<int, int>> CrearPdf(byte[] pdf, int numeroFactura)
        {
            const string query = """

                                    INSERT INTO factura (factura, secuencia) VALUES (@Factura, @Secuencia) RETURNING id;
                                             
                                 """;

            var result = await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<int>(query, new
                { 
                    Factura = pdf, 
                    Secuencia = numeroFactura 
                }
            );

            if(result == 0)
                return Result<int, int>.Failure("Error al guardar el PDF en la base de datos", StatusCodes.Status500InternalServerError);

            return Result<int, int>.Success(result, StatusCodes.Status200OK);
        }


        /// <summary>
        /// Obtiene el PDF de una factura específica a partir de su identificador único (facturaId) en la base de datos. 
        /// El método realiza una consulta SQL para recuperar el PDF almacenado en la tabla "factura" junto con el nombre del cliente asociado a esa factura.
        /// Si se encuentra la factura, se devuelve el PDF y el nombre del cliente encapsulados en un objeto FacturaDescarga, 
        /// junto con un código de estado HTTP 200 OK. Si no se encuentra la factura, se devuelve un mensaje de error indicando que la factura no 
        /// fue encontrada, junto con un código de estado HTTP 404 Not Found.
        /// </summary>
        /// <param name="facturaId">identificador de la factura</param>
        /// <returns></returns>
        public async Task<Result<FacturaDescarga, int>> ObtenerFacura(int facturaId)
        {
            const string query = """

                                     SELECT 
                                         factura.factura as PDF,
                                         (usuario.nombres || ' ' || usuario.apellidos) AS NombreCliente
                                     FROM deuda  
                                     INNER JOIN factura ON factura.id = deuda.factura_id 
                                     INNER JOIN usuario ON usuario.id = deuda.usuario_id
                                     WHERE factura.id = @FacturaId;
                                             
                                 """;
            var result = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<FacturaDescarga>(query, new { FacturaId = facturaId });
            if (result == null)
                return Result<FacturaDescarga, int>.Failure("Factura no encontrada", StatusCodes.Status404NotFound);

            return Result<FacturaDescarga, int>.Success(result, StatusCodes.Status200OK);
        }
    }
}
