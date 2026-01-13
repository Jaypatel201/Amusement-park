namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PackageBookingDetail")]
    public partial class PackageBookingDetail
    {
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal PackageBookingDetailId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackageBookingId { get; set; }

        [StringLength(50)]
        public string OrderId { get; set; }

        [StringLength(50)]
        public string PackageType { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackageId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackagePriceID { get; set; }

        public string PackageName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackagePricePerAdult { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NoOfAdult { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackagePricePerChild { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NoOfChild { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PackageSubTotal { get; set; }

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
