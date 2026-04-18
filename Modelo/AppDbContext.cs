using Microsoft.EntityFrameworkCore;

namespace WebApiDemo.Modelo
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSet para la tabla tienda_22310
        public DbSet<Producto> Tienda22310 { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("tienda_22310");
                entity.HasKey(e => e.IdProducto);
                entity.Property(e => e.IdProducto)
                      .HasColumnName("id_producto")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto)
                      .HasColumnName("nombre_producto")
                      .HasMaxLength(100)
                      .IsRequired(false);

                entity.Property(e => e.Descripcion)
                      .HasColumnName("descripcion")
                      .HasColumnType("text")
                      .IsRequired(false);

                entity.Property(e => e.Precio)
                      .HasColumnName("precio")
                      .HasColumnType("decimal(10,2)");

                entity.Property(e => e.Stock)
                      .HasColumnName("stock");
            });
        }
    }
}
