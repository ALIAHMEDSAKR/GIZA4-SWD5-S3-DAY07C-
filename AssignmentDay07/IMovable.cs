
namespace AssignmentDay07
{

    //Why is it useful to use an interface reference to access implementing class methods ?
    /*
     Using an interface reference (IMovable vehicle) instead of the concrete class reference (Car vehicle) is a core principle of Polymorphism and Decoupling.

        Flexibility: It allows you to swap the underlying implementation without changing the code that uses it. You could later change new Car() to new Truck() (assuming Truck also implements IMovable), and the rest of your code wouldn't know the difference.

        Abstraction: It hides the specific details of the Car class. The code only cares that the object can move, not how it moves or what other specific features the car has.
     */

    public interface IMovable
    {
        void Move();
    }

    // Class implementing multiple interfaces
    {
        public void Read()
        {
            Console.WriteLine("Reading data from file...");
        }

        public void Write()
        {
            Console.WriteLine("Writing data to file...");
        }
    }
}
