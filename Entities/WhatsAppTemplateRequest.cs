namespace AadhakiloBackOfficeAPI.Entities
{
    public class WhatsAppTemplateRequest
    {
        public string custom_data { get; set; }
        public string status_callback { get; set; }
        public Whatsapp whatsapp { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Component
    {
        public string type { get; set; }
        public List<Parameter> parameters { get; set; }
    }

    public class Content
    {
        public string type { get; set; }
        public Template template { get; set; }
    }

    public class Language
    {
        public string policy { get; set; }
        public string code { get; set; }
    }

    public class Message
    {
        public string from { get; set; }
        public string to { get; set; }
        public Content content { get; set; }
        public string status { get; set; }
        public Data data { get; set; }
    }

    public class Parameter
    {
        public string type { get; set; }
        public string text { get; set; }
    }

    public class Template
    {
        public string name { get; set; }
        public Language language { get; set; }
        public List<Component> components { get; set; }
    }

    public class Whatsapp
    {
        public List<Message> messages { get; set; }
    }
}
