namespace Shop.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MetaGiay")]
    public partial class MetaGiay
    {
        [Key]
        public int mameta { get; set; }

        [StringLength(255)]
        public string keymeta { get; set; }

        [StringLength(255)]
        public string valuemeta { get; set; }

        public int? maGiay { get; set; }

        public virtual Giay Giay { get; set; }
    }
}
