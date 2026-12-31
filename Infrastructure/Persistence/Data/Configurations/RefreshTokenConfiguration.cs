namespace Persistence.Data.Configurations
{
    internal class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(r => r.Token).HasMaxLength(200);
            builder.HasOne<User>().WithOne().HasForeignKey<RefreshToken>(r => r.UserId);
            builder.HasIndex(e => e.Token).IsUnique();
            builder.HasIndex(e => e.UserId).IsUnique();
        }
    }
}