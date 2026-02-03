namespace MvcPracticaFinal.Models.Marta
{
    public class Inscripcion
    {
        public int IdInscripcion { get; set; }
        public int IdUsuario { get; set; }
        public int IdEventoActividad { get; set; }
        public bool Capitan { get; set; }
        public DateTime FechaInscripcion { get; set; }
    }
}
