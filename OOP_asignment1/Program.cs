namespace OOP_asignment1
{
    public class StudentGrads
    {
        public double[] grads = new double[5];

        public double this[int index]
        {
            get { return grads[index]; }
            set { grads[index] = value; }

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentGrads s = new StudentGrads();
            s[0] = 90;
            s[1] = 95;
            Console.WriteLine($"first student grade : {s[0]}");
            Console.WriteLine($"second student grade : {s[1]}");

        }
    }
}
