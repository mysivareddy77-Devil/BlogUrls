using AadhakiloBackOfficeAPI.Entities;
using Newtonsoft.Json;
using RestSharp;
using System.Text;

namespace AadhakiloBackOfficeAPI.Services
{
    public static class RazorPayService
    {

        public static async Task<RazorpayOrder> GetRazorPayOrderAPI(string orderId,string razorPayAPIKey,string razorPayAPISecrete)
        {
            RazorpayOrder order = new RazorpayOrder();

            try
            {
                var options = new RestClientOptions("https://api.razorpay.com/v1/")
                {
                    Timeout = TimeSpan.FromMilliseconds(-1)
                };

                var client = new RestSharp.RestClient(options);

                var request = new RestRequest($"orders/{orderId}", Method.Get);

                // Basic Authentication Header
                string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{razorPayAPIKey}:{razorPayAPISecrete}"));
                request.AddHeader("Authorization", $"Basic {credentials}");

                RestResponse response = await client.ExecuteAsync(request);

                order = JsonConvert.DeserializeObject<RazorpayOrder>(response.Content);
            }
            catch (Exception ex)
            {

            }

            return order;
        }
    }
}
