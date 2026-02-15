namespace AssignmentDay07
{
    public class Car {
        public int Id { get; set; }
        public string? Brand { get; set; }
        public decimal Price { get; set; }

        public Car() // default constructor
        {
        }

        public Car(int id) // constructor with one parameter
        {
            Id = id;
        }

        public Car(int id, string brand) // constructor with two parameters
        {
            Id = id;
            Brand = brand;
        }

        public Car(int id, string brand, decimal price) // Full parameterized constructor
        {
            Id = id;
            Brand = brand;
            Price = price;
        }


        public static void DemonstrateConstructorOverloading()
        {
            // Using default constructor
            Car car1 = new Car();
            Console.WriteLine($"Car1 - Id: {car1.Id}, Brand: {car1.Brand}, Price: {car1.Price}");
            // Using constructor with one parameter
            Car car2 = new Car(1);
            Console.WriteLine($"Car2 - Id: {car2.Id}, Brand: {car2.Brand}, Price: {car2.Price}");
            // Using constructor with two parameters
            Car car3 = new Car(2, "Toyota");
            Console.WriteLine($"Car3 - Id: {car3.Id}, Brand: {car3.Brand}, Price: {car3.Price}");
            // Using full parameterized constructor
            Car car4 = new Car(3, "Honda", 25000m);
            Console.WriteLine($"Car4 - Id: {car4.Id}, Brand: {car4.Brand}, Price: {car4.Price}");
        }
    }
}
