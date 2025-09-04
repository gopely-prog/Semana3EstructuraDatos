using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JPSEMANA3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Lista lista = new Lista();
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lista.Buscar(int.Parse(txtNumero.Text)))
                {
                    MessageBox.Show("Su numero ya existe en la lista");
                }
                else
                {
                    lista.Insertar(int.Parse(txtNumero.Text));
                    lista.Listar(txtS);
                    txtNumero.Clear();
                    txtNumero.Focus();
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Completar corretamente el formulario");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
              if (lista.Buscar(int.Parse(txtNumero.Text))) 
                {

                    lista.Eliminar(int.Parse(txtNumero.Text));
                    lista.Listar(txtS);
                    txtNumero.Clear();
                    txtNumero.Focus();
                } 
                else
                {
                    MessageBox.Show("Su numero no existe en la lista o lista vacia");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Completar corretamente el formulario");
            }
            
        }
    }
}
