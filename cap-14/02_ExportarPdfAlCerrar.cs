//
// Proyecto: Exportar PDF al cerrar proyecto
// Capítulo: 14 - Event Handlers - Reaccionar a eventos
// Descripción: Event handler que pregunta si deseas exportar PDF antes de cerrar proyecto
// Fecha: Enero 2026
//
// Evento: Eplan.EplApi.OnUserPreCloseProject
// Cuándo se ejecuta: ANTES de cerrar un proyecto (permite interacción con usuario)
//
// Características:
//   - Pregunta al usuario si quiere exportar PDF
//   - Muestra barra de progreso durante exportación
//   - Usa PathMap para obtener rutas del proyecto
//   - Exporta usando CommandLineInterpreter
//

using System.IO;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap14_EventHandlers
{
    public class ExportarPdfAlCerrar
    {
        // Event Handler que se ejecuta antes de cerrar proyecto
        [DeclareEventHandler("Eplan.EplApi.OnUserPreCloseProject")]
        public void AlCerrarProyecto()
        {
            // Paso 1: Obtener información del proyecto usando PathMap
            string rutaDocumentos = PathMap.SubstitutePath("$(DOC)");
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

            // Paso 2: Preguntar al usuario si quiere exportar PDF
            DialogResult resultado = MessageBox.Show(
                "Do you want export a PDF for project '" + nombreProyecto + "' ?",
                "PDF-Export",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Paso 3: Si el usuario seleccionó "Sí", exportar
            if (resultado == DialogResult.Yes)
            {
                // Crear y configurar barra de progreso
                Progress progress = new Progress("SimpleProgress");
                progress.SetAllowCancel(true);          // Permitir cancelar
                progress.SetAskOnCancel(true);          // Preguntar antes de cancelar
                progress.BeginPart(100, "");            // Iniciar con 100 pasos
                progress.ShowImmediately();             // Mostrar inmediatamente

                // Preparar comando de exportación
                CommandLineInterpreter cli = new CommandLineInterpreter();
                ActionCallingContext acc = new ActionCallingContext();

                // Construir ruta completa del archivo de salida
                string archivoCompleto = Path.Combine(rutaDocumentos, nombreProyecto);

                // Configurar parámetros de exportación
                acc.AddParameter("TYPE", "PDFPROJECTSCHEME");
                acc.AddParameter("EXPORTFILE", archivoCompleto);
                acc.AddParameter("EXPORTSCHEME", "Estándar"); // Cambiar por vuestro filtro

                // Ejecutar exportación
                cli.Execute("export", acc);

                // Cerrar barra de progreso
                progress.EndPart(true);
            }
        }
    }
}
