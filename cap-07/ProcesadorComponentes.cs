//
// Proyecto: Procesador Automático de Componentes Eléctricos
// Capítulo: 7
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class ProcesadorComponentes
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // DATOS DE ENTRADA
        // ========================================

        string[] componentesID = {"K1", "K2", "Q1", "Q2", "F1", "F2", "M1", "M2"};
        double[] corrientes = {25.0, 40.0, 16.0, 20.0, 10.0, 16.0, 7.5, 11.0};
        double[] resistenciasSerie = {100, 220, 330, 470, 560};
        double[] voltajesMedidos = {232.5, 228.3, 235.1, 226.8, 230.2, 233.7};

        // ========================================
        // PROCESAMIENTO 1: VALIDAR COMPONENTES (FOR)
        // ========================================

        string reporteComponentes = "=== VALIDACIÓN DE COMPONENTES ===\n\n";
        int componentesOK = 0;
        int componentesAdvertencia = 0;

        for (int i = 0; i < componentesID.Length; i++)
        {
            string id = componentesID[i];
            double corriente = corrientes[i];

            string clasificacion;
            if (corriente < 16.0)
            {
                clasificacion = "Baja corriente";
                componentesOK++;
            }
            else if (corriente <= 32.0)
            {
                clasificacion = "Corriente media";
                componentesOK++;
            }
            else
            {
                clasificacion = "ALTA CORRIENTE - Verificar";
                componentesAdvertencia++;
            }

            reporteComponentes += string.Format("{0}: {1:F1}A - {2}\n", id, corriente, clasificacion);
        }

        reporteComponentes += string.Format("\nResumen: {0} OK, {1} con advertencia\n", componentesOK, componentesAdvertencia);

        // ========================================
        // PROCESAMIENTO 2: CALCULAR RESISTENCIAS (FOREACH)
        // ========================================

        string reporteResistencias = "\n=== CÁLCULO DE RESISTENCIAS ===\n\n";

        double resistenciaTotalSerie = 0;
        foreach (double resistencia in resistenciasSerie)
        {
            resistenciaTotalSerie += resistencia;
        }

        reporteResistencias += string.Format("Resistencia total en serie: {0:F2} Ω\n", resistenciaTotalSerie);

        double sumaInversos = 0;
        foreach (double resistencia in resistenciasSerie)
        {
            sumaInversos += 1.0 / resistencia;
        }

        double resistenciaTotalParalelo = 1.0 / sumaInversos;
        reporteResistencias += string.Format("Resistencia total en paralelo: {0:F2} Ω\n", resistenciaTotalParalelo);

        reporteResistencias += "\nDetalle:\n";
        int numeroResistencia = 1;
        foreach (double resistencia in resistenciasSerie)
        {
            reporteResistencias += string.Format("R{0}: {1} Ω\n", numeroResistencia, resistencia);
            numeroResistencia++;
        }

        // ========================================
        // PROCESAMIENTO 3: VALIDAR VOLTAJES (WHILE)
        // ========================================

        string reporteVoltajes = "\n=== VALIDACIÓN DE VOLTAJES ===\n\n";

        double voltajeMinimo = 207.0;
        double voltajeMaximo = 253.0;
        int voltajesCorrectos = 0;
        int voltajesIncorrectos = 0;
        int indice = 0;

        while (indice < voltajesMedidos.Length)
        {
            double voltaje = voltajesMedidos[indice];

            if (voltaje >= voltajeMinimo && voltaje <= voltajeMaximo)
            {
                reporteVoltajes += string.Format("Punto {0}: {1:F1}V - OK\n", indice + 1, voltaje);
                voltajesCorrectos++;
            }
            else
            {
                reporteVoltajes += string.Format("Punto {0}: {1:F1}V - FUERA DE RANGO\n", indice + 1, voltaje);
                voltajesIncorrectos++;
            }

            indice++;
        }

        reporteVoltajes += string.Format("\nTotal: {0} correctos, {1} fuera de rango\n", voltajesCorrectos, voltajesIncorrectos);

        // ========================================
        // PROCESAMIENTO 4: ANÁLISIS POR TIPO (BUCLES ANIDADOS)
        // ========================================

        string reporteTipos = "\n=== ANÁLISIS POR TIPO DE COMPONENTE ===\n\n";

        string[] tiposComponentes = {"K", "Q", "F", "M"};
        string[] nombresDescriptivos = {"Contactores", "Guardamotores", "Relés térmicos", "Motores"};

        for (int t = 0; t < tiposComponentes.Length; t++)
        {
            string tipo = tiposComponentes[t];
            string nombre = nombresDescriptivos[t];
            double corrienteTotal = 0;
            int cantidad = 0;

            for (int i = 0; i < componentesID.Length; i++)
            {
                if (componentesID[i].StartsWith(tipo))
                {
                    corrienteTotal += corrientes[i];
                    cantidad++;
                }
            }

            if (cantidad > 0)
            {
                double corrientePromedio = corrienteTotal / cantidad;
                reporteTipos += string.Format("{0}:\n  Cantidad: {1}\n  Corriente total: {2:F1}A\n  Corriente promedio: {3:F1}A\n\n",
                    nombre, cantidad, corrienteTotal, corrientePromedio);
            }
        }

        // ========================================
        // PROCESAMIENTO 5: DETECTAR PROBLEMAS (BREAK/CONTINUE)
        // ========================================

        string reporteProblemas = "\n=== DETECCIÓN DE PROBLEMAS ===\n\n";

        string primerProblematico = "";
        double corrienteProblematica = 0;
        double limite = 35.0;

        for (int i = 0; i < componentesID.Length; i++)
        {
            if (corrientes[i] > limite)
            {
                primerProblematico = componentesID[i];
                corrienteProblematica = corrientes[i];
                break;
            }
        }

        if (primerProblematico != "")
        {
            reporteProblemas += string.Format("ADVERTENCIA: Componente {0} con corriente excesiva: {1:F1}A (límite: {2}A)\n",
                primerProblematico, corrienteProblematica, limite);
        }
        else
        {
            reporteProblemas += "Todos los componentes dentro de límites normales.\n";
        }

        int componentesValidos = 0;
        foreach (double corriente in corrientes)
        {
            if (corriente > limite)
            {
                continue;
            }
            componentesValidos++;
        }

        reporteProblemas += string.Format("Componentes válidos: {0} de {1}\n", componentesValidos, corrientes.Length);

        // ========================================
        // REPORTE FINAL
        // ========================================

        string separador = new string('=', 60);

        string reporteFinal = string.Format(
            "{0}\n" +
            "PROCESADOR AUTOMÁTICO DE COMPONENTES ELÉCTRICOS\n" +
            "{0}\n\n" +
            "{1}\n{2}\n{3}\n{4}\n{5}\n\n" +
            "{0}\n" +
            "Procesamiento completado con {6} componentes\n" +
            "{0}",
            separador, reporteComponentes, reporteResistencias, reporteVoltajes,
            reporteTipos, reporteProblemas, componentesID.Length
        );

        MessageBox.Show(reporteFinal, "Procesador de Componentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
