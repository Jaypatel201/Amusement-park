namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OfferBookingPackage")]
    public partial class OfferBookingPackage
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal OBPId { get; set; }

        [StringLength(200)]
        public string OBPTitle { get; set; }

        public string OBPDescription { get; set; }

        public DateTime? OBPFrom { get; set; }

        public DateTime? OBPTo { get; set; }

        [StringLength(70)]
        public string OBPImage { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? OBPPricePerUser { get; set; }

        [StringLength(200)]
        public string OfferTagLine { get; set; }

        [StringLength(100)]
        public string PriceTagLine { get; set; }

        public bool? IsDisplay { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? IsAddedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsAddedBy { get; set; }

        public DateTime? IsUpdatedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsUpdatedBy { get; set; }

        public DateTime? IsDeletedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsDeletedBy { get; set; }
    }
}
