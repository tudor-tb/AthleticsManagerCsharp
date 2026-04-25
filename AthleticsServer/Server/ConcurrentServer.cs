using System.Net.Sockets;

namespace AthleticsServer.Server;

public abstract class ConcurrentServer:AbstractServer
{
            
    public ConcurrentServer(string host, int port) : base(host, port)
    {}

    public override void processRequest(TcpClient client)
    {
                
        Thread t = createWorker(client);
        t.Start();
                
    }

    protected abstract  Thread createWorker(TcpClient client);
            
}