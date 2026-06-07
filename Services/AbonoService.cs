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

    public async Task<Result<string, int>> CrearAbono(Abono abono)
    {
        if (abono.Monto <= 0)
        {
            return Result<string, int>.Failure(
                "El monto debe ser mayor a cero",
                400);
        }

        var pedidoResult = await _pedidoService.ObtenerPedido(abono.PedidoId);

        if (!pedidoResult.IsSuccess)
        {
            return Result<string, int>.Failure(
                pedidoResult.Error,
                pedidoResult.Status);
        }

        var pedido = pedidoResult.Value;

        const string obtenerAbonos = """
            select coalesce(sum(monto), 0)
            from abono
            where deuda_id = @PedidoId;
            """;

        var totalAbonado =
            await _aromaseoLimpiezClient.connection.ExecuteScalarAsync<decimal>(
                obtenerAbonos,
                new { PedidoId = abono.PedidoId });

        var saldoPendiente = pedido.Total - totalAbonado;

        if (abono.Monto > saldoPendiente)
        {
            return Result<string, int>.Failure(
                $"El abono supera el saldo pendiente de {saldoPendiente}",
                400);
        }

        var nuevoTotalAbonado = totalAbonado + abono.Monto;

        var estado =
            nuevoTotalAbonado >= pedido.Total
                ? EstadoPedido.PAGADO
                : EstadoPedido.ABONADO;

        return await PonerAbono(abono, estado);
    }

    private async Task<Result<string, int>> PonerAbono(
        Abono abono,
        EstadoPedido estadoPedido)
    {
        await using var transaction =
            await _aromaseoLimpiezClient.connection.BeginTransactionAsync();

        try
        {
            const string insertarAbono = """
                insert into abono
                (
                    deuda_id,
                    monto,
                    fecha_abono
                )
                values
                (
                    @DeudaId,
                    @Monto,
                    @FechaAbono
                );
                """;

            var insertado =
                await _aromaseoLimpiezClient.connection.ExecuteAsync(
                    insertarAbono,
                    new
                    {
                        DeudaId = abono.PedidoId,
                        Monto = abono.Monto,
                        FechaAbono = DateTime.UtcNow
                    },
                    transaction);

            if (insertado == 0)
            {
                await transaction.RollbackAsync();

                return Result<string, int>.Failure(
                    "No fue posible registrar el abono",
                    500);
            }

            const string actualizarEstado = """
                update deuda
                set estado = @Estado
                where id = @Id;
                """;

            var actualizado =
                await _aromaseoLimpiezClient.connection.ExecuteAsync(
                    actualizarEstado,
                    new
                    {
                        Estado = estadoPedido.ToString(),
                        Id = abono.PedidoId
                    },
                    transaction);

            if (actualizado == 0)
            {
                await transaction.RollbackAsync();

                return Result<string, int>.Failure(
                    "No fue posible actualizar el estado de la deuda",
                    500);
            }

            await transaction.CommitAsync();

            return Result<string, int>.Success(
                "Abono registrado exitosamente",
                200);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Result<string, int>> ActualizarAbono(Abono abono)
    {
        return Result<string, int>.Failure(
            "Actualizar abonos no está implementado. Los abonos deben manejarse mediante edición directa del registro.",
            501);
    }
}