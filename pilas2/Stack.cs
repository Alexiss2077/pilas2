using pilas2;
using System;

namespace pilas2
{
    public class MyStack<T>
    {
        private Node<T> tope;
        private int count;

        // inicializar una pila vacía
        public MyStack()
        {
            tope = null;
            count = 0;
        }

        // agregar un elemento al tope de la pila
        public void Push(T valor)
        {
            Node<T> nuevo = new Node<T>(valor);
            nuevo.Next = tope;
            tope = nuevo;
            count++;
        }

        // quitar el elemento del tope y devolver su valor
        public T Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
                
            T val = tope.Value;
            tope = tope.Next;
            count--;
            return val;
        }
        // verificar si la pila está vacía
        public bool IsEmpty() =>tope == null;

        // obtener el número de elementos en la pila
        public int Count => count;

        // ver el valor del elemento en el tope sin quitarlo
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            return tope.Value;
        }


        // vaciar la pila
        public void Clear()
        {
            tope = null;
            count = 0;
        }

        // verificar si un elemento está en la pila
        public bool Contains(T item)
        {
            Node<T> current = tope;
            while (current != null)
            {
                if (object.Equals(current.Value, item))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // devolver un array con los elementos de la pila (de tope a fondo)
        public T[] ToArray()
        {
            T[] array = new T[count];
            Node<T> actual = tope;
            int i = 0;
            while (actual != null)
            {
                array[i++] = actual.Value;
                actual = actual.Next;
            }
            return array;
        }
    }
}
