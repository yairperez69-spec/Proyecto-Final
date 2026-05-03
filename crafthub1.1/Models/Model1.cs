using System.Data.Entity;

namespace crafthub1._1.Models
{
    public partial class Model1 : DbContext
    {
        // Usa el nombre exacto de tu connectionString en Web.config
        public Model1() : base("name=ConexionBd") { }

        public virtual DbSet<Artesano> Artesanos { get; set; }
        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<Pedido> Pedidos { get; set; }
        public virtual DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuramos los decimales para evitar errores de precisión en los precios
            modelBuilder.Entity<Producto>()
                .Property(e => e.Precio)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pedido>()
                .Property(e => e.Total)
                .HasPrecision(10, 2);
        }
    }
}