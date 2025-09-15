using LeitorNFS.Core.Interface;
using LeitorNFS.Repositorio;
using LeitorNFS.Servico;
using System.Xml.Linq;

namespace LeitorNFS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<XDocument> _arquivosXMLSelecionados = [];

        private void btnProcessar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new()
            {
                Title = "Selecione arquivos",
                Multiselect = true,
                Filter = "Arquivos .xml (*.xml) | *.xml"
            };

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                _arquivosXMLSelecionados = [.. ofd.FileNames.Select(XDocument.Load)];
                txtCaminhoArquivos.Text = _arquivosXMLSelecionados.Count > 1 ?
                        $"Foram selecionados {_arquivosXMLSelecionados.Count} arquivos" :
                        ofd.FileName;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if(_arquivosXMLSelecionados.Count == 0)
            {
                throw new Exception("Selecione pelo menos um arquivo .xml");
            }

            new NFSServico(new NFSRepositorio()).ProcessarNotas(_arquivosXMLSelecionados);
            MessageBox.Show("Notas salvas com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}