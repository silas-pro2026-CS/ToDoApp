namespace ToDo.App;

internal class MenuDialog
{
    public static void WelcomeMessage()
    {
        Console.WriteLine("Hej och välkommen till ToDo-Appen!");
        Console.WriteLine("");
    }

    public static void MainMenu()
    {
        bool running = true;


        do
        {
            Console.WriteLine("#### HUVUDMENY ####");
            Console.WriteLine("1, lägg till en uppgift");
            Console.WriteLine("2, lägg till en uppgift");
            Console.WriteLine("0, Avsluta applikationen");
            Console.WriteLine("");
            Console.Write("Välj ett alternativ: ");

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    AddTask();

                    break;
                case "2":
                    ViewTasks();

                    break;


                case "0":
                    running = false;

                    break;

                default:
                    ExitApplication();
                    break;

            }
            Console.Clear();

        } while (running);
    }

    public static void AddTask()
    {
        Console.Clear();
        Console.WriteLine("Ange uppgiftens titel:");
        string? title = Console.ReadLine();
        Console.WriteLine("Ange uppgiftens beskrivning:");
        string? description = Console.ReadLine();
        // Här kan du lägga till logik för att spara uppgiften
    }

    public static void ViewTasks()
    {
        Console.Clear();
        // Här kan du lägga till logik för att visa uppgifter
        Console.WriteLine("Här är dina uppgifter:");
        // Exempel på att visa uppgifter
        Console.WriteLine("1. Uppgift 1 - Beskrivning 1");
        Console.WriteLine("2. Uppgift 2 - Beskrivning 2");
    }

    public static void ExitApplication()
    {
        Console.WriteLine("Avslutar applikationen. Tack för att du använde ToDo-Appen!");
    }
}



