using System.Data.Entity;
using System.Data.Entity.Migrations;

namespace OpticsServer.Models
{
    public class OpticsDbContext : DbContext
    {
        public OpticsDbContext() : base("OpticsDbConnection")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<OpticsDbContext>());
        }

        public DbSet<Optics> Optics { get; set; }
    }
    public class OpticsDbInitializer : CreateDatabaseIfNotExists<OpticsDbContext>
    {
        protected override void Seed(OpticsDbContext context)
        {
            context.Optics.AddOrUpdate(
                o => o.ID,
                new Optics { Left_Lens = "-2.0", Right_Lens = "-2.0", Price = 5000, Coating = "Antireflective", Frame_Material = "Metal", In_Installments = false },
                new Optics { Left_Lens = "-1.5", Right_Lens = "-1.75", Price = 6500, Coating = "Blue-block", Frame_Material = "Plastic", In_Installments = true }
            );
            context.SaveChanges();
        }
    }
}