// Capítulo 23: Sobrecarga de métodos
// Ejemplo básico del script oficial
// 

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class SobrecargaBasica
{
    [Start]
    public void Function()
    {
        // Llamar a la primera versión (1 parámetro)
        string mensaje1 = DoSomething("Manzanas");
        MessageBox.Show(
            mensaje1,
            "Información",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        // Muestra: "I have just eaten Manzanas!"

        // Llamar a la segunda versión (2 parámetros)
        string mensaje2 = DoSomething("Manzanas", "5");
        MessageBox.Show(
            mensaje2,
            "Información",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        // Muestra: "I have just eaten 5 Manzanas!"
    }

    /// <summary>
    /// Primera versión: Solo comida
    /// </summary>
    /// <param name="food">Nombre de la comida</param>
    /// <returns>Mensaje indicando qué se comió</returns>
    private static string DoSomething(string food)
    {
        string fullMessage = "I have just eaten " + food + "!";
        return fullMessage;
    }

    /// <summary>
    /// Segunda versión: Comida y cantidad
    /// </summary>
    /// <param name="food">Nombre de la comida</param>
    /// <param name="amount">Cantidad</param>
    /// <returns>Mensaje indicando qué y cuánto se comió</returns>
    private static string DoSomething(string food, string amount)
    {
        return "I have just eaten " + amount + " " + food + "!";
    }
}

