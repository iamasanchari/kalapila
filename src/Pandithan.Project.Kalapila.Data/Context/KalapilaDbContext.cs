using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Context;

public class KalapilaDbContext : DbContext
{
    public KalapilaDbContext(DbContextOptions<KalapilaDbContext> options) : base(options) { }

    public DbSet<UserDetail> UserDetails => Set<UserDetail>();
    public DbSet<TopicDetail> TopicDetails => Set<TopicDetail>();
    public DbSet<CompetorDetail> CompetorDetails => Set<CompetorDetail>();
    public DbSet<CompetorTopicMapping> CompetorTopicMappings => Set<CompetorTopicMapping>();
    public DbSet<MessageLog> MessageLogs => Set<MessageLog>();
    public DbSet<FanCompetorMapping> FanCompetorMappings => Set<FanCompetorMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // UserDetails
        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.HasIndex(u => u.UserName).IsUnique();
        });

        // TopicDetails
        modelBuilder.Entity<TopicDetail>(entity =>
        {
            entity.HasIndex(t => t.TopicName).IsUnique();

            entity.HasOne(t => t.CreatedByUser)
                  .WithMany(u => u.CreatedTopics)
                  .HasForeignKey(t => t.CreatedUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // CompetorDetails
        modelBuilder.Entity<CompetorDetail>(entity =>
        {
            entity.HasOne(c => c.CreatedByUser)
                  .WithMany(u => u.CreatedCompetors)
                  .HasForeignKey(c => c.CreatedUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // CompetorTopicMapping
        modelBuilder.Entity<CompetorTopicMapping>(entity =>
        {
            entity.HasOne(m => m.Topic)
                  .WithMany(t => t.CompetorMappings)
                  .HasForeignKey(m => m.TopicId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Competor)
                  .WithMany(c => c.TopicMappings)
                  .HasForeignKey(m => m.CompetorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // MessageLog
        modelBuilder.Entity<MessageLog>(entity =>
        {
            entity.HasOne(ml => ml.Sender)
                  .WithMany(u => u.Messages)
                  .HasForeignKey(ml => ml.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ml => ml.Topic)
                  .WithMany(t => t.Messages)
                  .HasForeignKey(ml => ml.TopicId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // FanCompetorMapping — unique vote constraint (user can only vote once per mapping)
        modelBuilder.Entity<FanCompetorMapping>(entity =>
        {
            entity.HasIndex(f => new { f.UserId, f.CompMapid }).IsUnique();

            entity.HasOne(f => f.User)
                  .WithMany(u => u.FanVotes)
                  .HasForeignKey(f => f.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.CompetorMapping)
                  .WithMany(m => m.FanVotes)
                  .HasForeignKey(f => f.CompMapid)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
