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

namespace actividad_04_programacion_avanzada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Apellidos = tbApellido.Text;
            string Nombre = tbNombre.Text;
            string Telefono = tbTelefono.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Genero = "";
            if (rbFemenino.Checked)
            {
                Genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                Genero = "Masculino";
            }
            string datos = $"Nombre: {Nombre}\n\r Apellidos: {Apellidos}\n\r" +
                $"Telefono: {Telefono}\n\r Edad: {Edad}\n\r" +
                $"Estatura: {Estatura}\n\r Genero: {Genero}\n\r ";

            // 👉 Guardar en la carpeta Documentos del usuario
            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "OneDrive.txt"
            );

            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
                MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void tbNombre_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
