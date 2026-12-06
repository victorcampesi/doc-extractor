using DocExtractor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocExtractor.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<Extracao> Extracoes => Set<Extracao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Documento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.NomeArquivo).HasMaxLength(255).IsRequired();
            e.Property(x => x.CaminhoArquivo).HasMaxLength(500).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.HasMany(x => x.Extracoes)
             .WithOne(x => x.Documento)
             .HasForeignKey(x => x.DocumentoId);
        });

        modelBuilder.Entity<Extracao>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.JsonBruto).HasColumnType("jsonb");
            e.Property(x => x.Modelo).HasMaxLength(100);
            e.Property(x => x.CustoEstimado).HasPrecision(12, 6);
        });
    }
}