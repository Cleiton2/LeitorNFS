using LeitorNFS.Core;
using LeitorNFS.Core.Interface;
using Microsoft.Data.SqlClient;

namespace LeitorNFS.Repositorio
{
    public class NFSRepositorio : INFSRepositorio
    {
        public List<NotaFiscal> ConsulteNotas()
        {
            throw new NotImplementedException();
        }

        public void SalvarNotas(List<NotaFiscal> notas)
        {
            string sql = @"INSERT INTO dbo.NFS(Numero, CNPJPrestador, CNPJTomador, DataEmissao, Descricao, Valor)
                                        VALUES(@Numero, @CNPJPrestador, @CNPJTomador, @DataEmissao, @Descricao, @Valor)";

            string connectionString = new DataBaseHelper().ObtenhaStringConexao();

            SqlConnection connection = new(connectionString);
            connection.Open();

            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                foreach (NotaFiscal notaFiscal in notas)
                {
                    SqlCommand cmd = new(sql, connection, transaction);

                    cmd.Parameters.AddWithValue("@Numero", notaFiscal.Numero);
                    cmd.Parameters.AddWithValue("@CNPJPrestador", notaFiscal.CNPJPrestador);
                    cmd.Parameters.AddWithValue("@CNPJTomador", notaFiscal.CNPJTomador);
                    cmd.Parameters.AddWithValue("@DataEmissao", notaFiscal.DataEmissao);
                    cmd.Parameters.AddWithValue("@Descricao", notaFiscal.Descricao);
                    cmd.Parameters.AddWithValue("@Valor", notaFiscal.Valor);

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception ex) 
            {
                transaction.Rollback();

                throw new Exception($"Houve um erro ao salvar nota no banco de dados: {ex.Message}");
            }
        }
    }
}