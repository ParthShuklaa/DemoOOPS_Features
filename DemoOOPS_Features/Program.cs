// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Shape  circle = new Shape();
circle.Area(5); // Output: Calculating area of circle with radius: 5
Shape rectangle = new Shape();
rectangle.Area(4, 6); // Output: Area of Rectangle 24
rectangle.Area(5, 6);
Shape square = new Shape();
square.Area(4); // Output: Area of Square 16
Shape triangle = new Shape();
triangle.Area(5.0, 6.0); // Output: Area of Triangle 15.0




//What is OOPs ?
//Student  in school  has sevral fucntionality
//like 1. attendence 2. submit assignment 3. give exam 4. get result

//Student goes to University has different fucntionality 
//like 1. attendence 2. submit assignment 3. give exam 4.
//get result 5. pay fees 6. apply for leave


//Employee in company has different fucntionality
//daily meeting, work, submit report, get salary, apply for leave
//no more summer vacation, no more winter vacation, no more spring vacation, no more autumn vacation


// for Student fucntionality is different for school and university but some of the functionality is common like attendence, submit assignment, give exam, get result
//if we plan in terms of classes and object not in terms of functionality then we can say that Student is a class and school student and university student are two different objects of the same class Student.
//In OOPs we plan in terms of classes and objects not in terms of functionality

//OOPs is a programming paradigm that uses objects and classes to design and structure software.
//It focuses on the concepts of encapsulation, inheritance, polymorphism, and abstraction to create modular and reusable code.
//OOPs allows developers to model real-world entities as objects, making it easier to manage complexity and improve code maintainability.

//Why OOPs  is imp for developing enterprise applications?
//1. Modularity: OOPs allows developers to break down complex applications into smaller, manageable modules (classes and objects), making it easier to develop, test, and maintain code.
//2. Reusability: OOPs promotes code reusability through inheritance and polymorphism, allowing developers to create new classes based on existing ones, reducing redundancy and improving efficiency.
//3. Scalability: OOPs provides a structured approach to software development, making it easier to scale applications as they grow in size and complexity.
//4. Maintainability: OOPs encourages encapsulation, which helps to hide the internal implementation details of classes and objects, making it easier to maintain and update code without affecting other parts of the application.
//5. Flexibility: OOPs allows developers to create flexible and adaptable code by using polymorphism, which enables objects to take on multiple forms and behaviors based on their class hierarchy.
//6. Improved Collaboration: OOPs promotes a clear separation of concerns, allowing developers to work on different classes and objects independently, improving collaboration and productivity in team-based projects.




//What all features of C# supports for OOPs ?
//1. Encapsulation: C# supports encapsulation through the use of classes and access modifiers
//(public, private, protected, internal) to control the visibility and accessibility of class members
//(fields, properties, methods).
//ex car fucntionlity like start, stop, accelerate, brake, etc. all these functionality are encapsulated in a class called Car and we can control the access to these functionality using access modifiers.
//2. Inheritance: C# supports inheritance, allowing developers to create new classes (derived classes) based on existing classes (base classes).
//This promotes code reusability and establishes a natural hierarchical relationship between classes.
//3. Polymorphism: C# supports polymorphism, which allows objects of different classes to be treated as objects of a common base class.
//This is achieved through method overriding and method overloading, enabling developers to create flexible and adaptable code.
//ex Speak() method in base class and different implementation of Speak() method in derived class like Dog class and Cat class both have Speak() method but implementation is different for both classes.
//Speak() method in Dog class will print "Woof!" and Speak() method in Cat class will print "Meow!" but both classes are derived from the same base class called Animal and we can treat both Dog and Cat objects as Animal objects and call the Speak() method on them without worrying about their specific implementation.

//Area() method in base class and different implementation of Area() method in derived class like Circle class and Rectangle class both have Area() method but implementation is different for both classes.

//4. Abstraction: C# supports abstraction through the use of abstract classes and interfaces, allowing developers to define abstract methods and properties that must be implemented by derived classes.
//This helps to hide the implementation details and expose only the necessary functionality to the users of the class.

//Abstract class can have both abstract and non-abstract members, while an interface can only have abstract members.
//Abstract classes are used when there is a common base class that provides some implementation, while interfaces are used to define a contract that multiple classes can implement without sharing a common base class.

//Object persistance: C# supports object persistence through serialization, allowing developers to convert objects into a format that can be stored and later reconstructed.
//A pure object -oriented programming language is a programming language that strictly adheres to the principles of object-oriented programming (OOP) and does not support any procedural programming features.
//In a pure object-oriented programming language, everything is treated as an object, and all operations are performed through objects and their interactions.
//Examples of pure object-oriented programming languages include Smalltalk and Ruby.


//Method Overaloading steps : 
//Step 1: Define a class with a method that you want to overload.
//Step 2: Create multiple versions of the method with the same name but different parameters (different number of parameters, different types of parameters, or both).
//Step 3: Call the overloaded methods with different arguments to see how the compiler determines which version of the method to execute based on the provided parameters.
//Step 4: Ensure that the overloaded methods have different signatures (parameter lists) to avoid ambiguity and allow the compiler to correctly identify which method to cal


class Shape
{
    public void Area()
    {
        Console.WriteLine("Calculating area of shape...");

    }

    public void Area(int radius)
    {
        Console.WriteLine("Calculating area of circle with radius: " + radius);
    }
    public void Area(int length, int bredth)
    {
        Console.WriteLine(" Area of Rectangle" + length * bredth);

    }

    public void Area(double side)
    {
        Console.WriteLine(" Area of Square" + side * side);
    }

    public void Area(double length, double width)
    {
        Console.WriteLine(" Area of Triangle" + 0.5 * length * width);
    }


    //Steps for Method overiding :
    //Step 1: Define a base class with a virtual method that you want to override.
    ///Step 2: Create a derived class that inherits from the base class and override the virtual method using the override keyword.
    //Step 3: Create an instance of the derived class and call the overridden method to see how it provides a different implementation than the base class method.
    //Step 4: Ensure that the overridden method in the derived class has the same signature (method name and parameters) as the virtual method in the base class to allow for proper overriding and polymorphic behavior.

    class Speaker
    {
        public virtual void Speak()
            //virtual method in base class as it can be overridden in derived class
        {
            Console.WriteLine("The speaker is speaking...");
        }
    }

    class Dog : Speaker
    {
        public override void Speak()//overriding the Speak() method in derived class Dog

        {
            Console.WriteLine("Woof!");
        }
    }

    class Cat : Speaker
    {
        public override void Speak()//overriding the Speak() method in derived class Cat
        {
            Console.WriteLine("Meow!");
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Speaker speaker = new Speaker();
            speaker.Speak(); // Output: The speaker is speaking...
            Dog dog = new Dog();
            dog.Speak(); // Output: Woof!
            Cat cat = new Cat();
            cat.Speak(); // Output: Meow!
            // Polymorphism in action

            Speaker animalSpeaker = new Dog();
            //here AnimalSpeaker is a reference of type Speaker but it is pointing to an object of type Dog. This is possible because Dog is a derived class of Speaker and it inherits the Speak() method from the Speaker class.
            // here we are treating Dog object as Speaker object
            animalSpeaker.Speak(); // Output: Woof!
            animalSpeaker = new Cat();
            animalSpeaker.Speak(); // Output: Meow!
        }
    }

}