namespace Assessment_Movie_Theater2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] seats = new int[4, 4];
            int booked = 0;

            while (booked < 16)
            {
                Console.Write("Row (0-3): ");
                int r = int.Parse(Console.ReadLine());

                Console.Write("Col (0-3): ");
                int c = int.Parse(Console.ReadLine());

                if (r < 0 || r > 3 || c < 0 || c > 3)
                {
                    Console.WriteLine("Invalid");
                    continue;
                }

                if (seats[r, c] == 0)
                {
                    seats[r, c] = 1;
                    booked++;
                    Console.WriteLine("Booked");
                }
                else
                {
                    Console.WriteLine("Already booked");
                }
            }

           
        }
    }
}
