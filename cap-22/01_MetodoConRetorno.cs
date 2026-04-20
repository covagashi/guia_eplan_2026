// Capítulo 22: Métodos con valor de retorno
// Ejemplo básico del script oficial
// 

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class MetodoConRetorno
{
    [DeclareAction("MetodoConRetorno")]
    public void Function(int int1, int int2)
    {
        // Llamar al método y ALMACENAR el resultado
        int resultado = Calc(int1, int2);

        // Usar el resultado
        MessageBox.Show(
            int1.ToString() + " + " + int2.ToString() + " = " + resultado.ToString()
        );

        // También podemos mostrar un mensaje final
        FinishedMessageBox();
    }

    // Método con retorno: Devuelve un int
    private static int Calc(int int1, int int2)
    {
        return int1 + int2;  // 'return' devuelve la suma
    }

    // Método void: No devuelve nada, solo hace algo
    private static void FinishedMessageBox()
    {
        MessageBox.Show("Cálculo completado correctamente.");
    }
}

// Para ejecutar este script desde línea de comandos de EPLAN:
// script: MetodoConRetorno /int1:10 /int2:5
// Mostrará: "10 + 5 = 15"
