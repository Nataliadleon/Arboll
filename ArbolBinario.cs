using System;

namespace Arboll
{
    internal class ArbolBinario
    {
        private Nodo raiz;

        public ArbolBinario()
        {
            raiz = null;
        }

        // Inserción
        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        private Nodo InsertarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarRecursivo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarRecursivo(nodo.Derecho, valor);

            return nodo;
        }

        // Búsqueda
        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return false;

            if (valor == nodo.Valor)
                return true;

            if (valor < nodo.Valor)
                return BuscarRecursivo(nodo.Izquierdo, valor);

            return BuscarRecursivo(nodo.Derecho, valor);
        }

        // Eliminación
        public void Eliminar(int valor)
        {
            raiz = EliminarRecursivo(raiz, valor);
        }

        private Nodo EliminarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return nodo;

            if (valor < nodo.Valor)
                nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, valor);
            else
            {
                // Nodo con un hijo o sin hijos
                if (nodo.Izquierdo == null)
                    return nodo.Derecho;
                if (nodo.Derecho == null)
                    return nodo.Izquierdo;

                // Nodo con dos hijos
                nodo.Valor = ValorMinimo(nodo.Derecho);
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, nodo.Valor);
            }
            return nodo;
        }

        private int ValorMinimo(Nodo nodo)
        {
            int minimo = nodo.Valor;
            while (nodo.Izquierdo != null)
            {
                minimo = nodo.Izquierdo.Valor;
                nodo = nodo.Izquierdo;
            }
            return minimo;
        }

        // Mostrar (Recorrido en orden)
        public void Mostrar()
        {
            Console.Write("Árbol (InOrden): ");
            MostrarInOrden(raiz);
            Console.WriteLine();
        }

        private void MostrarInOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                MostrarInOrden(nodo.Izquierdo);
                Console.Write(nodo.Valor + " ");
                MostrarInOrden(nodo.Derecho);
            }
        }
    }
}