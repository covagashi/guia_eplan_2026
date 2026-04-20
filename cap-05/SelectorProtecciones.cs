//
// Proyecto: Selector Automático de Protecciones Eléctricas
// Capítulo: 5
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class SelectorProtecciones
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // DATOS DEL CIRCUITO
        // ========================================

        string nombreCircuito = "Línea producción - Zona 2";
        string tipoCarga = "Motor";  // Opciones: "Iluminacion", "Motor", "Tomas", "Informatica"
        double corrienteNominal = 18.5;  // Amperios
        double longitudCable = 42.0;     // Metros
        bool ambienteHumedo = false;
        double voltajeNominal = 230.0;   // Voltios

        // ========================================
        // PASO 1: SELECCIONAR CURVA DE DISPARO
        // ========================================

        string curvaDisparo;
        string justificacionCurva;

        if (tipoCarga.Equals("Motor", StringComparison.OrdinalIgnoreCase))
        {
            curvaDisparo = "Curva D";
            justificacionCurva = "Motores tienen alta corriente de arranque (6-8x In)";
        }
        else if (tipoCarga.Equals("Iluminacion", StringComparison.OrdinalIgnoreCase))
        {
            curvaDisparo = "Curva B";
            justificacionCurva = "Iluminación tiene bajo pico de arranque";
        }
        else if (tipoCarga.Equals("Informatica", StringComparison.OrdinalIgnoreCase))
        {
            curvaDisparo = "Curva C";
            justificacionCurva = "Equipos informáticos tienen pico moderado";
        }
        else
        {
            // Tomas y uso general
            curvaDisparo = "Curva C";
            justificacionCurva = "Uso general y tomas de corriente";
        }

        // ========================================
        // PASO 2: SELECCIONAR CORRIENTE NOMINAL
        // ========================================

        int corrienteMagnetotermico;

        if (corrienteNominal <= 10.0)
        {
            corrienteMagnetotermico = 10;
        }
        else if (corrienteNominal <= 16.0)
        {
            corrienteMagnetotermico = 16;
        }
        else if (corrienteNominal <= 20.0)
        {
            corrienteMagnetotermico = 20;
        }
        else if (corrienteNominal <= 25.0)
        {
            corrienteMagnetotermico = 25;
        }
        else if (corrienteNominal <= 32.0)
        {
            corrienteMagnetotermico = 32;
        }
        else if (corrienteNominal <= 40.0)
        {
            corrienteMagnetotermico = 40;
        }
        else
        {
            corrienteMagnetotermico = 63;
        }

        double margenProteccion = ((corrienteMagnetotermico - corrienteNominal) / corrienteNominal) * 100;

        // ========================================
        // PASO 3: SELECCIONAR SECCIÓN DE CABLE
        // ========================================

        double seccionCable;
        double corrienteAdmisible;

        // Tabla simplificada de corrientes admisibles (instalación tipo B)
        if (corrienteMagnetotermico <= 10)
        {
            seccionCable = 1.5;
            corrienteAdmisible = 15.0;
        }
        else if (corrienteMagnetotermico <= 16)
        {
            seccionCable = 2.5;
            corrienteAdmisible = 21.0;
        }
        else if (corrienteMagnetotermico <= 20)
        {
            seccionCable = 4.0;
            corrienteAdmisible = 27.0;
        }
        else if (corrienteMagnetotermico <= 25)
        {
            seccionCable = 6.0;
            corrienteAdmisible = 36.0;
        }
        else if (corrienteMagnetotermico <= 32)
        {
            seccionCable = 10.0;
            corrienteAdmisible = 50.0;
        }
        else if (corrienteMagnetotermico <= 40)
        {
            seccionCable = 16.0;
            corrienteAdmisible = 68.0;
        }
        else
        {
            seccionCable = 25.0;
            corrienteAdmisible = 89.0;
        }

        // Validar que el cable soporte la corriente del magnetotérmico
        bool cableSuficiente = (corrienteAdmisible >= corrienteMagnetotermico);

        // ========================================
        // PASO 4: SELECCIONAR TIPO DE CABLE
        // ========================================

        string tipoCable;
        string descripcionCable;

        if (ambienteHumedo)
        {
            tipoCable = "H07RN-F";
            descripcionCable = "Cable flexible resistente a humedad y aceites";
        }
        else
        {
            tipoCable = "H07V-K";
            descripcionCable = "Cable flexible para instalación estándar";
        }

        // ========================================
        // PASO 5: CALCULAR CAÍDA DE TENSIÓN
        // ========================================

        double resistividadCobre = 0.018;  // Ω·mm²/m
        double caidaTension = (2 * longitudCable * corrienteNominal * resistividadCobre) / seccionCable;
        double porcentajeCaida = (caidaTension / voltajeNominal) * 100;

        bool caidaAceptable = (porcentajeCaida <= 3.0);

        string advertenciaCaida = "";
        if (!caidaAceptable)
        {
            advertenciaCaida = "\n¡ADVERTENCIA! Caída de tensión excede 3%";
            // Sugerir sección superior
            double seccionSuperior = seccionCable;
            if (seccionCable == 1.5) seccionSuperior = 2.5;
            else if (seccionCable == 2.5) seccionSuperior = 4.0;
            else if (seccionCable == 4.0) seccionSuperior = 6.0;
            else if (seccionCable == 6.0) seccionSuperior = 10.0;
            else if (seccionCable == 10.0) seccionSuperior = 16.0;
            else if (seccionCable == 16.0) seccionSuperior = 25.0;

            advertenciaCaida += string.Format("\nConsiderar sección {0}mm²", seccionSuperior);
        }

        // ========================================
        // PASO 6: SELECCIONAR DIFERENCIAL
        // ========================================

        string tipoDiferencial;
        int sensibilidadDiferencial;  // mA
        int corrienteDiferencial;

        // Tipo de diferencial según carga
        if (tipoCarga.Equals("Motor", StringComparison.OrdinalIgnoreCase))
        {
            tipoDiferencial = "Tipo A";  // Sensible a corriente alterna y continua pulsante
        }
        else if (tipoCarga.Equals("Informatica", StringComparison.OrdinalIgnoreCase))
        {
            tipoDiferencial = "Tipo B";  // Sensible a corriente continua
        }
        else
        {
            tipoDiferencial = "Tipo AC";  // Sensible a corriente alterna (estándar)
        }

        // Sensibilidad según ambiente
        if (ambienteHumedo)
        {
            sensibilidadDiferencial = 30;  // Alta sensibilidad en ambiente húmedo
        }
        else
        {
            if (corrienteMagnetotermico > 32)
            {
                sensibilidadDiferencial = 300;  // Menor sensibilidad para altas corrientes
            }
            else
            {
                sensibilidadDiferencial = 30;
            }
        }

        // Corriente nominal del diferencial (debe ser >= magnetotérmico)
        if (corrienteMagnetotermico <= 25)
        {
            corrienteDiferencial = 25;
        }
        else if (corrienteMagnetotermico <= 40)
        {
            corrienteDiferencial = 40;
        }
        else
        {
            corrienteDiferencial = 63;
        }

        // ========================================
        // CONSTRUCCIÓN DEL REPORTE
        // ========================================

        string reporte = string.Format(
            "=== SELECTOR AUTOMÁTICO DE PROTECCIONES ===\n\n" +
            "DATOS DEL CIRCUITO:\n" +
            "- Nombre: {0}\n" +
            "- Tipo de carga: {1}\n" +
            "- Corriente nominal: {2:F1} A\n" +
            "- Longitud: {3:F1} m\n" +
            "- Ambiente húmedo: {4}\n\n" +
            "PROTECCIÓN MAGNETOTÉRMICA:\n" +
            "- {5} - {6}A\n" +
            "- Justificación: {7}\n" +
            "- Margen: {8:F1}%\n\n" +
            "CABLE:\n" +
            "- Tipo: {9}\n" +
            "- Sección: {10}mm²\n" +
            "- Descripción: {11}\n" +
            "- Corriente admisible: {12:F1}A\n\n" +
            "PROTECCIÓN DIFERENCIAL:\n" +
            "- {13} - {14}mA - {15}A\n\n" +
            "CAÍDA DE TENSIÓN:\n" +
            "- Calculada: {16:F2}V ({17:F2}%)\n" +
            "- Estado: {18}{19}",
            nombreCircuito,
            tipoCarga,
            corrienteNominal,
            longitudCable,
            ambienteHumedo ? "Sí" : "No",
            curvaDisparo,
            corrienteMagnetotermico,
            justificacionCurva,
            margenProteccion,
            tipoCable,
            seccionCable,
            descripcionCable,
            corrienteAdmisible,
            tipoDiferencial,
            sensibilidadDiferencial,
            corrienteDiferencial,
            caidaTension,
            porcentajeCaida,
            caidaAceptable ? "Aceptable (< 3%)" : "Excesiva (> 3%)",
            advertenciaCaida
        );

        // ========================================
        // MOSTRAR REPORTE
        // ========================================

        MessageBoxIcon icono = caidaAceptable ? MessageBoxIcon.Information : MessageBoxIcon.Warning;

        MessageBox.Show(reporte, "Selector de Protecciones", MessageBoxButtons.OK, icono);
    }
}
