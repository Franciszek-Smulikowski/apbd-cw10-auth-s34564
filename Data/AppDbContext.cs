using apbd_cw10_auth_s34564.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw10_auth_s34564.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> AppUsers => Set<AppUser>();

    public DbSet<UserNote> UserNotes => Set<UserNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasMany(user => user.Notes)
            .WithOne(note => note.AppUser)
            .HasForeignKey(note => note.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
