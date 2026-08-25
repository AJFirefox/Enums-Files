namespace Enums___Files
{
    internal class Program
    {
       public enum Months
        {
            January = 1,
            February,
            March,
            April,
            May,
            June,
            July,
            August,
            September,
            October,
            November,
            December
        }
        static void Main(string[] args)
        {
            // Create a variable to hold the month of your birthday
            int myBirthMonth = (int)Months.November;
            // Create a variable to hold the day of your birthday
            int myBirthDay = 26;
            // Create a variable to hold the year of your birthday
            int myBirthYear = 2008;

            // Create a string that uses string interpolation to display your birthday in the format "My birthday is on [month]/[day]/[year]."
            string myBirthDate = $"My birthday is on {myBirthMonth}/{myBirthDay}/{myBirthYear}.";


            // Create and write to myFile.txt
            File.WriteAllText(
                "myFile.txt",
                "This is the first line of my file.\n");

            // Read and display myFile.txt
            Console.WriteLine("Contents of myFile.txt after writing:");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // Append text to myFile.txt
            File.AppendAllText(
                "myFile.txt",
                "This is an appended line.\n");

            // Display the updated file
            Console.WriteLine("Contents of myFile.txt after appending:");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // Copy myFile.txt to newFile.txt.
            // If newFile.txt exists, replace it.
            File.Copy("myFile.txt", "newFile.txt", true);

            // Append birth date to newFile.txt
            File.AppendAllText("newFile.txt", myBirthDate + "\n");

            // Display the contents of newFile.txt
            Console.WriteLine("Contents of newFile.txt after appending birth date:");
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }
}
