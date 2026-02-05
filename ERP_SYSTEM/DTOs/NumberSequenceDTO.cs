namespace ERP_SYSTEM.DTOs
{
    public class NumberSequenceDTO
    {
        public int SequenceId { get; set; }
        public int CompanyId { get; set; }
        public string EntityName { get; set; }
        public string Prefix { get; set; }
        public int LastNumber { get; set; }
        public int NumberLength { get; set; }
        public string ResetType { get; set; }
        public bool IsActive { get; set; }
    }
}
