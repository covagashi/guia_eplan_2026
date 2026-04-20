//
// Proyecto: Suite de Acciones EPLAN
// Capítulo: 13 - El atributo [DeclareAction]
// Descripción: Suite completa de acciones con manejo de errores y workflows
// Fecha: Enero 2026
//
// Acciones disponibles:
//   - MostrarProyecto: Muestra nombre del proyecto
//   - MostrarRutas: Muestra rutas importantes
//   - MostrarPropiedades: Muestra propiedades del proyecto
//   - ResumenCompleto: Ejecuta las tres anteriores en orden
//
// Características:
//   - Combina [Start] y [DeclareAction]
//   - Manejo robusto de errores con try-catch
//   - Mensajes descriptivos al usuario
//   - Workflow que ejecuta múltiples acciones en orden
//

using System;
using System.Windows.Forms;
using Eplan.EplApi.Scripting;
using Eplan.EplApi.Base;

namespace Cap13_DeclareAction
{
    public class SuiteAcciones
    {
        // [Start] - Se ejecuta al abrir el script directamente
        // Muestra información sobre las acciones disponibles
        [Start]
        public void MostrarInfo()
        {
            MessageBox.Show(
                "Suite de Acciones EPLAN\n\n" +
                "Acciones disponibles:\n" +
                "- MostrarProyecto\n" +
                "- MostrarRutas\n" +
                "- MostrarPropiedades\n" +
                "- ResumenCompleto\n\n" +
                "Puedes asignar estas acciones a botones en la cinta de opciones:\n" +
                "1. Clic derecho en la cinta\n" +
                "2. Personalizar cinta de opciones\n" +
                "3. Nuevo botón > Seleccionar acción",
                "Suite de Acciones",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Acción 1: Mostrar nombre del proyecto
        [DeclareAction("MostrarProyecto")]
        public void MostrarProyecto()
        {
            try
            {
                string nombre = PathMap.SubstitutePath("$(PROJECTNAME)");

                MessageBox.Show(
                    "Proyecto actual: " + nombre,
                    "Información de Proyecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener nombre del proyecto:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Acción 2: Mostrar rutas importantes
        [DeclareAction("MostrarRutas")]
        public void MostrarRutas()
        {
            try
            {
                string rutaProyecto = PathMap.SubstitutePath("$(PROJECTPATH)");
                string rutaDoc = PathMap.SubstitutePath("$(DOC)");
                string rutaEplan = PathMap.SubstitutePath("$(EPLAN)");

                MessageBox.Show(
                    "Rutas del sistema:\n\n" +
                    "Proyecto: " + rutaProyecto + "\n" +
                    "Documentos: " + rutaDoc + "\n" +
                    "EPLAN: " + rutaEplan,
                    "Rutas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener rutas:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Acción 3: Mostrar propiedades del proyecto
        [DeclareAction("MostrarPropiedades")]
        public void MostrarPropiedades()
        {
            try
            {
                string campo1 = PathMap.SubstitutePath("$(PROJECTPROPERTYFIELD1)");
                string campo2 = PathMap.SubstitutePath("$(PROJECTPROPERTYFIELD2)");
                string campo3 = PathMap.SubstitutePath("$(PROJECTPROPERTYFIELD3)");

                MessageBox.Show(
                    "Propiedades del proyecto:\n\n" +
                    "Campo 1: " + campo1 + "\n" +
                    "Campo 2: " + campo2 + "\n" +
                    "Campo 3: " + campo3,
                    "Propiedades",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener propiedades:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Acción 4: Resumen completo
        // Ejecuta las tres acciones anteriores en secuencia
        [DeclareAction("ResumenCompleto")]
        public void ResumenCompleto()
        {
            try
            {
                // Paso 1
                MostrarProyecto();

                // Paso 2
                MostrarRutas();

                // Paso 3
                MostrarPropiedades();

                // Mensaje final de confirmación
                MessageBox.Show(
                    "Resumen completo ejecutado:\n\n" +
                    "1. Nombre de proyecto mostrado\n" +
                    "2. Rutas mostradas\n" +
                    "3. Propiedades mostradas",
                    "Resumen Completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error durante el resumen:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
