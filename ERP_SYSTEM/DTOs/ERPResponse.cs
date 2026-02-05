namespace ERP_SYSTEM.DTOs
{
    public class ERPResponse<T>
    {
        public string Status { get; set; } = "success"; // success / fail / error
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
