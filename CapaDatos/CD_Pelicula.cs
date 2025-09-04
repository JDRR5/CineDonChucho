using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// trabajar con sql server
using System.Data.SqlClient;
using System.Data;

// trabajar con archivos de configuracion
using System.Configuration;

namespace CapaDatos
{
    public class CD_Pelicula
    {
        // cadena de conexion
        private static readonly string cadenaConexion = 
            ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        // <!------------- seguir aca abajo con lo demas ------------- !>
    }
}
