using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Noto_borrador1
{
    
    public partial class Editor_De_Texto : Form
    {
        
        public Editor_De_Texto()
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

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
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

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        String Archivo2;

        private void Abrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpenFile = new OpenFileDialog();
            OpenFile.Filter = "Texto|*.txt";
            if (OpenFile.ShowDialog() == DialogResult.OK)
            {
                Archivo2 = OpenFile.FileName;
                using (StreamReader A = new StreamReader(Archivo2))
                {
                    richTextBox1.Text = A.ReadToEnd();
                }

            }
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog SaveFile = new SaveFileDialog();
            SaveFile.Filter = "Texto|*.txt";
            if (Archivo2 != null)
            {
                using (StreamWriter G = new StreamWriter(Archivo2))
                {
                    G.Write(richTextBox1.Text);
                }
            }
            else
            {
                if (SaveFile.ShowDialog() == DialogResult.OK)
                {
                    Archivo2 = SaveFile.FileName;
                    using (StreamWriter g = new StreamWriter(SaveFile.FileName))
                    {
                        g.Write(richTextBox1.Text);

                    }
                }


            }
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void Atras_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void Adelante_Click(object sender, EventArgs e)
        {
            richTextBox1.Redo();
        }

        private void Copiar_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void Cortar_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void Pegar_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void SeleccionarTodo_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void EliminarTodo_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

        }

        private void Color_Click(object sender, EventArgs e)
        {
            var cl = colorDialog1.ShowDialog();
            if (cl == DialogResult.OK)
            {
                richTextBox1.ForeColor = colorDialog1.Color;
            }
        }

        private void Formato_Click(object sender, EventArgs e)
        {
            var frmt = fontDialog1.ShowDialog();
            if (frmt == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
            }
        }

        private void ComboBox1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectedText != "")
            {
                richTextBox1.SelectionFont = new Font(richTextBox1.Font.SystemFontName, float.Parse
(ComboBox1.SelectedItem.ToString()), richTextBox1.Font.Style);
            }
        }

        private void Editor_De_Texto_Load(object sender, EventArgs e)
        {

        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            Archivo2 = null;
        }
    }
}
