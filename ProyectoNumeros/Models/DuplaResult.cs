namespace ProyectoNumeros.Models
{
    public class DuplaResult
    {
        public bool Found { get; set; }
        public int? Resultado { get; set; }
        public string? Message { get; set; }
        public List<int>? Array1 { get; set; }
        public List<int>? Array2 { get; set; }
        public List<int>? SecuenciaComun { get; set; }        
    }
}
