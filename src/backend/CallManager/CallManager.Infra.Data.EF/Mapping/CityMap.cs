using CallManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallManager.Infra.Data.EF.Mapping
{
    public class CityMap : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("City");

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Name).HasMaxLength(100).IsRequired();
            builder.Property(u => u.CityCode).HasMaxLength(10).IsRequired();

            #region Default

            builder.Property(u => u.DateCreated);
            builder.Property(u => u.UserIdCreated).HasMaxLength(50);

            builder.Property(u => u.DateModified);
            builder.Property(u => u.UserIdModified).HasMaxLength(50);

            builder.Property(u => u.DateDeleted);
            builder.Property(u => u.UserIdDeleted).HasMaxLength(50);

            //Enum
            builder.Property(u => u.Situation).IsRequired().HasDefaultValueSql("0");

            #endregion Default

            //Relaciomanto

            builder.HasOne(o => o.State).WithMany(c => c.Citys).HasForeignKey(c => c.StateId);

            builder.HasMany(o => o.Companies).WithOne(c => c.City).HasForeignKey(c => c.CityId);
        }
    }
}