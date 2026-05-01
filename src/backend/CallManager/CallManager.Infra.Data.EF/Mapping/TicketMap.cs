using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallManager.Infra.Data.EF.Mapping
{
    public class TicketMap : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Ticket");

            #region Default

            builder.Property(u => u.DateCreated);
            builder.Property(u => u.UserIdCreated).HasMaxLength(50);

            builder.Property(u => u.DateModified);
            builder.Property(u => u.UserIdModified).HasMaxLength(50);

            builder.Property(u => u.DateDeleted);
            builder.Property(u => u.UserIdDeleted).HasMaxLength(50);

            //Enum
            builder.Property(u => u.Situation).IsRequired().HasDefaultValueSql("0");
            builder.Property(u => u.Status).IsRequired().HasDefaultValueSql("0");

            #endregion Default

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Enterprise)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Empresa obrigatório máximo 100 caracteres.");

            builder.Property(u => u.Description).HasMaxLength(1000).HasComment("Descrição opcional da tarefa.");

            builder.Property(u => u.Title)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("Título obrigatório máximo 200 caracteres.");

            builder.Property(u => u.DateConclusion).HasComment("Data de conclusão.");

            //Enum
            builder.Property(x => x.Status)
                .HasColumnName("Status")
                .HasColumnType("tinyint")
                .IsRequired()
                .HasConversion<byte>()
                .HasComment("Status: 0=Em Aberto, 1=Concluído pelo Técnico, 2=Concluido pelo Supervisor");
        }
    }
}