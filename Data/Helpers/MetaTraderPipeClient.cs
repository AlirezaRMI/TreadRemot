using System.IO.Pipes;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Data.Helpers
{
    public sealed class MetaTraderPipeClient(ILogger<MetaTraderPipeClient> logger) : IDisposable
    {
        private const string PipeName = "MQL4_PIPE";
        private readonly ILogger<MetaTraderPipeClient> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private NamedPipeClientStream _pipeClient = new(".", PipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        
        public void Connect(int timeoutMs = 5000)
        {
            if (_pipeClient == null)
                _pipeClient = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut, PipeOptions.Asynchronous);

            if (_pipeClient.IsConnected) return;

            _logger.LogInformation("Connecting to MQL4 pipe '{PipeName}'...", PipeName);

            try
            {
                _pipeClient.Connect(timeoutMs);
                _pipeClient.ReadMode = PipeTransmissionMode.Byte;
                _logger.LogInformation("Connected to MQL4.");
            }
            catch (TimeoutException)
            {
                _logger.LogWarning("Timeout while connecting to MQL4 pipe.");
                throw;
            }
        }

        public async Task<string> SendCommandAsync(string command)
        {
            if (string.IsNullOrEmpty(command)) throw new ArgumentNullException(nameof(command));

            try
            {
                if (_pipeClient == null || !_pipeClient.IsConnected)
                    Connect();

                var writer = new byte[Encoding.UTF8.GetByteCount(command)];
                Encoding.UTF8.GetBytes(command, 0, command.Length, writer, 0);
                
                await _pipeClient.WriteAsync(writer, 0, writer.Length).ConfigureAwait(false);
                await _pipeClient.FlushAsync().ConfigureAwait(false);
                _logger.LogInformation("Sent: {Command}", command);
                
                var buffer = new byte[8192];
                int read = await _pipeClient.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                if (read <= 0)
                {
                    _logger.LogWarning("No data read from pipe (read==0).");
                    return "ERROR,No response from MT4";
                }

                var response = Encoding.UTF8.GetString(buffer, 0, read).TrimEnd('\0').Trim();
                _logger.LogInformation("Received: {Response}", response);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendCommandAsync");
                return $"ERROR,{ex.Message}";
            }
        }

        public void Dispose()
        {
            try
            {
                _pipeClient?.Dispose();
            }
            catch
            {
                // ignored
            }

            _pipeClient = null;
        }
    }
}
