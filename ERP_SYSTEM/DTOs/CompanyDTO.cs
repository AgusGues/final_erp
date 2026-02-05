using System.ComponentModel.DataAnnotations;

namespace ERP_SYSTEM.DTOs
{
    public class CompanyDTO
    {
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Company Code wajib diisi")]
        [StringLength(50)]
        public string CompanyCode { get; set; }

        [Required(ErrorMessage = "Company Name wajib diisi")]
        [StringLength(50)]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Base Currency Code Code wajib diisi")]
        [StringLength(50)]
        public string BaseCurrencyCode { get; set; }

    }
}
