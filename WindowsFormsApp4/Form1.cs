using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";

            // Borra el texto de la segunda caja (Contraseña)
            textBox2.Clear();

            // Opcional: Envía el cursor de vuelta al primer campo para volver a escribir
            textBox1.Focus();
        }

        private void btnCambiarModo_Click(object sender, EventArgs e)
        {
            if (this.Text == "Login")
            {
                // ==========================================
                // PASAR A MODO OSCURO
                // ==========================================
                this.BackColor = Color.FromArgb(30, 30, 30);                // Fondo de la ventana oscuro
                groupBox1.BackColor = Color.FromArgb(45, 45, 45);            // Fondo del recuadro de datos oscuro
                groupBox1.ForeColor = Color.White;                          // Texto del recuadro blanco

                // Cambiar los textos de las etiquetas a blanco para que se lean
                label1.ForeColor = Color.White;                             // Texto "Usuario"
                usuario.ForeColor = Color.White;                             // Texto "Contraseña"
                contraseña.ForeColor = Color.LightBlue;                         // Texto de "Solo cracks"

                // Cambiar el texto del botón interruptor
                btnCambiarModo.Text = "Cambiar a Modo Claro";
                this.Text = "Login - Modo Oscuro";                          // Usamos el título como truco para saber el estado
            }
            else
            {
                // ==========================================
                // VOLVER A MODO CLARO (Estado original)
                // ==========================================
                this.BackColor = SystemColors.Control;                      // Fondo gris claro original
                groupBox1.BackColor = SystemColors.Control;
                groupBox1.ForeColor = Color.Black;                          // Texto negro

                label1.ForeColor = Color.Black;
                usuario.ForeColor = Color.Black;
                contraseña.ForeColor = Color.SteelBlue;                         // Color azul original del título

                btnCambiarModo.Text = "Cambiar a Modo Oscuro";
                this.Text = "Login";                                        // Restauramos el título original
            }
        }
    }
}
