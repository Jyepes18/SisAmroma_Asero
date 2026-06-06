using Dapper;
using Interfaces;
using Models;
using Models.Abonos;
using Models.Enums;

namespace Services;

public class AbonoService : IAbonoService
{
    private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;
    private readonly IPedidoService _pedidoService;
    
    public AbonoService(IAromaseoLimpiezClient aromaseoLimpiezClient, IPedidoService pedidoService)
    {
        _aromaseoLimpiezClient = aromaseoLimpiezClient;
        _pedidoService = pedidoService;
    }
    
    /// <summary>
    /// Crear un abono
    /// <remarks>
    /// 1. llamo a pedido y obtengo los datos en especial el costo total del pedido
    /// 2. si el monto del abono es mayor al costo total del pedido, devuelvo un error
    /// 3. si el monto del abono es menor al costo total del pedido, se le resta el monto del abono al costo total del pedido
    /// 4. se crea el abono
    /// </remarks>
    /// </summary>
    /// <param name="abono"></param>
    /// <returns></returns>
    public async Task<Result<string, int>> CrearAbono(Abono abono)
    {
        var datosPedido = await _pedidoService.ObtenerPedido(abono.PedidoId);
        
        if (abono.Monto > datosPedido.Value.Total) return Result<string, int>.Failure("El monto del abono no puede ser mayor al costo total del pedido", 400);

        if (abono.Monto < datosPedido.Value.Total)
        {
            var nuevoAbono = PonerAbonoParcial(abono);
            if (nuevoAbono.Result.Status == 500) return Result<string, int>.Failure(nuevoAbono.Result.Error, nuevoAbono.Result.Status);
            
            return Result<string, int>.Success(nuevoAbono.Result.Value, nuevoAbono.Result.Status);
        }
        
        if (abono.Monto == datosPedido.Value.Total)
        {
            var nuevoAbonoTotal = PonerAbonoTotal(abono);
            if (nuevoAbonoTotal.Result.Status == 500) return Result<string, int>.Failure(nuevoAbonoTotal.Result.Error, nuevoAbonoTotal.Result.Status);
            
            return Result<string, int>.Success(nuevoAbonoTotal.Result.Value, nuevoAbonoTotal.Result.Status);
        }
        
        return Result<string, int>.Failure("Error al crear el abono", 500);
    }
    
    public async Task<Result<string, int>> PonerAbonoParcial(Abono abono)
    {
        const string subirAbono = """
                                    insert into abono (deuda_id, monto, fecha_abono) values (@DeudaId, @Monto, @FechaAbono)
                                  """;

        var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(subirAbono, new
        {
            DeudaId = abono.PedidoId,
            Monto = abono.Monto,
            FechaAbono = DateTime.Now
        });
        
        if (result == 0) return Result<string, int>.Failure("Error al subir el abono", 500);

        const string actualizarPedido = """
                                            update deuda set estado = @Estado where id = @Id;
                                        """;
        
        var actualizar = await _aromaseoLimpiezClient.connection.ExecuteAsync(actualizarPedido, new
            {
                Estado = EstadoPedido.ABONADO.ToString(),
                Id = abono.PedidoId 
            }
        );
        
        return Result<string, int>.Success("Abono subido exitosamente", 200);
    }
    
    public async Task<Result<string, int>> PonerAbonoTotal(Abono abono)
    {
        const string subirAbono = """
                                    insert into abono (deuda_id, monto, fecha_abono) values (@DeudaId, @Monto, @FechaAbono)
                                  """;

        var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(subirAbono, new
        {
            DeudaId = abono.PedidoId,
            Monto = abono.Monto,
            FechaAbono = DateTime.Now
        });
        
        if (result == 0) return Result<string, int>.Failure("Error al subir abono total", 500);
        
        const string actualizarPedido = """
                                            update deuda set estado = @Estado where id = @Id;
                                        """;
        
        var actualizar = await _aromaseoLimpiezClient.connection.ExecuteAsync(actualizarPedido, new
            {
                Estado = EstadoPedido.PAGADO.ToString(),
                Id = abono.PedidoId 
            }
        );
        
        return Result<string, int>.Success("Abono subido exitosamente", 200);
    }

    /// <summary>
    /// Actulizar abono
    /// <remarks>
    /// 1. Si el abono es 0 o null se pondra valor total del pedido nuevamente
    /// 2. Si el valor es mayor al total del pedido se enviara un error
    /// 3. Si el valor es menor al total del pedido se actualizara el valor del abono
    /// </remarks>
    /// </summary>
    /// <param name="abono"></param>
    /// <returns></returns>
    public async Task<Result<string, int>> ActualizarAbono(Abono abono)
    {
        
    }
}