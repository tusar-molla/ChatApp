using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.UserName).HasMaxLength(30);
            user.Property(u => u.Role).HasMaxLength(20);
            user.HasIndex(u => u.UserName).IsUnique();
        });

        modelBuilder.Entity<Room>(room =>
        {
            room.Property(r => r.Name).HasMaxLength(50);
            room.HasData(new Room { Id = 1, Name = "General" });
        });

        modelBuilder.Entity<Message>(message =>
        {
            message.Property(m => m.Text).HasMaxLength(Message.MaxLength);
            message.HasOne<Room>().WithMany().HasForeignKey(m => m.RoomId);
            message.HasOne(m => m.User).WithMany().HasForeignKey(m => m.UserId);
            // Supports "latest messages in a room" and keyset pagination.
            message.HasIndex(m => new { m.RoomId, m.Id });
        });
    }
}
