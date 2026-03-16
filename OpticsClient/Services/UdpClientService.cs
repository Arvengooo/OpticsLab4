using Newtonsoft.Json;
using OpticsClient.Models;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OpticsClient.Services
{
    public class UdpClientService
    {
        private readonly int _serverPort = 8001;
        private readonly int _clientPort = 8002; 
        private UdpClient _udpClient;

        public UdpClientService()
        {
            _udpClient = new UdpClient(_clientPort);
        }

        private async Task<string> SendRequestAsync(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _udpClient.SendAsync(data, data.Length, "127.0.0.1", _serverPort);

            var result = await _udpClient.ReceiveAsync();
            return Encoding.UTF8.GetString(result.Buffer);
        }

        public async Task<List<Optics>> GetAllRecordsAsync()
        {
            string response = await SendRequestAsync("GET_ALL");
            return JsonConvert.DeserializeObject<List<Optics>>(response);
        }

        public async Task<string> ReplaceAllRecordsAsync(List<Optics> records)
        {
            string json = JsonConvert.SerializeObject(records);
            string request = "REPLACE_ALL|" + json;
            return await SendRequestAsync(request);
        }
    }
}