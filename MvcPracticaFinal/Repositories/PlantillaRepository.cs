using Microsoft.Data.SqlClient;
using MvcPracticaFinal.Models;
using System.Data;

#region PROCEDURES

//create or alter procedure SP_PLANTILLA_UPSERT
//(@hospitalCod int
//, @salaCod int
//, @empleadono int
//, @apellido NVARCHAR(50)
//, @funcion NVARCHAR(50)
//, @t NVARCHAR(50)
//, @salario NVARCHAR(50))
//as
//	declare @existe int
//	select @existe = Count(*) from PLANTILLA
//	where EMPLEADO_NO = @empleadono

//	if @existe > 0
//	begin
//		update PLANTILLA set HOSPITAL_COD=@hospitalCod, SALA_COD = @salaCod, APELLIDO = @apellido,
//        FUNCION = @funcion, T = @t, SALARIO = @salario
//		where EMPLEADO_NO=@empleadono

//	end
//	else
//	begin
//		insert into PLANTILLA values (@hospitalCod, @salaCod, @empleadono,
//                                      @apellido, @funcion, @t, @salario) 
//	end


//go

#endregion

namespace MvcPracticaFinal.Repositories
{
    public class PlantillaRepository
    {
        DataTable tablaPlantilla = new DataTable();
        SqlConnection cn;
        SqlCommand com;

        public PlantillaRepository()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Password=123456;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from PLANTILLA";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, connectionString);
            this.tablaPlantilla = new DataTable();

            adapter.Fill(this.tablaPlantilla);

            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public List<Plantilla> GetPlantillas()
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           select datos;

            List<Plantilla> plantillas = new List<Plantilla>();

            foreach(var row in consulta)
            {
                Plantilla plantilla = new Plantilla
                {
                    HospitalCod = row.Field<int>("HOSPITAL_COD"),
                    SalaCod = row.Field<int>("SALA_COD"),
                    EmpleadoCod = row.Field<int>("EMPLEADO_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Funcion = row.Field<string>("FUNCION"),
                    Tipo = row.Field<string>("T"),
                    Salario = row.Field<int>("SALARIO")
                };
                plantillas.Add(plantilla);
            }
            return plantillas;
        }

        public Plantilla GetPlantilla(int empleadoCod)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<int>("EMPLEADO_NO") == empleadoCod
                           select datos;

            Plantilla plantilla = new Plantilla();
            
            foreach(var row in consulta)
            {
                plantilla.HospitalCod = row.Field<int>("HOSPITAL_COD");
                plantilla.SalaCod = row.Field<int>("SALA_COD");
                plantilla.EmpleadoCod = row.Field<int>("EMPLEADO_NO");
                plantilla.Apellido = row.Field<string>("APELLIDO");
                plantilla.Funcion = row.Field<string>("FUNCION");
                plantilla.Tipo = row.Field<string>("T");
                plantilla.Salario = row.Field<int>("SALARIO");
            }
            return plantilla;
        }

        public async Task DeletePlantilla(int empleadoCod)
        {
            string sql = "delete from PLANTILLA where EMPLEADO_NO=@empleadocod";

            this.com.Parameters.AddWithValue("@empleadocod", empleadoCod);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task CreateOrUpdateAsync
           (int hospitalcod, int salacod, int empleadocod,
            string apellido, string funcion, string t, int salario)
        {

            string sql = "SP_PLANTILLA_UPSERT";

            this.com.Parameters.AddWithValue("@hospitalCod", hospitalcod);
            this.com.Parameters.AddWithValue("@salaCod", salacod);
            this.com.Parameters.AddWithValue("@empleadono", empleadocod);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@funcion", funcion);
            this.com.Parameters.AddWithValue("@t", t);
            this.com.Parameters.AddWithValue("@salario", salario);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in this.tablaPlantilla.AsEnumerable()
                            select datos.Field<string>("FUNCION")).Distinct();

            return consulta.ToList();
         
        }

        public Funciones GetPlantillasByFuncion(string funcion)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<string>("FUNCION") == funcion
                           select datos;

            int maximo = consulta.Max(x => x.Field<int>("SALARIO"));
            double media = consulta.Average(x => x.Field<int>("SALARIO"));
            int suma = consulta.Sum(x => x.Field<int>("SALARIO"));

            DataFuncion data = new DataFuncion();
            List<Plantilla> plantillas = new List<Plantilla>();

            foreach (var row in consulta)
            {
                Plantilla plantilla = new Plantilla
                {
                    HospitalCod = row.Field<int>("HOSPITAL_COD"),
                    SalaCod = row.Field<int>("SALA_COD"),
                    EmpleadoCod = row.Field<int>("EMPLEADO_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Funcion = row.Field<string>("FUNCION"),
                    Tipo = row.Field<string>("T"),
                    Salario = row.Field<int>("SALARIO")
                };
                plantillas.Add(plantilla);
            }
            data.Plantillas = plantillas;
            data.Suma = suma;
            data.Media = media;
            data.Maximo = maximo;

            Funciones funciones = new Funciones();
            funciones.Data = data;

            return funciones;
        }

    }
}
