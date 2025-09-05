using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _3MLITDS_AlejandroAlvarez_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            //limpiar los controles despues de guardar

            tbNombre.Clear();
            tbApellido.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = tbNombre.Text;
            string Apellido = tbApellido.Text;
            string Estatura = tbEstatura.Text;
            string Telefono = tbTelefono.Text;
            string Edad = tbEdad.Text;

            //Obtener el genero seleccionado
            string Genero = "";
            if (rbHombre.Checked)
            {
                Genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                Genero = "Mujer";
            }
            if (!string.IsNullOrEmpty(tbApellido.Text)&& !string.IsNullOrEmpty(tbNombre.Text)&& !string.IsNullOrEmpty(tbEdad.Text)
                && !string.IsNullOrEmpty(tbEstatura.Text) && !string.IsNullOrEmpty(tbTelefono.Text))
               
            {
                //crear una cadena con los datos


                string datos = $"Nombre :{Nombre}\r\nApellidos:{Apellido}\r\nTelefono{Telefono} \r\nEstatura {Estatura} cm\r\nEdad: " +
                    $"{Edad}\r\nGenero: {Genero}  ";
                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string ruta = @"C:\Users\aleja\OneDrive\Documents\nomas.txt";
                bool archivoexiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoexiste)
                    {
                        writer.WriteLine();
;
                    }
                    writer.WriteLine(datos);

                }

                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

            else
            {
                MessageBox.Show("Ingrese valores a los texBox", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
