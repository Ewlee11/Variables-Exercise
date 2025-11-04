namespace VariablesExercise
{
    public class Program
    {
        static void Main(string[] args)
        {
            string myName = "Kris Robin";
            string YourTown = "Gravlander";
            decimal Age = 25m;
            int HP = 10;
            double MP = 5.5;
            double STR = 5.1;
            double VIT = 2.5;
            double INT = 4.1;
            bool isAlive = true;
            char yourIntials = 'K';
                
            Console.WriteLine($"\n  Important Information \nName: {myName}\nInitials: {yourIntials}\nAge: {Age}\nTown: {YourTown}");
            Console.WriteLine($"\n  Stats\nHealth: {HP}\nMana: {MP}\nStrength: {STR}\nVitality: {VIT}\nIntellegence: {INT}");
            Console.WriteLine($"\nIf still Alive: {isAlive}");
        }
    }
}
