// ==================================================
// Capítulo 41: Verificar si Carpeta Existe
// Ejemplo 1: Verificación y creación simple de carpeta
// ==================================================
// Referencia: EPLAN-Scripting-4.0/12_FilesFolders/01_CheckFolder.cs
// Adaptado para propósitos educativos
//
// Este script demuestra cómo:
// - Verificar si una carpeta existe con Directory.Exists()
// - Crear una carpeta con Directory.CreateDirectory()
// - Integrar con rutas de EPLAN usando PathMap

using System;
using System.IO;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class VerificarCarpetaSimple
{
    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        // ==================================================
        // OPCIÓN 1: RUTA FIJA (para pruebas)
        // ==================================================

        // Ruta fija de carpeta
        string rutaFija = @"C:\temp\EPLANScripts\";

        VerificarYCrearCarpeta(rutaFija);

        // ==================================================
        // OPCIÓN 2: RUTA DINÁMICA (basada en proyecto EPLAN)
        // ==================================================

        // Obtener ruta del proyecto actual
        string rutaProyecto = PathMap.SubstitutePath("$(PROJECTPATH)");

        // Verificar que hay un proyecto abierto
        if (!string.IsNullOrEmpty(rutaProyecto) && rutaProyecto != "$(PROJECTPATH)")
        {
            // Crear subcarpeta "Exportaciones" en el proyecto
            string rutaExportaciones = Path.Combine(rutaProyecto, "Exportaciones");

            VerificarYCrearCarpeta(rutaExportaciones);
        }
        else
        {
            MessageBox.Show(
                "No hay proyecto abierto.\n\n" +
                "Solo se verificó la carpeta de prueba:\n" + rutaFija,
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    // ==================================================
    // MÉTODO PRINCIPAL: VERIFICAR Y CREAR CARPETA
    // ==================================================

    /// <summary>
    /// Verifica si una carpeta existe y la crea si no existe
    /// </summary>
    private void VerificarYCrearCarpeta(string ruta)
    {
        try
        {
            // ==================================================
            // VERIFICAR SI LA CARPETA EXISTE
            // ==================================================

            if (Directory.Exists(ruta))
            {
                // La carpeta ya existe
                RegistrarMensaje("Carpeta existente: " + ruta, MessageLevel.Message);

                MessageBox.Show(
                    "La carpeta ya existe:\n\n" + ruta,
                    "Carpeta Existente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                // ==================================================
                // CREAR LA CARPETA
                // ==================================================

                // Directory.CreateDirectory() crea la carpeta
                // y también crea carpetas padres si no existen
                DirectoryInfo info = Directory.CreateDirectory(ruta);

                RegistrarMensaje("Carpeta creada: " + info.FullName, MessageLevel.Message);

                MessageBox.Show(
                    "Carpeta creada exitosamente:\n\n" + info.FullName + "\n\n" +
                    "Fecha de creación: " + info.CreationTime.ToString(),
                    "Carpeta Creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            // Error: No tienes permisos para crear la carpeta
            string mensaje = "No tienes permisos para crear la carpeta:\n\n" +
                            ruta + "\n\n" +
                            "Error: " + ex.Message;

            RegistrarMensaje(mensaje, MessageLevel.Error);

            MessageBox.Show(
                mensaje,
                "Acceso Denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (PathTooLongException ex)
        {
            // Error: La ruta es demasiado larga (>260 caracteres)
            string mensaje = "La ruta es demasiado larga:\n\n" +
                            "Longitud: " + ruta.Length.ToString() + " caracteres\n" +
                            "Máximo: 260 caracteres\n\n" +
                            "Error: " + ex.Message;

            RegistrarMensaje(mensaje, MessageLevel.Error);

            MessageBox.Show(
                mensaje,
                "Ruta Demasiado Larga",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (DirectoryNotFoundException ex)
        {
            // Error: La ruta especificada no es válida
            string mensaje = "Ruta no válida:\n\n" + ruta + "\n\n" + "Error: " + ex.Message;

            RegistrarMensaje(mensaje, MessageLevel.Error);

            MessageBox.Show(
                mensaje,
                "Ruta No Válida",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (IOException ex)
        {
            // Error de entrada/salida (disco lleno, red no disponible, etc.)
            string mensaje = "Error de E/S al crear carpeta:\n\n" + ruta + "\n\n" + "Error: " + ex.Message;

            RegistrarMensaje(mensaje, MessageLevel.Error);

            MessageBox.Show(
                mensaje,
                "Error de E/S",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (Exception ex)
        {
            // Otros errores inesperados
            string mensaje = "Error inesperado:\n\n" + ex.Message;

            RegistrarMensaje(mensaje, MessageLevel.Error);

            MessageBox.Show(
                mensaje,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ==================================================
    // MÉTODO AUXILIAR: LOGGING
    // ==================================================

    /// <summary>
    /// Registra un mensaje en la ventana "Mensajes de sistema" de EPLAN
    /// </summary>
    private void RegistrarMensaje(string texto, MessageLevel nivel)
    {
        try
        {
            BaseException mensaje = new BaseException(texto, nivel);
            mensaje.FixMessage();
        }
        catch
        {
            // Si falla el logging, no interrumpir el flujo
        }
    }
}
