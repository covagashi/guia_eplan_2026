//
// Proyecto: Register y UnRegister básico
// Capítulo: 15 - Register/Unregister - Carga automática
// Descripción: Ejemplo básico de inicialización y limpieza de scripts
// Fecha: Enero 2026
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap15_RegisterUnregister
{
    public class RegisterBasico
    {
        // [DeclareRegister] se ejecuta cuando EPLAN carga el script
        // Esto ocurre:
        // - Al iniciar EPLAN (si está en carpeta de scripts)
        // - Al ejecutar el script manualmente por primera vez
        [DeclareRegister]
        public void Register()
        {
            MessageBox.Show("Script loaded.");
        }

        // [DeclareUnregister] se ejecuta cuando EPLAN descarga el script
        // Esto ocurre:
        // - Al cerrar EPLAN
        // - Al descargar manualmente el script
        [DeclareUnregister]
        public void UnRegister()
        {
            MessageBox.Show("Script unloaded.");
        }
    }
}
