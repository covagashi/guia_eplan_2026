using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

public class ExportacionSobrecargada
{
    [Start]
    public void Function()
    {
        MessageBox.Show(
            "Ejecutando Version 1: Exportar con valores por defecto",
            "Demo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        ExportarProyecto();

        MessageBox.Show(
            "Ejecutando Version 2: Exportar a ruta especifica",
            "Demo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        ExportarProyecto(@"C:\temp\miproyecto_v2.pdf");

        MessageBox.Show(
            "Ejecutando Version 3: Exportar con todas las opciones",
            "Demo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        ExportarProyecto(@"C:\temp\miproyecto_v3.pdf", true, true);
    }

    private void ExportarProyecto()
    {
        string rutaPorDefecto = @"C:\temp\export_default.pdf";
        ExportarProyecto(rutaPorDefecto);
    }

    private void ExportarProyecto(string ruta)
    {
        ExportarProyecto(ruta, false, false);
    }

    private void ExportarProyecto(string ruta, bool incluirReporte, bool mostrarMensaje)
    {
        try
        {
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");
            if (string.IsNullOrEmpty(nombreProyecto) || nombreProyecto.StartsWith("$("))
            {
                MessageBox.Show(
                    "Error: No hay proyecto abierto",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            new BaseException(
                "Iniciando exportacion a: " + ruta,
                MessageLevel.Message
            ).FixMessage();

            ActionCallingContext ctx = new ActionCallingContext();
            ctx.AddParameter("EXPORTFILE", ruta);
            ctx.AddParameter("TYPE", "PDFPROJECTSCHEME");

            CommandLineInterpreter cli = new CommandLineInterpreter();
            cli.Execute("export", ctx);

            new BaseException(
                "Exportacion completada: " + ruta,
                MessageLevel.Message
            ).FixMessage();

            if (mostrarMensaje)
            {
                MessageBox.Show(
                    "Proyecto exportado correctamente a:\n\n" + ruta,
                    "Exportacion completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (Exception ex)
        {
            new BaseException(
                "Error al exportar: " + ex.Message,
                MessageLevel.Error
            ).FixMessage();

            MessageBox.Show(
                "Error al exportar el proyecto.\n\n" +
                "Ver 'Mensajes de sistema' (F8) para detalles.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}