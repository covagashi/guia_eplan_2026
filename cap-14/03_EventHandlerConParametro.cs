//
// Proyecto: Event Handler con parámetro IEventParameter
// Capítulo: 14 - Event Handlers - Reaccionar a eventos
// Descripción: Capturar el nombre de cualquier acción ejecutada en EPLAN
// Fecha: Enero 2026
//
// Evento: onActionEnd.String.*
// Cuándo se ejecuta: Después de CUALQUIER acción en EPLAN (wildcard *)
//
// Importante: 
//   - Genera muchos mensajes si se ejecuta en producción
//   - Se recomienda Descargar el script.
//
// Características:
//   - Usa IEventParameter para capturar información del evento
//   - Convierte a EventParameterString para extraer el nombre
//   - Se ejecuta después de cada acción (puede generar muchos mensajes)
//

using System;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap14_EventHandlers
{
    public class EventHandlerConParametro
    {
        // Event Handler que captura TODAS las acciones ejecutadas
        // El asterisco (*) es un wildcard que captura cualquier acción
        [DeclareEventHandler("onActionEnd.String.*")]
        public long DespuesDeCualquierAccion(IEventParameter iEventParameter)
        {
            try
            {
                // Paso 1: Convertir IEventParameter a EventParameterString
                // IEventParameter es una interfaz genérica
                // EventParameterString es la implementación concreta para strings
                EventParameterString oEventParameterString = new EventParameterString(iEventParameter);

                // Paso 2: Extraer el nombre de la acción ejecutada
                // La propiedad .String contiene el nombre de la acción
                string nombreAccion = oEventParameterString.String;

                // Paso 3: Hacer algo con la información capturada
                // Ejemplos de uso:
                // - Logging de todas las acciones
                // - Auditoría de operaciones
                // - Enviar datos a servidor externo
                // - Validación post-acción

                // Para este ejemplo simple, mostrar mensaje
                // NOTA: En producción, esto generaría demasiados mensajes
                // Es mejor usar logging a archivo o base de datos
                MessageBox.Show(
                    "Acción ejecutada: " + nombreAccion,
                    "Event Handler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                // Manejar cualquier error
                MessageBox.Show(
                    "Error en event handler:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            // Los event handlers con IEventParameter deben devolver long
            // Generalmente se devuelve 0
            return 0;
        }
    }
}
