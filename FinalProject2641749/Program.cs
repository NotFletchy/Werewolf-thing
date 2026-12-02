partial class Program
{
    static int PlayerCount()
    {
        bool validInput = false;
        int input = 0;

        while (validInput == false)
        {

            Console.Write("Please input the number of players playing [4-10] : ");
            input = int.Parse(Console.ReadLine());

            if (input < 4 || input > 10)
            {
                Console.WriteLine("Please select a number of players between 4 and 10");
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
                Console.WriteLine($"Please insert a name for P{i + 1}");
                Console.WriteLine("Current names:");

                //Show current assigned names
                for (int j = 0; j < players.Length; j++)
                {
                    Console.WriteLine($" {j + 1} - {players[j]}");
                }
                input = Console.ReadLine();

                //Check if this name has already been used
                foreach (string p in players)
                {
                    if (input == p) //If the player has entered an already used name
                    {
                        Console.WriteLine("\fThis name has already been used");
                        validInput = false;
                        RefreshTab();
                        break;
                    }
                    else if (input == "") // If they did not enter a name
                    {
                        Console.WriteLine("Please input a username");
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
                Console.WriteLine("You are the rat");
            }
            else
            {
                Console.WriteLine("You are a mafia member");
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
                    Console.WriteLine($"{pNames[i]}, who would you like to jail?");
                    Console.WriteLine("Current names:");
                   
                    //Show current assigned names
                    for (int j = 0; j < pNames.Length; j++)
                    {
                        Console.WriteLine($" {j + 1}. {pNames[j]} - jailed: {Jailed[j]}");
                    }

                    string input = Console.ReadLine();

                    for (int j = 0; j < pNames.Length; j++)
                    {
                        if (input == pNames[j] && Jailed[j] == false)
                        {
                            Jailed[j] = true;
                            Valid = true;

                            Console.WriteLine($"{pNames[j]} was sent to prison!");
                            
                            RefreshTab();
                            

                            break;
                        }
                    }
                    if (Valid == false)
                    {
                     
                        
                        Console.WriteLine("You need to choose someone who isn't in jail");
                    }
                    
                }
            }
            else 
            {
                Console.WriteLine($"{pNames[i]} slept soundly throughout the night.");
                RefreshTab();
            }
        }
        
    }


    static void RefreshTab()
    {
        Thread.Sleep(1000);
        Console.Clear();
    }



    static int ratAssigment(int numOfPlayers)
    {

        int ratNumber;

        ratNumber = new Random().Next(0, numOfPlayers - 1);
        return ratNumber;
    }

    static void Main()
    {
        int numOfPlayers = PlayerCount();
        int ratNum = ratAssigment(numOfPlayers);
        string[] playerList = Setup(numOfPlayers, ratNum);
        bool[] StatusList = PlayerStatus(numOfPlayers);

        NightCycle(playerList,ratNum, StatusList);
        


    }



}
