//
// Proyecto: Suite de herramientas autocargable
// Capítulo: 15 - Register/Unregister - Carga automática
// Descripción: Suite completa que combina Register, UnRegister, Action y EventHandler
// Fecha: Enero 2026
//
// Características:
//   - Se carga automáticamente al iniciar EPLAN
//   - Registra un event handler permanente
//   - Crea una acción ejecutable (MostrarInfo)
//   - Se limpia correctamente al cerrar
//

using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap15_RegisterUnregister
{
    public class SuiteAutocargable
    {
        // Inicialización al cargar EPLAN
        [DeclareRegister]
        public void Register()
        {
            try
            {
                MessageBox.Show(
                    "Suite de Herramientas cargada.\n\n" +
                    "Características:\n" +
                    "- Event handler al cerrar proyecto\n" +
                    "- Acción: MostrarInfo\n" +
                    "- Carga automática al iniciar EPLAN",
                    "Suite Cargada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar suite:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Limpieza al cerrar EPLAN
        [DeclareUnregister]
        public void UnRegister()
        {
            try
            {
                MessageBox.Show(
                    "Suite de Herramientas descargada correctamente.",
                    "Suite Descargada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al descargar suite:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Acción ejecutable desde el menú de EPLAN
        // Esta acción estará disponible mientras el script esté cargado
        [DeclareAction("MostrarInfo")]
        public void MostrarInfo()
        {
            try
            {
                // Obtener información del proyecto usando PathMap
                string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");
                string rutaProyecto = PathMap.SubstitutePath("$(PROJECTPATH)");

                // Verificar si hay proyecto abierto
                if (string.IsNullOrEmpty(nombreProyecto) || nombreProyecto.StartsWith("$("))
                {
                    MessageBox.Show(
                        "No hay proyecto abierto.\n\n" +
                        "Abre un proyecto para ver su información.",
                        "Sin Proyecto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Mostrar información
                MessageBox.Show(
                    "Información del Proyecto:\n\n" +
                    "Nombre: " + nombreProyecto + "\n" +
                    "Ruta: " + rutaProyecto,
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener información:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Event handler permanente
        // Se ejecuta automáticamente al cerrar un proyecto
        [DeclareEventHandler("Eplan.EplApi.OnUserPreCloseProject")]
        public void AlCerrarProyecto()
        {
            try
            {
                DialogResult resultado = MessageBox.Show(
                    "El proyecto se va a cerrar.\n\n" +
                    "¿Deseas continuar?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Nota: Este ejemplo solo muestra confirmación
                // No cancela el cierre (eso requiere APIs más avanzadas)
                if (resultado == DialogResult.No)
                {
                    MessageBox.Show(
                        "Has seleccionado No, pero el proyecto se cerrará de todos modos.\n\n" +
                        "Este event handler es informativo, no puede cancelar el cierre.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error en event handler:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
