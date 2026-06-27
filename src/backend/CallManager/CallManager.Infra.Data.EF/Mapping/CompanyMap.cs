using CallManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallManager.Infra.Data.EF.Mapping
{
    public class CompanyMap : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Company");

            builder.HasKey(u => u.Id);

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

            builder.Property(u => u.Cnpj).HasMaxLength(18);

            builder.Property(u => u.Cpf).HasMaxLength(14);

            builder.Property(u => u.StateRegistration).HasMaxLength(20);

            builder.Property(u => u.Neighborhood).HasMaxLength(20);

            builder.Property(u => u.CompanyName).HasMaxLength(100).IsRequired();

            builder.Property(u => u.SocialReason).HasMaxLength(100);

            builder.Property(u => u.Email).HasMaxLength(80).IsRequired();

            builder.Property(u => u.Address).HasMaxLength(100).IsRequired();

            builder.Property(u => u.Number).HasMaxLength(8).IsRequired();

            builder.Property(u => u.Complement).HasMaxLength(10);

            builder.Property(u => u.ZipCode).HasMaxLength(9).IsRequired();

            builder.Property(u => u.PhoneFirst).HasMaxLength(15).IsRequired();

            builder.Property(u => u.PhoneSecond).HasMaxLength(15);

            //Relacionamento
            builder.HasOne(o => o.City).WithMany(c => c.Companies).HasForeignKey(c => c.CityId);

            //Enum
            builder.Property(u => u.ClientType).IsRequired().HasDefaultValueSql("0");
        }
    }
}