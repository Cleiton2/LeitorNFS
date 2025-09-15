using System.Xml.Linq;

namespace LeitorNFS.Core.Interface
{
    public interface INFSServico
    {
        void ProcessarNotas(List<XDocument> xmls);

        List<NotaFiscal> ObtenhaTodasNotas();
    }
}