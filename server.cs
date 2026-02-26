using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class server
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ali yehia mohamed gaber");
        Console.WriteLine("Section 3");
        Console.WriteLine("Computer Systems");
        Console.WriteLine("=================");

        string path = "test.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string name = Path.GetFileName(path);
        byte[] nameBytes = Encoding.ASCII.GetBytes(name);
        byte[] fileBytes = File.ReadAllBytes(path);

        Socket serverSocket = new Socket(AddressFamily.InterNetwork,
                                          SocketType.Stream,
                                          ProtocolType.Tcp);

        IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 8000);

        serverSocket.Bind(endPoint);
        serverSocket.Listen(1);

        Console.WriteLine("Server waiting for connection...");

        Socket clientSocket = serverSocket.Accept();

        byte[] nameLength = BitConverter.GetBytes(nameBytes.Length);
        clientSocket.Send(nameLength);
        clientSocket.Send(nameBytes);
        clientSocket.Send(fileBytes);

        Console.WriteLine("File sent successfully.");

        clientSocket.Close();
        serverSocket.Close();
    }
}