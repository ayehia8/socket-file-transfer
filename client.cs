using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class client
{
    static void Main()
    {
        Console.WriteLine("Ali yehia mohamed gaber");
        Console.WriteLine("Section 3");
        Console.WriteLine("Computer Systems");
        Console.WriteLine("=================");

        
        Socket clientSocket = new Socket(AddressFamily.InterNetwork,
                                          SocketType.Stream,
                                          ProtocolType.Tcp);

        IPEndPoint serverAddress = new IPEndPoint(IPAddress.Loopback, 8000);

        clientSocket.Connect(serverAddress);

        
        byte[] lengthBuffer = new byte[4];
        clientSocket.Receive(lengthBuffer);
        int nameLength = BitConverter.ToInt32(lengthBuffer, 0);

        
        byte[] nameBuffer = new byte[nameLength];
        clientSocket.Receive(nameBuffer);
        string fileName = Encoding.ASCII.GetString(nameBuffer);

        
        byte[] fileBuffer = new byte[1024 * 1024];
        int bytesReceived = clientSocket.Receive(fileBuffer);

        byte[] fileData = new byte[bytesReceived];
        Array.Copy(fileBuffer, fileData, bytesReceived);


        File.WriteAllBytes(fileName, fileData);

        Console.WriteLine("File received: " + fileName);

        clientSocket.Close();
    }
}