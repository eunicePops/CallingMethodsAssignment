
namespace CallingMethodsAssignment
{
    class program
    {
        static void Main(string[] args)
        {
            //Asking user to enter in an integer
            Console.WriteLine("Please enter in an integer - your lucky number.");
            int userInput = Convert.ToInt32(Console.ReadLine());

            //Creating an object of the class MathsOperations

            MathsOperations mathsOps = new MathsOperations();

            //Calling the methods in the class MathsOperations
            int multiplyResult = mathsOps.MultiplyBy3(userInput);
            //Displaying the result of Method 1
            Console.WriteLine("Your lucky number multiplied by 3 is: " + multiplyResult);

            //Calling Method 2
            int squareResult = mathsOps.Square(userInput);
            //Displaying the result of Method 2
            Console.WriteLine("The square of your lucky number is: " + squareResult);


            //Calling Method 3
            int addResult = mathsOps.Add10(userInput);
            //Displaying the result of Method 3
            Console.WriteLine("Your lucky number plus 10 is: " + addResult);
        }
    }
}