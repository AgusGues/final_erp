using System.ComponentModel.DataAnnotations;

namespace ERP_SYSTEM.DTOs
{
    public class ItemDTO
    {
        public int ItemId { get; set; }

        [Required(ErrorMessage = "ItemCode wajib diisi")]
        [StringLength(50)]
        public string ItemCode { get; set; }

        [Required(ErrorMessage = "ItemName wajib diisi")]
        [StringLength(100)]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "BaseUnitId wajib diisi")]
        public int BaseUnitId { get; set; }

        [Required(ErrorMessage = "ItemType wajib diisi")]
        [StringLength(20)]
        public string ItemType { get; set; }
    }
}
