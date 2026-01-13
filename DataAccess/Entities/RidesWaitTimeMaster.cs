namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RidesWaitTimeMaster")]
    public partial class RidesWaitTimeMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal RidesWaitTimeId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? RideId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? EmployeeId { get; set; }

        [StringLength(50)]
        public string EmployeeName { get; set; }

        public DateTime? ApplicableDateTime { get; set; }

        public TimeSpan? UpdateTime { get; set; }

        [StringLength(500)]
        public string Message { get; set; }

        public bool? IsCurrent { get; set; }
    }
}
