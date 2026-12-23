
using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.Data;

// Primary constructor: nhận cấu hình kết nối DB từ Dependency Injection trong Program.cs
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Mỗi DbSet<T> tương ứng với 1 bảng trong PostgreSQL
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SkillTree> SkillTrees => Set<SkillTree>();
    public DbSet<SkillNode> SkillNodes => Set<SkillNode>();
    public DbSet<SkillEdge> SkillEdges => Set<SkillEdge>();
    public DbSet<SkillResource> SkillResources => Set<SkillResource>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            // Tạo Unique Index trong PostgreSQL để không trùng Username / Email
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            // Bỏ qua Level vì đây là thuộc tính tự tính từ TotalXp
            entity.Ignore(u => u.Level);
        });
        modelBuilder.Entity<Category>(entity =>
        {
           entity.HasKey(u=>u.Id);
           entity.Property(u=>u.Name).HasMaxLength(40).IsRequired();
           entity.Property(u=>u.Slug).HasMaxLength(50).IsRequired();
           entity.Property(u=>u.Description).HasMaxLength(250);
           entity.HasIndex(u=>u.Name).IsUnique();
           entity.HasIndex(u=>u.Slug).IsUnique();
           entity.HasMany(u=>u.SkillTrees).WithOne(c=>c.Category).HasForeignKey(c=>c.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SkillTree>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(120).IsRequired();
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.HasOne(t=>t.Owner)
            .WithMany(u=>u.SkillTrees)
            .HasForeignKey(t=>t.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SkillNode>(entity =>
        {
            entity.Property(n => n.Title).HasMaxLength(120).IsRequired();
            entity.Property(n => n.Description).HasMaxLength(1000);
            entity.Property(n => n.Status).HasConversion<string>();
            entity.Property(n => n.XpReward).HasDefaultValue(50);
        });

        modelBuilder.Entity<SkillEdge>(entity =>
        {
            entity.HasOne(e => e.PrerequisiteNode).WithMany(n => n.OutgoingEdges)
                .HasForeignKey(e => e.PrerequisiteNodeId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.TargetNode).WithMany(n => n.IncomingEdges)
                .HasForeignKey(e => e.TargetNodeId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.PrerequisiteNodeId, e.TargetNodeId }).IsUnique();
        });

        modelBuilder.Entity<SkillResource>(entity =>
        {
            entity.Property(r => r.Title).HasMaxLength(150).IsRequired();
            entity.Property(r => r.Type).HasConversion<string>();
            entity.Property(r => r.Url).HasMaxLength(500);
            entity.Property(r=> r.FileKey).HasMaxLength(500);
            entity.Property(r=>r.FileName).HasMaxLength(255);
            entity.Property(r=>r.ContentType).HasMaxLength(100);
        });
    }
}
