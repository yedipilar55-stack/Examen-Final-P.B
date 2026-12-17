namespace Examen_Final_P.B
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            fileSystemWatcher1 = new FileSystemWatcher();
            lblEstudiante = new Label();
            lblTitulo = new Label();
            lblCodigo = new Label();
            lblFecha = new Label();
            lblDias = new Label();
            txtEstudiante = new TextBox();
            txtTitulo = new TextBox();
            txtCodigo = new TextBox();
            dtpFechaLimite = new DateTimePicker();
            nudDias = new NumericUpDown();
            label2 = new Label();
            dtpDevuelto = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 21);
            label1.Name = "label1";
            label1.Size = new Size(125, 15);
            label1.TabIndex = 0;
            label1.Text = "Biblioteca - Prestamos";
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(26, 53);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(58, 15);
            lblEstudiante.TabIndex = 1;
            lblEstudiante.Text = "Estuiante:";
            lblEstudiante.Click += lblEstudiante_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(26, 94);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(40, 15);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Titulo:";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(256, 53);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 3;
            lblCodigo.Text = "Codigo:";
            lblCodigo.Click += lblCodigo_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(256, 94);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            lblFecha.Click += lblFecha_Click;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(545, 94);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(32, 15);
            lblDias.TabIndex = 5;
            lblDias.Text = "Diaz:";
            lblDias.Click += lblDias_Click;
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(90, 50);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(100, 23);
            txtEstudiante.TabIndex = 6;
            txtEstudiante.TextChanged += textBox1_TextChanged;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(90, 86);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 7;
            txtTitulo.TextChanged += textBox2_TextChanged;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(325, 50);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 8;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // dtpFechaLimite
            // 
            dtpFechaLimite.Location = new Point(303, 88);
            dtpFechaLimite.Name = "dtpFechaLimite";
            dtpFechaLimite.Size = new Size(200, 23);
            dtpFechaLimite.TabIndex = 9;
            dtpFechaLimite.ValueChanged += dtpFechaLimite_ValueChanged;
            // 
            // nudDias
            // 
            nudDias.Location = new Point(594, 88);
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(120, 23);
            nudDias.TabIndex = 10;
            nudDias.ValueChanged += nudDias_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 171);
            label2.Name = "label2";
            label2.Size = new Size(135, 15);
            label2.TabIndex = 11;
            label2.Text = "Fecha limite: 04/12/2026";
            label2.Click += label2_Click;
            // 
            // dtpDevuelto
            // 
            dtpDevuelto.Location = new Point(105, 224);
            dtpDevuelto.Name = "dtpDevuelto";
            dtpDevuelto.Size = new Size(200, 23);
            dtpDevuelto.TabIndex = 12;
            dtpDevuelto.ValueChanged += dtpDevuelto_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 230);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 13;
            label3.Text = "Devuelto el:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(259, 171);
            label4.Name = "label4";
            label4.Size = new Size(180, 15);
            label4.TabIndex = 14;
            label4.Text = "Retraso: 4 dias Mora: RD% 100.00";
            label4.Click += label4_Click;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(40, 298);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(75, 23);
            btnPrestar.TabIndex = 15;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(211, 298);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(75, 23);
            btnDevolver.TabIndex = 16;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(403, 308);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpDevuelto);
            Controls.Add(label2);
            Controls.Add(nudDias);
            Controls.Add(dtpFechaLimite);
            Controls.Add(txtCodigo);
            Controls.Add(txtTitulo);
            Controls.Add(txtEstudiante);
            Controls.Add(lblDias);
            Controls.Add(lblFecha);
            Controls.Add(lblCodigo);
            Controls.Add(lblTitulo);
            Controls.Add(lblEstudiante);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Biblioteca";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private FileSystemWatcher fileSystemWatcher1;
        private Label lblTitulo;
        private Label lblEstudiante;
        private Label lblCodigo;
        private Label lblFecha;
        private Label lblDias;
        private TextBox txtEstudiante;
        private TextBox txtTitulo;
        private TextBox txtCodigo;
        private DateTimePicker dtpFechaLimite;
        private NumericUpDown nudDias;
        private Label label2;
        private DateTimePicker dtpDevuelto;
        private Label label3;
        private Button btnPrestar;
        private Label label4;
        private Button btnDevolver;
        private Button btnSalir;
    }
}
