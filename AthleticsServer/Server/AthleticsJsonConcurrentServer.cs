using System.Net.Sockets;
using AthleticsModel.Service;

namespace AthleticsServer.Server;

public class AthleticsJsonConcurrentServer : ConcurrentServer
{
    private readonly IAthleticsServices _serverService;

    public AthleticsJsonConcurrentServer(string host, int port, IAthleticsServices serverService) :base(host, port)
    {
        _serverService = serverService;
    }

    protected override Thread createWorker(TcpClient client)
    {
        var worker = new AthleticsClientJsonWorker(_serverService, client);
        return new Thread(worker.Run);
    }
}