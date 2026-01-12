namespace GSUPAXRADARCatalogs.API.DTO
{
    public class LambdaRequest
    {
        public string Action { get; set; } = string.Empty;
        public string? Token { get; set; }
        public Dictionary<string, object>? Parameters { get; set; }
    }
}
