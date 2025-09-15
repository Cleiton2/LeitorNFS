namespace LeitorNFS.Core.Interface
{
    public interface INFSRepositorio
    {
        void SalvarNotas(List<NotaFiscal> notas);

        List<NotaFiscal> ConsulteNotas();
    }
}