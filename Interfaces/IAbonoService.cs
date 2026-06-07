using Models;
using Models.Abonos;

namespace Interfaces;

public interface IAbonoService
{
    Task<Result<string, int>> CrearAbono(Abono abono);
    Task<Result<string, int>> ActualizarAbono(Abono abono);
}