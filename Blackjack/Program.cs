// Welcome message

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("~~~~    WELCOME TO BLACKJACK    ~~~~");
Console.ResetColor();
Console.WriteLine("\nPress any key to start gambling! ^^");
Console.ReadKey();
Console.Clear();

Random random = new Random();

// Ask if player knows how to play
bool validKnowledge = false;
string knowsGame = "";

do
{
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine("= = = = = = = = = = = = = = = = =");
    Console.WriteLine("    DO YOU KNOW HOW TO PLAY?     ");
    Console.WriteLine("= = = = = = = = = = = = = = = = =");
    Console.ResetColor();
    Console.Write("\nDo you know how to play Blackjack? (yes/no): ");
    knowsGame = Console.ReadLine().ToLower();

    switch (knowsGame)
    {
        case "yes":
        case "no":
            validKnowledge = true;
            break;
        default:
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\nPlease answer 'yes' or 'no'!\n");
            Console.ResetColor();
            break;
    }
} while (!validKnowledge);

// Show rules if player doesn't know
if (knowsGame == "no")
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("~~~~    HOW TO PLAY BLACKJACK    ~~~~");
    Console.ResetColor();
    Console.WriteLine("\n=== OBJECTIVE ===");
    Console.WriteLine("Get as close to 21 points as possible WITHOUT going over!");

    Console.WriteLine("\n=== CARD VALUES ===");
    Console.WriteLine("• Number cards (2-10): Worth their face value");
    Console.WriteLine("• Face cards (Jack, Queen, King): Worth 10 points");
    Console.WriteLine("• Ace: Worth 1 or 11 points (you choose!)");

    Console.WriteLine("\n=== HOW TO WIN ===");
    Console.WriteLine("• Get exactly 21 points = BLACKJACK! (Best score)");
    Console.WriteLine("• Get closer to 21 than your opponent");
    Console.WriteLine("• If you go over 21, you BUST and score 0!");

    Console.WriteLine("\n=== GAMEPLAY ===");
    Console.WriteLine("1. You'll receive 2 cards to start");
    Console.WriteLine("2. You can choose to draw more cards or stop");
    Console.WriteLine("3. Try to beat your opponent's score!");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\nGood luck! May the cards be in your favor! ^^");
    Console.ResetColor();
    Console.WriteLine("\nPress any key to start the game...");
    Console.ReadKey();
}

Console.Clear();

// Variables for final scores
int player1Score = 0;
int player2Score = 0;

// Game loop for 2 players
int player = 1;

do
{
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine($"~~ PLAYER {player}'s TURN >:) ~~\n");
    Console.ResetColor();

    int totalScore = 0;
    int cardCount = 0;
    bool busted = false;

    // Deal first two cards
    for (int i = 0; i < 2; i++)
    {
        cardCount++;
        int cardValue = random.Next(1, 14);

        // Determine card name and points
        string cardName = ""; //It's assigned as a "blank" so line 181 doesn't give an error :)
        int points = 0;

        switch (cardValue) //Card values
        {
            case 1: //Explanation of the Ace mechanics
                cardName = "Ace";
                bool validInput = false;
                do
                {
                    Console.Write("You got an Ace ^^! It can be worth 1 or 11. Which value do you want? (1/11): ");
                    string input = Console.ReadLine();

                    switch (input)
                    {
                        case "1":
                            points = 1;
                            validInput = true;
                            break;
                        case "11":
                            points = 11;
                            validInput = true;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("\n\nNot a valid value... Please enter 1 or 11!\n");
                            Console.ResetColor();
                            break;
                    }
                } while (!validInput);
                Console.WriteLine($"You chose: {points} points\n");
                break;
            case 2:
                cardName = "Two";
                points = 2;
                break;
            case 3:
                cardName = "Three";
                points = 3;
                break;
            case 4:
                cardName = "Four";
                points = 4;
                break;
            case 5:
                cardName = "Five";
                points = 5;
                break;
            case 6:
                cardName = "Six";
                points = 6;
                break;
            case 7:
                cardName = "Seven";
                points = 7;
                break;
            case 8:
                cardName = "Eight";
                points = 8;
                break;
            case 9:
                cardName = "Nine";
                points = 9;
                break;
            case 10:
                cardName = "Ten";
                points = 10;
                break;
            case 11:
                cardName = "Jack (J)";
                points = 10;
                break;
            case 12:
                cardName = "Queen (Q)";
                points = 10;
                break;
            case 13:
                cardName = "King (K)";
                points = 10;
                break;
        }
        Console.WriteLine("~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Card {cardCount}: {cardName} - Points: {points}");
        Console.ResetColor();
        totalScore += points;
        Console.WriteLine($"Total score so far: {totalScore}");
        Console.WriteLine("~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~\n");
    }

    // Check if Blackjack on first two cards
    if (totalScore == 21)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("~~~ BLACKJACK! ~~~");
        Console.ResetColor();

        switch (player)
        {
            case 1:
                player1Score = totalScore;
                break;
            case 2:
                player2Score = totalScore;
                break;
        }
    }
    else
    {
        // Ask if they want more cards
        bool wantCard = true;

        // Two Aces counted as 11 go over 21 (the player's score stays at 0)
        if (totalScore > 21)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("!!! BUSTED! You went over 21! !!!");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Player {player} - Final score: 0\n");
            Console.ResetColor();
            busted = true;
        }

        while (wantCard && totalScore < 21)
        {
            string response = "";
            bool validResponse = false;

            // Validate user input
            do
            {
                Console.Write("Do you want to draw another card? (yes/no): ");
                response = Console.ReadLine().ToLower();

                switch (response)
                {
                    case "yes":
                    case "no":
                        validResponse = true;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("\n\nI didn't understand you... Can you say that again? Yes or No?\n");
                        Console.ResetColor();
                        break;
                }
            } while (!validResponse);

            // Process response
            if (response == "yes")
            {
                cardCount++;
                int cardValue = random.Next(1, 14);

                // Determine card name and points
                string cardName = "";
                int points = 0;

                switch (cardValue)
                {
                    case 1:
                        cardName = "Ace";
                        bool validInput = false;
                        do
                        {
                            Console.Write("\nYou got an Ace ^^! It can be worth 1 or 11. Which value do you want? (1/11): ");
                            string input = Console.ReadLine();

                            switch (input)
                            {
                                case "1":
                                    points = 1;
                                    validInput = true;
                                    break;
                                case "11":
                                    points = 11;
                                    validInput = true;
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.DarkRed;
                                    Console.WriteLine("Not a valid value... Please enter 1 or 11!\n");
                                    Console.ResetColor();
                                    break;
                            }
                        } while (!validInput);
                        Console.WriteLine($"You chose: {points} points\n");
                        break;
                    case 2:
                        cardName = "Two";
                        points = 2;
                        break;
                    case 3:
                        cardName = "Three";
                        points = 3;
                        break;
                    case 4:
                        cardName = "Four";
                        points = 4;
                        break;
                    case 5:
                        cardName = "Five";
                        points = 5;
                        break;
                    case 6:
                        cardName = "Six";
                        points = 6;
                        break;
                    case 7:
                        cardName = "Seven";
                        points = 7;
                        break;
                    case 8:
                        cardName = "Eight";
                        points = 8;
                        break;
                    case 9:
                        cardName = "Nine";
                        points = 9;
                        break;
                    case 10:
                        cardName = "Ten";
                        points = 10;
                        break;
                    case 11:
                        cardName = "Jack (J)";
                        points = 10;
                        break;
                    case 12:
                        cardName = "Queen (Q)";
                        points = 10;
                        break;
                    case 13:
                        cardName = "King (K)";
                        points = 10;
                        break;
                }
                Console.WriteLine("\n~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Card {cardCount}: {cardName} - Points: {points}");
                Console.ResetColor();
                totalScore += points;
                Console.WriteLine($"Total score: {totalScore}");
                Console.WriteLine("~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~ ~\n");

                // Check if busted or Blackjack
                if (totalScore > 21)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("!!! BUSTED! You went over 21! !!!");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Player {player} - Final score: 0\n");
                    Console.ResetColor();
                    busted = true;

                    switch (player)
                    {
                        case 1:
                            player1Score = 0;
                            break;
                        case 2:
                            player2Score = 0;
                            break;
                    }
                    wantCard = false;
                }
                else if (totalScore == 21)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("~~~ BLACKJACK! ~~~");
                    Console.ResetColor();

                    switch (player)
                    {
                        case 1:
                            player1Score = totalScore;
                            break;
                        case 2:
                            player2Score = totalScore;
                            break;
                    }
                    wantCard = false;
                }
            }
            else //Answer is no
            {
                wantCard = false;
            }
        }

        // Show final score if not busted
        if (!busted && totalScore != 21)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nPlayer {player} - Final score: {totalScore}\n");
            Console.ResetColor();

            switch (player)
            {
                case 1:
                    player1Score = totalScore;
                    break;
                case 2:
                    player2Score = totalScore;
                    break;
            }
        }
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
    Console.Clear();

    player++;

} while (player <= 2);

// Show final results
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("~~~~     FINAL RESULTS      ~~~~");
Console.WriteLine("--------------------------------");
Console.ResetColor();
Console.WriteLine($"Player 1: {player1Score} points");
Console.WriteLine($"Player 2: {player2Score} points");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("--------------------------------");
Console.ResetColor();

// Determine winner
if (player1Score > player2Score)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("!!! PLAYER 1 WINS !!!");
    Console.ResetColor();
}
else if (player2Score > player1Score)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("!!! PLAYER 2 WINS !!!");
    Console.ResetColor();
}
else
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("!!! IT'S A TIE !!!");
    Console.ResetColor();
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
