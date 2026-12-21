using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class CourseDbContext : DbContext
{
    public CourseDbContext(DbContextOptions<CourseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LessonProgress> LessonProgress => Set<LessonProgress>();
    public DbSet<DropboxLessonProgress> DropboxLessonProgress =>
        Set<DropboxLessonProgress>();
    public DbSet<DropboxCoupon> DropboxCoupons => Set<DropboxCoupon>();
    public DbSet<DropboxCouponRedemption> DropboxCouponRedemptions =>
        Set<DropboxCouponRedemption>();
    public DbSet<PendingRegistration> PendingRegistrations =>
        Set<PendingRegistration>();
    public DbSet<PasswordResetToken> PasswordResetTokens =>
        Set<PasswordResetToken>();
    public DbSet<SsoTicketReplay> SsoTicketReplays =>
        Set<SsoTicketReplay>();
    public DbSet<SsoExchangeCode> SsoExchangeCodes =>
        Set<SsoExchangeCode>();
    public DbSet<PortfolioHubSsoSession> PortfolioHubSsoSessions =>
        Set<PortfolioHubSsoSession>();
    public DbSet<VocabularyItem> VocabularyItems => Set<VocabularyItem>();
    public DbSet<VocabularyCategory> VocabularyCategories => Set<VocabularyCategory>();
    public DbSet<VocabularyItemCategory> VocabularyItemCategories => Set<VocabularyItemCategory>();
    public DbSet<VocabularyProgress> VocabularyProgress => Set<VocabularyProgress>();
    public DbSet<VocabularyReview> VocabularyReviews => Set<VocabularyReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LessonProgress>()
            .HasIndex(progress => new
            {
                progress.UserId,
                progress.LessonId
            })
            .IsUnique();

        modelBuilder.Entity<LessonProgress>()
            .HasOne(progress => progress.User)
            .WithMany()
            .HasForeignKey(progress => progress.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LessonProgress>()
            .HasOne(progress => progress.Lesson)
            .WithMany()
            .HasForeignKey(progress => progress.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DropboxLessonProgress>()
            .HasIndex(progress => new
            {
                progress.UserId,
                progress.LessonPath
            })
            .IsUnique();

        modelBuilder.Entity<DropboxLessonProgress>()
            .HasOne(progress => progress.User)
            .WithMany()
            .HasForeignKey(progress => progress.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DropboxCoupon>()
            .Property(coupon => coupon.Type)
            .HasConversion<string>();

        modelBuilder.Entity<DropboxCoupon>()
            .HasIndex(coupon => coupon.CodeHash)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(user => user.EmailConfirmed)
            .HasDefaultValue(true);

        modelBuilder.Entity<PendingRegistration>()
            .HasIndex(registration => registration.Email)
            .IsUnique();

        modelBuilder.Entity<PendingRegistration>()
            .HasIndex(registration => registration.ConfirmationTokenHash)
            .IsUnique();

        modelBuilder.Entity<PasswordResetToken>()
            .HasIndex(token => token.TokenHash)
            .IsUnique();

        modelBuilder.Entity<PasswordResetToken>()
            .HasIndex(token => token.UserId)
            .IsUnique();

        modelBuilder.Entity<SsoTicketReplay>()
            .HasKey(replay => replay.TicketIdHash);

        modelBuilder.Entity<SsoExchangeCode>()
            .HasKey(code => code.CodeHash);

        modelBuilder.Entity<SsoExchangeCode>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(code => code.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PortfolioHubSsoSession>()
            .HasKey(session => session.TokenId);

        modelBuilder.Entity<PortfolioHubSsoSession>()
            .HasIndex(session => new { session.UserId, session.ExpiresAt });

        modelBuilder.Entity<PortfolioHubSsoSession>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PasswordResetToken>()
            .HasOne(token => token.User)
            .WithMany()
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DropboxCouponRedemption>()
            .HasIndex(redemption => new
            {
                redemption.CouponId,
                redemption.UserId
            })
            .IsUnique();

        modelBuilder.Entity<DropboxCouponRedemption>()
            .HasOne(redemption => redemption.Coupon)
            .WithMany()
            .HasForeignKey(redemption => redemption.CouponId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DropboxCouponRedemption>()
            .HasOne(redemption => redemption.User)
            .WithMany()
            .HasForeignKey(redemption => redemption.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyCategory>()
            .HasIndex(category => new { category.UserId, category.Name })
            .IsUnique();

        modelBuilder.Entity<VocabularyCategory>()
            .HasOne(category => category.User)
            .WithMany()
            .HasForeignKey(category => category.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyItem>()
            .HasIndex(item => new { item.UserId, item.Word });

        modelBuilder.Entity<VocabularyItem>()
            .HasOne(item => item.User)
            .WithMany()
            .HasForeignKey(item => item.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyItemCategory>()
            .HasKey(link => new { link.VocabularyItemId, link.VocabularyCategoryId });

        modelBuilder.Entity<VocabularyItemCategory>()
            .HasOne(link => link.VocabularyItem)
            .WithMany(item => item.ItemCategories)
            .HasForeignKey(link => link.VocabularyItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyItemCategory>()
            .HasOne(link => link.VocabularyCategory)
            .WithMany(category => category.ItemCategories)
            .HasForeignKey(link => link.VocabularyCategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyProgress>()
            .HasIndex(progress => progress.VocabularyItemId)
            .IsUnique();

        modelBuilder.Entity<VocabularyProgress>()
            .HasOne(progress => progress.VocabularyItem)
            .WithOne(item => item.Progress)
            .HasForeignKey<VocabularyProgress>(progress => progress.VocabularyItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyProgress>()
            .HasOne(progress => progress.User)
            .WithMany()
            .HasForeignKey(progress => progress.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyReview>()
            .HasOne(review => review.VocabularyItem)
            .WithMany()
            .HasForeignKey(review => review.VocabularyItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VocabularyReview>()
            .HasOne(review => review.User)
            .WithMany()
            .HasForeignKey(review => review.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
