using Practica_3.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practica_3.Views
{
    public partial class frmAlumno : Form
    {
        Datos datos = new Datos();
        bool updating = false;
        int id = 0;
        public frmAlumno()
        {
            InitializeComponent();
        }

        public frmAlumno(int idAlumnos, int noctrl, String nombre, String Apaterno, 
                         String Amaterno, string grupo)
        {
            InitializeComponent();
            this.id = id;
            txtNoCtrl.Text = noctrl.ToString();
            txtNombre.Text = nombre;
            txtApat.Text = Apaterno;
            txtAmat.Text = Amaterno;
            txtGrupo.Text = grupo;
            updating = true;

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            bool resultado = datos.ejecutarComando(
            $"Insert into Alumnos (noctrl, nombre, Apaterno, Amaterno, grupo) " +
            $"values ('{txtNoCtrl.Text}','{txtNombre.Text}','{txtApat.Text}','{txtAmat.Text}', '{txtGrupo.Text}')");

            if (resultado)
            {
                MessageBox.Show("Alumno agregada correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al agregar el Alumno");
            }
        }


    }
}
