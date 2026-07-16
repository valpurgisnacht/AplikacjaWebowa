using AnkietyWebowe.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnkietyWebowe.Data;

public class BazaDanych : IdentityDbContext<Uzytkownik>
{
    public BazaDanych(DbContextOptions<BazaDanych> opcje) : base(opcje) { }

    public DbSet<Ankieta> Ankiety { get; set; }
    public DbSet<Opcja>   Opcje   { get; set; }
    public DbSet<Glos>    Glosy   { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Ankieta>()
            .HasOne(a => a.Tworzyciel)
            .WithMany()
            .HasForeignKey(a => a.TworzycielId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Ankieta>()
            .HasMany(a => a.Opcje)
            .WithOne(o => o.Ankieta)
            .HasForeignKey(o => o.AnkietaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Opcja>()
            .HasMany(o => o.Glosy)
            .WithOne(g => g.Opcja)
            .HasForeignKey(g => g.OpcjaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Glos>()
            .Property(g => g.AnkietaId)
            .IsRequired();

        builder.Entity<Glos>()
            .HasIndex(g => new { g.AnkietaId, g.UzytkownikId })
            .IsUnique();
    }
}
