using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JPSEMANA3
{
    internal class Lista
    {
        private Nodo primero;
        private Nodo ultimo;
        public Lista()
        {
            primero = null;
            ultimo = null;
        }
        public void Insertar(int num)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = num;
            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
                primero.Siguiente = primero;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                nuevo.Siguiente = primero;
                ultimo = nuevo;
            }
        }
        public void Listar(ListBox Lista) 
        {
            Nodo actual = primero;
            Lista.Items.Clear();
            if (primero == null)
            {
                MessageBox.Show("La lista esta vacia");
                return;
            }
            do 
            {
                Lista.Items.Add(actual.Dato);
                actual = actual.Siguiente;
            }while (actual != primero);
        }
        public void Eliminar(int num) 
        {
            Nodo actual = primero;
            Nodo anterior = null;
            if (primero == null)
            {
                return;
            }
            do 
            {
                if (actual.Dato == num)
                {
                    if (primero==ultimo && actual==primero) 
                    {
                        primero=null;
                        ultimo = null;
                    }
                    else if (actual == primero)
                    {
                        primero = primero.Siguiente;
                        ultimo.Siguiente= primero;
                    }
                    else if (actual == ultimo)
                    {
                        ultimo = anterior;
                        ultimo.Siguiente = primero;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                    }
                    MessageBox.Show("Numero eliminado correctamente");
                    return;
                } 
                    anterior = actual;
                actual = actual.Siguiente;
            }while (actual != primero);
        }
        public bool Buscar(int num) 
        {
            Nodo actual=new Nodo();
            actual = primero;
            if (primero == null) return false;
            do 
            {
                if (actual.Dato == num) return true;
                actual=actual.Siguiente;
            }while (actual != primero);
            return false;
        }
    }
}
