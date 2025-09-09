using Microsoft.EntityFrameworkCore;
using practica_web3.models;

namespace practica_web3.data
{
    public class ArtesaniasDBContext : DbContext
    {
        // Variable estática para la cadena de conexión por defecto
        public static string DefaultConnectionString { get; set; }

        public ArtesaniasDBContext(DbContextOptions<ArtesaniasDBContext> options) : base(options) { }

        // Constructor sin parámetros SOLO para scaffolding
        public ArtesaniasDBContext() { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured && !string.IsNullOrEmpty(DefaultConnectionString))
            {
                optionsBuilder.UseSqlServer(DefaultConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar claves primarias explícitamente
            modelBuilder.Entity<Cliente>()
                .HasKey(c => c.IdCliente);

            modelBuilder.Entity<Producto>()
                .HasKey(p => p.IdProducto);

            modelBuilder.Entity<Pedido>()
                .HasKey(p => p.IdPedido);

            modelBuilder.Entity<DetallePedido>()
                .HasKey(d => d.IdDetalle);

            // Relación Pedido-Cliente (Many-to-One)
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.IdCliente);

            // Relación Pedido-DetallePedido (One-to-Many)
            modelBuilder.Entity<Pedido>()
                .HasMany(p => p.DetallePedidos)
                .WithOne(d => d.Pedido)
                .HasForeignKey(d => d.IdPedido);

            // Relación DetallePedido-Producto (Many-to-One)
            modelBuilder.Entity<DetallePedido>()
                .HasOne(d => d.Producto)
                .WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdProducto);
        }
    }
}