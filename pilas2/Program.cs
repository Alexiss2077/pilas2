using System;
using pilas2;

class Program
{
    static void Main()
    {
        var pila = new MyStack<int>();

        //Console.WriteLine("Push 10, 20, 30");
        pila.Push(10);
        pila.Push(20);
        pila.Push(30);

        Console.WriteLine("Count: " + pila.Count);               // 3
        Console.WriteLine("Peek: " + pila.Peek());               // 30
        Console.WriteLine("Contains 20? " + pila.Contains(20));  // True

        Console.WriteLine("Pop: " + pila.Pop());                 // 30
      //  Console.WriteLine("Pop: " + pila.Pop());                 // 20

        Console.WriteLine("ToArray (de tope a fondo):");

        Console.WriteLine(string.Join(", ", pila.ToArray()));

        pila.Clear();
        Console.WriteLine("IsEmpty después de Clear: " + pila.IsEmpty());
    }
}
