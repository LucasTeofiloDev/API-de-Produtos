

using EvolveDb;
using Microsoft.Data.SqlClient;

using Serilog;

namespace ApiDeProdutos.Configurations
{
    public static class EvolveConfig
    {

        public static IServiceCollection ConfigureEvolve(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var configurationString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(configurationString))
            {
                throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");
            }
            else
            {
                var connection = new SqlConnection(configurationString);
                var evolve = new Evolve(connection,
                    msg => Log.Information(msg));
                evolve.Locations = new[]
                {
                "db/migrations",
                "db/dataset"
            };
                evolve.CommandTimeout = 60;
                evolve.IsEraseDisabled = true;

                evolve.Migrate();

                return services;
            }


        }
    }
}
