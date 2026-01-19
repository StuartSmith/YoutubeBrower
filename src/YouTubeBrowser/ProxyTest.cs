using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace YouTubeBrowser.Tests
{
    public class ProxyTest
    {
        public static async Task TestProxyConnection()
        {
            try
            {
                var handler = new HttpClientHandler()
                {
                    Proxy = new System.Net.WebProxy("http://localhost:8080"),
                    UseProxy = true
                };

                using var client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                Console.WriteLine("Testing proxy connection to http://localhost:8080...");
                
                // Test with a simple HTTP request
                var response = await client.GetAsync("http://httpbin.org/ip");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Proxy test successful!");
                    Console.WriteLine($"Response: {content}");
                }
                else
                {
                    Console.WriteLine($"Proxy test failed with status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Proxy test failed: {ex.Message}");
                Console.WriteLine("Make sure your proxy server is running on http://localhost:8080");
            }
        }
    }
}