namespace OrderSystem.FIX;

using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.Sockets;
using System.Text;

/// <summary>
/// Hosted Service que gerencia o servidor FIX usando QuickFIXn
/// Escuta em 127.0.0.1:8888 por padrão
/// Implementação customizada que usa QuickFIXn para parsing de mensagens
/// </summary>
public class FIXServerService : IHostedService
{
    private readonly FIXApplication _fixApplication;
    private readonly ILogger<FIXServerService> _logger;
    private TcpListener? _listener;
    private Task? _listenTask;
    private CancellationTokenSource _cancellationTokenSource = new();
    private const int FIX_PORT = 8888;

    public FIXServerService(FIXApplication fixApplication, ILogger<FIXServerService> logger)
    {
        _fixApplication = fixApplication ?? throw new ArgumentNullException(nameof(fixApplication));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Inicia o servidor FIX
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _listener = new TcpListener(IPAddress.Loopback, FIX_PORT);
            _listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            _listener.Start();

            _logger.LogInformation("🔧 Servidor FIX iniciado na porta {Port}", FIX_PORT);

            // Iniciar escuta assíncrona de conexões
            _listenTask = AcceptConnectionsAsync(_cancellationTokenSource.Token);
            await Task.CompletedTask;
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
        {
            _logger.LogError("❌ Porta {Port} já está em uso. Aguarde 1 minuto ou feche outros processos.", FIX_PORT);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Erro ao iniciar servidor FIX");
            throw;
        }
    }

    /// <summary>
    /// Para o servidor FIX
    /// </summary>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            _cancellationTokenSource.Cancel();
            _listener?.Stop();
            _logger.LogInformation("Servidor FIX parado");

            if (_listenTask != null)
            {
                try
                {
                    await _listenTask;
                }
                catch (OperationCanceledException)
                {
                    // Esperado
                }
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao parar servidor FIX");
        }
    }

    /// <summary>
    /// Aceita conexões de clientes FIX
    /// </summary>
    private async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _listener != null)
        {
            try
            {
                var client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _logger.LogInformation("✓ Cliente FIX conectado: {RemoteEndPoint}", client.Client.RemoteEndPoint);
                
                // Processar cliente em thread separada
                _ = HandleClientAsync(client, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao aceitar conexão FIX");
            }
        }
    }

    /// <summary>
    /// Processa um cliente FIX conectado
    /// </summary>
    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using (client)
        using (var stream = client.GetStream())
        {
            try
            {
                // Enviar Logon
                await SendLogonAsync(stream, cancellationToken);

                using (var reader = new StreamReader(stream, Encoding.ASCII))
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var line = await reader.ReadLineAsync(cancellationToken);
                        if (string.IsNullOrEmpty(line)) break;
                        await ProcessMessageAsync(line, stream, cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar cliente FIX");
            }
            finally
            {
                _logger.LogInformation("Cliente FIX desconectado");
            }
        }
    }

    /// <summary>
    /// Processa uma mensagem FIX
    /// </summary>
    private async Task ProcessMessageAsync(string fixMessageStr, NetworkStream stream, CancellationToken cancellationToken)
    {
        try
        {
            // Rodar processamento em thread separada para não bloquear
            await Task.Run(() => _fixApplication.ProcessMessage(fixMessageStr, stream), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar mensagem FIX");
        }
    }

    /// <summary>
    /// Envia mensagem Logon para o cliente
    /// </summary>
    private async Task SendLogonAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        try
        {
            var msg = $"8=FIX.4.4|35=A|49=SERVER|56=CLIENT|34=1|52={DateTime.UtcNow:yyyyMMddHHmmss}|108=30";
            var bytes = Encoding.ASCII.GetBytes(msg + Environment.NewLine);
            await stream.WriteAsync(bytes, cancellationToken);

            _logger.LogInformation("💌 Logon enviado");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar Logon");
        }
    }
}
