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
    public partial class To_Do_List : Form
    {
        public To_Do_List()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wPAram, int lParam);

        private void To_Do_List_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'agenda2DataSet.agenda2' Puede moverla o quitarla según sea necesario.
            this.agenda2TableAdapter.Fill(this.agenda2DataSet.agenda2);
            // TODO: esta línea de código carga datos en la tabla 'agendaDataSet.agenda' Puede moverla o quitarla según sea necesario.
            // this.agendaTableAdapter.Fill(this.agendaDataSet.agenda);


        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn5Nuevo_Click(object sender, EventArgs e)
        {
            txt1Titulo.Text = "";
            txt2Descripcion.Text = "";
        }

        private void btn6Editar_Click(object sender, EventArgs e)
        {
            //this.agendaTableAdapter.Editar(txt1Titulo.Text, txt2Descripcion.Text,txt1Titulo.Text);
            //this.agendaTableAdapter.Fill(this.agendaDataSet.agenda);

            this.agenda2TableAdapter.Editar2(txt1Titulo.Text, txt2Descripcion.Text, txt1Titulo.Text);
            this.agenda2TableAdapter.Fill(this.agenda2DataSet.agenda2);

        }

        private void btn7Eliminar_Click(object sender, EventArgs e)
        {
            //this.agendaTableAdapter.Eliminar(txt1Titulo.Text);
            //this.agendaTableAdapter.Fill(this.agendaDataSet.agenda);

            this.agenda2TableAdapter.Borrar2(txt1Titulo.Text);
            this.agenda2TableAdapter.Fill(this.agenda2DataSet.agenda2);

        }

        private void btn8Guardar_Click(object sender, EventArgs e)
        {
            //this.agendaTableAdapter.Guardar(txt1Titulo.Text, txt2Descripcion.Text);
            //this.agendaTableAdapter.Fill(this.agendaDataSet.agenda);
            this.agenda2TableAdapter.Guardar2(txt1Titulo.Text, txt2Descripcion.Text);
            this.agenda2TableAdapter.Fill(this.agenda2DataSet.agenda2);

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

        private void btn3TablaPeriodica_Click(object sender, EventArgs e)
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

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
