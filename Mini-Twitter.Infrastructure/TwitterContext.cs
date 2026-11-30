namespace Mini_Twitter.Infrastructure
{
    public class TwitterContext : IdentityDbContext<ApplicationUser>
    {
        public TwitterContext() { }
        public TwitterContext(DbContextOptions<TwitterContext> options) : base(options) { }
        public virtual DbSet<Tweet> Tweets { get; set; }
        public virtual DbSet<Reply> Replies { get; set; }
        public virtual DbSet<Retweet> Retweets { get; set; }
        public virtual DbSet<UserFollowers> UserFollowers { get; set; }
        //public DbSet<UserTweet> UserTweets { get; set; }

        public DbSet<Module> Modules { get; set; }
        public DbSet<RoleAccessModule> RoleAccessModules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TwitterContext).Assembly);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityRole>()
                .ToTable("Roles", "security");

            modelBuilder.Entity<ApplicationUser>()
                .ToTable("Users", "security");

            modelBuilder.Entity<IdentityRoleClaim<string>>()
                .ToTable("RoleClaims", "security");

            modelBuilder.Entity<IdentityUserClaim<string>>()
                .ToTable("UserClaims", "security");

            modelBuilder.Entity<IdentityUserLogin<string>>()
                .ToTable("UserLogins", "security");

            modelBuilder.Entity<IdentityUserRole<string>>()
                .ToTable("UserRoles", "security");

            modelBuilder.Entity<IdentityUserToken<string>>()
                .ToTable("UserTokens", "security");

            modelBuilder.Entity<RefreshToken>()
                .ToTable("RefreshTokens", "security");

            modelBuilder.Entity<Module>()
                .ToTable("Modules", "security");

            modelBuilder.Entity<RoleAccessModule>()
                .ToTable("RoleAccessModules", "security");

            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.Followers)
                .WithMany(u => u.Followees)
                .UsingEntity<UserFollowers>(
                    j => j.HasOne(uf => uf.Follower)
                          .WithMany()
                          .HasForeignKey(uf => uf.FollowerId),
                    j => j.HasOne(uf => uf.Followee)
                          .WithMany()
                          .HasForeignKey(uf => uf.FolloweeId),
                    j =>
                    {
                        j.ToTable("UserFollowers");
                        j.HasKey(uf => new { uf.FollowerId, uf.FolloweeId });
                    }
                );

            modelBuilder.Entity<Retweet>()
                .HasOne(r => r.User)
                .WithMany(u => u.Retweets)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        break;

                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        break;
                }
            }

            foreach (var entry in ChangeTracker.Entries<ApplicationUser>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
