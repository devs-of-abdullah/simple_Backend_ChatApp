
using Data_Layer.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<ChatGroup> Groups { get; set; } = null!;
    public DbSet<GroupUser> GroupUsers { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;
    public DbSet<PrivateMessage> PrivateMessages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<GroupUser>()
            .HasKey(gu => new { gu.UserId, gu.GroupId });

        modelBuilder.Entity<GroupUser>()
            .HasOne(gu => gu.User)
            .WithMany(u => u.GroupUsers)
            .HasForeignKey(gu => gu.UserId);

        modelBuilder.Entity<GroupUser>()
            .HasOne(gu => gu.Group)
            .WithMany(g => g.GroupUsers)
            .HasForeignKey(gu => gu.GroupId);

        
        modelBuilder.Entity<PrivateMessage>()
            .HasOne(pm => pm.Sender)
            .WithMany(u => u.PrivateMessagesSent)
            .HasForeignKey(pm => pm.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PrivateMessage>()
            .HasOne(pm => pm.Receiver)
            .WithMany(u => u.PrivateMessagesReceived)
            .HasForeignKey(pm => pm.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
