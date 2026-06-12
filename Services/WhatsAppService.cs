using System.Text;
using AadhakiloBackOfficeAPI.Entities;
using Newtonsoft.Json;
using RestSharp;

namespace AadhakiloBackOfficeAPI.Services
{
    public class WhatsAppService
    {
        public async static Task<bool> SendWhatsAppTemplate(GetOrdersDetails getOrdersDetails, IConfiguration configuration)
        {
            var ExotelFrom = configuration["ExotelFrom"];
            var apiKey = configuration["ExotelApiKey"];
            var apiToken = configuration["ExotelApiToken"];
            var subdomain = configuration["ExotelSubdomain"]; // e.g., api.in.exotel.com
            var sid = configuration["ExotelSid"];             // your Exotel SID

            bool isWhatsAppSent = false;

            try
            {
                //Prepare Template Request
                var templateRequest = PrepareTemplateRequest(getOrdersDetails, ExotelFrom);

                var options = new RestClientOptions("https://api.exotel.com")
                {
                    Timeout = TimeSpan.FromMilliseconds(30000),  // Set timeout to 30 seconds
                };

                var client = new RestClient(options);

                var request = new RestRequest($"https://{subdomain}/v2/accounts/{sid}/messages", Method.Post);

                // Add Basic Authentication header
                var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{apiKey}:{apiToken}"));
                request.AddHeader("Authorization", $"Basic {authValue}");
                request.AddHeader("Content-Type", "application/json");


                // Convert templateRequest to JSON string
                var body = JsonConvert.SerializeObject(templateRequest);

                request.AddStringBody(body, DataFormat.Json);

                RestResponse response = await client.ExecuteAsync(request);

                // Check if response is not null and status code is 202
                if (response != null)
                {
                    if (response.Content != null)
                    {

                        // Deserialize the response content to a WhatsAppTemplateResponse object
                        WhatsAppTemplateResponse whatsAppTemplateResponse = JsonConvert.DeserializeObject<WhatsAppTemplateResponse>(response.Content);

                        if (whatsAppTemplateResponse != null)
                        {
                            // Check if the HTTP status code is 202 (Accepted)
                            if (whatsAppTemplateResponse.http_code == 202)  // 202 Accepted
                            {
                                return isWhatsAppSent = true;
                                //return Results.Accepted(whatsAppTemplateResponse.http_code.ToString(), whatsAppTemplateResponse);
                            }
                        }
                    }
                }

                return isWhatsAppSent = false;
            }
            catch (Exception ex)
            {
                return isWhatsAppSent = false;

            }
        }

        /// <summary>
        /// Prepares a WhatsAppTemplateRequest for sending a WhatsApp template message via Exotel.
        /// </summary>
        /// <param name="bookingDetails">Booking details including user information.</param>
        /// <param name="ExotelFrom">Sender ID or number configured in Exotel.</param>
        /// <returns>Prepared WhatsAppTemplateRequest object.</returns>
        private static WhatsAppTemplateRequest PrepareTemplateRequest(GetOrdersDetails getOrdersDetails, string ExotelFrom)
        {
            // Initialize the request object
            WhatsAppTemplateRequest whatsAppTemplateRequest = new WhatsAppTemplateRequest();
            whatsAppTemplateRequest.custom_data = getOrdersDetails.ReferenceID; // Custom tracking data
            whatsAppTemplateRequest.status_callback = "https://webhook.site"; // URL for receiving status updates

            // Initialize the WhatsApp object that holds message details
            Whatsapp whatsapp = new Whatsapp();
            List<Message> messages = new List<Message>();

            // Create a new message
            Message message = new Message
            {
                from = ExotelFrom, // Sender number
                to = getOrdersDetails.PhoneNumber // Receiver number
            };

            // Define the content of the message
            Content content = new Content
            {
                type = "template" // Using template message type
            };

            // Define the template
            Template template = new Template
            {
                name = "order_confirmation" // Template name defined in WhatsApp Business Account
            };

            // Set language preferences for the template
            Language language = new Language
            {
                policy = "deterministic", // Ensures a specific template version
                code = "en_US" // English language template
            };

            // Prepare the template components
            List<Component> components = new List<Component>();
            Component component = new Component
            {
                type = "body" // Template body
            };

            // Add dynamic parameters to the template
            List<AadhakiloBackOfficeAPI.Entities.Parameter> parameters = new List<AadhakiloBackOfficeAPI.Entities.Parameter>();
            AadhakiloBackOfficeAPI.Entities.Parameter parameter = new AadhakiloBackOfficeAPI.Entities.Parameter
            {
                type = "text",
                text = getOrdersDetails.ReferenceID // Booking ID as a parameter
            };
            parameters.Add(parameter);

            // Assign parameters to the component
            component.parameters = parameters;
            components.Add(component);

            // Complete template setup
            template.language = language;
            template.components = components;

            // Assign template to content
            content.template = template;

            // Assign content to the message
            message.content = content;

            // Add message to list
            messages.Add(message);

            // Assign messages to WhatsApp object
            whatsapp.messages = messages;

            // Assign WhatsApp details to the request
            whatsAppTemplateRequest.whatsapp = whatsapp;

            // Return the final request object
            return whatsAppTemplateRequest;
        }


        public async static Task<bool> SendWhatsAppTemplatev1(GetOrdersDetails getOrdersDetails, IConfiguration configuration,string WhatsAppTemplate)
        {
            var ExotelFrom = configuration["ExotelFrom"];
            var apiKey = configuration["ExotelApiKey"];
            var apiToken = configuration["ExotelApiToken"];
            var sid = configuration["ExotelSid"];             // your Exotel SID

            var subdomain = configuration["ExotelSubdomain"]; // e.g., api.in.exotel.com


            //var ExotelFrom = configuration["ExotelFrom"];
            //var apiKey = configuration["ExotelApiKey"];
            //var apiToken = configuration["ExotelApiToken"];
            //var sid = configuration["ExotelSid"];             // your Exotel SID

            bool isWhatsAppSent = false;

            try
            {
                //Prepare Template Request
                var templateRequest = PrepareTemplateRequestv1(getOrdersDetails, ExotelFrom,WhatsAppTemplate);

                var options = new RestClientOptions("https://api.exotel.com")
                {
                    Timeout = TimeSpan.FromMilliseconds(30000),  // Set timeout to 30 seconds
                };

                var client = new RestClient(options);

                var request = new RestRequest($"https://{subdomain}/v2/accounts/{sid}/messages", Method.Post);

                // Add Basic Authentication header
                var authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{apiKey}:{apiToken}"));
                request.AddHeader("Authorization", $"Basic {authValue}");
                request.AddHeader("Content-Type", "application/json");


                // Convert templateRequest to JSON string
                var body = JsonConvert.SerializeObject(templateRequest);

                request.AddStringBody(body, DataFormat.Json);

                RestResponse response = await client.ExecuteAsync(request);

                // Check if response is not null and status code is 202
                if (response != null)
                {
                    if (response.Content != null)
                    {

                        // Deserialize the response content to a WhatsAppTemplateResponse object
                        WhatsAppTemplateResponse whatsAppTemplateResponse = JsonConvert.DeserializeObject<WhatsAppTemplateResponse>(response.Content);

                        if (whatsAppTemplateResponse != null)
                        {
                            // Check if the HTTP status code is 202 (Accepted)
                            if (whatsAppTemplateResponse.http_code == 202)  // 202 Accepted
                            {
                                return isWhatsAppSent = true;
                                //return Results.Accepted(whatsAppTemplateResponse.http_code.ToString(), whatsAppTemplateResponse);
                            }
                        }
                    }
                }

                return isWhatsAppSent = false;
            }
            catch (Exception ex)
            {
                return isWhatsAppSent = false;

            }
        }


        /// <summary>
        /// Prepares a WhatsAppTemplateRequest for sending a WhatsApp template message via Exotel.
        /// </summary>
        /// <param name="bookingDetails">Booking details including user information.</param>
        /// <param name="ExotelFrom">Sender ID or number configured in Exotel.</param>
        /// <returns>Prepared WhatsAppTemplateRequest object.</returns>
        private static WhatsAppTemplateRequest PrepareTemplateRequestv1(GetOrdersDetails getOrdersDetails, string ExotelFrom,string WhatsAppTemplate)
        {
            // Initialize the request object
            WhatsAppTemplateRequest whatsAppTemplateRequest = new WhatsAppTemplateRequest();
            //whatsAppTemplateRequest.custom_data = getOrdersDetails.ReferenceID; // Custom tracking data
            whatsAppTemplateRequest.status_callback = "https://webhook.site"; // URL for receiving status updates

            // Initialize the WhatsApp object that holds message details
            Whatsapp whatsapp = new Whatsapp();
            List<Message> messages = new List<Message>();

            // Create a new message
            Message message = new Message
            {
                from = ExotelFrom, // Sender number
                to = getOrdersDetails.PhoneNumber // Receiver number
            };

            // Define the content of the message
            Content content = new Content
            {
                type = "template" // Using template message type
            };

            // Define the template
            Template template = new Template
            {
                name = WhatsAppTemplate // Template name defined in WhatsApp Business Account
            };

            // Set language preferences for the template
            Language language = new Language
            {
                policy = "deterministic", // Ensures a specific template version
                code = "en_US" // English language template
            };

            // Prepare the template components
            List<Component> components = new List<Component>();
            Component component = new Component
            {
                type = "body" // Template body
            };

            // Add dynamic parameters to the template
            List<AadhakiloBackOfficeAPI.Entities.Parameter> parameters = new List<AadhakiloBackOfficeAPI.Entities.Parameter>();
            AadhakiloBackOfficeAPI.Entities.Parameter parameter = new AadhakiloBackOfficeAPI.Entities.Parameter
            {
                type = "text",
                text = getOrdersDetails.ReferenceID // Booking ID as a parameter
            };
            parameters.Add(parameter);

            // Assign parameters to the component
            component.parameters = parameters;
            components.Add(component);

            // Complete template setup
            template.language = language;
            template.components = components;

            // Assign template to content
            content.template = template;

            // Assign content to the message
            message.content = content;

            // Add message to list
            messages.Add(message);

            // Assign messages to WhatsApp object
            whatsapp.messages = messages;

            // Assign WhatsApp details to the request
            whatsAppTemplateRequest.whatsapp = whatsapp;

            // Return the final request object
            return whatsAppTemplateRequest;
        }
    }
}
