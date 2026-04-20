//
// Proyecto: Sistema de Verificación de Instalación Eléctrica
// Capítulo: 4
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class VerificacionInstalacion
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // DATOS DE LA INSTALACIÓN
        // ========================================

        string nombreCircuito = "Circuito Taller - Línea 3";

        // Parámetros eléctricos medidos
        double voltajeMedido = 225.0;        // V
        double corrienteMedida = 14.8;       // A
        double factorPotencia = 0.88;

        // Datos del cable instalado
        double longitudCable = 45.0;         // m
        double seccionCable = 2.5;           // mm²
        double corrienteAdmisible = 21.0;    // A (tabla para 2.5mm²)

        // Límites normativos
        double voltajeNominal = 230.0;       // V
        double corrienteCircuito = 16.0;     // A (protección)
        double toleranciaVoltaje = 0.10;     // 10%
        double caidaMaximaPorcentaje = 0.03; // 3%
        double factorPotenciaMinimo = 0.85;

        // ========================================
        // VERIFICACIÓN 1: RANGO DE VOLTAJE
        // ========================================

        double voltajeMinimo = voltajeNominal * (1 - toleranciaVoltaje);
        double voltajeMaximo = voltajeNominal * (1 + toleranciaVoltaje);

        bool voltajeOK = (voltajeMedido >= voltajeMinimo) && (voltajeMedido <= voltajeMaximo);

        string resultadoVoltaje;
        if (voltajeOK)
        {
            resultadoVoltaje = string.Format("OK ({0:F1}V está entre {1:F1}V y {2:F1}V)",
                voltajeMedido, voltajeMinimo, voltajeMaximo);
        }
        else
        {
            resultadoVoltaje = string.Format("FALLO ({0:F1}V fuera del rango {1:F1}V - {2:F1}V)",
                voltajeMedido, voltajeMinimo, voltajeMaximo);
        }

        // ========================================
        // VERIFICACIÓN 2: CORRIENTE
        // ========================================

        bool corrienteOK = (corrienteMedida <= corrienteCircuito);

        string resultadoCorriente;
        if (corrienteOK)
        {
            double porcentajeUso = (corrienteMedida / corrienteCircuito) * 100;
            resultadoCorriente = string.Format("OK ({0:F1}A / {1:F1}A = {2:F1}% de uso)",
                corrienteMedida, corrienteCircuito, porcentajeUso);
        }
        else
        {
            resultadoCorriente = string.Format("FALLO ({0:F1}A excede límite de {1:F1}A)",
                corrienteMedida, corrienteCircuito);
        }

        // ========================================
        // VERIFICACIÓN 3: CAÍDA DE TENSIÓN
        // ========================================

        double resistividadCobre = 0.018;  // Ω·mm²/m

        double caidaTension = (2 * longitudCable * corrienteMedida * resistividadCobre) / seccionCable;
        double porcentajeCaida = (caidaTension / voltajeNominal) * 100;
        double caidaMaximaVoltios = voltajeNominal * caidaMaximaPorcentaje;

        bool caidaTensionOK = (caidaTension <= caidaMaximaVoltios);

        string resultadoCaida;
        if (caidaTensionOK)
        {
            resultadoCaida = string.Format("OK ({0:F2}V = {1:F2}% < {2:F2}%)",
                caidaTension, porcentajeCaida, caidaMaximaPorcentaje * 100);
        }
        else
        {
            resultadoCaida = string.Format("FALLO ({0:F2}V = {1:F2}% > {2:F2}%)",
                caidaTension, porcentajeCaida, caidaMaximaPorcentaje * 100);
        }

        // ========================================
        // VERIFICACIÓN 4: FACTOR DE POTENCIA
        // ========================================

        bool factorPotenciaOK = (factorPotencia >= factorPotenciaMinimo);

        string resultadoFP;
        if (factorPotenciaOK)
        {
            resultadoFP = string.Format("OK ({0:F2} >= {1:F2})",
                factorPotencia, factorPotenciaMinimo);
        }
        else
        {
            resultadoFP = string.Format("BAJO ({0:F2} < {1:F2})",
                factorPotencia, factorPotenciaMinimo);
        }

        // ========================================
        // VERIFICACIÓN 5: DIMENSIONADO CABLE
        // ========================================

        bool cableDimensionadoOK = (corrienteAdmisible >= corrienteMedida);

        string resultadoCable;
        if (cableDimensionadoOK)
        {
            double margenSeguridad = ((corrienteAdmisible - corrienteMedida) / corrienteAdmisible) * 100;
            resultadoCable = string.Format("OK ({0}mm² soporta {1:F1}A, medido {2:F1}A, margen {3:F1}%)",
                seccionCable, corrienteAdmisible, corrienteMedida, margenSeguridad);
        }
        else
        {
            resultadoCable = string.Format("FALLO ({0}mm² solo soporta {1:F1}A, medido {2:F1}A)",
                seccionCable, corrienteAdmisible, corrienteMedida);
        }

        // ========================================
        // EVALUACIÓN GENERAL
        // ========================================

        bool instalacionConforme = voltajeOK && corrienteOK && caidaTensionOK &&
                                   factorPotenciaOK && cableDimensionadoOK;

        string estadoGeneral = instalacionConforme ? "CONFORME" : "NO CONFORME";

        // ========================================
        // CONSTRUCCIÓN DEL REPORTE
        // ========================================

        string reporte = string.Format(
            "=== VERIFICACIÓN DE INSTALACIÓN ELÉCTRICA ===\n\n" +
            "Circuito: {0}\n" +
            "Estado: {1}\n\n" +
            "RESULTADOS:\n\n" +
            "1. Voltaje: {2}\n" +
            "2. Corriente: {3}\n" +
            "3. Caída tensión: {4}\n" +
            "4. Factor potencia: {5}\n" +
            "5. Dimensionado cable: {6}\n\n" +
            "DATOS TÉCNICOS:\n" +
            "- Cable: {7}mm², {8}m\n" +
            "- Potencia activa: {9:F2} W\n" +
            "- Potencia aparente: {10:F2} VA",
            nombreCircuito,
            estadoGeneral,
            resultadoVoltaje,
            resultadoCorriente,
            resultadoCaida,
            resultadoFP,
            resultadoCable,
            seccionCable,
            longitudCable,
            voltajeMedido * corrienteMedida * factorPotencia,
            voltajeMedido * corrienteMedida
        );

        // ========================================
        // MOSTRAR REPORTE
        // ========================================

        MessageBoxIcon icono = instalacionConforme ? MessageBoxIcon.Information : MessageBoxIcon.Warning;

        MessageBox.Show(reporte, "Verificación de Instalación", MessageBoxButtons.OK, icono);
    }
}
