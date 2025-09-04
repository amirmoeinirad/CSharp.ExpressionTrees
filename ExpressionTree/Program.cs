
// Amir Moeini Rad
// April 2025

// Main Concept: Expression Trees
// Expression trees represent code in a tree-like data structure,
// where each node is an expression, such as a method call or a binary operation (e.g., addition or multiplication).

// When do we need to use Expression Trees?
// 1. When building dynamic queries (e.g., LINQ to SQL, Entity Framework).
// 2. When creating dynamic code at runtime.

// 'Expression Tree' is a feature of dynamic languages.
// C# is a statically typed language, but it supports dynamic features like expression trees.

using System.Linq.Expressions;

namespace ExpressionTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Working with Expression Trees in C#.NET...");
            Console.WriteLine("------------------------------------------\n");


            // (1) Defining an expression tree
            // 'Expression<>' class: represents a strongly-typed lambda expression as a data structure in the form of an expression tree.
            // The syntax for the lambda expression is from the LINQ syntax.
            // 'Func' is a built-in delegate type that represents a function that takes parameters and returns a value.
            // Delegates are the basis for lambda expressions and expression trees in C#.
            Expression<Func<int, int, int>> add = (a, b) => a + b;


            // (2) Compile the expression tree (lambda expression) into executable code.
            // Expression Tree is like a blueprint of code. It's like text. To run it, we need to compile it into actual code.
            // The 'Compile' method converts the expression tree into a delegate that can be executed.
            var compiledAdd = add.Compile();


            // (3) Execute it.
            int result = compiledAdd(3, 4);


            Console.WriteLine("Result: {0}", result);


            Console.WriteLine("\nDone.");
        }
    }
}

