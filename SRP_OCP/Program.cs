namespace SRP_OCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("\n----- Shape Examples -----");

            Shape square = new Shape (new Square(5));
            Console.WriteLine($"Shape: {square.ShapeName}, Area: {square.Area()}");

            Shape rectangle = new Shape (new Rectangle(4, 6));
            Console.WriteLine($"Shape: {rectangle.ShapeName}, Area: {rectangle.Area()}");

            Shape triangular = new Shape (new Triangular(3, 7));
            Console.WriteLine($"Shape: {triangular.ShapeName}, Area: {triangular.Area()}");
                        
            Shape circle = new Shape (new Circle(4));
            Console.WriteLine($"Shape: {circle.ShapeName}, Area: {circle.Area()}");

        
        Console.WriteLine("\n----- Logger Examples -----");
            /*
            ILogger fileLogger = new FileLogger();
            fileLogger.Log("This is a log message to a file.");

            ILogger databaseLogger = new DatebaseLogger();
            databaseLogger.Log("This is a log message to a database.");
            */

            ILogger fileLogger = new FileLogger();
            ILogger databaseLogger = new DatebaseLogger();

            Logger fileLoggerClient = new Logger(fileLogger);
            Logger databaseLoggerClient = new Logger(databaseLogger);

            fileLoggerClient.Log("This is a log message to a file.");
            databaseLoggerClient.Log("This is a log message to a database.");

        Console.WriteLine("\n----- Payment Gateway Examples -----");
            PaymentGateway momoGateway = new PaymentGateway(new MoMoPayment());
            momoGateway.MakePayment(100.00m);

        }
    }
}
