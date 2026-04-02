using Npgsql;

namespace Interfaces
{
    public interface IAromaseoLimpiezClient
    {
        NpgsqlConnection connection { get; }
    }
}
