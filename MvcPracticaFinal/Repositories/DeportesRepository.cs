using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using MvcPracticaFinal.Models.Marta;
using System.Data;


#region

//CREATE VIEW vw_AlumnoActividades AS
//SELECT 
//    u.IDUSUARIO,
//    u.NOMBRE,
//    u.APELLIDOS,
//    u.EMAIL,
//    u.IMAGEN,
//    a.id_actividad,
//    a.NOMBRE AS NombreActividad,
//    a.jugadores_min,
//    i.id_inscripcion,
//    i.quiere_ser_capitan,
//    i.fecha_inscripcion
//FROM USUARIOSTAJAMAR u
//LEFT JOIN INSCRIPCIONES i ON u.IDUSUARIO = i.id_usuario
//LEFT JOIN EVENTO_ACTIVIDADES ea ON i.IDEVENTOACTIVIDAD = ea.IDEVENTOACTIVIDAD
//LEFT JOIN ACTIVIDADES a ON ea.IDACTIVIDAD = a.id_actividad;

#endregion
namespace MvcPracticaFinal.Repositories
{
    public class DeportesRepository
    {
        public DataSet dataSet { get; private set; }

        public DeportesRepository()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Deportes;Persist Security Info=True;User ID=SA;Password=123456;Trust Server Certificate=True";

            // Aquí escribimos una sola consulta con múltiples SELECTs
            string sql = @"
                SELECT * FROM actividades;
                SELECT * FROM evento_actividades;
                SELECT * FROM inscripciones;
                SELECT * FROM USUARIOSTAJAMAR;
                SELECT * FROM vw_AlumnoActividades
            ";

            SqlDataAdapter adapter = new SqlDataAdapter(sql, connectionString);

            // Creamos el DataSet que contendrá todas las tablas
            this.dataSet = new DataSet();

            // Llenamos el DataSet
            adapter.Fill(this.dataSet);

            // Renombrar las tablas para poder acceder fácilmente
            this.dataSet.Tables[0].TableName = "Actividades";
            this.dataSet.Tables[1].TableName = "EventoActividades";
            this.dataSet.Tables[2].TableName = "Inscripciones";
            this.dataSet.Tables[3].TableName = "Usuarios";
            this.dataSet.Tables[4].TableName = "vw_AlumnoActividades"; 

        }


        public List<Alumno> GetAlumnos()
        {
            DataTable actividadesTable = this.dataSet.Tables["Usuarios"];

            var consulta = from datos in actividadesTable.AsEnumerable()
                           select datos;

            List<Alumno> alumnos = new List<Alumno>();
            foreach (var row in consulta)
            {
                Alumno alumno = new Alumno
                {
                    IdUsuario = row.Field<int>("IDUSUARIO"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Apellidos = row.Field<string>("APELLIDOS"),
                    Email = row.Field<string>("EMAIL"),
                    Imagen = row.Field<string>("IMAGEN")
                };
                alumnos.Add(alumno);
            }
            return alumnos;

        }

        public Alumno GetAlumno(int id)
        {
            DataTable usuarios = this.dataSet.Tables["Usuarios"];
            DataTable inscripciones = this.dataSet.Tables["Inscripciones"];
            DataTable eventos = this.dataSet.Tables["EventoActividades"];
            DataTable actividades = this.dataSet.Tables["Actividades"];

            // JOIN encadenado
            var consulta = from u in usuarios.AsEnumerable()
                           where u.Field<int>("IDUSUARIO") == id
                           join i in inscripciones.AsEnumerable()
                               on u.Field<int>("IDUSUARIO") equals i.Field<int>("id_usuario")
                           join e in eventos.AsEnumerable()
                               on i.Field<int>("idEventoActividad") equals e.Field<int>("idEventoActividad")
                           join a in actividades.AsEnumerable()
                               on e.Field<int>("idActividad") equals a.Field<int>("id_actividad")
                           select new
                           {
                               Alumno = new Alumno
                               {
                                   IdUsuario = u.Field<int>("IDUSUARIO"),
                                   Nombre = u.Field<string>("NOMBRE"),
                                   Apellidos = u.Field<string>("APELLIDOS"),
                                   Email = u.Field<string>("EMAIL"),
                                   Imagen = u.Field<string>("IMAGEN"),
                                   actividades = new List<Actividad>()
                               },
                               Actividad = new Actividad
                               {
                                   IdActividad = a.Field<int>("id_actividad"),
                                   Nombre = a.Field<string>("nombre"),
                                   JugadoresMin = a.Field<int>("jugadores_min"),
                                   Inscripcion = new Inscripcion
                                   {
                                       IdInscripcion = i.Field<int>("id_inscripcion"),
                                       IdUsuario = i.Field<int>("id_usuario"),
                                       IdEventoActividad = i.Field<int>("idEventoActividad"),
                                       Capitan = i.Field<bool>("quiere_ser_capitan"),
                                       FechaInscripcion = i.Field<DateTime>("fecha_inscripcion")
                                   }
                               }
                           };

            // Creamos el Alumno final y agregamos todas sus actividades
            Alumno alumnoFinal = null;
            foreach (var item in consulta)
            {
                if (alumnoFinal == null)
                {
                    alumnoFinal = item.Alumno;
                }
                item.Actividad.Inscripcion = item.Actividad.Inscripcion;
                alumnoFinal.actividades.Add(item.Actividad);
            }

            return alumnoFinal;
        }

        public Alumno GetAlumnoV2(int id)
        {
            // DataTable de la vista
            DataTable vista = this.dataSet.Tables["vw_AlumnoActividades"];

            // Filtramos filas del alumno por ID
            var consulta = from row in vista.AsEnumerable()
                           where row.Field<int>("IDUSUARIO") == id
                           select row;

            Alumno alumno = null;

            foreach (var row in consulta)
            {
                // Creamos el Alumno solo la primera vez
                if (alumno == null)
                {
                    alumno = new Alumno
                    {
                        IdUsuario = row.Field<int>("IDUSUARIO"),
                        Nombre = row.Field<string>("NOMBRE"),
                        Apellidos = row.Field<string>("APELLIDOS"),
                        Email = row.Field<string>("EMAIL"),
                        Imagen = row.Field<string>("IMAGEN"),
                        actividades = new List<Actividad>()
                    };
                }

                if (!row.IsNull("id_actividad"))
                {
                    var actividad = new Actividad
                    {
                        IdActividad = row.Field<int>("id_actividad"),
                        Nombre = row.Field<string>("NombreActividad"),
                        JugadoresMin = row.Field<int>("jugadores_min"),
                        Inscripcion = new Inscripcion
                        {
                            IdInscripcion = row.Field<int>("id_inscripcion"),
                            IdUsuario = row.Field<int>("IDUSUARIO"),
                            IdEventoActividad = row.Field<int>("id_inscripcion"), 
                            Capitan = row.Field<bool>("quiere_ser_capitan"),
                            FechaInscripcion = row.Field<DateTime>("fecha_inscripcion")
                        }
                    };

                    // Agregamos la actividad a la lista del alumno
                    alumno.actividades.Add(actividad);
                }
            }

            return alumno;
        }

    }
}
