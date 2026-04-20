// ==================================================
// Capítulo 37: Windows Forms Template
// Ejemplo 1: Formulario simple básico
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra la estructura mínima de un formulario
// en EPLAN usando Windows Forms

using System.Drawing;
using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class FormularioSimple : Form
{
    // ==================================================
    // CONSTRUCTOR
    // ==================================================
    // El constructor SIEMPRE debe llamar a InitializeComponent()
    // NUNCA pongas código antes de esta llamada

    public FormularioSimple()
    {
        // Inicializar todos los componentes del formulario
        InitializeComponent();

        // Aquí puedes agregar lógica adicional si es necesario
        // Por ejemplo: cargar datos, configurar valores iniciales, etc.
    }

    // ==================================================
    // REGIÓN DEL DISEÑADOR DE WINDOWS FORMS
    // ==================================================
    // Esta región contiene código autogenerado (si usas Visual Studio Designer)
    // También puedes escribirlo a mano como en este ejemplo
    // Es buena práctica mantener esta región por convención

    #region Código generado por el diseñador de Windows Forms

    /// <summary>
    /// Variable para componentes que requieren disposición
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Libera los recursos usados por el formulario
    /// Este método se llama automáticamente cuando se cierra el formulario
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        // Si disposing es true, liberar recursos administrados
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        // Siempre llamar a Dispose de la clase base
        base.Dispose(disposing);
    }

    /// <summary>
    /// Método que configura todas las propiedades del formulario
    /// Este método se llama desde el constructor
    /// </summary>
    private void InitializeComponent()
    {
        // ==================================================
        // SUSPENDER LAYOUT
        // ==================================================
        // Suspender el cálculo de posiciones para evitar parpadeos
        this.SuspendLayout();

        // ==================================================
        // CONFIGURACIÓN DEL FORMULARIO
        // ==================================================

        // Tamaño del área cliente (sin bordes ni barra de título)
        // 400 píxeles de ancho x 300 píxeles de alto
        this.ClientSize = new System.Drawing.Size(400, 300);

        // Nombre interno del formulario (usado en debugging)
        this.Name = "FormularioSimple";

        // Posición inicial: centrado en la pantalla
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        // Título visible en la barra de título de la ventana
        this.Text = "Mi Primer Formulario";

        // ==================================================
        // REANUDAR LAYOUT
        // ==================================================
        // Reactivar el cálculo de posiciones y redibujar
        this.ResumeLayout(false);
    }

    #endregion

    // ==================================================
    // MÉTODO DE ENTRADA [Start]
    // ==================================================
    // Este es el método que EPLAN ejecuta cuando ejecutas el script
    // Debe estar marcado con el atributo [Start]

    [Start]
    public void Function()
    {
        // Crear una instancia del formulario
        // Esto llama al constructor, que a su vez llama a InitializeComponent()
        FormularioSimple formulario = new FormularioSimple();

        // Mostrar el formulario como ventana modal
        // Modal = bloquea la ventana padre hasta que se cierre
        // El usuario debe cerrar este formulario antes de volver a EPLAN
        formulario.ShowDialog();

        // Cuando el usuario cierra el formulario, la ejecución continúa aquí
        // En este caso, el script termina
    }
}

