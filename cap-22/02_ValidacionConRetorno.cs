using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

public class ValidacionConRetorno
{
    [Start]
    public void Function()
    {
        if (!HayProyectoAbierto())
        {
            MessageBox.Show(
                "Error: No hay ningun proyecto abierto.\n\n" +
                "Por favor, abre un proyecto antes de ejecutar este script.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        string nombreProyecto = ObtenerNombreProyecto();

        if (EsProyectoDemo(nombreProyecto))
        {
            MessageBox.Show(
                "Este es un proyecto de demostracion: " + nombreProyecto + "\n\n" +
                "Ejecutando en modo seguro (sin guardar cambios).",
                "Proyecto Demo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        else
        {
            DialogResult respuesta = MessageBox.Show(
                "Proyecto real: " + nombreProyecto + "\n\n" +
                "Desea continuar con el proceso?",
                "Confirmacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                EjecutarProceso(nombreProyecto);
            }
        }
    }

    private bool HayProyectoAbierto()
    {
        string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

        if (string.IsNullOrEmpty(nombreProyecto))
        {
            return false;
        }

        return true;
    }

    private string ObtenerNombreProyecto()
    {
        return PathMap.SubstitutePath("$(PROJECTNAME)");
    }

    private bool EsProyectoDemo(string nombreProyecto)
    {
        if (nombreProyecto.Contains("Demo") ||
            nombreProyecto.Contains("Test") ||
            nombreProyecto.Contains("Prueba"))
        {
            return true;
        }

        return false;
    }

    private void EjecutarProceso(string nombreProyecto)
    {
        new BaseException(
            "Iniciando proceso para proyecto: " + nombreProyecto,
            MessageLevel.Message
        ).FixMessage();

        try
        {
            ActionCallingContext accGen = new ActionCallingContext();
            accGen.AddParameter("TYPE", "CONNECTIONS");
            CommandLineInterpreter cli = new CommandLineInterpreter();
            bool generado = cli.Execute("generate", accGen);

            new BaseException(
                generado ? "Proyecto generado correctamente" : "Error al generar el proyecto",
                generado ? MessageLevel.Message : MessageLevel.Error
            ).FixMessage();

            MessageBox.Show(
                generado
                    ? "Proceso completado correctamente.\n\nProyecto generado: " + nombreProyecto
                    : "El proceso se completo pero hubo un error al generar.",
                generado ? "Exito" : "Advertencia",
                MessageBoxButtons.OK,
                generado ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );
        }
        catch (Exception ex)
        {
            new BaseException("Error: " + ex.Message, MessageLevel.Error).FixMessage();
        }
    }
}