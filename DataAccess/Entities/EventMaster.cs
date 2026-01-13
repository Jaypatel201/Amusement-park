namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventMaster")]
    public partial class EventMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal EventId { get; set; }

        [StringLength(100)]
        public string EventName { get; set; }

        public DateTime? EventDateFrom { get; set; }

        public DateTime? EventDateTo { get; set; }

        [StringLength(50)]
        public string EventDays { get; set; }

        [StringLength(200)]
        public string EventImg { get; set; }

        public bool? AloatParking { get; set; }

        [StringLength(50)]
        public string ApproxParking { get; set; }

        [StringLength(50)]
        public string ParkingFor { get; set; }

        [StringLength(50)]
        public string ParkingUUID { get; set; }

        [StringLength(50)]
        public string UUID { get; set; }

        [StringLength(50)]
        public string EventTypeId { get; set; }

        [StringLength(50)]
        public string ApproxGuest { get; set; }

        public string Description { get; set; }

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
