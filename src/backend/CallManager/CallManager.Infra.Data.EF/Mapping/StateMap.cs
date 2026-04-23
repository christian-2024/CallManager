using CallManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallManager.Infra.Data.EF.Mapping
{
    public class StateMap : IEntityTypeConfiguration<State>
    {
        public void Configure(EntityTypeBuilder<State> builder)
        {
            builder.ToTable("State");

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

            builder.Property(u => u.Name).HasMaxLength(100).IsRequired();

            builder.Property(u => u.Uf).HasMaxLength(2).IsRequired();

            builder.Property(u => u.StateCode).HasMaxLength(2).IsRequired();

            builder.HasMany(o => o.Citys).WithOne(c => c.State).HasForeignKey(c => c.StateId);
        }
    }
}