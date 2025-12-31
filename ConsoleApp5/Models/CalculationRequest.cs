namespace ConsoleApp5.Models
{
    public class CalculationRequest
    {
        public int Operand1 { get; set; }
        public int Operand2 { get; set; }

        public CalculationRequest(int operand1, int operand2)
        {
            Operand1 = operand1;
            Operand2 = operand2;
        }
    }
}
