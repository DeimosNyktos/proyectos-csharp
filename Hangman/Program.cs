// Hangman! ~ by Ness Verde Medina

// VARIABLE DECLARATION AND INITIALIZATION

// Welcome message
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("----    WELCOME TO HANGMAN GAME    ----");
Console.ResetColor();
Console.WriteLine("\nPress any key to start playing! ^^");
Console.ReadKey();
Console.Clear();

// Game variables
int nLives = 5; // Default, normal level
int nCorrect = 0;

// Bidimensional alphabet array (3 rows x 9 columns)
char[,] alphabet = new char[3, 9] {
    {'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I'},
    {'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R'},
    {'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', ' '}
};

// Array to track used letters (to change color)
bool[,] usedLetters = new bool[3, 9];

// Array of words for the game
string[] words = new string[10] { "ADVENTURE", "BEAUTIFUL", "LANDSCAPE", "BUTTERFLY", "YESTERDAY", "DANGEROUS", "CHOCOLATE", "IMPORTANT", "DISCOVERY", "SUPERCALIFRAGILISTICEXPIALIDOCIOUS" };

// Select random word
Random random = new Random();
int wordIndex = random.Next(0, words.Length);
string wordToGuess = words[wordIndex];

// Word to complete (with underscores)
char[] wordToComplete = new char[wordToGuess.Length];
for (int i = 0; i < wordToGuess.Length; i++)
{
    wordToComplete[i] = '_';
}

// Letter chosen by the player
char chosenLetter = ' ';

// END OF VARIABLE DECLARATION
// --------------------------------------------
// CODE DEVELOPMENT

// Call welcome function and level selection
printWelcome(ref nLives);

// Main game loop
while (nLives > 0 && nCorrect < wordToGuess.Length)
{
    Console.Clear();
    printNumLives(nLives);
    printAlphabet(alphabet, usedLetters);
    printWord(wordToComplete);
    printDrawing(nLives);
    chosenLetter = askForLetter();
    updateCorrect(wordToGuess, wordToComplete, chosenLetter, ref nCorrect, ref nLives, alphabet, usedLetters);
}

// Verify if the player has won or lost
Console.Clear();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("----    FINAL RESULT    ----");
Console.ResetColor();
Console.WriteLine();

if (nCorrect == wordToGuess.Length)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("CONGRATULATIONS! YOU WON !!! ^^");
    Console.ResetColor();
    Console.WriteLine($"\nYou guessed the word: {wordToGuess}");
    printWord(wordToComplete);
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" YOU LOST !!! :(");
    Console.ResetColor();
    Console.WriteLine($"\nThe word was: {wordToGuess}");
    printDrawing(0); // Complete hangman drawing
}

Console.WriteLine("\n\nPress any key to exit...");
Console.ReadKey();

// GAME FUNCTIONS

// FUNCTION: Print welcome and select difficulty level
static void printWelcome(ref int nLives)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("= = = = = = = = = = = = = = = = = = = =");
    Console.WriteLine("    SELECT THE DIFFICULTY LEVEL    ");
    Console.WriteLine("= = = = = = = = = = = = = = = = = = = =");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n1. Easy (7 attempts)");
    Console.WriteLine("2. Normal (5 attempts)");
    Console.WriteLine("3. Hard (4 attempts)");
    Console.WriteLine("4. Hardcore (3 attempts)");
    Console.ResetColor();

    bool validLevel = false;

    do
    {
        Console.Write("\nChoose the level (1-4): ");
        string option = Console.ReadLine();

        switch (option)
        {
            case "1":
                nLives = 7;
                validLevel = true;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nEASY level selected!");
                Console.ResetColor();
                break;
            case "2":
                nLives = 5;
                validLevel = true;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nNORMAL level selected!");
                Console.ResetColor();
                break;
            case "3":
                nLives = 4;
                validLevel = true;
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("\nHARD level selected!");
                Console.ResetColor();
                break;
            case "4":
                nLives = 3;
                validLevel = true;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nHARDCORE level selected!");
                Console.ResetColor();
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nInvalid option! Choose between 1 and 4.");
                Console.ResetColor();
                break;
        }
    } while (!validLevel);

    Console.WriteLine("\nPress any key to start...");
    Console.ReadKey();
}

// FUNCTION: Print remaining number of lives
static void printNumLives(int nLives)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("================================");
    Console.ResetColor();
    Console.Write("Number of lives remaining: ");

    // Change color based on remaining lives
    if (nLives <= 2)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else if (nLives <= 4)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }

    Console.WriteLine(nLives);
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("================================\n");
    Console.ResetColor();
}

// FUNCTION: Print alphabet with colors for used letters
static void printAlphabet(char[,] alphabet, bool[,] usedLetters)
{
    Console.WriteLine("ALPHABET:");
    Console.WriteLine();

    // Go through the bidimensional array
    for (int row = 0; row < 3; row++)
    {
        Console.Write("   "); // Indentation
        for (int column = 0; column < 9; column++)
        {
            // If the letter has been used, put it in gray
            if (usedLetters[row, column])
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.Write(alphabet[row, column] + "  ");
            Console.ResetColor();
        }
        Console.WriteLine();
    }
    Console.WriteLine("\n");
}

// FUNCTION: Print the word to guess
static void printWord(char[] wordToComplete)
{
    Console.WriteLine("WORD TO GUESS:");
    Console.WriteLine();
    Console.Write("   ");

    // Print each letter or underscore
    foreach (char letter in wordToComplete)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(letter + " ");
        Console.ResetColor();
    }
    Console.WriteLine("\n");
}

// FUNCTION: Print the hangman drawing based on remaining lives
static void printDrawing(int numLives)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("HANGMAN:");
    Console.WriteLine();

    /* Drawing based on number of lives (7 = nothing, 0 = complete)
     This drawing assumes easy level with 7 lives
     Automatically adapts to fewer lives */

    switch (numLives)
    {
        case 7:
        case 6:
        case 5:
        case 4:
        case 3:
        case 2:
        case 1:
        case 0:
            // Base always visible
            Console.WriteLine("   ________");
            Console.WriteLine("   |      |");

            // Head (disappears with 6+ lives)
            if (numLives <= 6)
            {
                Console.WriteLine("   |      O");
            }
            else
            {
                Console.WriteLine("   |      ");
            }

            // Body and arms
            if (numLives <= 5 && numLives > 3)
            {
                Console.WriteLine("   |      |");
            }
            else if (numLives <= 3 && numLives > 2)
            {
                Console.WriteLine("   |     /|");
            }
            else if (numLives <= 2)
            {
                Console.WriteLine("   |     /|\\");
            }
            else
            {
                Console.WriteLine("   |      ");
            }

            // Legs
            if (numLives <= 1 && numLives > 0)
            {
                Console.WriteLine("   |     /");
            }
            else if (numLives == 0)
            {
                Console.WriteLine("   |     / \\");
            }
            else
            {
                Console.WriteLine("   |      ");
            }

            Console.WriteLine("   |");
            Console.WriteLine("___|___");
            break;
    }

    Console.ResetColor();
    Console.WriteLine();
}

// FUNCTION: Ask the player for a letter
static char askForLetter()
{
    char letter = ' ';
    bool validLetter = false;

    do
    {
        Console.Write("Enter a letter (UPPERCASE): ");
        string input = Console.ReadLine();

        // Validate that it's a single uppercase letter
        if (input.Length == 1 && char.IsLetter(input[0]) && char.IsUpper(input[0]))
        {
            letter = input[0];
            validLetter = true;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\nPlease enter ONE LETTER in UPPERCASE!\n");
            Console.ResetColor();
        }
    } while (!validLetter);

    return letter;
}

// FUNCTION: Update hits and lives
static void updateCorrect(string wordToGuess, char[] wordToComplete, char chosenLetter, ref int nCorrect, ref int nLives, char[,] alphabet, bool[,] usedLetters)
{
    bool correctFound = false;
    bool alreadyUsed = false;

    // Check if letter was already used
    for (int row = 0; row < 3; row++)
    {
        for (int column = 0; column < 9; column++)
        {
            if (alphabet[row, column] == chosenLetter && usedLetters[row, column])
            {
                alreadyUsed = true;
                break;
            }
        }
        if (alreadyUsed) break;
    }

    // If letter was already used, inform player and return without penalty
    if (alreadyUsed)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"\nYou already tried the letter '{chosenLetter}'! Try a different one.");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }

    // Go through the word to guess letter by letter
    for (int i = 0; i < wordToGuess.Length; i++)
    {
        // If the letter matches
        if (wordToGuess[i] == chosenLetter)
        {
            // Update the word to complete
            if (wordToComplete[i] == '_')
            {
                wordToComplete[i] = chosenLetter;
                nCorrect++;
                correctFound = true;
            }
        }
    }

    // Mark the letter as used in the alphabet
    for (int row = 0; row < 3; row++)
    {
        for (int column = 0; column < 9; column++)
        {
            if (alphabet[row, column] == chosenLetter)
            {
                usedLetters[row, column] = true;
            }
        }
    }

    // Show message based on whether they guessed or not
    if (correctFound)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nWell done! The letter '{chosenLetter}' is in the word! :D");
        Console.ResetColor();
    }
    else
    {
        nLives--;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nSorry! The letter '{chosenLetter}' is NOT in the word. :(");
        Console.WriteLine($"You lost a life. Remaining lives: {nLives}");
        Console.ResetColor();
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
