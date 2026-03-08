using Microsoft.EntityFrameworkCore;
using Proyectocatering.Entity;

namespace Proyectocatering.DAL.DBCONTEXT
{
    public partial class CateringMgContext : DbContext
    {
        public CateringMgContext() { }

        public CateringMgContext(DbContextOptions<CateringMgContext> options)
            : base(options) { }

        // DbSet con alias para controladores
        public virtual DbSet<Usuario> Usuarios { get; set; }
        public virtual DbSet<Rol> Rols { get; set; }
        public virtual DbSet<Empleado> Empleados { get; set; }
        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<Plato> Platos { get; set; }
        public virtual DbSet<TipoPlato> TipoPlatos { get; set; }
        public virtual DbSet<Pedido> Pedidos { get; set; }
        public virtual DbSet<DetallePedido> DetallePedidos { get; set; }
        public virtual DbSet<Pago> Pagos { get; set; }
        public virtual DbSet<TipoPago> TipoPagos { get; set; }
        public virtual DbSet<OrdenProduccion> OrdenProduccions { get; set; }
        public virtual DbSet<Insumo> Insumos { get; set; }
        public virtual DbSet<Receta> Receta { get; set; }
        public virtual DbSet<RecetaInsumo> RecetaInsumos { get; set; }
        public virtual DbSet<Bitacora> Bitacoras { get; set; }
        public DbSet<MovimientoInsumo> MovimientoInsumos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;Database=CateringMG;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuario");
                entity.HasKey(e => e.IdUsuario);

                entity.HasOne(e => e.IdEmpleadoNavigation)
                      .WithMany(emp => emp.Usuarios)
                      .HasForeignKey(e => e.IdEmpleado)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(e => e.IdRolNavigation)
                      .WithMany(r => r.Usuarios)
                      .HasForeignKey(e => e.IdRol)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // Empleado
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.ToTable("Empleado");
                entity.HasKey(e => e.IdEmpleado);

                entity.HasOne(e => e.IdRolNavigation)
                      .WithMany(r => r.Empleados)
                      .HasForeignKey(e => e.IdRol)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // Rol
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.ToTable("Rol");
                entity.HasKey(e => e.IdRol);
            });

            // Plato
            modelBuilder.Entity<Plato>(entity =>
            {
                entity.ToTable("Plato");
                entity.HasKey(e => e.IdPlato);

                entity.HasOne(p => p.IdTipoPlatoNavigation)
                      .WithMany(tp => tp.Platos)
                      .HasForeignKey(p => p.IdTipoPlato)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasMany(p => p.Receta)
                      .WithOne(r => r.IdPlatoNavigation)
                      .HasForeignKey(r => r.IdPlato);

                entity.HasMany(p => p.DetallePedidos)
                      .WithOne(d => d.Plato)
                      .HasForeignKey(d => d.IdPlato);
            });

            // TipoPlato
            modelBuilder.Entity<TipoPlato>(entity =>
            {
                entity.ToTable("TipoPlato");
                entity.HasKey(e => e.IdTipoPlato);
            });

            // Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("Pedido");
                entity.HasKey(e => e.IdPedido);

                entity.HasOne(p => p.IdClienteNavigation)
                      .WithMany(c => c.Pedidos)
                      .HasForeignKey(p => p.IdCliente)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // DetallePedido
            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.ToTable("DetallePedido");
                entity.HasKey(d => d.IdDetallePedido);

                entity.HasOne(d => d.Pedido)
                      .WithMany(p => p.DetallePedidos)
                      .HasForeignKey(d => d.IdPedido)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.Plato)
                      .WithMany(p => p.DetallePedidos)
                      .HasForeignKey(d => d.IdPlato)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasMany(d => d.OrdenProduccions)
                      .WithOne(op => op.DetallePedido)
                      .HasForeignKey(op => op.IdDetallePedido);
            });

            // OrdenProduccion
            modelBuilder.Entity<OrdenProduccion>(entity =>
            {
                entity.ToTable("OrdenProduccion");
                entity.HasKey(op => op.IdOrdenProduccion);

                entity.HasOne(op => op.DetallePedido)
                      .WithMany(d => d.OrdenProduccions)
                      .HasForeignKey(op => op.IdDetallePedido)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });
            

            // Pago
            modelBuilder.Entity<Pago>(entity =>
            {
                entity.ToTable("Pago");
                entity.HasKey(e => e.IdPago);

                entity.HasOne(p => p.IdPedidoNavigation)
                      .WithMany(pe => pe.Pagos)
                      .HasForeignKey(p => p.IdPedido)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(p => p.IdTipoPagoNavigation)
                      .WithMany(tp => tp.Pagos)
                      .HasForeignKey(p => p.IdTipoPago)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // TipoPago
            modelBuilder.Entity<TipoPago>(entity =>
            {
                entity.ToTable("TipoPago");
                entity.HasKey(e => e.IdTipoPago);
            });

            // Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("Cliente");
                entity.HasKey(e => e.IdCliente);
            });

            // Bitacora
            modelBuilder.Entity<Bitacora>(entity =>
            {
                entity.ToTable("Bitacora");
                entity.HasKey(b => b.IdBitacora);

                entity.HasOne(b => b.IdUsuarioNavigation)
                      .WithMany(u => u.Bitacoras)
                      .HasForeignKey(b => b.IdUsuario)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            

            // Insumo
            modelBuilder.Entity<Insumo>(entity =>
            {
                entity.ToTable("Insumo");
                entity.HasKey(e => e.IdInsumo);
            });

            // Receta
            modelBuilder.Entity<Receta>(entity =>
            {
                entity.ToTable("Receta");
                entity.HasKey(r => r.IdReceta);

                entity.HasOne(r => r.IdPlatoNavigation)
                      .WithMany(p => p.Receta)
                      .HasForeignKey(r => r.IdPlato)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasMany(r => r.RecetaInsumos)
                      .WithOne(ri => ri.IdRecetaNavigation)
                      .HasForeignKey(ri => ri.IdReceta)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // RecetaInsumo
            modelBuilder.Entity<RecetaInsumo>(entity =>
            {
                entity.ToTable("RecetaInsumo");
                entity.HasKey(e => e.IdRecetaInsumo);

                entity.HasOne(e => e.IdRecetaNavigation)
                      .WithMany(r => r.RecetaInsumos)
                      .HasForeignKey(e => e.IdReceta)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(e => e.IdInsumoNavigation)
                      .WithMany(i => i.RecetaInsumos)
                      .HasForeignKey(e => e.IdInsumo)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });
            // MovimientoInsumo
            modelBuilder.Entity<MovimientoInsumo>(entity =>
            {
                entity.ToTable("MovimientoInsumo");
                entity.HasKey(e => e.IdMovimiento);

                entity.Property(e => e.TipoMovimiento)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(e => e.Descripcion)
                      .HasMaxLength(200);

                entity.Property(e => e.Cantidad)
                      .HasColumnType("decimal(10,2)");

                entity.Property(e => e.PrecioUnitario)
                      .HasColumnType("decimal(10,2)");


            });


            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
