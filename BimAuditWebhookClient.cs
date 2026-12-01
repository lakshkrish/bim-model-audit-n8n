using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ViskarBim.Automation
{
    public class BimAuditWebhookClient
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        // Use webhook-test while testing in n8n UI, switch to /webhook/ when active
        private const string N8nWebhookUrl = "http://localhost:5678/webhook-test/bim-audit";

        public static async Task SendModelAuditAsync(string projectName, string userName, string memberId, int boltCount, double boltDiameterMm)
        {
            var payload = new
            {
                project = projectName,
                user = userName,
                memberId = memberId,
                boltCount = boltCount,
                boltDiameterMm = boltDiameterMm,
                timestamp = DateTime.UtcNow.ToString("o")
            };

            string json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(N8nWebhookUrl, content);
            response.EnsureSuccessStatusCode();
        }
    }
}