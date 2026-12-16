using Microsoft.EntityFrameworkCore;
using MinimalAPI.Domain;

namespace MinimalAPI.Infrastructure.Persistence
{
    // Es la clase que sirve de puente entre nuestro codigo C# y EF Core(DbContext).
    public class ApplicationDbContext : DbContext
    {
        // Recibimos los datos de conexion a la DB(options) desde Program.cs y lo entregamos a EF Core(base) para que sepa con que DB trabajar.
        // <ApplicationDbContext> es una etiqueta para que .NET sepa exactamente que paquete de configuracion pertenece a este contexto.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet es una clase propia de EF Core que representa una tabla completa de la DB y nos da metodos para interactuar con ella.
        // => Atajo para declarar una propiedad de solo lectura y ejecutar lo que esta a la derecha cada vez que se llame a _context.Products.
        // Set es un metodo de EF Core que sirve para buscar o fabricar internamente la instancia lista del DbSet<Product> para que nunca devuelva null.
        public DbSet<Product> Products => Set<Product>();

        // protected indica que el metodo es privado para el resto del programa pero EF Core(DbContext) si tiene permiso para ejecutarlo automaticamente cuando arranca.
        // OnModelCreating nombre reservado de EF Core que significa "Al momento de crear el modelo (Plano de la DB).
        // ModelBuilder es la caja de herramientas que nos entrea EF Core como parametro, adentro de este metodo usaremos model builder para configurar cada entidad.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Instanciamos un objeto configurador enfocado en la tabla Products.
            var entity = modelBuilder.Entity<Product>();

            // table abre un bloque de configuracion extra para aplicar reglas a nivel de toda la tabla
            entity.ToTable("Products", table =>
            {
                // Precion estrictamente mayor a 0 y Stock mayor o igual a 0.
                table.HasCheckConstraint("CK_Price", "\"Price\" > 0");
                table.HasCheckConstraint("CK_Stock", "\"Stock\" >= 0");
            });

            entity.HasKey(p => p.Id);
            
            entity.Property(p => p.Id)
                .UseIdentityByDefaultColumn();

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(p => p.Stock)
                .IsRequired();

            entity.Property(p => p.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(p => p.UpdatedAt)
                .HasColumnType("timestamp with time zone");
        }
    }
}
