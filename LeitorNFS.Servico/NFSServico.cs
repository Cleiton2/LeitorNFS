using LeitorNFS.Core;
using LeitorNFS.Core.Interface;
using System.Text;
using System.Xml.Linq;

namespace LeitorNFS.Servico
{
    public class NFSServico(INFSRepositorio nfsRepositorio) : INFSServico
    {
        private INFSRepositorio _nfsRepositorio = nfsRepositorio;

        public void ProcessarNotas(List<XDocument> xmls)
        {
            List<NotaFiscal> notasFiscais = [];

            foreach (XDocument xml in xmls) 
            {
                if(xml.Root != null)
                {
                    XElement element = xml.Root;

                    string erros = ValideXML(element);

                    if (!string.IsNullOrEmpty(erros))
                    {
                        throw new Exception($"Xml inválido:\n {erros}");
                    }

                    NotaFiscal notaFiscal = ObtenhaNotaFiscal(element);

                    notasFiscais.Add(notaFiscal);
                }
            }

            _nfsRepositorio.SalvarNotas(notasFiscais);
        }

        private static NotaFiscal ObtenhaNotaFiscal(XElement element) =>
            new()
            {
                Numero = Convert.ToInt32(element.Element("Numero")?.Value),
                CNPJPrestador = element.Element("Prestador")?.Element("CNPJ")?.Value,
                CNPJTomador = element.Element("Tomador")?.Element("CNPJ")?.Value,
                DataEmissao = DateTime.Parse(element.Element("DataEmissao")?.Value),
                Descricao = element.Element("Servico")?.Element("Descricao")?.Value,
                Valor = decimal.Parse(element.Element("Servico")?.Element("Valor")?.Value)
            };

        private static string ValideXML(XElement element)
        {
           StringBuilder sb = new();

            if (string.IsNullOrEmpty(element.Element("Numero")?.Value))
                sb.AppendLine("Campo numero não informado ou nulo.<Numero>");

            if (string.IsNullOrEmpty(element.Element("Prestador")?.Element("CNPJ")?.Value))
                sb.AppendLine("Campo CNPJ do prestador não informado ou nulo.<Prestador><CNPJ>");

            if (string.IsNullOrEmpty(element.Element("Tomador")?.Element("CNPJ")?.Value))
                sb.AppendLine("Campo CNPJ do tomador não informado ou nulo.<Tomador><CNPJ>");

            if (string.IsNullOrEmpty(element.Element("DataEmissao")?.Value))
                sb.AppendLine("Campo de data de emissão não informado ou nulo.<DataEmissao>");

            if (string.IsNullOrEmpty(element.Element("Servico")?.Element("Descricao")?.Value))
                sb.AppendLine("Campo descrição não informado ou nulo.<Servico><Descricao>");

            if (string.IsNullOrEmpty(element.Element("Servico")?.Element("Valor")?.Value))
                sb.AppendLine("Campo valor não informado ou nulo.<Servico><Valor>");

            return sb.ToString();
        }

        public List<NotaFiscal> ObtenhaTodasNotas() =>
            _nfsRepositorio.ConsulteNotas();
    }
}