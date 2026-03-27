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
    public partial class frmAsistencia : Form
    {
        public frmAsistencia()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNoCtrl.Text == "" || cbGrupo.Text == "")
            {
                MessageBox.Show("Ingresa número de control y selecciona grupo");
                return;
            }

            Datos d = new Datos();

            string numero = txtNoCtrl.Text;
            string grupo = cbGrupo.Text;
            string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");

            string validarAlumno = $@"
                SELECT * FROM Alumnos 
                WHERE noctrl = '{numero}';";

            var alumno = d.ejecutar(validarAlumno);

            if (alumno.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("El alumno no existe");
                return;
            }

            string verificar = $@"
                SELECT * FROM Asistencias
                WHERE noctrl = '{numero}' 
                AND fecha = '{fecha}';";

            var ds = d.ejecutar(verificar);

            if (ds.Tables[0].Rows.Count > 0)
            {
                MessageBox.Show("Ese alumno ya tiene asistencia en esa fecha");
                return;
            }

            string query = $@"
                INSERT INTO Asistencias (fecha, noctrl, grupo, presente)
                VALUES ('{fecha}', '{numero}', 1, '{grupo}');";

            bool resultado = d.ejecutarComando(query);

            if (resultado)
            {
                MessageBox.Show("Asistencia registrada");

                cargarAsistencia();

                txtNoCtrl.Clear();
                txtNoCtrl.Focus();
            }
            else
            {
                MessageBox.Show("Error al registrar asistencia");
            }
        }

        private void cargarAsistencia()
        {
            try
            {
                if (cbGrupo.Text == "") return;

                Datos d = new Datos();

                string grupo = cbGrupo.Text;
                string fecha = dtpFecha.Value.ToString("yyyy-MM-dd");

                string query = $@"
                SELECT 
                    a.noctrl,
                    a.nombre,
                    a.Apaterno,
                    a.Amaterno,
                    a.grupo,
                    IFNULL(asist.presente, 0) AS presente
                FROM Alumnos a
                LEFT JOIN Asistencia asist 
                    ON a.noctrl = asist.noctrl
                    AND asist.fecha = '{fecha}'
                WHERE a.grupo = '{grupo}';";

                dgvAsistencia.DataSource = d.ejecutarConsulta(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cbGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargarAsistencia();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            cargarAsistencia();
        }
    }
}
