using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using NLog;

namespace OpticsServer
{
    class Program
    {
        private static UdpClient udpServer;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        static void Main(string[] args)
        {
            var config = new NLog.Config.LoggingConfiguration();
            var logfile = new NLog.Targets.FileTarget("logfile") { FileName = "server.log" };
            config.AddRule(LogLevel.Info, LogLevel.Fatal, logfile);
            LogManager.Configuration = config;

            Logger.Info("Сервер запущен");
            udpServer = new UdpClient(8001); 
            Console.WriteLine("Сервер работает. Ожидание сообщений...");

            while (true)
            {
                try
                {
                    IPEndPoint clientEndPoint = null;
                    byte[] data = udpServer.Receive(ref clientEndPoint);
                    string message = Encoding.UTF8.GetString(data);
                    Console.WriteLine($"Получено: {message}");

                    string response;

                    if (message == "GET_ALL")
                    {
                        response = Controller.GetAllRecords();
                    }
                    else if (message.StartsWith("REPLACE_ALL|"))
                    {
                        string json = message.Substring("REPLACE_ALL|".Length);
                        response = Controller.ReplaceAllRecords(json);
                    }
                    else
                    {
                        response = "Неизвестная команда";
                    }

                    byte[] responseData = Encoding.UTF8.GetBytes(response);
                    udpServer.Send(responseData, responseData.Length, clientEndPoint);

                    Logger.Info($"Обработана команда: {message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                    Logger.Error(ex);
                }
            }
        }
    }
}