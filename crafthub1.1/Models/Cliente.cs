using System;
using System.Collections.Generic;

namespace crafthub1._1.Models
{
    public partial class Cliente
    {
        public int ClienteID { get; set; }
        public string NombreCompleto { get; set; }
        public string CorreoGmail { get; set; }
        public string Telefono { get; set; }
        public string DireccionEnvio { get; set; }
        public DateTime? FechaRegistro { get; set; }

        // --- PROPIEDADES NUEVAS (Para que no marque error el controlador) ---
        public string Password { get; set; }
        public string CodigoVerificacion { get; set; }
        public bool? CuentaConfirmada { get; set; }
    }
}