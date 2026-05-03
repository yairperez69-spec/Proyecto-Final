namespace crafthub1._1.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Pedidos")]
    public partial class Pedido
    {
        public int PedidoID { get; set; }

        public int? ClienteID { get; set; }

        public DateTime? FechaPedido { get; set; }

        public decimal? Total { get; set; }

        [StringLength(20)]
        public string EstadoPedido { get; set; }

        public virtual Cliente Cliente { get; set; }
    }
}
