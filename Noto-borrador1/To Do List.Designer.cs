
namespace Noto_borrador1
{
    partial class To_Do_List
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(To_Do_List));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn4Minimizar = new System.Windows.Forms.PictureBox();
            this.btn1Cerrar = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn4Totito = new System.Windows.Forms.Button();
            this.btn3TablaPeriodica = new System.Windows.Forms.Button();
            this.btn2ToDoList = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.btn1Calculadora = new System.Windows.Forms.Button();
            this.lbl1Titulo = new System.Windows.Forms.Label();
            this.lbl2Titulo = new System.Windows.Forms.Label();
            this.lbl3Descripcion = new System.Windows.Forms.Label();
            this.txt1Titulo = new System.Windows.Forms.TextBox();
            this.agenda2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.agenda2DataSet = new Noto_borrador1.agenda2DataSet();
            this.agendaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.agendaDataSet = new Noto_borrador1.AgendaDataSet();
            this.txt2Descripcion = new System.Windows.Forms.TextBox();
            this.btn5Nuevo = new System.Windows.Forms.Button();
            this.btn6Editar = new System.Windows.Forms.Button();
            this.btn7Eliminar = new System.Windows.Forms.Button();
            this.btn8Guardar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tituloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.agendaTableAdapter = new Noto_borrador1.AgendaDataSetTableAdapters.agendaTableAdapter();
            this.agenda2TableAdapter = new Noto_borrador1.agenda2DataSetTableAdapters.agenda2TableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn4Minimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn1Cerrar)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agenda2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agenda2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agendaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agendaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Chocolate;
            this.panel1.Controls.Add(this.btn4Minimizar);
            this.panel1.Controls.Add(this.btn1Cerrar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1060, 38);
            this.panel1.TabIndex = 37;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            // 
            // btn4Minimizar
            // 
            this.btn4Minimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn4Minimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4Minimizar.Image = global::Noto_borrador1.Properties.Resources.botonMinimizar_chocolate;
            this.btn4Minimizar.Location = new System.Drawing.Point(1001, 7);
            this.btn4Minimizar.Name = "btn4Minimizar";
            this.btn4Minimizar.Size = new System.Drawing.Size(25, 25);
            this.btn4Minimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn4Minimizar.TabIndex = 1;
            this.btn4Minimizar.TabStop = false;
            this.btn4Minimizar.Click += new System.EventHandler(this.btn4Minimizar_Click);
            // 
            // btn1Cerrar
            // 
            this.btn1Cerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn1Cerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1Cerrar.Image = global::Noto_borrador1.Properties.Resources.botonCerrar_chocolate;
            this.btn1Cerrar.Location = new System.Drawing.Point(1032, 7);
            this.btn1Cerrar.Name = "btn1Cerrar";
            this.btn1Cerrar.Size = new System.Drawing.Size(25, 25);
            this.btn1Cerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn1Cerrar.TabIndex = 2;
            this.btn1Cerrar.TabStop = false;
            this.btn1Cerrar.Click += new System.EventHandler(this.btn1Cerrar_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.panel7);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.btn4Totito);
            this.panel2.Controls.Add(this.btn3TablaPeriodica);
            this.panel2.Controls.Add(this.btn2ToDoList);
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.btn1Calculadora);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 38);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(220, 573);
            this.panel2.TabIndex = 38;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Chocolate;
            this.panel3.Location = new System.Drawing.Point(0, 321);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(8, 32);
            this.panel3.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Chocolate;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(3, 321);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(217, 32);
            this.button1.TabIndex = 5;
            this.button1.Text = "Totito";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Chocolate;
            this.panel7.Location = new System.Drawing.Point(0, 283);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(8, 32);
            this.panel7.TabIndex = 1;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Chocolate;
            this.panel6.Location = new System.Drawing.Point(0, 245);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(8, 32);
            this.panel6.TabIndex = 1;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Chocolate;
            this.panel5.Location = new System.Drawing.Point(0, 207);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(8, 32);
            this.panel5.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Chocolate;
            this.panel4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.panel4.Location = new System.Drawing.Point(0, 169);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(8, 32);
            this.panel4.TabIndex = 0;
            // 
            // btn4Totito
            // 
            this.btn4Totito.FlatAppearance.BorderSize = 0;
            this.btn4Totito.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Chocolate;
            this.btn4Totito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4Totito.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4Totito.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn4Totito.Location = new System.Drawing.Point(3, 283);
            this.btn4Totito.Name = "btn4Totito";
            this.btn4Totito.Size = new System.Drawing.Size(217, 32);
            this.btn4Totito.TabIndex = 4;
            this.btn4Totito.Text = "Word";
            this.btn4Totito.UseVisualStyleBackColor = true;
            this.btn4Totito.Click += new System.EventHandler(this.btn4Totito_Click);
            // 
            // btn3TablaPeriodica
            // 
            this.btn3TablaPeriodica.FlatAppearance.BorderSize = 0;
            this.btn3TablaPeriodica.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Chocolate;
            this.btn3TablaPeriodica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3TablaPeriodica.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3TablaPeriodica.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn3TablaPeriodica.Location = new System.Drawing.Point(0, 245);
            this.btn3TablaPeriodica.Name = "btn3TablaPeriodica";
            this.btn3TablaPeriodica.Size = new System.Drawing.Size(217, 32);
            this.btn3TablaPeriodica.TabIndex = 3;
            this.btn3TablaPeriodica.Text = "Tabla Periodica";
            this.btn3TablaPeriodica.UseVisualStyleBackColor = true;
            this.btn3TablaPeriodica.Click += new System.EventHandler(this.btn3TablaPeriodica_Click);
            // 
            // btn2ToDoList
            // 
            this.btn2ToDoList.FlatAppearance.BorderSize = 0;
            this.btn2ToDoList.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Chocolate;
            this.btn2ToDoList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2ToDoList.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2ToDoList.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn2ToDoList.Location = new System.Drawing.Point(3, 207);
            this.btn2ToDoList.Name = "btn2ToDoList";
            this.btn2ToDoList.Size = new System.Drawing.Size(217, 32);
            this.btn2ToDoList.TabIndex = 2;
            this.btn2ToDoList.Text = "Agenda";
            this.btn2ToDoList.UseVisualStyleBackColor = true;
            this.btn2ToDoList.Click += new System.EventHandler(this.btn2ToDoList_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::Noto_borrador1.Properties.Resources.Sutodi_Logo_v2_1_dark;
            this.pictureBox5.Location = new System.Drawing.Point(0, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(220, 107);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 1;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // btn1Calculadora
            // 
            this.btn1Calculadora.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1Calculadora.FlatAppearance.BorderSize = 0;
            this.btn1Calculadora.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Chocolate;
            this.btn1Calculadora.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Chocolate;
            this.btn1Calculadora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1Calculadora.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1Calculadora.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn1Calculadora.Location = new System.Drawing.Point(3, 169);
            this.btn1Calculadora.Name = "btn1Calculadora";
            this.btn1Calculadora.Size = new System.Drawing.Size(217, 32);
            this.btn1Calculadora.TabIndex = 0;
            this.btn1Calculadora.Text = "Calculadora";
            this.btn1Calculadora.UseVisualStyleBackColor = true;
            this.btn1Calculadora.Click += new System.EventHandler(this.btn1Calculadora_Click);
            // 
            // lbl1Titulo
            // 
            this.lbl1Titulo.AutoSize = true;
            this.lbl1Titulo.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1Titulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbl1Titulo.Location = new System.Drawing.Point(575, 72);
            this.lbl1Titulo.Name = "lbl1Titulo";
            this.lbl1Titulo.Size = new System.Drawing.Size(131, 32);
            this.lbl1Titulo.TabIndex = 39;
            this.lbl1Titulo.Text = "AGENDA";
            // 
            // lbl2Titulo
            // 
            this.lbl2Titulo.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2Titulo.ForeColor = System.Drawing.Color.White;
            this.lbl2Titulo.Location = new System.Drawing.Point(245, 114);
            this.lbl2Titulo.Name = "lbl2Titulo";
            this.lbl2Titulo.Size = new System.Drawing.Size(778, 23);
            this.lbl2Titulo.TabIndex = 40;
            this.lbl2Titulo.Text = "Titulo";
            // 
            // lbl3Descripcion
            // 
            this.lbl3Descripcion.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3Descripcion.ForeColor = System.Drawing.Color.White;
            this.lbl3Descripcion.Location = new System.Drawing.Point(245, 163);
            this.lbl3Descripcion.Name = "lbl3Descripcion";
            this.lbl3Descripcion.Size = new System.Drawing.Size(778, 23);
            this.lbl3Descripcion.TabIndex = 41;
            this.lbl3Descripcion.Text = "Descripción";
            // 
            // txt1Titulo
            // 
            this.txt1Titulo.BackColor = System.Drawing.Color.White;
            this.txt1Titulo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.agenda2BindingSource, "Titulo", true));
            this.txt1Titulo.Location = new System.Drawing.Point(248, 139);
            this.txt1Titulo.Name = "txt1Titulo";
            this.txt1Titulo.Size = new System.Drawing.Size(778, 20);
            this.txt1Titulo.TabIndex = 42;
            // 
            // agenda2BindingSource
            // 
            this.agenda2BindingSource.DataMember = "agenda2";
            this.agenda2BindingSource.DataSource = this.agenda2DataSet;
            // 
            // agenda2DataSet
            // 
            this.agenda2DataSet.DataSetName = "agenda2DataSet";
            this.agenda2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // agendaBindingSource
            // 
            this.agendaBindingSource.DataMember = "agenda";
            this.agendaBindingSource.DataSource = this.agendaDataSet;
            // 
            // agendaDataSet
            // 
            this.agendaDataSet.DataSetName = "AgendaDataSet";
            this.agendaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txt2Descripcion
            // 
            this.txt2Descripcion.BackColor = System.Drawing.Color.White;
            this.txt2Descripcion.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.agenda2BindingSource, "Descripcion", true));
            this.txt2Descripcion.Location = new System.Drawing.Point(249, 191);
            this.txt2Descripcion.Name = "txt2Descripcion";
            this.txt2Descripcion.Size = new System.Drawing.Size(778, 20);
            this.txt2Descripcion.TabIndex = 43;
            // 
            // btn5Nuevo
            // 
            this.btn5Nuevo.BackColor = System.Drawing.Color.Chocolate;
            this.btn5Nuevo.FlatAppearance.BorderSize = 0;
            this.btn5Nuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5Nuevo.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5Nuevo.ForeColor = System.Drawing.Color.White;
            this.btn5Nuevo.Location = new System.Drawing.Point(248, 228);
            this.btn5Nuevo.Name = "btn5Nuevo";
            this.btn5Nuevo.Size = new System.Drawing.Size(190, 39);
            this.btn5Nuevo.TabIndex = 44;
            this.btn5Nuevo.Text = "Nuevo";
            this.btn5Nuevo.UseVisualStyleBackColor = false;
            this.btn5Nuevo.Click += new System.EventHandler(this.btn5Nuevo_Click);
            // 
            // btn6Editar
            // 
            this.btn6Editar.BackColor = System.Drawing.Color.Chocolate;
            this.btn6Editar.FlatAppearance.BorderSize = 0;
            this.btn6Editar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6Editar.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6Editar.ForeColor = System.Drawing.Color.White;
            this.btn6Editar.Location = new System.Drawing.Point(444, 228);
            this.btn6Editar.Name = "btn6Editar";
            this.btn6Editar.Size = new System.Drawing.Size(190, 39);
            this.btn6Editar.TabIndex = 45;
            this.btn6Editar.Text = "Editar";
            this.btn6Editar.UseVisualStyleBackColor = false;
            this.btn6Editar.Click += new System.EventHandler(this.btn6Editar_Click);
            // 
            // btn7Eliminar
            // 
            this.btn7Eliminar.BackColor = System.Drawing.Color.Chocolate;
            this.btn7Eliminar.FlatAppearance.BorderSize = 0;
            this.btn7Eliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7Eliminar.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7Eliminar.ForeColor = System.Drawing.Color.White;
            this.btn7Eliminar.Location = new System.Drawing.Point(640, 228);
            this.btn7Eliminar.Name = "btn7Eliminar";
            this.btn7Eliminar.Size = new System.Drawing.Size(190, 39);
            this.btn7Eliminar.TabIndex = 46;
            this.btn7Eliminar.Text = "Eliminar";
            this.btn7Eliminar.UseVisualStyleBackColor = false;
            this.btn7Eliminar.Click += new System.EventHandler(this.btn7Eliminar_Click);
            // 
            // btn8Guardar
            // 
            this.btn8Guardar.BackColor = System.Drawing.Color.Chocolate;
            this.btn8Guardar.FlatAppearance.BorderSize = 0;
            this.btn8Guardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8Guardar.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8Guardar.ForeColor = System.Drawing.Color.White;
            this.btn8Guardar.Location = new System.Drawing.Point(836, 228);
            this.btn8Guardar.Name = "btn8Guardar";
            this.btn8Guardar.Size = new System.Drawing.Size(190, 39);
            this.btn8Guardar.TabIndex = 47;
            this.btn8Guardar.Text = "Guardar";
            this.btn8Guardar.UseVisualStyleBackColor = false;
            this.btn8Guardar.Click += new System.EventHandler(this.btn8Guardar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Chocolate;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 25;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tituloDataGridViewTextBoxColumn,
            this.Descripcion});
            this.dataGridView1.DataSource = this.agenda2BindingSource;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.Chocolate;
            this.dataGridView1.Location = new System.Drawing.Point(248, 273);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Chocolate;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightSalmon;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(779, 326);
            this.dataGridView1.TabIndex = 48;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // tituloDataGridViewTextBoxColumn
            // 
            this.tituloDataGridViewTextBoxColumn.DataPropertyName = "Titulo";
            this.tituloDataGridViewTextBoxColumn.HeaderText = "Titulo";
            this.tituloDataGridViewTextBoxColumn.Name = "tituloDataGridViewTextBoxColumn";
            // 
            // Descripcion
            // 
            this.Descripcion.DataPropertyName = "Descripcion";
            this.Descripcion.HeaderText = "Descripcion";
            this.Descripcion.Name = "Descripcion";
            // 
            // agendaTableAdapter
            // 
            this.agendaTableAdapter.ClearBeforeFill = true;
            // 
            // agenda2TableAdapter
            // 
            this.agenda2TableAdapter.ClearBeforeFill = true;
            // 
            // To_Do_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.ClientSize = new System.Drawing.Size(1060, 611);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn8Guardar);
            this.Controls.Add(this.btn7Eliminar);
            this.Controls.Add(this.btn6Editar);
            this.Controls.Add(this.btn5Nuevo);
            this.Controls.Add(this.txt2Descripcion);
            this.Controls.Add(this.txt1Titulo);
            this.Controls.Add(this.lbl3Descripcion);
            this.Controls.Add(this.lbl2Titulo);
            this.Controls.Add(this.lbl1Titulo);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "To_Do_List";
            this.Text = "SUTODI";
            this.Load += new System.EventHandler(this.To_Do_List_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btn4Minimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn1Cerrar)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agenda2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agenda2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agendaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agendaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox btn4Minimizar;
        private System.Windows.Forms.PictureBox btn1Cerrar;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn4Totito;
        private System.Windows.Forms.Button btn3TablaPeriodica;
        private System.Windows.Forms.Button btn2ToDoList;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btn1Calculadora;
        private System.Windows.Forms.Label lbl1Titulo;
        private System.Windows.Forms.Label lbl2Titulo;
        private System.Windows.Forms.Label lbl3Descripcion;
        private System.Windows.Forms.TextBox txt1Titulo;
        private System.Windows.Forms.TextBox txt2Descripcion;
        private System.Windows.Forms.Button btn5Nuevo;
        private System.Windows.Forms.Button btn6Editar;
        private System.Windows.Forms.Button btn7Eliminar;
        private System.Windows.Forms.Button btn8Guardar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private AgendaDataSet agendaDataSet;
        private System.Windows.Forms.BindingSource agendaBindingSource;
        private AgendaDataSetTableAdapters.agendaTableAdapter agendaTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn tituloDataGridViewTextBoxColumn;
        private agenda2DataSet agenda2DataSet;
        private System.Windows.Forms.BindingSource agenda2BindingSource;
        private agenda2DataSetTableAdapters.agenda2TableAdapter agenda2TableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripcion;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button1;
    }
}