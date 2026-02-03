namespace MvcPracticaFinal.Models.Marta
{
    public class Alumno
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }

        public string Curso { get; set; }
        
        public List<Actividad> actividades { get; set; }
    }
}
