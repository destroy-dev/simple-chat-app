using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatClient
{
    class Program
    {
        private static TcpClient client;
        private static NetworkStream stream;

        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter server IP (default 127.0.0.1): ");
                string serverIp = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(serverIp))
                {
                    serverIp = "127.0.0.1";
                }

                Console.Write("Enter your username: ");
                string username = Console.ReadLine();

                client = new TcpClient(serverIp, 8888);
                stream = client.GetStream();

                byte[] usernameBytes = Encoding.UTF8.GetBytes(username);
                stream.Write(usernameBytes, 0, usernameBytes.Length);

                Thread receiveThread = new Thread(ReceiveMessages);
                receiveThread.Start();

                Console.WriteLine("Connected to chat server. Type 'exit' to disconnect.");

                while (true)
                {
                    string message = Console.ReadLine();
                    if (message.ToLower() == "exit")
                    {
                        break;
                    }
                    byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                    stream.Write(messageBytes, 0, messageBytes.Length);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
                client?.Close();
            }
        }

        private static void ReceiveMessages()
        {
            try
            {
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine(message);
                }
            }
            catch
            {
                Console.WriteLine("Disconnected from server.");
            }
        }
    }
}