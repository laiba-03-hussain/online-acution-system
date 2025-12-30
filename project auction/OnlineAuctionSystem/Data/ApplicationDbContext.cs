using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Data
{
    /// <summary>
    /// ApplicationDbContext is the main database context for the auction system
    /// It inherits from IdentityDbContext to support ASP.NET Core Identity
    /// This class configures all database tables and their relationships
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Constructor - receives database configuration options
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet properties - each represents a table in the database

        /// <summary>
        /// Categories table - stores all auction categories
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Items table - stores all auction items
        /// </summary>
        public DbSet<Item> Items { get; set; }

        /// <summary>
        /// Bids table - stores all bids placed by users
        /// </summary>
        public DbSet<Bid> Bids { get; set; }

        /// <summary>
        /// Notifications table - stores user notifications
        /// </summary>
        public DbSet<Notification> Notifications { get; set; }

        /// <summary>
        /// Ratings table - stores ratings given by sellers to buyers
        /// </summary>
        public DbSet<Rating> Ratings { get; set; }

        /// <summary>
        /// OnModelCreating - Configures database relationships and constraints
        /// This method is called by Entity Framework when creating the database
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call base method to configure Identity tables
            base.OnModelCreating(modelBuilder);

            // Configure Item entity
            modelBuilder.Entity<Item>(entity =>
            {
                // Make ItemTitle unique - no two items can have the same title
                entity.HasIndex(e => e.ItemTitle).IsUnique();

                // Configure relationship: Item -> Category
                // Each item belongs to one category
                entity.HasOne(i => i.Category)
                    .WithMany(c => c.Items)
                    .HasForeignKey(i => i.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete items if category is deleted

                // Configure relationship: Item -> Seller (ApplicationUser)
                // Each item is sold by one user
                entity.HasOne(i => i.Seller)
                    .WithMany(u => u.ItemsForSale)
                    .HasForeignKey(i => i.SellerId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete items if user is deleted
            });

            // Configure Bid entity
            modelBuilder.Entity<Bid>(entity =>
            {
                // Configure relationship: Bid -> Item
                // Each bid is for one item
                entity.HasOne(b => b.Item)
                    .WithMany(i => i.Bids)
                    .HasForeignKey(b => b.ItemId)
                    .OnDelete(DeleteBehavior.Cascade); // Delete all bids if item is deleted

                // Configure relationship: Bid -> User
                // Each bid is placed by one user
                entity.HasOne(b => b.User)
                    .WithMany(u => u.Bids)
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete bids if user is deleted
            });

            // Configure Notification entity
            modelBuilder.Entity<Notification>(entity =>
            {
                // Configure relationship: Notification -> User
                // Each notification belongs to one user
                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade); // Delete notifications if user is deleted
            });

            // Configure Rating entity
            modelBuilder.Entity<Rating>(entity =>
            {
                // Configure relationship: Rating -> Item
                entity.HasOne(r => r.Item)
                    .WithMany(i => i.Ratings)
                    .HasForeignKey(r => r.ItemId)
                    .OnDelete(DeleteBehavior.Cascade); // Delete ratings if item is deleted

                // Configure relationship: Rating -> RatedUser (user being rated)
                entity.HasOne(r => r.RatedUser)
                    .WithMany(u => u.RatingsReceived)
                    .HasForeignKey(r => r.RatedUserId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete ratings if user is deleted

                // Configure relationship: Rating -> RaterUser (user giving rating)
                entity.HasOne(r => r.RaterUser)
                    .WithMany(u => u.RatingsGiven)
                    .HasForeignKey(r => r.RaterUserId)
                    .OnDelete(DeleteBehavior.Restrict); // Don't delete ratings if user is deleted
            });
        }
    }
}
