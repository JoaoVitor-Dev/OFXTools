namespace OFXTools.Modelos
{
    public class MovimentacaoOfx
    {
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Identificador { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }
}
