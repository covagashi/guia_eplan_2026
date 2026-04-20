// Capítulo 25: ListSelectDecisionContext - Selección de lista
// Ejemplo básico del script oficial
// 

using System.Collections.Specialized;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class ListSelectBasico
{
    [Start]
    public void Function()
    {
        // Definir opciones
        string title = "¿Qué píldora eliges?";
        string redPill = "Píldora roja";
        string bluePill = "Píldora azul";

        // Crear lista de opciones (StringCollection)
        StringCollection entries = new StringCollection();
        entries.Add(redPill);
        entries.Add(bluePill);

        // Crear contexto de decisión con lista
        ListSelectDecisionContext listSelectDecision =
            new ListSelectDecisionContext(
                entries,    // Lista de opciones
                redPill,    // Opción seleccionada por defecto
                title       // Título del diálogo
            );

        // Configurar selección simple (no múltiple)
        listSelectDecision.AllowMultiSelect = false;

        // Mostrar diálogo usando Decider
        var result = new Decider().Decide(listSelectDecision);

        // Procesar resultado
        if (result == EnumDecisionReturn.eOK)
        {
            // Usuario presionó OK - obtener selección
            string seleccion = listSelectDecision.SelectedEntry;

            MessageBox.Show(
                "Elegiste: " + seleccion,
                "Resultado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        else
        {
            // Usuario presionó Cancel
            MessageBox.Show("No se seleccionó nada (usuario canceló)");
        }
    }
}

// Nota: ListSelectDecisionContext es útil cuando tienes 3+ opciones.
// Para 2 opciones, Decider con Yes/No es más directo.
