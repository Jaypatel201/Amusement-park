namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GMapAPIMaster")]
    public partial class GMapAPIMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal GMapAPIId { get; set; }

        [StringLength(50)]
        public string Imagebaseurl { get; set; }

        [StringLength(100)]
        public string GMapApiKey { get; set; }

        [StringLength(100)]
        public string AndroidApiKey { get; set; }

        [StringLength(100)]
        public string ISOApiKey { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? IsUpdatedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsUpdatedBy { get; set; }

        public bool? IsDisplay { get; set; }
    }
}
