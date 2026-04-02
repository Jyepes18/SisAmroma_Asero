using Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Models;
using Npgsql;

namespace Conexion
{
    public class AromaseoLimpiezClient : IAromaseoLimpiezClient, IDisposable
    {
        private bool _disposedValue;
        public NpgsqlConnection connection { get; }
        private ILogger<AromaseoLimpiezClient> _logger;

        public AromaseoLimpiezClient(IOptions<AromaseoClient> options, ILogger<AromaseoLimpiezClient> logger)
        {
            connection = !string.IsNullOrEmpty(options.Value.ConnectionString) ? new NpgsqlConnection(options.Value.ConnectionString) : throw new ArgumentNullException(nameof(AromaseoClient));
            if (connection == null)
            {
                throw new ArgumentNullException("When creating the connection on TransplantcClient");
            }
            connection.Open();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    connection.Close();
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
