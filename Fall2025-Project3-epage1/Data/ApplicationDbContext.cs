using Fall2025_Project3_epage1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fall2025_Project3_epage1.Data;
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }
    public DbSet<Movies> Movies { get; set; } = default!;
    public DbSet<Actors> Actors { get; set; } = default!;
    public DbSet<MovAct> MovActs { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder) {
            base.OnModelCreating(builder); 

            builder.Entity<MovAct> ().HasKey(ma => 
                new {ma.MovieId, ma.ActorId});

            builder.Entity<MovAct> ().HasOne(ma => ma.Mov)
                .WithMany(m => m.MovActors)
                .HasForeignKey(ma => ma.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<MovAct>().HasOne(ma => ma.Act)
                .WithMany(a => a.MovActors)
                .HasForeignKey(ma => ma.ActorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
