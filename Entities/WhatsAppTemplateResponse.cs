namespace AadhakiloBackOfficeAPI.Entities
{
    public class WhatsAppTemplateResponse
    {
        public string request_id { get; set; }
        public string method { get; set; }
        public int http_code { get; set; }
        public Metadata metadata { get; set; }
        public Response response { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Data
    {
        public string sid { get; set; }
    }  

    public class Metadata
    {
        public int failed { get; set; }
        public int total { get; set; }
        public int success { get; set; }
    }

    public class Response
    {
        public Whatsapp whatsapp { get; set; }
    } 
}
