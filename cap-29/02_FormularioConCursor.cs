// ==================================================
// Capítulo 39: Cambiar Cursor Durante Operaciones
// Ejemplo 2: Formulario con cambio de cursor interactivo
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra un formulario con botones que:
// - Cambian el cursor durante operaciones
// - Deshabilitan controles mientras procesan
// - Combinan feedback visual múltiple
// - Manejan errores correctamente

using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class FormularioConCursor : Form
{
    // ==================================================
    // DECLARACIÓN DE CONTROLES
    // ==================================================

    private Label etiquetaTitulo;
    private Button botonOperacionRapida;
    private Button botonOperacionMedia;
    private Button botonOperacionLarga;
    private Button botonCerrar;
    private ProgressBar barraProgreso;
    private Label etiquetaEstado;

    // ==================================================
    // CONSTRUCTOR
    // ==================================================

    public FormularioConCursor()
    {
        InitializeComponent();
    }

    // ==================================================
    // REGIÓN DEL DISEÑADOR
    // ==================================================

    #region Código generado por el diseñador de Windows Forms

    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Crear instancias
        this.etiquetaTitulo = new System.Windows.Forms.Label();
        this.botonOperacionRapida = new System.Windows.Forms.Button();
        this.botonOperacionMedia = new System.Windows.Forms.Button();
        this.botonOperacionLarga = new System.Windows.Forms.Button();
        this.botonCerrar = new System.Windows.Forms.Button();
        this.barraProgreso = new System.Windows.Forms.ProgressBar();
        this.etiquetaEstado = new System.Windows.Forms.Label();

        this.SuspendLayout();

        // ==================================================
        // CONFIGURAR LABEL TÍTULO
        // ==================================================

        this.etiquetaTitulo.AutoSize = true;
        this.etiquetaTitulo.Location = new System.Drawing.Point(10, 10);
        this.etiquetaTitulo.Name = "etiquetaTitulo";
        this.etiquetaTitulo.Text = "Demostración de Cambio de Cursor";
        this.etiquetaTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

        // ==================================================
        // CONFIGURAR BOTÓN - OPERACIÓN RÁPIDA
        // ==================================================

        this.botonOperacionRapida.Location = new System.Drawing.Point(10, 45);
        this.botonOperacionRapida.Name = "botonOperacionRapida";
        this.botonOperacionRapida.Size = new System.Drawing.Size(280, 30);
        this.botonOperacionRapida.TabIndex = 0;
        this.botonOperacionRapida.Text = "Operación Rápida (1 seg - Sin cursor)";
        this.botonOperacionRapida.UseVisualStyleBackColor = true;
        this.botonOperacionRapida.Click += new System.EventHandler(this.BotonOperacionRapida_Click);

        // ==================================================
        // CONFIGURAR BOTÓN - OPERACIÓN MEDIA
        // ==================================================

        this.botonOperacionMedia.Location = new System.Drawing.Point(10, 80);
        this.botonOperacionMedia.Name = "botonOperacionMedia";
        this.botonOperacionMedia.Size = new System.Drawing.Size(280, 30);
        this.botonOperacionMedia.TabIndex = 1;
        this.botonOperacionMedia.Text = "Operación Media (3 seg - AppStarting)";
        this.botonOperacionMedia.UseVisualStyleBackColor = true;
        this.botonOperacionMedia.Click += new System.EventHandler(this.BotonOperacionMedia_Click);

        // ==================================================
        // CONFIGURAR BOTÓN - OPERACIÓN LARGA
        // ==================================================

        this.botonOperacionLarga.Location = new System.Drawing.Point(10, 115);
        this.botonOperacionLarga.Name = "botonOperacionLarga";
        this.botonOperacionLarga.Size = new System.Drawing.Size(280, 30);
        this.botonOperacionLarga.TabIndex = 2;
        this.botonOperacionLarga.Text = "Operación Larga (7 seg - WaitCursor)";
        this.botonOperacionLarga.UseVisualStyleBackColor = true;
        this.botonOperacionLarga.Click += new System.EventHandler(this.BotonOperacionLarga_Click);

        // ==================================================
        // CONFIGURAR PROGRESSBAR
        // ==================================================

        this.barraProgreso.Location = new System.Drawing.Point(10, 160);
        this.barraProgreso.Name = "barraProgreso";
        this.barraProgreso.Size = new System.Drawing.Size(280, 20);
        this.barraProgreso.TabIndex = 3;
        this.barraProgreso.Value = 0;
        this.barraProgreso.Maximum = 100;

        // ==================================================
        // CONFIGURAR LABEL ESTADO
        // ==================================================

        this.etiquetaEstado.AutoSize = true;
        this.etiquetaEstado.Location = new System.Drawing.Point(10, 190);
        this.etiquetaEstado.Name = "etiquetaEstado";
        this.etiquetaEstado.Text = "Estado: Esperando acción...";
        this.etiquetaEstado.ForeColor = System.Drawing.Color.Blue;

        // ==================================================
        // CONFIGURAR BOTÓN - CERRAR
        // ==================================================

        this.botonCerrar.Location = new System.Drawing.Point(100, 220);
        this.botonCerrar.Name = "botonCerrar";
        this.botonCerrar.Size = new System.Drawing.Size(100, 25);
        this.botonCerrar.TabIndex = 4;
        this.botonCerrar.Text = "Cerrar";
        this.botonCerrar.UseVisualStyleBackColor = true;
        this.botonCerrar.Click += new System.EventHandler(this.BotonCerrar_Click);

        // ==================================================
        // CONFIGURAR FORMULARIO
        // ==================================================

        this.ClientSize = new System.Drawing.Size(300, 260);
        this.Name = "FormularioConCursor";
        this.Text = "Cambio de Cursor en Formularios";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

        // ==================================================
        // AGREGAR CONTROLES AL FORMULARIO
        // ==================================================

        this.Controls.Add(this.etiquetaTitulo);
        this.Controls.Add(this.botonOperacionRapida);
        this.Controls.Add(this.botonOperacionMedia);
        this.Controls.Add(this.botonOperacionLarga);
        this.Controls.Add(this.barraProgreso);
        this.Controls.Add(this.etiquetaEstado);
        this.Controls.Add(this.botonCerrar);

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    // ==================================================
    // EVENTOS - BOTONES DE OPERACIONES
    // ==================================================

    /// <summary>
    /// Operación rápida: NO cambiar cursor (parpadeo molesto)
    /// </summary>
    private void BotonOperacionRapida_Click(object sender, System.EventArgs e)
    {
        try
        {
            // Deshabilitar botones
            DeshabilitarBotones();

            // Actualizar estado
            etiquetaEstado.Text = "Estado: Ejecutando operación rápida...";
            etiquetaEstado.ForeColor = Color.Green;

            // Resetear barra de progreso
            barraProgreso.Value = 0;

            // Refrescar UI
            Application.DoEvents();

            // ==================================================
            // OPERACIÓN RÁPIDA (1 segundo)
            // ==================================================
            // Para operaciones <2 segundos, NO cambiar el cursor
            // El parpadeo del cursor es más molesto que útil

            // Simular trabajo
            Thread.Sleep(1000);

            // Actualizar barra de progreso
            barraProgreso.Value = 100;

            // ==================================================
            // CONFIRMAR ÉXITO
            // ==================================================

            etiquetaEstado.Text = "Estado: Operación rápida completada";
            etiquetaEstado.ForeColor = Color.Blue;

            MessageBox.Show(
                "Operación rápida completada.\n\n" +
                "Nota: No se cambió el cursor porque la operación\n" +
                "fue demasiado rápida (<2 segundos).",
                "Completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
        finally
        {
            // Rehabilitar botones
            HabilitarBotones();

            // Resetear barra de progreso
            barraProgreso.Value = 0;
        }
    }

    /// <summary>
    /// Operación media: Usar AppStarting (flecha + reloj)
    /// </summary>
    private void BotonOperacionMedia_Click(object sender, System.EventArgs e)
    {
        // Guardar cursor original del formulario
        Cursor cursorOriginal = this.Cursor;

        try
        {
            // Deshabilitar botones
            DeshabilitarBotones();

            // ==================================================
            // CAMBIAR CURSOR A APPSTARTING
            // ==================================================
            // AppStarting = Flecha + reloj de arena pequeño
            // Indica operación media (1-5 segundos)
            // Usuario puede interactuar pero está ocupado

            this.Cursor = Cursors.AppStarting;

            // Actualizar estado
            etiquetaEstado.Text = "Estado: Ejecutando operación media (AppStarting)...";
            etiquetaEstado.ForeColor = Color.Orange;

            barraProgreso.Value = 0;
            Application.DoEvents();

            // ==================================================
            // OPERACIÓN MEDIA (3 segundos)
            // ==================================================

            // Simular trabajo con actualizaciones de progreso
            for (int i = 0; i <= 100; i = i + 10)
            {
                Thread.Sleep(300); // 300ms por paso = 3 segundos total
                barraProgreso.Value = i;
                Application.DoEvents();
            }

            // ==================================================
            // CONFIRMAR ÉXITO
            // ==================================================

            etiquetaEstado.Text = "Estado: Operación media completada";
            etiquetaEstado.ForeColor = Color.Blue;

            MessageBox.Show(
                "Operación media completada.\n\n" +
                "Se usó cursor AppStarting (flecha + reloj pequeño)\n" +
                "apropiado para operaciones de 1-5 segundos.",
                "Completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
        finally
        {
            // ==================================================
            // RESTAURAR CURSOR ORIGINAL (CRÍTICO)
            // ==================================================

            this.Cursor = cursorOriginal;

            // Rehabilitar botones
            HabilitarBotones();

            barraProgreso.Value = 0;
        }
    }

    /// <summary>
    /// Operación larga: Usar WaitCursor (solo reloj)
    /// </summary>
    private void BotonOperacionLarga_Click(object sender, System.EventArgs e)
    {
        // Guardar cursor original
        Cursor cursorOriginal = this.Cursor;

        try
        {
            // Deshabilitar botones
            DeshabilitarBotones();

            // ==================================================
            // CAMBIAR CURSOR A WAITCURSOR
            // ==================================================
            // WaitCursor = Solo reloj de arena
            // Indica operación larga (>5 segundos)
            // Usuario debe esperar, sistema ocupado

            this.Cursor = Cursors.WaitCursor;

            // Actualizar estado
            etiquetaEstado.Text = "Estado: Ejecutando operación larga (WaitCursor)...";
            etiquetaEstado.ForeColor = Color.Red;

            barraProgreso.Value = 0;
            Application.DoEvents();

            // ==================================================
            // OPERACIÓN LARGA (7 segundos)
            // ==================================================

            // Simular trabajo pesado con actualizaciones de progreso
            for (int i = 0; i <= 100; i = i + 10)
            {
                Thread.Sleep(700); // 700ms por paso = 7 segundos total
                barraProgreso.Value = i;
                Application.DoEvents();
            }

            // ==================================================
            // CONFIRMAR ÉXITO
            // ==================================================

            etiquetaEstado.Text = "Estado: Operación larga completada";
            etiquetaEstado.ForeColor = Color.Blue;

            MessageBox.Show(
                "Operación larga completada.\n\n" +
                "Se usó cursor WaitCursor (solo reloj de arena)\n" +
                "apropiado para operaciones >5 segundos.",
                "Completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
        finally
        {
            // ==================================================
            // RESTAURAR CURSOR ORIGINAL (CRÍTICO)
            // ==================================================

            this.Cursor = cursorOriginal;

            // Rehabilitar botones
            HabilitarBotones();

            barraProgreso.Value = 0;
        }
    }

    /// <summary>
    /// Cerrar el formulario
    /// </summary>
    private void BotonCerrar_Click(object sender, System.EventArgs e)
    {
        this.Close();
    }

    // ==================================================
    // MÉTODOS AUXILIARES
    // ==================================================

    /// <summary>
    /// Deshabilita todos los botones de operación
    /// </summary>
    private void DeshabilitarBotones()
    {
        botonOperacionRapida.Enabled = false;
        botonOperacionMedia.Enabled = false;
        botonOperacionLarga.Enabled = false;
        botonCerrar.Enabled = false;
    }

    /// <summary>
    /// Habilita todos los botones de operación
    /// </summary>
    private void HabilitarBotones()
    {
        botonOperacionRapida.Enabled = true;
        botonOperacionMedia.Enabled = true;
        botonOperacionLarga.Enabled = true;
        botonCerrar.Enabled = true;
    }

    /// <summary>
    /// Muestra un mensaje de error
    /// </summary>
    private void MostrarError(Exception ex)
    {
        etiquetaEstado.Text = "Estado: Error";
        etiquetaEstado.ForeColor = Color.Red;

        MessageBox.Show(
            "Error: " + ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }

    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        FormularioConCursor formulario = new FormularioConCursor();
        formulario.ShowDialog();
    }
}
