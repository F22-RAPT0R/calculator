using System;
// using System.IO.Pipelines;

namespace Calculator
{
    class Program
    {
        static float get_operand(string message="")
        {
            Console.WriteLine(message);
            do
            {
                string user_input = Console.ReadLine();
                if (float.TryParse(user_input, out float operator1))
                {
                    return operator1;
                }
                else
                {
                    Console.WriteLine("not a float, try again:");
                }
            }
            while (true);
        }

        static char get_operator(string message="enter operator")
        {
            char[] valid_chars = { '+', '-', '*', '/' };
            Console.WriteLine(message);
            do
            {
                string user_input = Console.ReadLine();
                if (user_input.Length==1 && Array.IndexOf(valid_chars, user_input[0]) >= 0)
                {
                    return user_input[0];
                }
                else
                {
                    Console.WriteLine("not a valid operator, try again");
                }
            }
            while (true);
        }

        static float calculate(float operand1, float operand2, char operator1)
        {
            switch (operator1)
            {
                case '+':
                    return operand1 + operand2;
                case '-':
                    return operand1 - operand2;
                case '*':
                    return operand1 * operand2;
                case '/':
                    if(operand2==0)
                    {
                        throw new DivideByZeroException("division by 0");
                    }
                    return operand1 / operand2;
                default:
                    throw new ArgumentException($"invalid operator: {operator1}");
            }
        }

        static char get_yes_no()
        {
            do
            {
                Console.Write("do you want to continue? (Y/N): ");
                string prompt = Console.ReadLine();
                if (prompt == "Y" || prompt == "N")
                {
                    return prompt[0];
                }
                Console.WriteLine("invalid prompt, try again");
            }
            while (true);
        }
        
        static void Main(string[] args)
        {
            char prompt;

            do
            {
                float operand1 = get_operand(message: "enter 1st operand:");
                char operator1 = get_operator();
                float operand2 = get_operand(message: "enter 2nd operand:");

                try
                {
                    float result = calculate(operand1, operand2, operator1);
                    Console.WriteLine($"{operand1} {operator1} {operand2} = {result}");
                }
                catch(DivideByZeroException e)
                {
                    Console.WriteLine(e);
                }

                prompt = get_yes_no();
            }
            while (prompt=='Y');
        }
    }
}