using AadhakiloBackOfficeAPI.Entities;
using AadhakiloBackOfficeAPI.Repositories;
using AadhakiloBackOfficeAPI.Services;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Serialization;

namespace AadhakiloBackOfficeAPI.EndPoint;
public static class AadhakiloPartnerEndPoint
{
    public static RouteGroupBuilder MapAadhakiloPartnerEndPoint(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/AadhakiloPartner").WithParameterValidation();

        //Login with OTP using SMSGateWay
        group.MapPost("/LoginOTP", async (IAadhakiloRepository repository, LoginOTPRequest loginOTPRequest, IConfiguration config) =>
        {
            string phoneNumber = loginOTPRequest.PhoneNumber;

            bool isExist = await repository.GetAadhakiloPartners(loginOTPRequest.PhoneNumber);

            int otp = 0;

            if (isExist)
            {
                Random random = new Random();
                otp = random.Next(100000, 1000000); // Generates a number from 100000 to 999999

                string HashKey = "0X1hU_baxeyL";

                string message = $"<#> Your Aadhakilo OTP is {otp}. Do not share it with anyone. It is valid for 5 minutes.\n{HashKey}";

                // Send SMS and check result
                var smsSent = await SMSService.SendOTPSMSAsync(phoneNumber, message, config);
                if (!smsSent)
                    return Results.Ok(false); // ✅ Return false if SMS fails

                // Convert OTP to string, then to bytes
                string otpString = otp.ToString();
                byte[] otpBytes = Encoding.UTF8.GetBytes(otpString);

                // Encode to Base64
                string base64Otp = Convert.ToBase64String(otpBytes);

                //ist time
                TimeZoneInfo istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);

                LoginOTP loginOTP = new LoginOTP();

                loginOTP.PhoneNumber = phoneNumber;
                loginOTP.OTP = base64Otp;
                loginOTP.DateTime = istTime;

                await repository.UpdateOTP(loginOTP);

                return Results.Ok(true);
            }

            return Results.Ok(false);
        });

        //ValidateOTP with OTP using SMSGateWay
        group.MapPost("/ValidateOTP", async (IAadhakiloRepository repository, validateOTPRequest loginOTPRequest, IConfiguration config) =>
        {
            string phoneNumber = loginOTPRequest.PhoneNumber;

            PartnerLogin? partnerLogin = await repository.ValidateOTP(phoneNumber);

            if (partnerLogin == null)
            {
                return Results.Ok(false); // No OTP found or expired
            } 
            
            if (partnerLogin.OTP == null)
            {
                return Results.Ok(false); // No OTP found or expired
            }

            if (loginOTPRequest.OTP == partnerLogin.OTP)
            {
                return Results.Ok(partnerLogin);
            }
            else
            {
                return Results.Ok(false);
            }
        });


        //ValidateOTP with OTP using SMSGateWay
        group.MapPost("/ValidateUser", async (IAadhakiloRepository repository, ValidUserRequest request, IConfiguration config) =>
        {
            string phoneNumber = request.PhoneNumber;

            if (string.IsNullOrEmpty(phoneNumber))
            {
                return Results.Ok(false); // No phone number provided
            }

            bool isExist = await repository.GetAadhakiloPartners(phoneNumber);

            if (isExist)
            {
                return Results.Ok(true); // valid user
            }           
            else
            {
                return Results.Ok(false);
            }
        });

        //GetOrders aadhakilo partner
        group.MapGet("/GetOrdersPlaced", async (IAadhakiloRepository repository) =>
        {
            var orders = await repository.GetOrdersPlaced();
            return Results.Ok(orders);
        });

        //GetOrders aadhakilo partner
        group.MapGet("/GetOrdersPlacedProducts/{OrderID}", async (long OrderID,IAadhakiloRepository repository) =>
        {
            var orderProducts = await repository.GetOrderProductsByOrderIdAsync(OrderID);
            return Results.Ok(orderProducts);
        });

        group.MapPost("/connect-call", async (ConnectCallRequest connectCallRequest, IConfiguration configuration, IAadhakiloRepository repository) =>
        {
            var from = connectCallRequest.From;
            var to = connectCallRequest.To;
            var callerId = "040-482-12345";

            var data = new FormUrlEncodedContent(new[]
            {
                     new KeyValuePair<string, string>("From", from),
                     new KeyValuePair<string, string>("To", to),
                     new KeyValuePair<string, string>("CallerId", callerId),
                    new KeyValuePair<string, string>("Record", "true")
            });

            // Replace with your actual credentials and values
            var apiKey = configuration.GetConnectionString("apiKey");
            var apiToken = configuration.GetConnectionString("apiToken");
            var subdomain = configuration.GetConnectionString("subdomain");
            var sid = configuration.GetConnectionString("sid");

            var url = $"https://{subdomain}/v1/Accounts/{sid}/Calls/connect";

            var client = new HttpClient();
            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{apiKey}:{apiToken}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            try
            {
                var response = await client.PostAsync(url, data);
                var responseString = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    // 🔹 Log error response in DB
                    var errorLog = new ErrorLog
                    {
                        Source = "ConnectCall API",
                        Message = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}",
                        StackTrace = responseString  // log full API error response here
                    };

                    await repository.InsertErrorLog(errorLog);

                    return Results.Problem($"Call API failed: {response.StatusCode}");
                }


                // Deserialize XML to C# object
                var serializer = new XmlSerializer(typeof(TwilioResponse));
                using var reader = new StringReader(responseString);
                var result = (TwilioResponse)serializer.Deserialize(reader)!;

                return Results.Ok(result); // ← this will return proper JSON
            }
            catch (Exception ex)
            {
                var errorLog = new ErrorLog
                {
                    Source = "ConnectCall API Exception",
                    Message = ex.Message,
                    StackTrace = ex.StackTrace
                };

                await repository.InsertErrorLog(errorLog);

                return Results.Problem($"Exception occurred: {ex.Message}");
            }
        });

        group.MapPost("/upload-delivery-image", async (ImageUploadRequest request, IConfiguration config) =>
        {
            if (request == null || string.IsNullOrEmpty(request.Base64Image))
                return Results.BadRequest("Invalid request");

            try
            {
                // Read Azure Blob Storage config values
                string connectionString = config["images-blob-constr"];
                string containerName = config["delivery-images"];

                // Convert Base64 to byte[]
                byte[] imageBytes = Convert.FromBase64String(request.Base64Image);

                // Create Blob client
                BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
                BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);

                // Ensure the container exists
                await containerClient.CreateIfNotExistsAsync();
                await containerClient.SetAccessPolicyAsync(PublicAccessType.Blob); // Optional: make blob public

                // Set file name
                string blobName = $"delivery-images/{request.OrderID}/{Guid.NewGuid()}_{request.FileName}";
                BlobClient blobClient = containerClient.GetBlobClient(blobName);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    await blobClient.UploadAsync(ms, overwrite: true);
                }

                // Return the blob URL
                var imageUrl = blobClient.Uri.ToString();
                return Results.Ok(new { ImageUrl = imageUrl });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Upload Error: {ex.Message}");
                return Results.Problem("Error uploading image. Try again.");
            }
        });

        group.MapGet("/Credentials", async (IAadhakiloRepository repository) =>
        {
            Credentials credentials = await repository.GetCredentials();

            return Results.Ok(credentials);
        });


        //UpdateDeliveryStatus this api only used in backoffice and partner portal to update order status
        group.MapPost("/UpdateDeliveryStatusPartner", async (IAadhakiloRepository repository, UpdateDeliveryStatusPartnerReq request) =>
        {
            await repository.UpdateDeliveryStatusPartner(request);
            if (request.DeliveryStatus == "Order Delivered")
            {
                await repository.InsertInvoices(request.OrderID);
            }
            return Results.Ok();
        });

        return group;
    }
}

