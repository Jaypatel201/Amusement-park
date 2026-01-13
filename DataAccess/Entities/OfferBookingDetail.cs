namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OfferBookingDetail")]
    public partial class OfferBookingDetail
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal OBId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? OBPId { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }

        [StringLength(50)]
        public string BookingDate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? NoOfGuest { get; set; }

        [StringLength(300)]
        public string Message { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? OfferAvailedPrice { get; set; }

        public DateTime? OfferAvailedDate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TotalBookingAmount { get; set; }

        public bool? IsBooked { get; set; }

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
