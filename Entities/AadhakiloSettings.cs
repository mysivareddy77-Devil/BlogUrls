namespace AadhakiloBackOfficeAPI.Entities
{
    public class AadhakiloSettings
    {
        public int id { get; set; }
        public bool SendViaMail { get; set; }
        public bool SendViaWhatsApp { get; set; }
        public bool SendViaSMS { get; set; }
        public bool isErrorLogStore { get; set; }
        public string? isTestNumber { get; set; }
    }
}
