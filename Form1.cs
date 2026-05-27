using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Practica204
{
    /// <summary>
    /// NAHR 113450
    /// 16-05-2024
    /// Programa que permite agregar, eliminar y editar alumnos en un DataGridView, guardando los datos en un archivo de texto.
    /// </summary>
    public partial class Form1 : Form
    {
        List<Alumno> list = new List<Alumno>();
        string ruta = "alumnos.txt";
        public Form1()
        {
            InitializeComponent();
        }

        void CargarArchivo()
        {
            list.Clear();
            if (File.Exists(ruta))
            {
                string[] lineas = File.ReadAllLines(ruta);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    // Ignorar líneas mal formateadas
                    if (datos.Length < 2) continue;
                    if (!int.TryParse(datos[1], out int edad)) continue;
                    Alumno alumno = new Alumno
                    {
                        Nombre = datos[0],
                        Edad = edad
                    };
                    list.Add(alumno);
                }
            }
            dgvAlumnos.DataSource = null;
            dgvAlumnos.DataSource = list;
        }

        void GuardarArchivo()
        {
            List<string> lineas = new List<string>();
            foreach (Alumno alumno in list)
            {
                lineas.Add($"{alumno.Nombre},{alumno.Edad}");
            }
            File.WriteAllLines(ruta, lineas);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarArchivo();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Alumno a = new Alumno();
            a.Nombre = txtNombre.Text;
            if (!int.TryParse(txtEdad.Text, out int edadAgregar))
            {
                MessageBox.Show("Edad inválida. Introduzca un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return;
            }
            a.Edad = edadAgregar;
            list.Add(a);
            GuardarArchivo();
            CargarArchivo();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = dgvAlumnos.CurrentRow.Index;
            list.RemoveAt(indice);
            GuardarArchivo();
            CargarArchivo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int indice = dgvAlumnos.CurrentRow.Index;
            list[indice].Nombre = txtNombre.Text;
            if (!int.TryParse(txtEdad.Text, out int edadEditar))
            {
                MessageBox.Show("Edad inválida. Introduzca un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return;
            }
            list[indice].Edad = edadEditar;
            GuardarArchivo();
            CargarArchivo();
        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvAlumnos.CurrentRow.Cells[0].Value.ToString();
            txtEdad.Text = dgvAlumnos.CurrentRow.Cells[1].Value.ToString();
        }
    }
}
