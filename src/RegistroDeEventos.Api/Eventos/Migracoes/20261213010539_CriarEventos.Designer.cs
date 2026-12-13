using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RegistroDeEventos.Api.Eventos;

#nullable disable

namespace RegistroDeEventos.Api.Eventos.Migracoes
{
    [DbContext(typeof(EventosContexto))]
    [Migration("20261213010539_CriarEventos")]
    partial class CriarEventos
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("RegistroDeEventos.Api.Eventos.Evento", b =>
                {
                    b.Property<string>("IdExterno")
                        .HasMaxLength(100)
                        .IsUnicode(false)
                        .HasColumnType("varchar(100)")
                        .UseCollation("Latin1_General_100_BIN2");

                    b.Property<DateTimeOffset>("RegistradoEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("nvarchar(80)");

                    b.HasKey("IdExterno");

                    b.ToTable("Eventos");
                });
#pragma warning restore 612, 618
        }
    }
}
