using RestSharp;

namespace AadhakiloBackOfficeAPI.Services
{
    public class SMSService
    {
        public static async Task<bool> SendSMSAsync(string toPhoneNumber, string message, IConfiguration configuration)
        {
            bool isSMSSent = false;

            try
            {

                // Read SMS configuration from app settings
                var smsGatewayUrl = configuration["SmsGateWayUrl"];
                var apiKey = configuration["SmsAPIKey"];
                var senderId = "ADHAKL";
                var entityId = configuration["SmsEntityId"];
                var templateId = configuration["SmsDltTemplateid"];
                var route = configuration["Smsroute"];

                // Create REST client with timeout
                var clientOptions = new RestClientOptions(smsGatewayUrl)
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };

                var client = new RestClient(clientOptions);

                // Build the request URL with query parameters
                var url = $"/api/mt/SendSMS?" +
                          $"APIKey={Uri.EscapeDataString(apiKey)}&" +
                          $"senderid={Uri.EscapeDataString(senderId)}&" +
                          $"channel=2&DCS=0&flashsms=0&" +
                          $"number={Uri.EscapeDataString(toPhoneNumber)}&" +
                          $"text={Uri.EscapeDataString(message)}&" +
                          $"route={Uri.EscapeDataString(route)}&" +
                          $"EntityId={Uri.EscapeDataString(entityId)}&" +
                          $"dlttemplateid={Uri.EscapeDataString(templateId)}";

                var request = new RestRequest(url, Method.Get);

                // Execute request
                var response = await client.ExecuteAsync(request);

                // Optional: check response status
                if (!response.IsSuccessful)
                {
                    return isSMSSent = false;
                }

                return isSMSSent = true;

            }
            catch (Exception ex)
            {
                // Handle or log exception
                return isSMSSent = false;
            }
        }

        public static async Task<bool> SendOTPSMSAsync(string toPhoneNumber, string message, IConfiguration configuration)
        {
            try
            {
                var smsGatewayUrl = configuration["SmsGateWayUrl"];
                var apiKey = configuration["SmsAPIKey"];
                var senderId = configuration["SmsOTPSenderId"];
                var entityId = configuration["SmsEntityId"];
                var templateId = configuration["SmsOTPTemplateid"];
                var route = configuration["Smsroute"];

                var clientOptions = new RestClientOptions(smsGatewayUrl)
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };

                var client = new RestClient(clientOptions);

                var url = $"/api/mt/SendSMS?" +
                          $"APIKey={Uri.EscapeDataString(apiKey)}&" +
                          $"senderid={Uri.EscapeDataString(senderId)}&" +
                          $"channel=2&DCS=0&flashsms=0&" +
                          $"number={Uri.EscapeDataString(toPhoneNumber)}&" +
                          $"text={Uri.EscapeDataString(message)}&" +
                          $"route={Uri.EscapeDataString(route)}&" +
                          $"EntityId={Uri.EscapeDataString(entityId)}&" +
                          $"dlttemplateid={Uri.EscapeDataString(templateId)}";

                var request = new RestRequest(url, Method.Get);
                var response = await client.ExecuteAsync(request);

                return response.IsSuccessful;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while sending SMS: {ex.Message}");
                return false;
            }
        }
    }
}
