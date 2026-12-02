namespace ChamadosAPI.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public string Status { get; set; } = "Aberto";
    }
}
