namespace Shop.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Giay")]
    public partial class Giay
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Giay()
        {
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
            DanhGias = new HashSet<DanhGia>();
            MetaShopLaptops = new HashSet<MetaGiay>();
        }

        [Key]
        public int maGiay { get; set; }

        [Required]
        [StringLength(100)]
        public string tenGiay { get; set; }

        public decimal? giaban { get; set; }

        [Column(TypeName = "ntext")]
        public string mota { get; set; }

        [StringLength(70)]
        public string hinh { get; set; }

        public int? mahang { get; set; }

        public int? manhucau { get; set; }

        [StringLength(100)]
        public string cpu { get; set; }

        [StringLength(100)]
        public string gpu { get; set; }

        [StringLength(100)]
        public string ram { get; set; }

        [StringLength(100)]
        public string hardware { get; set; }

        [StringLength(100)]
        public string manhinh { get; set; }

        public DateTime? ngaycapnhat { get; set; }

        public int? soluongton { get; set; }

        [StringLength(100)]
        public string pin { get; set; }

        public bool? trangthai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DanhGia> DanhGias { get; set; }

        public virtual Hang Hang { get; set; }

        public virtual NhuCau NhuCau { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MetaGiay> MetaShopLaptops { get; set; }
    }
}
