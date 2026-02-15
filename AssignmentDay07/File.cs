
namespace AssignmentDay07
{
    public class File : IReadable, IWritable {
        public void Read()
        {
            Console.WriteLine("Reading data from file...");
        }

        public void Write()
        {
            Console.WriteLine("Writing data to file...");
        }

        //How does C# overcome the limitation of single inheritance with interfaces?
        /*
         C# enforces Single Inheritance for classes (a class can only inherit from one parent class) to avoid complexity like the "Diamond Problem" (ambiguity when two parent classes define the same method).

However, C# allows a class to implement multiple interfaces.

Since interfaces only declare method signatures (contracts) without implementation details, there is no risk of conflicting logic.

This allows a class like File to inherit behavior contracts from multiple sources (being both "Readable" and "Writable") effectively simulating multiple inheritance of behavior.
         */
    }
}
