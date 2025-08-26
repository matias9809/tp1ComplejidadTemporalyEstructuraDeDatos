using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp1complejidadMatiasLoiza
{
    public class ProfundidadDeArbolBinario
    {
        private ArbolBinario<int> arbol;

        public ProfundidadDeArbolBinario(ArbolBinario<int> arbol)
        {
            this.arbol = arbol;
        }

        public int sumaElementosProfundidad(int p)
        {
            return sumaEnNivel(arbol, 0, p);
        }

        private int sumaEnNivel(ArbolBinario<int> nodo, int nivelActual, int nivelObjetivo)
        {
            if (nodo == null)
                return 0;

            if (nivelActual == nivelObjetivo)
                return nodo.getDatoRaiz();

            int sumaIzquierda = sumaEnNivel(nodo.getHijoIzquierdo(), nivelActual + 1, nivelObjetivo);
            int sumaDerecha = sumaEnNivel(nodo.getHijoDerecho(), nivelActual + 1, nivelObjetivo);

            return sumaIzquierda + sumaDerecha;
        }
    }

    public class ArbolBinario<T>
    {
		
	
		private T dato;
        private ArbolBinario<T> hijoIzquierdo;
        private ArbolBinario<T> hijoDerecho;


        public ArbolBinario(T dato)
        {
            this.dato = dato;
        }

        public T getDatoRaiz()
        {
            return this.dato;
        }

        public ArbolBinario<T> getHijoIzquierdo()
        {
            return this.hijoIzquierdo;
        }

        public ArbolBinario<T> getHijoDerecho()
        {
            return this.hijoDerecho;
        }

        public void agregarHijoIzquierdo(ArbolBinario<T> hijo)
        {
            this.hijoIzquierdo = hijo;
        }

        public void agregarHijoDerecho(ArbolBinario<T> hijo)
        {
            this.hijoDerecho = hijo;
        }

        public void eliminarHijoIzquierdo()
        {
            this.hijoIzquierdo = null;
        }

        public void eliminarHijoDerecho()
        {
            this.hijoDerecho = null;
        }

        public bool esHoja()
        {
            return this.hijoIzquierdo == null && this.hijoDerecho == null;
        }

        public void inorden()
        {
        }

        public void preorden()
        {
        }

        public void postorden()
        {
        }

        public void recorridoPorNiveles()
        {
        }

        public int contarHojas()
        {
            return 0;
        }

        public void recorridoEntreNiveles(int n, int m)
        {
        }
    }
    public class Program
    {
        public static void Main()
        {
            // Crear árbol:
            //         10
            //        /  \
            //       5    20
            //      / \     \
            //     3   7     30

            ArbolBinario<int> raiz = new ArbolBinario<int>(10);
            ArbolBinario<int> nodo5 = new ArbolBinario<int>(5);
            ArbolBinario<int> nodo20 = new ArbolBinario<int>(20);
            ArbolBinario<int> nodo3 = new ArbolBinario<int>(3);
            ArbolBinario<int> nodo7 = new ArbolBinario<int>(7);
            ArbolBinario<int> nodo30 = new ArbolBinario<int>(30);

            raiz.agregarHijoIzquierdo(nodo5);
            raiz.agregarHijoDerecho(nodo20);
            nodo5.agregarHijoIzquierdo(nodo3);
            nodo5.agregarHijoDerecho(nodo7);
            nodo20.agregarHijoDerecho(nodo30);

            ProfundidadDeArbolBinario profundidad = new ProfundidadDeArbolBinario(raiz);

            Console.WriteLine("Suma en profundidad 0: " + profundidad.sumaElementosProfundidad(0)); // 10
            Console.WriteLine("Suma en profundidad 1: " + profundidad.sumaElementosProfundidad(1)); // 5 + 20 = 25
            Console.WriteLine("Suma en profundidad 2: " + profundidad.sumaElementosProfundidad(2)); // 3 + 7 + 30 = 40
        }
    }
}
