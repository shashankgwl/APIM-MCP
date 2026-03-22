using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Dataverse.Functions
{
    public class ArithmeticFunctions
    {
        private readonly ILogger _logger;

        public ArithmeticFunctions(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ArithmeticFunctions>();
        }

        [Function("AddTwoNumbers")]
        public async static Task<IActionResult> AddTwoNumbers(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("Adding two numbers");
            logger.LogInformation("C# HTTP trigger function processed a request.");
            // read numbers from POST body only
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var body = JsonSerializer.Deserialize<AddTwoNumbersRequest>(requestBody);
            var firstnumber = body?.FirstNumber.ToString();
            var secondnumber = body?.SecondNumber.ToString();
            var sum = double.Parse(firstnumber??"0") + double.Parse(secondnumber??"0");
            return new OkObjectResult(new { Sum = sum });
        }

        [Function("MultiplyTwoNumbers")]
        public async static Task<IActionResult> MultiplyTwoNumbers(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("Multiplying two numbers");
            logger.LogInformation("C# HTTP trigger function processed a request.");
            // read numbers from POST body only
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var body = JsonSerializer.Deserialize<MultiplyTwoNumbersRequest>(requestBody);
            var firstnumber = body?.FirstNumber.ToString();
            var secondnumber = body?.SecondNumber.ToString();
            var product = double.Parse(firstnumber??"0") * double.Parse(secondnumber??"0");
            return new OkObjectResult(new { Product = product });
        }

        [Function("DivideTwoNumbers")]
        public static async Task<IActionResult> DivideTwoNumbers(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("Dividing two numbers");
            logger.LogInformation("C# HTTP trigger function processed a request.");
            // read numbers from POST body only
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var body = JsonSerializer.Deserialize<DivideTwoNumbersRequest>(requestBody);
            var firstnumber = body?.FirstNumber.ToString();
            var secondnumber = body?.SecondNumber.ToString();
            if (secondnumber == "0")
            {
                logger.LogWarning("Attempted division by zero.");
                return new BadRequestObjectResult("Division by zero is not allowed. Please provide a non-zero second number.");
            }

            try
            {
                var quotient = double.Parse(firstnumber??"0") / double.Parse(secondnumber??"0");
                return new OkObjectResult(new { Quotient = quotient });
            }
            catch (FormatException ex )
            {
                    logger.LogError(ex, "Invalid input format for division.");
                    return new BadRequestObjectResult($"Error parsing input: {ex.Message}. Please ensure both numbers are valid.");
            }
            
        }

        [Function("FactorialOfNumber")]
        public static async Task<IActionResult> FactorialOfNumber(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("Calculating factorial");
            logger.LogInformation("C# HTTP trigger function processed a request.");
            // read number from POST body only
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var body = JsonSerializer.Deserialize<FactorialRequest>(requestBody);
            var number = body?.Number.ToString();
            if (int.TryParse(number, out int n) && n >= 0)
            {
                var factorial = CalculateFactorial(n);
                return new OkObjectResult(new { Factorial = factorial });
            }
            else
            {
                return new BadRequestObjectResult("Invalid input. Please provide a non-negative integer for factorial calculation.");
            }
        }

        private static int CalculateFactorial(int n)
        {
            if (n == 0) return 1;
            return n * CalculateFactorial(n - 1);
        }
    }

    internal class MultiplyTwoNumbersRequest
    {
        public double FirstNumber { get; set; }
        public double SecondNumber { get; set; }
    }

    internal class FactorialRequest
    {
        public int Number { get; set; }
    }

    internal class DivideTwoNumbersRequest
    {
        public double FirstNumber { get; set; }
        public double SecondNumber { get; set; }
    }

    internal class AddTwoNumbersRequest
    {
        public double FirstNumber { get; set; }
        public double SecondNumber { get; set; }
    }
}