namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserAnalyticsMaster")]
    public partial class UserAnalyticsMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal UserAnalyticsId { get; set; }

        [StringLength(10)]
        public string AnalyticsType { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? UserId { get; set; }

        [StringLength(50)]
        public string UserUUID { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? AnalyticsId { get; set; }

        [StringLength(50)]
        public string AnalyticsUUID { get; set; }

        public bool? IsMultiDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? IsAddedOn { get; set; }
    }
}
