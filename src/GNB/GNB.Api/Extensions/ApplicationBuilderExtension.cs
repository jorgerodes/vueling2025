using GNB.Application.Rates;
using GNB.Application.Transactions;
using GNB.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GNB.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static async Task ImportRatesTransactionsAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var env = services.GetRequiredService<IHostEnvironment>();


        static string ToAbsolute(string? path, string contentRoot)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;
            return Path.IsPathRooted(path) ? path : Path.Combine(contentRoot, path);
        }

        try
        {
            // 🧱 Ejecutar migraciones y asegurar que la BD existe
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var rateImporter = services.GetRequiredService<RatesImporter>();
            var transactionImporter = services.GetRequiredService<TransactionsImporter>();

            // 🌐 Obtener rutas y URLs desde configuración
            var ratesUrl = configuration["DataSources:RatesUrl"];
            var transactionsUrl = configuration["DataSources:TransactionsUrl"];
            var ratesLocal = configuration["DataSources:RatesPath"];
            var transactionsLocal = configuration["DataSources:TransactionsPath"];

            // ✅ Resolver a rutas absolutas usando ContentRootPath
            var ratesLocalPath = ToAbsolute(ratesLocal, env.ContentRootPath);
            var transactionsLocalPath = ToAbsolute(transactionsLocal, env.ContentRootPath);

            logger.LogInformation("ContentRootPath: {root}. RatesPath: {rates}. TxPath: {tx}. CWD: {cwd}",
                           env.ContentRootPath, ratesLocalPath, transactionsLocalPath, Directory.GetCurrentDirectory());

            // 📊 Comprobamos si hay datos en BD
            var hasRates = await context.Set<GNB.Domain.Rate.Rate>().AnyAsync();
            var hasTransactions = await context.Set<GNB.Domain.Transaction.Transaction>().AnyAsync();

            // 🧩 Si la BD está vacía → importar desde local
            if (!hasRates || !hasTransactions)
            {
                logger.LogInformation("📦 Database empty. Importing initial data from local SeedData...");

                if (!string.IsNullOrWhiteSpace(ratesLocal) && File.Exists(ratesLocal))
                {
                    await rateImporter.ImportFromJsonAsync(ratesLocal);
                    logger.LogInformation("✅ Rates imported successfully from local file.");
                }
                else
                {
                    logger.LogWarning("⚠️ Local 'rates.json' not found. Skipping rates import.");
                }

                if (!string.IsNullOrWhiteSpace(transactionsLocal) && File.Exists(transactionsLocal))
                {
                    await transactionImporter.ImportFromJsonAsync(transactionsLocal);
                    logger.LogInformation("✅ Transactions imported successfully from local file.");
                }
                else
                {
                    logger.LogWarning("⚠️ Local 'transactions.json' not found. Skipping transactions import.");
                }
            }
            else
            {
                // 🌍 Si ya hay datos → intentar actualizar desde URLs remotas
                logger.LogInformation("🌍 Existing data found. Trying to update from remote sources...");

                bool updated = false;

                // --- Rates ---
                if (!string.IsNullOrWhiteSpace(ratesUrl))
                {
                    try
                    {
                        if (ratesUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        {
                            await rateImporter.ImportFromUrlAsync(ratesUrl);
                            logger.LogInformation("🌍 Rates updated successfully from URL.");
                            updated = true;
                        }
                        else if (File.Exists(ratesUrl))
                        {
                            await rateImporter.ImportFromJsonAsync(ratesUrl);
                            logger.LogInformation("📦 Rates updated successfully from local path.");
                            updated = true;
                        }
                        else
                        {
                            logger.LogWarning("⚠️ Invalid 'RatesUrl' path or file not found. Keeping existing rates.");
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "⚠️ Failed to import rates. Keeping existing data.");
                    }
                }

                // --- Transactions ---
                if (!string.IsNullOrWhiteSpace(transactionsUrl))
                {
                    try
                    {
                        if (transactionsUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        {
                            await transactionImporter.ImportFromUrlAsync(transactionsUrl);
                            logger.LogInformation("🌍 Transactions updated successfully from URL.");
                            updated = true;
                        }
                        else if (File.Exists(transactionsUrl))
                        {
                            await transactionImporter.ImportFromJsonAsync(transactionsUrl);
                            logger.LogInformation("📦 Transactions updated successfully from local path.");
                            updated = true;
                        }
                        else
                        {
                            logger.LogWarning("⚠️ Invalid 'TransactionsUrl' path or file not found. Keeping existing transactions.");
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "⚠️ Failed to import transactions. Keeping existing data.");
                    }
                }

                if (!updated)
                {
                    logger.LogInformation("🟢 Existing data kept. No updates applied.");
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "💥 Error during database initialization.");
        }
    }
}
