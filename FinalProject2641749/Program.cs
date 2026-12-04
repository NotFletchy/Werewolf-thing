partial class Program
{

    static void TypeWriterEffect(string msg)
    {
        foreach (char c in msg)
        {
            Console.Write(c);
            Thread.Sleep(24);
        }
        Console.WriteLine(""); //Separate messages that are being looped such as the players 
    }
    static void MainMenu()
    {
        string message = """
        =====================================
                ====================


                    M A F I A
        
                    Start [ENTER]
                    Quit  [Q]

                ====================
        =====================================

        """;       

        TypeWriterEffect(message);

        ConsoleKey input = Console.ReadKey().Key;

        if (input == ConsoleKey.Q)
        {
            Environment.Exit(0);
        } 
        else if (input == ConsoleKey.Enter)
        {
          Console.Clear();  
        }




    }




    static int PlayerCount()
    {
        bool validInput = false;
        int input = 0;

        while (validInput == false)
        {

            TypeWriterEffect("Please input the number of players playing [4-10] : ");
            input = int.Parse(Console.ReadLine());

            if (input < 4 || input > 10)
            {
                TypeWriterEffect("Please select a number of players between 4 and 10");
                RefreshTab();
            }
            else
            {
                return input;
            }

        }

        return input;



    }


    static bool[] PlayerStatus(int NumP)
    {
        bool[] statusList = new bool[NumP];

        for (int i = 0; i < NumP; i++)
        {
            statusList[i] = false;
        }



        return statusList;
    }





    static string[] Setup(int numP, int ratNum) //Gives each player a name and assigns a rat.
    {

        bool validInput = false;



        string[] players = new string[numP];

        Console.WriteLine($"{players.Length} players");





        RefreshTab();


        for (int i = 0; i < players.Length; i++)
        {
            validInput = false;
            
            string input = "";
            
            while (validInput == false)
            {
                TypeWriterEffect($"""                
                Please insert a name for P{i + 1}
                Current names:
                """);


                //Show current assigned names
                for (int j = 0; j < players.Length; j++)
                {
                    TypeWriterEffect($" {j + 1} - {players[j]}");
                }
                input = Console.ReadLine();

                //Check if this name has already been used
                foreach (string p in players)
                {
                    if (input == p) //If the player has entered an already used name
                    {
                        TypeWriterEffect("\fThis name has already been used");
                        validInput = false;
                        RefreshTab();
                        break;
                    }
                    else if (input == "") // If they did not enter a name
                    {
                        TypeWriterEffect("Please input a username");
                        validInput = false;
                        RefreshTab();
                        break;
                    }
                    else
                    {
                        validInput = true;
                    }

                }




            }

            players[i] = input; //Assign their name

            if (i == ratNum)
            {
                TypeWriterEffect("You are the rat, a mafia member who made a deal with the police to be free of all crimes by exposing your partners.");
            }
            else
            {
                TypeWriterEffect("You are a mafioso, a proud member of the familia. Find and vote out the rat.");
            }
            RefreshTab();
        }
        return players;
    }
    static void NightCycle(string[] pNames, int ratNum, bool[] Jailed)
    {
        for (int i = 0; i < pNames.Length; i++)
        {
            if (i == ratNum)
            {
                bool Valid = false;
                string ratName = pNames[i];
                while (Valid == false)
                {
                    TypeWriterEffect($"{pNames[i]}, who would you like to jail?");
                    TypeWriterEffect("\bCurrent names:");
                   
                    //Show current assigned names
                    for (int j = 0; j < pNames.Length; j++)
                    {
                        TypeWriterEffect($" {j + 1}. {pNames[j]} - jailed: {Jailed[j]}");
                    }

                    string input = Console.ReadLine();

                    for (int j = 0; j < pNames.Length; j++)
                    {
                        if (input == pNames[j] && Jailed[j] == false)
                        {
                            Jailed[j] = true;
                            Valid = true;

                            TypeWriterEffect($"{pNames[j]} was sent to prison!");
                            
                            RefreshTab();
                            

                            break;
                        }
                    }
                    if (Valid == false)
                    {   
                        TypeWriterEffect("You need to choose someone who isn't in jail");
                        RefreshTab();
                    }
                    
                }
            }
            else 
            {
                TypeWriterEffect($"{pNames[i]} slept soundly throughout the night.");
                RefreshTab();
            }
        }
        
    }


    static void RefreshTab()
    {
        TypeWriterEffect("Press enter to continue");
        while (Console.ReadKey().Key != ConsoleKey.Enter) {}
        Console.Clear();
    }



    static int RatAssignment(int numOfPlayers)
    {

        int ratNumber;

        ratNumber = new Random().Next(0, numOfPlayers);
        return ratNumber;
    }

    static void Main()
    {
        MainMenu();
        int numOfPlayers = PlayerCount();
        int ratNum = RatAssignment(numOfPlayers);
        string[] playerList = Setup(numOfPlayers, ratNum);
        bool[] StatusList = PlayerStatus(numOfPlayers);

        NightCycle(playerList,ratNum, StatusList);
        


    }



}
