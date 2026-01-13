namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RidesMaster")]
    public partial class RidesMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal RideId { get; set; }

        [StringLength(400)]
        public string ServiceTitle { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MapPointerID { get; set; }

        [StringLength(400)]
        public string GuestMustBe { get; set; }

        [StringLength(400)]
        public string AgeInterest { get; set; }

        [StringLength(400)]
        public string RideType { get; set; }

        public string ServiceDescription { get; set; }

        [StringLength(100)]
        public string ServiceImage { get; set; }

        [StringLength(100)]
        public string ServiceHeaderImage { get; set; }

        [StringLength(100)]
        public string Restriction { get; set; }

        [StringLength(150)]
        public string ReelsLink { get; set; }

        public bool? IsDisplayHome { get; set; }

        public bool? IsCrown { get; set; }

        public int? RideFor { get; set; }

        public bool? IsBlur { get; set; }

        [StringLength(200)]
        public string BlurText { get; set; }

        public int? SortNum { get; set; }

        public bool? IsGroupA { get; set; }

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

        public string WaitingTime { get; set; }
    }
}
