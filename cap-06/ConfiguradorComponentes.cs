//
// Proyecto: Configurador de Componentes Eléctricos
// Capítulo: 6
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class ConfiguradorComponentes
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // CÓDIGO DE ARTÍCULO A CONSULTAR
        // ========================================

        string codigoArticulo = "3RT2026-1BB40";

        // Variables para almacenar información
        string tipoComponente;
        string fabricante;
        string descripcionCorta;
        string descripcionLarga;
        string especificacionesTecnicas;

        // ========================================
        // PASO 1: IDENTIFICAR FABRICANTE
        // ========================================

        string prefijo = codigoArticulo.Substring(0, 3);

        switch (prefijo)
        {
            case "3RT":
            case "3RV":
            case "3RA":
            case "3RU":
                fabricante = "Siemens";
                break;
            case "LC1":
            case "LR2":
            case "GV2":
            case "GV3":
                fabricante = "Schneider Electric";
                break;
            case "AF0":
            case "AF1":
            case "AF2":
            case "AX0":
                fabricante = "ABB";
                break;
            case "DIL":
            case "PKZ":
            case "NZM":
                fabricante = "Eaton / Moeller";
                break;
            default:
                fabricante = "Fabricante no identificado";
                break;
        }

        // ========================================
        // PASO 2: IDENTIFICAR TIPO DE COMPONENTE
        // ========================================

        switch (prefijo)
        {
            case "3RT":
            case "LC1":
            case "AF0":
            case "AF1":
            case "AF2":
            case "DIL":
                tipoComponente = "Contactor";
                break;
            case "3RV":
            case "PKZ":
                tipoComponente = "Guardamotor";
                break;
            case "3RA":
            case "LR2":
            case "AX0":
                tipoComponente = "Relé térmico";
                break;
            case "3RU":
                tipoComponente = "Relé de sobrecarga";
                break;
            case "GV2":
            case "GV3":
                tipoComponente = "Disyuntor motor";
                break;
            case "NZM":
                tipoComponente = "Interruptor automático caja moldeada";
                break;
            default:
                tipoComponente = "Componente no identificado";
                break;
        }

        // ========================================
        // PASO 3: ESPECIFICACIONES POR CÓDIGO
        // ========================================

        switch (codigoArticulo)
        {
            // Contactores Siemens 3RT20
            case "3RT2026-1BB40":
                descripcionCorta = "Contactor 3P 25A AC3";
                descripcionLarga = "Contactor tripolar, corriente nominal 25A en AC3, " +
                                  "bobina 24V DC, 1NA+1NC auxiliar";
                especificacionesTecnicas =
                    "- Corriente nominal: 25A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 24V DC\n" +
                    "- Contactos auxiliares: 1NA + 1NC\n" +
                    "- Poder de corte: 18.5kW @ 400V\n" +
                    "- Categoría: AC3 (motores)";
                break;

            case "3RT2036-1BB40":
                descripcionCorta = "Contactor 3P 40A AC3";
                descripcionLarga = "Contactor tripolar, corriente nominal 40A en AC3, " +
                                  "bobina 24V DC, 1NA+1NC auxiliar";
                especificacionesTecnicas =
                    "- Corriente nominal: 40A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 24V DC\n" +
                    "- Contactos auxiliares: 1NA + 1NC\n" +
                    "- Poder de corte: 22kW @ 400V\n" +
                    "- Categoría: AC3 (motores)";
                break;

            case "3RT2046-1BB40":
                descripcionCorta = "Contactor 3P 65A AC3";
                descripcionLarga = "Contactor tripolar, corriente nominal 65A en AC3, " +
                                  "bobina 24V DC, 1NA+1NC auxiliar";
                especificacionesTecnicas =
                    "- Corriente nominal: 65A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 24V DC\n" +
                    "- Contactos auxiliares: 1NA + 1NC\n" +
                    "- Poder de corte: 37kW @ 400V\n" +
                    "- Categoría: AC3 (motores)";
                break;

            // Guardamotores Siemens 3RV20
            case "3RV2011-1JA10":
                descripcionCorta = "Guardamotor 3.5-5A";
                descripcionLarga = "Guardamotor ajustable, rango 3.5-5A, " +
                                  "disparo magnético 65A";
                especificacionesTecnicas =
                    "- Rango ajuste: 3.5-5A\n" +
                    "- Disparo magnético: 65A\n" +
                    "- Poder de corte: 100kA @ 400V\n" +
                    "- Clase disparo: Clase 10\n" +
                    "- Contactos auxiliares: 1NA+1NC";
                break;

            case "3RV2021-4BA10":
                descripcionCorta = "Guardamotor 18-25A";
                descripcionLarga = "Guardamotor ajustable, rango 18-25A, " +
                                  "disparo magnético 325A";
                especificacionesTecnicas =
                    "- Rango ajuste: 18-25A\n" +
                    "- Disparo magnético: 325A\n" +
                    "- Poder de corte: 100kA @ 400V\n" +
                    "- Clase disparo: Clase 10\n" +
                    "- Contactos auxiliares: 1NA+1NC";
                break;

            // Contactores Schneider LC1D
            case "LC1D09BD":
                descripcionCorta = "Contactor 3P 9A AC3";
                descripcionLarga = "Contactor TeSys D, corriente nominal 9A en AC3, " +
                                  "bobina 24V DC";
                especificacionesTecnicas =
                    "- Corriente nominal: 9A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 24V DC\n" +
                    "- Contactos auxiliares: 1NA + 1NC\n" +
                    "- Poder de corte: 4kW @ 400V\n" +
                    "- Serie: TeSys D";
                break;

            case "LC1D18BD":
                descripcionCorta = "Contactor 3P 18A AC3";
                descripcionLarga = "Contactor TeSys D, corriente nominal 18A en AC3, " +
                                  "bobina 24V DC";
                especificacionesTecnicas =
                    "- Corriente nominal: 18A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 24V DC\n" +
                    "- Contactos auxiliares: 1NA + 1NC\n" +
                    "- Poder de corte: 7.5kW @ 400V\n" +
                    "- Serie: TeSys D";
                break;

            // Contactores ABB
            case "AF09-30-10-13":
                descripcionCorta = "Contactor 3P 9A AC3";
                descripcionLarga = "Contactor AF, corriente nominal 9A en AC3, " +
                                  "bobina 100-250V AC/DC";
                especificacionesTecnicas =
                    "- Corriente nominal: 9A (AC3)\n" +
                    "- Polos principales: 3\n" +
                    "- Bobina: 100-250V AC/DC\n" +
                    "- Contactos auxiliares: 1NA\n" +
                    "- Poder de corte: 4kW @ 400V\n" +
                    "- Serie: AF";
                break;

            // Caso default
            default:
                descripcionCorta = "Código no encontrado en base de datos";
                descripcionLarga = string.Format(
                    "El código '{0}' no está registrado en el configurador. " +
                    "Consulte catálogo del fabricante.",
                    codigoArticulo
                );
                especificacionesTecnicas = "No disponible";
                break;
        }

        // ========================================
        // PASO 4: GENERAR DESIGNACIÓN EPLAN
        // ========================================

        string prefijoDesignacion;

        switch (tipoComponente)
        {
            case "Contactor":
                prefijoDesignacion = "K";
                break;
            case "Guardamotor":
                prefijoDesignacion = "Q";
                break;
            case "Relé térmico":
            case "Relé de sobrecarga":
                prefijoDesignacion = "F";
                break;
            case "Disyuntor motor":
                prefijoDesignacion = "Q";
                break;
            case "Interruptor automático caja moldeada":
                prefijoDesignacion = "Q";
                break;
            default:
                prefijoDesignacion = "?";
                break;
        }

        string designacionSugerida = prefijoDesignacion + "1";

        // ========================================
        // CONSTRUCCIÓN DEL REPORTE
        // ========================================

        string separador = new string('=', 50);

        string reporte = string.Format(
            "{0}\n" +
            "CONFIGURADOR DE COMPONENTES ELÉCTRICOS\n" +
            "{0}\n\n" +
            "CÓDIGO DE ARTÍCULO: {1}\n\n" +
            "IDENTIFICACIÓN:\n" +
            "- Fabricante: {2}\n" +
            "- Tipo: {3}\n" +
            "- Designación sugerida: {4}\n\n" +
            "DESCRIPCIÓN:\n" +
            "{5}\n\n" +
            "ESPECIFICACIONES TÉCNICAS:\n" +
            "{6}\n\n" +
            "{0}",
            separador,
            codigoArticulo,
            fabricante,
            tipoComponente,
            designacionSugerida,
            descripcionLarga,
            especificacionesTecnicas
        );

        // ========================================
        // MOSTRAR REPORTE
        // ========================================

        MessageBoxIcon icono = (fabricante == "Fabricante no identificado")
            ? MessageBoxIcon.Warning
            : MessageBoxIcon.Information;

        MessageBox.Show(reporte, "Configurador de Componentes", MessageBoxButtons.OK, icono);
    }
}
