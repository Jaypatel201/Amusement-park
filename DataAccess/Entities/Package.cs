namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Package")]
    public partial class Package
    {
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal PackageId { get; set; }

        [StringLength(50)]
        public string PackageType { get; set; }

        [StringLength(50)]
        public string OfferPackage { get; set; }

        public string Name { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PriceChild { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PriceAdult { get; set; }

        [StringLength(100)]
        public string Image { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PerDayAllowed { get; set; }

        public bool? IsBookingDateLimit { get; set; }

        public DateTime? CanBookFrom { get; set; }

        public DateTime? CanBookTo { get; set; }

        public DateTime? NoBookFrom { get; set; }

        public DateTime? NoBookTo { get; set; }

        public int? SortNum { get; set; }

        public int? DisplayIndex { get; set; }

        public bool? IsDisplay { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? IsAddedOn { get; set; }

        [StringLength(50)]
        public string IsAddedBy { get; set; }

        public DateTime? IsUpdatedOn { get; set; }

        [StringLength(50)]
        public string IsUpdatedBy { get; set; }

        public DateTime? IsDeletedOn { get; set; }

        [StringLength(50)]
        public string IsDeletedBy { get; set; }
    }
}
