using Server;

public class Program
{
    static async Task Main(string[] args)
    {
        var server = new TCPServer();
        await server.RunServerAsync();
    }
}