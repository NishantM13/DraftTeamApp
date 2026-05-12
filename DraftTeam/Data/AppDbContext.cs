using DraftTeam.Models;
using Microsoft.EntityFrameworkCore;

namespace DraftTeam.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<League> Leagues { get; set; }
        public DbSet<Stat> Stats { get; set; }
        public DbSet<Athlete> Athletes { get; set; }
        public DbSet<AthleteStat> AthleteStats { get; set; }
        public DbSet<UserLeague> UserLeagues { get; set; }
        public DbSet<UserLeaguePick> UserLeaguePicks { get; set; }
        public DbSet<Result> Results { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<League>()
                .HasIndex(l => l.LeagueCode)
                .IsUnique();

            modelBuilder.Entity<UserLeague>()
                .HasIndex(ul => new { ul.UserId, ul.LeagueId })
                .IsUnique();

            modelBuilder.Entity<UserLeaguePick>()
                .HasIndex(p => new { p.UserId, p.AthleteId, p.LeagueId })
                .IsUnique();

            modelBuilder.Entity<League>().ToTable(t =>
                t.HasCheckConstraint(
                    "CK_League_LeagueCode_Alnum10",
                    "LEN(LeagueCode) = 10 AND LeagueCode NOT LIKE '%[^0-9A-Za-z]%'"
                )
            );

            modelBuilder.Entity<League>()
                .Property(l => l.Week)
                .HasDefaultValue(1);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Athlete>()
                .HasOne(a => a.League)
                .WithMany(l => l.Athletes)
                .HasForeignKey(a => a.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Stat>()
                .HasOne(s => s.League)
                .WithMany(l => l.Stats)
                .HasForeignKey(s => s.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AthleteStat>()
                .HasOne(asg => asg.Athlete)
                .WithMany(a => a.AthleteStats)
                .HasForeignKey(asg => asg.AthleteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AthleteStat>()
                .HasOne(asg => asg.Stat)
                .WithMany(s => s.AthleteStats)
                .HasForeignKey(asg => asg.StatId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UserLeague>()
                .HasOne(ul => ul.User)
                .WithMany(u => u.UserLeagues)
                .HasForeignKey(ul => ul.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserLeague>()
                .HasOne(ul => ul.League)
                .WithMany(l => l.UserLeagues)
                .HasForeignKey(ul => ul.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserLeaguePick>()
                .HasOne(p => p.User)
                .WithMany(u => u.Picks)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserLeaguePick>()
                .HasOne(p => p.Athlete)
                .WithMany(a => a.Picks)
                .HasForeignKey(p => p.AthleteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserLeaguePick>()
                .HasOne(p => p.League)
                .WithMany(l => l.Picks)
                .HasForeignKey(p => p.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Result>()
                .HasOne(r => r.User)
                .WithMany(u => u.Results)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Result>()
                .HasOne(r => r.League)
                .WithMany(l => l.Results)
                .HasForeignKey(r => r.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "Admin" },
                new Role { Id = 2, RoleName = "Organizer" },
                new Role { Id = 3, RoleName = "Player" }
            );
        }
    }
}
