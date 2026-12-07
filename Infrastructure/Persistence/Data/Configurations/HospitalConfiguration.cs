namespace Persistence.Data.Configurations
{
    internal class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
    {
        public void Configure(EntityTypeBuilder<Hospital> builder)
        {
            builder.Property(e => e.Email).HasMaxLength(150);
            builder.Property(e => e.Name).HasMaxLength(50);
            builder.Property(e => e.LocationUrl).HasMaxLength(200);
            builder.Property(e => e.PhoneNumber).HasMaxLength(20);
            builder.HasMany(h => h.Requests).WithOne(r => r.Hospital)
                .HasForeignKey(r => r.HospitalId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(h => h.Status)
                             .HasConversion<string>()
                             .HasMaxLength(20);
      
                           
  
        }
    }
}