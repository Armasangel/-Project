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
    public partial class Calculadora : Form
    {
        public Calculadora()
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

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txt_R_TextChanged(object sender, EventArgs e)
        {

        }
        int N1i, N2i, N3i, C;
        string S, N1, N2;


        private void btn7_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "7";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "8";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "9";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "4";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "5";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "6";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "1";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "2";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "3";
            NF = NA + NN;
            lbl_R.Text = NF;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            string NA, NN, NF;
            NA = lbl_R.Text;
            NN = "0";
            NF = NA + NN;
            lbl_R.Text = NF;
        }



        private void btn_Suma_Click(object sender, EventArgs e)
        {
            if (C == 0)
            {
                N1 = lbl_R.Text;
                S = "+";
                lbl_R.Text = string.Empty;
                C++;
            }
            else
            {
                N2 = lbl_R.Text;
                N1i = Convert.ToInt32(N1);
                N2i = Convert.ToInt32(N2);

                if (S == "+")
                {
                    N3i = N1i + N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "+";
                }
                else if (S == "-")
                {
                    N3i = N1i - N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "+";
                }
                else if (S == "*")
                {
                    N3i = N1i * N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "+";
                }
                else if (S == "/")
                {
                    N3i = N1i / N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "+";
                }
            }
        }

        private void btn_Repito_Click(object sender, EventArgs e)
        {
            lbl_R.Text = string.Empty;
            N1 = string.Empty;
            N2 = string.Empty;
            S = string.Empty;
            N1i = 0;
            N2i = 0;
            C = 0;
        }


        private void btn_Igu_Click(object sender, EventArgs e)
        {
            if (C!=0)
            {
                N2 = lbl_R.Text;
                N1i = Convert.ToInt32(N1);
                N2i = Convert.ToInt32(N2);
                lbl_R.Text = string.Empty;
                C = 0;


                if (S == "+")
                {
                    N3i = N1i + N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = N1;
                    N1 = string.Empty;
                    S = string.Empty;
                }
                else if (S == "-")
                {
                    N3i = N1i - N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = N1;
                    N1 = string.Empty;
                    S = string.Empty;
                }
                else if (S == "*")
                {
                    N3i = N1i * N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = N1;
                    N1 = string.Empty;
                    S = string.Empty;
                }
                else if (S == "/")
                {
                    N3i = N1i / N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = N1;
                    N1 = string.Empty;
                    S = string.Empty;
                }
                else
                {
                    lbl_R.Text = "Syntax Error";
                }
            }
            
        }

        private void btn_Divi_Click(object sender, EventArgs e)
        {
            if (C == 0)
            {
                N1 = lbl_R.Text;
                S = "/";
                lbl_R.Text = string.Empty;
                C++;
            }
            else
            {

                N2 = lbl_R.Text;
                N1i = Convert.ToInt32(N1);
                N2i = Convert.ToInt32(N2);

                if (S == "+")
                {
                    N3i = N1i + N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "/";
                }
                else if (S == "-")
                {
                    N3i = N1i - N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "/";
                }
                else if (S == "*")
                {
                    N3i = N1i * N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "/";
                }
                else if (S == "/")
                {
                    N3i = N1i / N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "/";
                }
            }
        }

        private void btn_Multi_Click(object sender, EventArgs e)
        {
            if (C == 0)
            {
                N1 = lbl_R.Text;
                S = "*";
                lbl_R.Text = string.Empty;
                C++;
            }
            else
            {
                N2 = lbl_R.Text;
                N1i = Convert.ToInt32(N1);
                N2i = Convert.ToInt32(N2);

                if (S == "+")
                {
                    N3i = N1i + N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "*";
                }
                else if (S == "-")
                {
                    N3i = N1i - N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "*";
                }
                else if (S == "*")
                {
                    N3i = N1i * N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "*";
                }
                else if (S == "/")
                {
                    N3i = N1i / N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "*";
                }
            }
        }

        private void btn_Resta_Click(object sender, EventArgs e)
        {
            if (C == 0)
            {
                N1 = lbl_R.Text;
                S = "-";
                lbl_R.Text = string.Empty;
                C++;
            }
            else
            {
                N2 = lbl_R.Text;
                N1i = Convert.ToInt32(N1);
                N2i = Convert.ToInt32(N2);

                if (S == "+")
                {
                    N3i = N1i + N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "-";
                }
                else if (S == "-")
                {
                    N3i = N1i - N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "-";
                }
                else if (S == "*")
                {
                    N3i = N1i * N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "-";
                }
                else if (S == "/")
                {
                    N3i = N1i / N2i;
                    N1 = Convert.ToString(N3i);
                    lbl_R.Text = string.Empty;
                    S = "-";
                }
            }
        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel1_MouseDown_1(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btn1Calculadora_Click(object sender, EventArgs e)
        {
            Calculadora principal = new Calculadora();
            principal.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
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


        private void lbl_R_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Editor_De_Texto principal = new Editor_De_Texto();
            principal.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        private void Calculadora_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }
    }
}
