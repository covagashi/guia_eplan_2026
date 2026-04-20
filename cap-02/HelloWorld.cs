//
// Proyecto: Hello World - Tu primer script
// Capítulo: 2
// Descripción: Script simple que muestra un mensaje en EPLAN
// Autor: C.D. López
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class HelloWorld
{
    [Start]
    public void Ejecutar()
    {
        MessageBox.Show("¡Hola! Este es mi primer script en EPLAN.",
                       "Mi Primer Script",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Information);
    }
}
