namespace Data;

public class PersonalInfoDbContext(DbContextOptions<PersonalInfoDbContext> options) : DbContext(options)
{
    public DbSet<PersonalInfo> PersonalInfos => Set<PersonalInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<PersonalInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Street).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.ZipCode).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });
    }
}
