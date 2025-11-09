using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Noto_borrador1
{
    public partial class Creditos : Form
    {
        public Creditos()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wPAram, int lParam);

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void Creditos_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        private void btn1Calculadora_Click(object sender, EventArgs e)
        {
            Calculadora principal = new Calculadora();
            principal.Show();
            this.Hide();
        }

        private void btn2ToDoList_Click(object sender, EventArgs e)
        {
            To_Do_List principal = new To_Do_List();
            principal.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Tabla_Periodica principal = new Tabla_Periodica();
            principal.Show();
            this.Hide();
        }

        private void btn4Totito_Click(object sender, EventArgs e)
        {
            Editor_De_Texto principal = new Editor_De_Texto();
            principal.Show();
            this.Hide();
        }

        private void btn5Word_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
