namespace crafthub1._1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Artesanos")]
    public partial class Artesano
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Artesano()
        {
            Productos = new HashSet<Producto>();
        }

        public int ArtesanoID { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreNegocio { get; set; }

        [StringLength(100)]
        public string NombreRepresentante { get; set; }

        [Required]
        [StringLength(100)]
        public string CorreoContacto { get; set; }

        [StringLength(13)]
        public string RFC { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        // --- NUEVOS CAMPOS AGREGADOS PARA LA VERIFICACIÓN ---
        [StringLength(10)]
        public string CodigoVerificacion { get; set; }

        public bool EsVerificado { get; set; } // BIT en SQL es bool en C#
        // ----------------------------------------------------

        public bool? EstadoCuenta { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Producto> Productos { get; set; }
    }
}