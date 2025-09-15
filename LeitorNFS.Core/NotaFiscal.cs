namespace LeitorNFS.Core
{
    public class NotaFiscal
    {
        public required int Numero {  get; set; }
        public required string CNPJPrestador { get; set; }
        public required string CNPJTomador { get; set; }
        public required DateTime DataEmissao { get; set; }
        public required string Descricao { get; set; }
        public required decimal Valor {  get; set; }
    }
}