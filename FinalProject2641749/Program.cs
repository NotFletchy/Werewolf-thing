
using System.Globalization;

partial class Program
{
    static void TypeWriterEffect(string msg)
    {
        foreach (char c in msg)
        {
            Console.Write(c);
            Thread.Sleep(24);
        }
        Console.WriteLine("");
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
        int num = 0;

        while (validInput == false)
        {
            TypeWriterEffect("Please input the number of players playing [4-10] : ");

            string? input = Console.ReadLine();

            bool success = int.TryParse(input, out num);

            if (success)
            {
                if (num < 4 || num > 10)
                {
                    TypeWriterEffect("Please select a number of players between 4 and 10");
                    RefreshTab();
                }
                else
                {
                    return num;
                }
            }
            else
            {
                TypeWriterEffect("Please input a NUMBER into the console");
                RefreshTab();
            }
        }

        return num;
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

    static string[] Setup(int numP, int ratNum)
    {
        bool validInput = false;

        string[] players = new string[numP];

        Console.WriteLine($"{players.Length} players");

        RefreshTab();

        for (int i = 0; i < players.Length; i++)
        {
            validInput = false;

            string? input = "";

            while (validInput == false)
            {
                TypeWriterEffect($"""
                Please insert a name for P{i + 1}
                Current names:
                """);

                for (int j = 0; j < i; j++)
                {
                    TypeWriterEffect($" {j + 1} - {players[j]}");
                }

                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    TypeWriterEffect("Please input a username");
                    RefreshTab();
                    continue;
                }

                bool duplicate = false;

                foreach (string p in players)
                {
                    if (input == p)
                    {
                        TypeWriterEffect("This name has already been used");
                        RefreshTab();
                        duplicate = true;
                        break;
                    }
                }

                if (!duplicate)
                {
                    validInput = true;
                }
            }

            players[i] = input;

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

    static void DayCycle(string[] players, bool[] PlayerStatus, int[] votes)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (PlayerStatus[i] == true)
            {
                TypeWriterEffect($"Skipping {players[i]}");
                continue;
            }

            RefreshTab();

            bool validInput = false;

            while (validInput == false)
            {
                TypeWriterEffect("VOTING PHASE");
                TypeWriterEffect($"{players[i]}, who do you suspect of being the rat?");
                TypeWriterEffect("\nCurrent names:");

                for (int j = 0; j < players.Length; j++)
                {
                    if (PlayerStatus[j] == false)
                    {
                        TypeWriterEffect($" {j + 1}. {players[j]}");
                    }
                    else
                    {
                        TypeWriterEffect($" {j + 1}. [JAILED]");
                    }
                }

                string? input = Console.ReadLine();

                for (int l = 0; l < players.Length; l++)
                {
                    if (players[l] == input &&
                        PlayerStatus[l] == false &&
                        players[i] != input)
                    {
                        votes[l] += 1;
                        validInput = true;
                        break;
                    }
                }

                if (validInput == false)
                {
                    TypeWriterEffect("Invalid choice. Please select an eligible player.");
                }
            }

            TypeWriterEffect("Your vote has been recorded.");
            RefreshTab();
        }
    }

    static void ResolveVotes(string[] players, bool[] PlayerStatus, int[] votes)
    {
        int highestVotes = 0;
        int playerToJail = -1;
        bool tie = false;

        TypeWriterEffect("\n========== VOTING RESULTS ==========");

        for (int i = 0; i < players.Length; i++)
        {
            if (PlayerStatus[i] == false)
            {
                TypeWriterEffect($"{players[i]}: {votes[i]} votes");

                if (votes[i] > highestVotes)
                {
                    highestVotes = votes[i];
                    playerToJail = i;
                    tie = false;
                }
                else if (votes[i] == highestVotes && highestVotes > 0)
                {
                    tie = true;
                }
            }
        }

        if (tie)
        {
            TypeWriterEffect("\nThe voting resulted in a tie!");
            TypeWriterEffect("Nobody gets jailed today.");
        }
        else if (playerToJail != -1)
        {
            PlayerStatus[playerToJail] = true;

            TypeWriterEffect($"\n{players[playerToJail]} has been jailed!");
        }

        RefreshTab();
    }

    static void NightCycle(string[] pNames, int ratNum, bool[] Jailed)
    {
        RefreshTab();

        bool valid = false;

        while (valid == false)
        {
            TypeWriterEffect("NIGHT PHASE");
            TypeWriterEffect($"{pNames[ratNum]}, who would you like to jail?");

            TypeWriterEffect("\nCurrent names:");

            for (int j = 0; j < pNames.Length; j++)
            {
                if (Jailed[j] == false && j != ratNum)
                {
                    TypeWriterEffect($" {j + 1}. {pNames[j]}");
                }
                else
                {
                    TypeWriterEffect($" {j + 1}. [UNAVAILABLE]");
                }
            }

            string? input = Console.ReadLine();

            for (int j = 0; j < pNames.Length; j++)
            {
                if (input == pNames[j] &&
                    Jailed[j] == false &&
                    j != ratNum)
                {
                    Jailed[j] = true;

                    TypeWriterEffect($"{pNames[j]} was sent to prison!");

                    valid = true;
                    break;
                }
            }

            if (valid == false)
            {
                TypeWriterEffect("Invalid choice. Please select an available player.");
            }
        }

        RefreshTab();
    }

    static bool EndGame(int ratNum, bool[] PlayerStatus, string[] players)
    {
        // Check if the Rat has been jailed
        if (PlayerStatus[ratNum] == true)
        {
            TypeWriterEffect("\n========== GAME OVER ==========");
            TypeWriterEffect("THE RAT HAS BEEN CAUGHT!");
            TypeWriterEffect("THE PLAYERS WIN!");

            RefreshTab();
            return true;
        }

        // Check if everyone else has been jailed
        bool allJailed = true;

        for (int i = 0; i < players.Length; i++)
        {
            if (i != ratNum && PlayerStatus[i] == false)
            {
                allJailed = false;
                break;
            }
        }

        if (allJailed)
        {
            TypeWriterEffect("\n========== GAME OVER ==========");
            TypeWriterEffect("THE RAT HAS JAILED EVERYONE!");
            TypeWriterEffect("THE RAT WINS!");

            RefreshTab();
            return true;
        }

        return false;
    }

    static void RefreshTab()
    {
        TypeWriterEffect("Press enter to continue");

        while (Console.ReadKey().Key != ConsoleKey.Enter) { }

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

        int[] votes = new int[numOfPlayers];

        // Main game loop
        while (EndGame(ratNum, StatusList, playerList) == false)
        {
            // NIGHT PHASE
            TypeWriterEffect("\n========== NIGHT PHASE ==========");

            NightCycle(playerList, ratNum, StatusList);

            if (EndGame(ratNum, StatusList, playerList))
            {
                break;
            }

            // Reset votes for the new day
            Array.Clear(votes, 0, votes.Length);

            // DAY PHASE
            TypeWriterEffect("\n========== DAY PHASE ==========");

            DayCycle(playerList, StatusList, votes);

            // Process voting results
            ResolveVotes(playerList, StatusList, votes);

            // Check if somebody has won
            if (EndGame(ratNum, StatusList, playerList))
            {
                break;
            }
        }
    }
}
