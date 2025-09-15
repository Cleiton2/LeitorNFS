using Microsoft.Extensions.Configuration;

namespace LeitorNFS.Repositorio
{
    public class DataBaseHelper
    {
        public string ObtenhaStringConexao()
        {
            try
            {
                IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
                                                                            .AddJsonFile("appSettings.json", false, true)
                                                                            .Build();

                return configuration.GetConnectionString("conexaoDB") ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception($"Não foi possível obter string de conexão: {ex.Message}");
            }
        }
    }
}