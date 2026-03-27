namespace Practica_3.Views
{
    partial class frmAlumno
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
            label1 = new Label();
            txtNombre = new TextBox();
            txtApat = new TextBox();
            txtAmat = new TextBox();
            txtNoCtrl = new TextBox();
            btnAgregar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtGrupo = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 46);
            label1.Name = "label1";
            label1.Size = new Size(78, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(57, 97);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 1;
            // 
            // txtApat
            // 
            txtApat.Location = new Point(242, 95);
            txtApat.Name = "txtApat";
            txtApat.Size = new Size(150, 31);
            txtApat.TabIndex = 2;
            // 
            // txtAmat
            // 
            txtAmat.Location = new Point(479, 97);
            txtAmat.Name = "txtAmat";
            txtAmat.Size = new Size(150, 31);
            txtAmat.TabIndex = 3;
            // 
            // txtNoCtrl
            // 
            txtNoCtrl.Location = new Point(61, 214);
            txtNoCtrl.Name = "txtNoCtrl";
            txtNoCtrl.Size = new Size(150, 31);
            txtNoCtrl.TabIndex = 4;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(517, 214);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 34);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(246, 46);
            label2.Name = "label2";
            label2.Size = new Size(143, 25);
            label2.TabIndex = 7;
            label2.Text = "Apellido Paterno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(479, 46);
            label3.Name = "label3";
            label3.Size = new Size(150, 25);
            label3.TabIndex = 8;
            label3.Text = "Apellido Materno";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 168);
            label4.Name = "label4";
            label4.Size = new Size(104, 25);
            label4.TabIndex = 9;
            label4.Text = "No. Control";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(274, 168);
            label5.Name = "label5";
            label5.Size = new Size(62, 25);
            label5.TabIndex = 10;
            label5.Text = "Grupo";
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(274, 214);
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(150, 31);
            txtGrupo.TabIndex = 11;
            // 
            // frmAlumno
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(711, 280);
            Controls.Add(txtGrupo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnAgregar);
            Controls.Add(txtNoCtrl);
            Controls.Add(txtAmat);
            Controls.Add(txtApat);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Name = "frmAlumno";
            Text = "frmAlumno";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private TextBox txtApat;
        private TextBox txtAmat;
        private TextBox txtNoCtrl;
        private Button btnAgregar;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtGrupo;
    }
}