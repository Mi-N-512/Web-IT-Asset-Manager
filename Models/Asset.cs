using System.ComponentModel.DataAnnotations;

namespace ITAssetManagementApp.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }

        public string Description { get; set; }
        public string SerialNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime PurchasedDate { get; set; }
        public string Condition { get; set; }

        public string? CreatedByUserId { get; set; }

    }
}
