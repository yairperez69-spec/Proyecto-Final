namespace crafthub1._1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Productos")]
    public partial class Producto
    {
        public int ProductoID { get; set; }

        public int? ArtesanoID { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreProducto { get; set; }

        [Column(TypeName = "text")]
        public string Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int StockActual { get; set; }

        [StringLength(50)]
        public string Categoria { get; set; }

        public string ImagenURL { get; set; }

        public virtual Artesano Artesano { get; set; }
    }
}
