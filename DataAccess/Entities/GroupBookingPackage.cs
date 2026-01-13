namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GroupBookingPackage")]
    public partial class GroupBookingPackage
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal GBPId { get; set; }

        [StringLength(200)]
        public string GBPTitle { get; set; }

        public string GBPDescription { get; set; }

        [StringLength(70)]
        public string GBPImage { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? GBPPricePerUser { get; set; }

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
