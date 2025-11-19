using Debts.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Debts.Infrastructure.EF;
public class DebtsDbContext(DbContextOptions<DebtsDbContext> opts) : DbContext(opts)
{
    public DbSet<Debt> Debts => Set<Debt>();

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Director> Directors => Set<Director>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieActor> MovieActors => Set<MovieActor>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Debt>(eb =>
        {
            eb.ToTable("debts");
            eb.HasKey(x => x.DebtId);
            eb.Property(x => x.DebtId).HasColumnName("debt_id").ValueGeneratedOnAdd();
            eb.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            eb.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            eb.Property(x => x.Description).HasColumnName("description");
            eb.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18,2).IsRequired();
            eb.Property(x => x.DueDate).HasColumnName("due_date").IsRequired();
            eb.Property(x => x.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            eb.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now() at time zone 'utc'");
            eb.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now() at time zone 'utc'");
            eb.HasIndex(x => new { x.UserId, x.Status });
        });
        // ----- Country -----
        b.Entity<Country>(eb =>
        {
            eb.ToTable("countries");
            eb.HasKey(x => x.CountryId);
            eb.Property(x => x.CountryId).HasColumnName("country_id").ValueGeneratedOnAdd();
            eb.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        });

        // ----- Genre -----
        b.Entity<Genre>(eb =>
        {
            eb.ToTable("genres");
            eb.HasKey(x => x.GenreId);
            eb.Property(x => x.GenreId).HasColumnName("genre_id").ValueGeneratedOnAdd();
            eb.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        });

        // ----- Director -----
        b.Entity<Director>(eb =>
        {
            eb.ToTable("directors");
            eb.HasKey(x => x.DirectorId);
            eb.Property(x => x.DirectorId).HasColumnName("director_id").ValueGeneratedOnAdd();
            eb.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            eb.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            eb.Property(x => x.CountryId).HasColumnName("country_id").IsRequired();

            eb.HasOne(x => x.Country)
              .WithMany(c => c.Directors)
              .HasForeignKey(x => x.CountryId);
        });

        // ----- Actor -----
        b.Entity<Actor>(eb =>
        {
            eb.ToTable("actors");
            eb.HasKey(x => x.ActorId);
            eb.Property(x => x.ActorId).HasColumnName("actor_id").ValueGeneratedOnAdd();
            eb.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            eb.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            eb.Property(x => x.CountryId).HasColumnName("country_id").IsRequired();

            eb.HasOne(x => x.Country)
              .WithMany(c => c.Actors)
              .HasForeignKey(x => x.CountryId);
        });

        // ----- Movie -----
        b.Entity<Movie>(eb =>
        {
            eb.ToTable("movies");
            eb.HasKey(x => x.MovieId);
            eb.Property(x => x.MovieId).HasColumnName("movie_id").ValueGeneratedOnAdd();
            eb.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            eb.Property(x => x.Review).HasColumnName("review").IsRequired();

            eb.Property(x => x.GenreId).HasColumnName("genre_id").IsRequired();
            eb.Property(x => x.CountryId).HasColumnName("country_id").IsRequired();
            eb.Property(x => x.DirectorId).HasColumnName("director_id").IsRequired();

            eb.HasOne(x => x.Genre)
              .WithMany(g => g.Movies)
              .HasForeignKey(x => x.GenreId);

            eb.HasOne(x => x.Country)
              .WithMany(c => c.Movies)
              .HasForeignKey(x => x.CountryId);

            eb.HasOne(x => x.Director)
              .WithMany(d => d.Movies)
              .HasForeignKey(x => x.DirectorId);
        });

        // ----- MovieActor (many-to-many) -----
        b.Entity<MovieActor>(eb =>
        {
            eb.ToTable("movie_actors");
            eb.HasKey(x => new { x.MovieId, x.ActorId });

            eb.Property(x => x.MovieId).HasColumnName("movie_id");
            eb.Property(x => x.ActorId).HasColumnName("actor_id");

            eb.HasOne(x => x.Movie)
              .WithMany(m => m.MovieActors)
              .HasForeignKey(x => x.MovieId);

            eb.HasOne(x => x.Actor)
              .WithMany(a => a.MovieActors)
              .HasForeignKey(x => x.ActorId);
        });
    }
    public override System.Threading.Tasks.Task<int> SaveChangesAsync(System.Threading.CancellationToken ct = default)
    {
        var now = System.DateTime.UtcNow;
        foreach (var e in ChangeTracker.Entries<Debt>())
        {
            if (e.State == EntityState.Added) { e.Entity.CreatedAt = now; e.Entity.UpdatedAt = now; }
            if (e.State == EntityState.Modified) e.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(ct);
    }
}
