using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP_SYSTEM.DTOs
{
    public class ItemDTO
    {
        public int ItemId { get; set; }
        [Required, MaxLength(50)]
        public string ItemCode { get; set; }
        [Required, MaxLength(150)]
        public string ItemName { get; set; }
        [Required]
        public int BaseUnitId { get; set; }
        [Required, RegularExpression("Inventory|Service|Package")]
        public string ItemType { get; set; }
        public List<ItemUOMDTO> UOMs { get; set; }
        public List<ItemBarcodeDTO> Barcodes { get; set; }
        public List<PriceListDTO> Prices { get; set; }
    }
}
