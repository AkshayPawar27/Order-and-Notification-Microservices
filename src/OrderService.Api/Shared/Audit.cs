namespace OrderService.Api.Shared
{
    public interface IAuditTagProvider
    {
        string Get();
    }

    public class AuditTagProvider : IAuditTagProvider
    {
        public string Get() => System.DateTime.UtcNow.ToString("yyyyMMddHHmmss");
    }
}