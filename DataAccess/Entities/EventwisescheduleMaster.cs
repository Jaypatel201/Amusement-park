namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventwisescheduleMaster")]
    public partial class EventwisescheduleMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal EventWiseScheduleId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? EventId { get; set; }

        public DateTime? ScheduleDate { get; set; }

        [StringLength(100)]
        public string ScheduleName { get; set; }

        public DateTime? TimeFrom { get; set; }

        public DateTime? TimeTo { get; set; }

        [StringLength(100)]
        public string VenuType { get; set; }

        [StringLength(50)]
        public string Ride { get; set; }

        [StringLength(100)]
        public string Shedulesheat { get; set; }

        [StringLength(100)]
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
