using ETLProject.Core.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace ETLProject.Infrastracture.Data
{
    public class ELTProjectDbContext : DbContext
    {
        public ELTProjectDbContext(DbContextOptions<ELTProjectDbContext> options) : base(options) { }


        public virtual DbSet<ETLEntity> ETLEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<ETLEntity>(builder =>
            {
                builder.HasKey(e => e.Id);

                builder.Property(e => e.Tpep_pickup_datetime).HasMaxLength(3);

                builder.HasIndex(e => e.PULocationID);

                builder.HasIndex(e => e.Trip_distance);

                builder.HasIndex(e => new { e.Tpep_pickup_datetime, e.Tpep_dropoff_datetime });

                builder.HasIndex(e => new { e.Tpep_pickup_datetime, e.Tpep_dropoff_datetime, e.Passenger_count }).IsUnique();

            });
        }
    }
}
