using CallManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallManager.Infra.Data.EF.Mapping
{
    public class UserMap : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");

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

            builder.Property(u => u.UserName).HasMaxLength(60).IsRequired();

            builder.Property(u => u.Password).HasMaxLength(100).IsRequired();

            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();

            builder.Property(u => u.Email).HasMaxLength(80).IsRequired();

            builder.Property(u => u.LastDate).IsRequired();
        }
    }
}