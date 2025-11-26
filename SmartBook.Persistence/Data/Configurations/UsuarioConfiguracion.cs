using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuarios");

            builder.Property(x => x.Identificacion)
                .HasColumnName("identificacion")
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Nombres)
                .HasColumnName("nombres")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CorreoInstitucional)
                .HasColumnName("correo_institucional")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Contrasena)
                .HasColumnName("contrasena")
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.Rol)
                .HasColumnName("rol")
                .HasConversion<string>()
                .IsRequired();

            builder.Property(x => x.CuentaConfirmada)
                .HasColumnName("cuenta_confirmada")
                .HasDefaultValue(false);

            builder.Property(x => x.TokenExpiracion)
                .HasColumnName("token_expiracion")
                .IsRequired(false);

            builder.Property(x => x.VerificationToken)
                .HasColumnName("verification_token")
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(x => x.FechaCreacion)
                .HasColumnName("fecha_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();

            builder.HasIndex(x => x.Identificacion);
            builder.HasIndex(x => x.CorreoInstitucional);
        }
    }
}
