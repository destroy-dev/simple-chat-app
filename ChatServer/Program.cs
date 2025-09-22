using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatServer
{
    class Program
    {
        private static readonly Dictionary<string, TcpClient> clients = new Dictionary<string, TcpClient>();
        private static readonly object lockObj = new object();

        static void Main(string[] args)
        {
            TcpListener server = null;
            try
            {
                IPAddress ipAddress = IPAddress.Any;
                int port = 8888;
                server = new TcpListener(ipAddress, port);
                server.Start();

                Console.WriteLine("Chat Server started on port 8888...");

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.Start();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
                server?.Stop();
            }
        }

        private static void HandleClient(TcpClient tcpClient)
        {
            NetworkStream stream = null;
            string username = null;
            try
            {
                stream = tcpClient.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead;

                bytesRead = stream.Read(buffer, 0, buffer.Length);
                username = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                lock (lockObj)
                {
                    if (clients.ContainsKey(username))
                    {
                        byte[] busyMsg = Encoding.UTF8.GetBytes("Username is already taken. Please choose another one.");
                        stream.Write(busyMsg, 0, busyMsg.Length);
                        tcpClient.Close();
                        return;
                    }
                    clients.Add(username, tcpClient);
                }

                Console.WriteLine($"{username} connected.");
                BroadcastMessage($"{username} has joined the chat.", username);

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    BroadcastMessage($"{username}: {message}", username);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                if (username != null)
                {
                    lock (lockObj)
                    {
                        clients.Remove(username);
                    }
                    Console.WriteLine($"{username} disconnected.");
                    BroadcastMessage($"{username} has left the chat.", username);
                }
                tcpClient.Close();
            }
        }

        private static void BroadcastMessage(string message, string senderUsername)
        {
            byte[] msg = Encoding.UTF8.GetBytes(message);
            lock (lockObj)
            {
                foreach (var client in clients)
                {
                     NetworkStream stream = client.Value.GetStream();
                     stream.Write(msg, 0, msg.Length);
                }
            }
            Console.WriteLine($"Broadcasting: {message}");
        }
    }
}