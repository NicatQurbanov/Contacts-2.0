namespace Contacts_2._0
{
    public class Program
    {
        public static void Main(string[] args)
        {
            UserController userCtrl = new();
            User nijat = new("nijat", "qurbanov");
            userCtrl.Users.Add(nijat);
            ContactController currentContacts = new(nijat);

            string dirPath = "/Users/User/Desktop/ContactBook";
            Console.WriteLine(Directory.GetCurrentDirectory());
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
                Console.WriteLine("Directory has been created!");
            }
            else
                Console.WriteLine("Directory has already exists!");

            using StreamWriter sw = new(dirPath + "/text.txt", true);
            {
                sw.WriteLine(Console.ReadLine());
            }
        }
    }
}