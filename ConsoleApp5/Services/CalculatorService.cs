using ConsoleApp5.Models;

namespace ConsoleApp5.Services
{
    public class CalculatorService
    {
        public int Add(CalculationRequest request)
        {
            return request.Operand1 + request.Operand2;
        }

        public int Subtract(CalculationRequest request)
        {
            return request.Operand1 - request.Operand2;
        }

        public int Multiply(CalculationRequest request)
        {
            return request.Operand1 * request.Operand2;
        }

        public double Divide(CalculationRequest request)
        {
            if (request.Operand2 == 0)
                throw new DivideByZeroException("0で割ることはできません。");

            return (double)request.Operand1 / request.Operand2;
        }
    }
}
