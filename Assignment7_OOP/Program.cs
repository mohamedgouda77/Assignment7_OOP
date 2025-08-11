namespace Assignment7_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {


            bool continueOperation = true;


            do
            {
                Console.WriteLine("Enter The Type Of Operation You Want (+,-,*,/,%,Avg)");
                string? optype = Console.ReadLine().ToLower();

                if (optype != "+" && optype !="-" && optype != "*" && optype != "/" && optype != "%" && optype != "avg") //Incase The User Entered Invalid Operation
                {  
                    // I Will Make Limititation Of Entering Operation Type (3 Times)

                    
                    int endcounter = 3;
                   
                    while (endcounter > 0)
                    {
                        Console.WriteLine("Invalid Operation , Enter The Type Of Operation Again (You Only 3 Times)");
                        optype= Console.ReadLine().ToLower();

                        if (optype == "+" || optype == "-" || optype == "*" || optype == "/" || optype == "%" || optype == "avg")
                        {
                            break;
                        }

                        else
                        {
                           --endcounter; 
                        }

                       if (endcounter > 0)
                       {
                            Console.WriteLine($"Invalid, try again ({endcounter} attempts left)");
                       }
  
                    }

                    if (endcounter==0)
                    {
                        Console.WriteLine("Sorry, You Reached The Maximum Limit Of Entering The Operation Type,Try Again After One Minute");
                        break;
                    }

                }

               

                switch (optype)
                {
                    case "+":
                        Console.WriteLine("Enter Number 1:");
                        double.TryParse(Console.ReadLine(), out double num1);

                        Console.WriteLine("Enter Number 2:");
                        double.TryParse(Console.ReadLine(), out double num2);

                        double result = Maths.Add(num1, num2);
                        Console.WriteLine($"The Sum Is : {result}");
                    break;

                    case "-":
                        Console.WriteLine("Enter Number 1:");
                        double.TryParse(Console.ReadLine(), out  num1);

                        Console.WriteLine("Enter Number 2:");
                        double.TryParse(Console.ReadLine(), out num2);

                        result = Maths.Subtract(num1, num2);
                        Console.WriteLine($"The Substraction Is : {result}");
                    break;

                    case "*":
                        Console.WriteLine("Enter Number 1:");
                        double.TryParse(Console.ReadLine(), out num1);

                        Console.WriteLine("Enter Number 2:");
                        double.TryParse(Console.ReadLine(), out num2);

                        result = Maths.Muliply(num1, num2);
                        Console.WriteLine($"The Multiblication Is: {result}");
                    break;

                    case "/":

                        Console.WriteLine("Enter Number 1:");
                        double.TryParse(Console.ReadLine(), out  num1);

                        Console.WriteLine("Enter Number 2:");
                        double.TryParse(Console.ReadLine(), out  num2);

                        result = Maths.Divide(num1, num2);
                        Console.WriteLine($"The Division Is : {result}");
                    break;

                    case "%":
                        Console.WriteLine("Enter Number 1:");
                        double.TryParse(Console.ReadLine(), out  num1);

                        Console.WriteLine("Enter Number 2:");
                        double.TryParse(Console.ReadLine(), out  num2); 
                        result = Maths.Power(num1, num2);
                        Console.WriteLine($"The Modulus Is : {result}");
                    break;

                    case "avg":
                        Console.WriteLine("Enter Numbers With Space Between Every Number :");
                        string input = Console.ReadLine();
                        result = Maths.Average(input);
                        Console.WriteLine($"The Average is : {result}");
                    break;

                    default:
                       
                    break;
                }

                Console.WriteLine("Do You Want Another Operation? (Yes,No)");
                string? choice = Console.ReadLine().ToLower() /*Incase The User Enter Upper Chars*/;

                if (choice=="yes")
                {
                    continue;
                }
                else
                {
                    break;
                }

        }while (continueOperation);
      

            Maths.ShowOperationCount();


        }
    }
}
