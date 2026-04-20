// Capítulo 24: Decider - Preguntar al usuario
// Ejemplo básico del script oficial
// 

using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class DeciderBasico
{
    [Start]
    public void Function()
    {
        // Ejemplo 1: Solo OK (informativo)
        Decider deciderOk = new Decider();
        deciderOk.Decide(
            EnumDecisionType.eOkDecision,
            "Este es un mensaje informativo.\n\nPresiona OK para continuar.",
            "Información",
            EnumDecisionReturn.eOK,
            EnumDecisionReturn.eOK
        );

        // Ejemplo 2: Yes/No (pregunta simple)
        Decider deciderYesNo = new Decider();
        EnumDecisionReturn respuestaYesNo = deciderYesNo.Decide(
            EnumDecisionType.eYesNoDecision,
            "¿Desea continuar con el proceso?",
            "Confirmación",
            EnumDecisionReturn.eYES,  // Por defecto: Yes
            EnumDecisionReturn.eNO    // Si presiona Esc: No
        );

        // Procesar la respuesta
        switch (respuestaYesNo)
        {
            case EnumDecisionReturn.eYES:
                MessageBox.Show("Usuario eligió: Sí");
                break;

            case EnumDecisionReturn.eNO:
                MessageBox.Show("Usuario eligió: No");
                break;
        }

        // Ejemplo 3: Yes/No/Yes to All/No to All (para lotes)
        Decider deciderYesNoAll = new Decider();
        EnumDecisionReturn respuestaYesNoAll = deciderYesNoAll.Decide(
            EnumDecisionType.eYesAllNoAllDecision,
            "¿Procesar este elemento?\n\n(Puedes elegir 'Sí a todo' o 'No a todo')",
            "Procesando lote",
            EnumDecisionReturn.eYES,
            EnumDecisionReturn.eNO
        );

        // Procesar la respuesta
        switch (respuestaYesNoAll)
        {
            case EnumDecisionReturn.eYES:
                MessageBox.Show("Usuario eligió: Sí (solo este)");
                break;

            case EnumDecisionReturn.eNO:
                MessageBox.Show("Usuario eligió: No (solo este)");
                break;

            case EnumDecisionReturn.eYES_ALL:
                MessageBox.Show("Usuario eligió: Sí a todo");
                break;

            case EnumDecisionReturn.eNO_ALL:
                MessageBox.Show("Usuario eligió: No a todo");
                break;
        }

        // Ejemplo 4: Con icono y checkbox
        Decider deciderIconCheckbox = new Decider();
        EnumDecisionReturn respuestaIconCheckbox = deciderIconCheckbox.Decide(
            EnumDecisionType.eRetryCancelDecision,
            "Se produjo un error al conectar.\n\n¿Reintentar?",
            "Error de conexión",
            EnumDecisionReturn.eRETRY,
            EnumDecisionReturn.eCANCEL,
            "ErrorConexionSetting",     // Nombre del setting (para persistir)
            true,                        // Mostrar checkbox "No volver a mostrar"
            EnumDecisionIcon.eQUESTION   // Icono de pregunta
        );

        if (respuestaIconCheckbox == EnumDecisionReturn.eRETRY)
        {
            MessageBox.Show("Reintentando...");
        }
        else
        {
            MessageBox.Show("Operación cancelada");
        }
    }
}


