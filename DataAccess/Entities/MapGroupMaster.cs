namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MapGroupMaster")]
    public partial class MapGroupMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal MapGroupId { get; set; }

        [StringLength(50)]
        public string MapGroupName { get; set; }

        public bool? IsActive { get; set; }
    }
}
