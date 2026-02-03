namespace MvcPracticaFinal.Models.Marta
{
    public class Actividad
    {
        public int IdActividad { get; set; }
        public string Nombre { get; set; }
        public int JugadoresMin { get; set; }

        public Inscripcion Inscripcion { get; set; }

        
    }
}
