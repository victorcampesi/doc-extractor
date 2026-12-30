using DocExtractor.Domain.Abstractions;
using DocExtractor.Infrastructure.Pdf;
using DocExtractor.Infrastructure.Persistence;
using DocExtractor.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DocExtractor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString, string diretorioArquivos)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectionString));
        services.AddSingleton<IArmazenamentoArquivos>(new ArmazenamentoArquivosEmDisco(diretorioArquivos));
        services.AddSingleton<IExtratorTextoPdf, ExtratorTextoPdf>();
        return services;
    }
}