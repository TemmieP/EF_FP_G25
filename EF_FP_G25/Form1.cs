using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EF_FP_G25
{
    public partial class Form1 : Form
    {
        //Listas globales
        List<G25_clientes> G25_listclientes = new List<G25_clientes>();
        List<G25_productos> G25_listproductos = new List<G25_productos>();

        //Nombres / Rutas de archivos
        string G25_txtclient = "clientes.txt";
        string G25_txtprods = "productos.txt";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            G25_CargarArchiv(); // Carga datos al iniciar
        }

        //Método recursivo para validar longitud

        bool G25_validaLongitud(string G25_texto, int G25_objetivo)
        {
            //Cadena vacía, se verifica si el contador llego a 0    
            if (string.IsNullOrEmpty(G25_texto)) return G25_objetivo == 0;
            //Paso recursivo
            return G25_validaLongitud(G25_texto.Substring(1), G25_objetivo - 1);
        }
        //Método recursivo para validar números
        bool G25_esnumero(string G25_texto, int G25_indx = 0)
        {
            if (G25_indx == G25_texto.Length) return true; // Fin de cadena
            if (!char.IsDigit(G25_texto[G25_indx])) return false; //False si no es digito
            return G25_esnumero(G25_texto, G25_indx + 1); //Llamada recursiva
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void listaclientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void DGVListaClient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        //Boton para registrar cliente
        private void btnRegistClien_Click(object sender, EventArgs e)
        {

            string G25_nom = txtNombre.Text;
            string G25_apel = txtApell.Text;
            string G25_dni = txtDNI.Text;
            string G25_cel = txtNumero.Text;
            //Validar
            if (!G25_validaLongitud(G25_dni, 8) || !G25_esnumero(G25_dni))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos numéricos.", "Error de registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!G25_validaLongitud(G25_cel, 9) || !G25_esnumero(G25_cel))
            {
                MessageBox.Show("El número celular debe tener 9 dígitos numéricos.", "Error de registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Crear
            G25_clientes nuevoG25 = new G25_clientes
            {
                G25_nombre = G25_nom,
                G25_apellido = G25_apel,
                G25_DNI = G25_dni,
                G25_celular = G25_cel
            };

            //Guardar en la tabla y en archivo .txt
            G25_listclientes.Add(nuevoG25);

            G25_Guardartxt(G25_txtclient, $"{G25_nom}|{G25_apel}|{G25_dni}|{G25_cel}");
            G25_Actualizartabla();
            MessageBox.Show("El cliente ha sido registrado", "Registro exitoso");

            //Limpiar controles
            txtNombre.Clear(); txtApell.Clear();txtDNI.Clear();txtNumero.Clear();
        }

        //Boton para registrar producto
        private void btnRegistProd_Click(object sender, EventArgs e)
        {
            try
            {
                G25_productos G25_prods = new G25_productos
                {
                    G25_codigo = txtCodig.Text,
                    G25_categoria = txtCat.Text,
                    G25_nomb = txtNomProd.Text,
                    G25_precio = double.Parse(txtPrecio.Text)
                };
                //Guardado de txt y registro de productos
                G25_listproductos.Add(G25_prods);
                G25_Guardartxt(G25_txtprods, $"{G25_prods.G25_codigo}|{G25_prods.G25_categoria}|{G25_prods.G25_nomb}|{G25_prods.G25_precio}");

                G25_ActualizListProd();
                MessageBox.Show("El producto ha sido registrado", "Registro exitoso");

                txtCodig.Clear(); txtCat.Clear(); txtNomProd.Clear(); txtPrecio.Clear();
            }
            catch
            {
                MessageBox.Show("El precio debe ser un número válido", "Error de registro" , MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
         }
        //Botón para asignar producto comprado a cliente
        private void btnAsigna_Click(object sender, EventArgs e)
        {
            string G25_buscDNI = txtasigClient.Text;
            string G25_buscCod = txtasigProduc.Text;

            //Busqueda usando LINQ
            var G25_DNIencont = G25_listclientes.FirstOrDefault(c => c.G25_DNI == G25_buscDNI);
            var G25_Codenont = G25_listproductos.FirstOrDefault(p => p.G25_codigo == G25_buscCod);
            if (G25_DNIencont !=null && G25_Codenont != null)
            {
                // Suma al acumulador del cliente
                G25_DNIencont.G25_gastototal += G25_Codenont.G25_precio;

                // Texto a mostrar en el label 
                lblTotal.Text = $"Cliente: {G25_DNIencont.G25_nombre}\r\n" +
                $"Nuevo producto adquirido: {G25_Codenont.G25_nomb}\r\n" +
                $"Total gastado: S/. {G25_DNIencont.G25_gastototal:F2}";

                MessageBox.Show("Venta asignada con éxito", "Venta completada", MessageBoxButtons.OK);
            }
            else
            {
                MessageBox.Show("No se encontró el DNI o código del producto", "Error en el registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Archivos y GUI
        void G25_Actualizartabla()
        {
            DGVListaClient.Rows.Clear();
            foreach(var item in G25_listclientes)
            {
                DGVListaClient.Rows.Add(item.G25_nombre, item.G25_apellido, item.G25_DNI, item.G25_celular);
            }
        }
        void G25_ActualizListProd()
        {
            listaproductos.Items.Clear();
            foreach(var item in G25_listproductos)
            {
                listaproductos.Items.Add(item); // Usa el tostring de la clase producto
            }
        }
        void G25_Guardartxt(string G25_ruta, string G25_datos)
        {
            using (StreamWriter swr= new StreamWriter(G25_ruta, true)) // true para append
            {
                swr.WriteLine(G25_datos);
            }
        }
       void G25_CargarArchiv()
        {
            //Cargar info de clientes
            if (File.Exists(G25_txtclient))
            {
                foreach(string lin in File.ReadAllLines(G25_txtclient))
                {
                    string[] d = lin.Split('|');
                    if (d.Length >= 4)
                        G25_listclientes.Add(new G25_clientes { G25_nombre = d[0], G25_apellido = d[1], G25_DNI = d[2], G25_celular = d[3] });
                }
                G25_Actualizartabla();
            }

            //Cargar info de productos
            if (File.Exists(G25_txtprods))
            {
                foreach (string lin in File.ReadAllLines(G25_txtprods))
                {
                    string[] d = lin.Split('|');
                    if (d.Length >= 4)
                        G25_listproductos.Add(new G25_productos { G25_codigo = d[0], G25_categoria = d[1], G25_nomb = d[2], G25_precio = double.Parse(d[3]) });
                }
                    G25_ActualizListProd();
                
            }
        }
    }
}
