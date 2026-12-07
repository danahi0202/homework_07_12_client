using System.Net.Sockets;

Console.Write("Name: ");
string name = Console.ReadLine()!;

var tcp = new TcpClient("127.0.0.1", 12345);
var reader = new StreamReader(tcp.GetStream());
var writer = new StreamWriter(tcp.GetStream()) { AutoFlush = true };

writer.WriteLine(name);
Console.WriteLine("Please write: recipient’s_name:message  (/quit)");

new Thread(() =>
{
    string? line;
    while ((line = reader.ReadLine()) != null)
        Console.WriteLine(line);
})
{ IsBackground = true }.Start();

string? msg;
while ((msg = Console.ReadLine()) != null && msg != "/quit")
    writer.WriteLine(msg);

tcp.Close();