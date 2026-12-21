using System;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace InfoStander
{
    internal class Program
    {
        // This program was developed using C#.
        // It uses Object oriented programming (OOP) principles to create a simple user management system with a console-based interface.
        // It uses all the basic programming principles such as variables, loops, conditionals, and functions to create a functional program.
        // The program allows users to register, view all users, manage news subscriptions and exit the application.

        #region Models
        // UserModel is a class that defines the structure of our user data this is what we call an model
        // This is used to create instances of our own types that we can use to store data in a structured way
        public class UserModel
        {
            #region Fields
            // Fields for our users this is how we define the info relating to our users
            // Public is the access modifier which allows us to access these fields from outside of this class
            // String is the data type which defines what kind of data this field can hold
            // For example Name, Email are the names of our fields which we can use to access them
            // Get and Set are accessors which allow us to get the value of this field and set the value of this field
            // Get happens when we access the field and Set happens when we assign a value to the field
            public string Firstname { get; set; }
            public string Lastname { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public int Age { get; set; }
            public string City { get; set; }
            public string PostalCode { get; set; }
            public string Address { get; set; }
            public int NewsInterval { get; set; }
            #endregion

            public UserModel()
            {

            }

            // When accessing this class we can create a new instance of it and pass in the parameters for Name, Email
            public UserModel(string firstname, string lastname, string email, string phoneNumber, int age, string city, string postalCode, string address, int newsInterval)
            {
                // Assigns the values passed in to the fields of this class
                // This is how we accept the info on a user and store it in our model for later use
                Firstname = firstname;
                Lastname = lastname;
                Email = email;
                PhoneNumber = phoneNumber;
                Age = age;
                City = city;
                PostalCode = postalCode;
                Address = address;
                NewsInterval = newsInterval;
            }
        }
        #endregion

        // This is a static array this means it can be accessed outside the context on the Main
        static UserModel[] users = new UserModel[0];

        // Password for administrative access i would never recommend storing passwords in plain text in a real application
        // this is just to stay within bounds of our assignment
        static string adminPassword = "admin123";

        static void Main(string[] args)
        {
            #region Initial Variables
            users = GenerateDummyUsers(20);

            // Initialize an index variable that keeps track of which menu option is currently selected by the user
            int selectedIndex = 0;

            // Is used to determine when the main logic of the program should stop running and exit the program
            bool programRunning = true;
            #endregion

            // Main program loop
            while (programRunning)
            {
                // Initialize our menu options
                string[] options =
                {
                    "Registrer Bruger",
                    "Find brugere",
                    "Gå ud"
                };

                // Clears the console of all text
                Console.Clear();
                // Writes text to the console
                Console.WriteLine("Info Stander");
                Console.WriteLine("");

                // Loops and draws our menu options
                for (int i = 0; i < options.Length; i++)
                {
                    // If the looped option is the selectedIndex which means we are on it we highlight it
                    if (i == selectedIndex)
                    {
                        // Sets text color to yellow
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        // Writes text to the console
                        Console.WriteLine($" > {options[i]}");
                        // Resets all console colors
                        Console.ResetColor();
                    }
                    // Else we draw it normally
                    else
                    {
                        // Writes text to the console
                        Console.WriteLine($"   {options[i]}");
                    }
                }

                // Writes text to the console with instructions for the user on how to use our interface
                Console.WriteLine();
                Console.WriteLine("Brug pil op eller ned til at vælge");
                Console.WriteLine("Tryk Enter for at vælge");

                // Awaits user key input and saves it to a variable
                ConsoleKey key = Console.ReadKey().Key;

                // Switches between our navigation cases allowing the user to use key presses to navigate the program
                switch (key)
                {
                    // If the UpArrow has been pressed
                    case ConsoleKey.UpArrow:
                        // Decrease our index
                        selectedIndex--;

                        // If the index is below our range we loop around and set it to the last item in the sequence
                        if (selectedIndex < 0)
                        {
                            selectedIndex = options.Length - 1;
                        }
                        break;

                    // If the DownArrow has been pressed
                    case ConsoleKey.DownArrow:
                        // Increase our index
                        selectedIndex++;

                        // If the index is above our range we loop around and set it to the first item in the sequence
                        if (selectedIndex >= options.Length)
                        {
                            selectedIndex = 0;
                        }
                        break;

                    // If the Enter key has been pressed
                    case ConsoleKey.Enter:
                        // Switch between our different controls
                        switch (selectedIndex)
                        {
                            // Enters user registration
                            case 0:
                                RegisterUser();
                                break;

                            // Enters the user search menu through password verification
                            case 1:
                                // Opens an input window to verify an password
                                if (VerifyPassword())
                                {
                                    // Opens the user search menu to show all users and allow filtering on them
                                    OpenUserSearchMenu();
                                }
                                break;

                            // Closes the program by changing the programRunning variable to false
                            case 2:
                                programRunning = false;
                                break;
                        }
                        break;

                    // Default switch case
                    default:
                        break;
                }
            }
        }

        #region Functions
        // Verifies password to enter administrative menus
        static bool VerifyPassword()
        {
            Console.Clear();
            Console.WriteLine("Indtast adgangskode for at fortsætte:");
            // Awaits user input and saves it to a string
            string password = Console.ReadLine();
            // Checks if the password does not match our adminPassword
            // I would never save or check passwords like this but the assignment never presents a viable solution within the requirements of it
            if (password != adminPassword)
            {
                // Write error with wrong password and return
                Console.WriteLine("Forkert adgangskode. Tryk på en tast for at vende tilbage til hovedmenuen.");
                Console.ReadKey();
                return false;
            }
            
            // If success 
            return true;
        }

        // Show all users or filtered users
        static void OpenUserSearchMenu()
        {
            // Fields that can be used to filter users
            string[] filterFields =
            {
                "Fornavn",
                "Efternavn",
                "Email",
                "Telefonnummer",
                "Alder",
                "By",
                "Postnummer",
                "Adresse",
                "Nyhedsbrevsfrekvens"
            };

            // Stores the filter values by creating a new empty array of the length of filterFields
            string[] filterValues = new string[filterFields.Length];

            // Selected menu index
            int selectedIndex = 0;

            // Controls whether the filter menu is running
            bool menuRunning = true;

            // Search menu logic loop
            while (menuRunning)
            {
                Console.Clear();

                // Prompts the user to input
                Console.WriteLine("Find og filtrer brugere");
                Console.WriteLine();
                Console.WriteLine("Brug piletasterne til at navigere.");
                Console.WriteLine("Tryk ENTER for at redigere et filter.");
                Console.WriteLine();

                // Loops our filterFields to draw them
                for (int i = 0; i < filterFields.Length; i++)
                {
                    // If the drawn field has the same index as our selected one highlight it
                    if (i == selectedIndex)
                    {
                        // Highlight with a yellow foreground and an arrow pointer
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(" > ");
                    }
                    // Else draw it normally
                    else
                    {
                        Console.Write("   ");
                    }

                    // Write the filterField name 
                    Console.Write($"{filterFields[i]}: ");

                    // Validates if the current filter value is set to anything
                    if (!string.IsNullOrWhiteSpace(filterValues[i]))
                    {
                        // If so write the value
                        Console.Write(filterValues[i]);
                    }
                    else
                    {
                        // Else write in gray with the [Alle] text
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[Alle]");
                    }

                    // Reset all console colors
                    Console.ResetColor();
                    Console.WriteLine();
                }

                Console.WriteLine();

                #region Show users
                // Show users option
                if (selectedIndex == filterFields.Length)
                {
                    // Highlight the foreground and add a pointer arrow
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    // Write a space
                    Console.Write("   ");
                }

                Console.WriteLine("Vis brugere");
                Console.ResetColor();
                #endregion

                #region Reset filters
                // Reset filters option
                if (selectedIndex == filterFields.Length + 1)
                {
                    // Highlight the foreground and add a pointer arrow
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    // Write a space
                    Console.Write("   ");
                }

                // Writes out the reset filters option
                Console.WriteLine("Nulstil filtre");
                Console.ResetColor();
                #endregion

                #region Return option
                // Return option
                if (selectedIndex == filterFields.Length + 2)
                {
                    // Highlight the foreground and add a pointer arrow
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    // Write a space
                    Console.Write("   ");
                }

                Console.WriteLine("Tilbage");
                Console.ResetColor();
                #endregion

                // Awaits user key input and saves it to a ConsoleKey object
                ConsoleKey key = Console.ReadKey(true).Key;

                // Switches between different navigation cases
                switch (key)
                {
                    // If UpArrow has been pressed
                    case ConsoleKey.UpArrow:
                        // Decrease index
                        selectedIndex--;

                        // If our index is at the start of the array set to the last one + 2
                        if (selectedIndex < 0)
                            selectedIndex = filterFields.Length + 2;

                        break;

                    // If DownArrow has been pressed
                    case ConsoleKey.DownArrow:
                        // Increase our index
                        selectedIndex++;

                        // If our index is at the end of the array + 2 set to the first index
                        if (selectedIndex > filterFields.Length + 2)
                            selectedIndex = 0;

                        break;

                    // If Enter key has been pressed
                    case ConsoleKey.Enter:
                        // Edit selected filter
                        if (selectedIndex < filterFields.Length)
                        {
                            Console.Clear();

                            // Prompts the user to enter an input into the field at the filterFields selectedIndex index
                            Console.WriteLine($"Indtast {filterFields[selectedIndex]}:");
                            Console.WriteLine("(Lad feltet være tomt for at fjerne filteret)");
                            Console.WriteLine();

                            // Sets the value of the filterValues at the associated index to an awaite textual user input
                            filterValues[selectedIndex] = Console.ReadLine();
                        }
                        // Writes out users
                        else if (selectedIndex == filterFields.Length)
                        {
                            // Create an array large enough to store all matching users
                            UserModel[] filteredUsers = new UserModel[users.Length];
                            // Variable to save the current user count
                            int filteredCount = 0;

                            // Loop through all users for each checking if the input filters match, if not it sets the matchesFilters to false and filters it away
                            for (int i = 0; i < users.Length; i++)
                            {
                                // Get the current user
                                UserModel user = users[i];

                                // Assume the user matches until a filter proves otherwise
                                bool matchesFilters = true;

                                // Firstname validation by checking if the value is non null
                                // it also uses IndexOf to search for a substring inside user user.Firstname field to match if it contains the filterValues value 
                                if (!string.IsNullOrWhiteSpace(filterValues[0]) &&
                                    user.Firstname.IndexOf(filterValues[0], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Lastname validation by checking if the value is non null
                                // it also uses IndexOf to search for a substring inside user user.Lastname field to match if it does not contain the filterValues value
                                if (!string.IsNullOrWhiteSpace(filterValues[1]) &&
                                    user.Lastname.IndexOf(filterValues[1], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Email validation by checking if the value is non null
                                // it also uses IndexOf to search for a substring inside user user.Email field to match if it does not contain the filterValues value
                                if (!string.IsNullOrWhiteSpace(filterValues[2]) &&
                                    user.Email.IndexOf(filterValues[2], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // PhoneNumber validation that checks if the input is a non null value and if the PhoneNumber does not match 
                                if (!string.IsNullOrWhiteSpace(filterValues[3]) &&
                                    !user.PhoneNumber.Contains(filterValues[3]))
                                {
                                    matchesFilters = false;
                                }

                                // Age validation that checks if the input is a non null value and if the Age value is not equal to the input
                                if (!string.IsNullOrWhiteSpace(filterValues[4]) &&
                                    user.Age.ToString() != filterValues[4])
                                {
                                    matchesFilters = false;
                                }

                                // City validation by checking if the value is non null
                                // it also uses IndexOf to search for a substring inside user user.City field to match if it does not contain the filterValues value
                                if (!string.IsNullOrWhiteSpace(filterValues[5]) &&
                                    user.City.IndexOf(filterValues[5], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // PostalCode validation checks if the input is a non null value and if the PostalCode value does not contain the input
                                if (!string.IsNullOrWhiteSpace(filterValues[6]) &&
                                    !user.PostalCode.Contains(filterValues[6]))
                                {
                                    matchesFilters = false;
                                }

                                // Address validation by checking if the value is non null
                                // it also uses IndexOf to search for a substring inside user user.Address field to match if it does not contain the filterValues value
                                if (!string.IsNullOrWhiteSpace(filterValues[7]) &&
                                    user.Address.IndexOf(filterValues[7], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // NewsInterval validation that checks if the value is non null and if the NewsInterval value is not equal to the input
                                if (!string.IsNullOrWhiteSpace(filterValues[8]) &&
                                    user.NewsInterval.ToString() != filterValues[8])
                                {
                                    matchesFilters = false;
                                }

                                // If all filters match, add the user to the filtered array
                                if (matchesFilters)
                                {
                                    filteredUsers[filteredCount] = user;
                                    filteredCount++;
                                }
                            }

                            // Remove unused array positions before sorting
                            Array.Resize(ref filteredUsers, filteredCount);
                            filteredUsers = SortUsersByFirstname(filteredUsers);

                            // Display the filtered users
                            ShowPaginatedUsers(filteredUsers);
                        }
                        // Reset filters
                        else if (selectedIndex == filterFields.Length + 1)
                        {
                            // Creates a new empty array of the same length as our filterFields
                            filterValues = new string[filterFields.Length];
                        }
                        // Return to main menu
                        else if (selectedIndex == filterFields.Length + 2)
                        {
                            menuRunning = false;
                        }

                        break;
                }
            }
        }

        // Takes an array of UserModel objects and sorts the collection on .firstname
        // Here we use the bubblesort method to methodically compare and sort an collection of items
        static UserModel[] SortUsersByFirstname(UserModel[] users)
        {
            // Loop through the array
            for (int i = 0; i < users.Length - 1; i++)
            {
                // Compare the currently looped user with the next user
                // This may run multiple times to validate if a user object can move more than 1 space in the collection
                for (int j = 0; j < users.Length - i - 1; j++)
                {
                    // Compare first names alphabetically
                    // This uses .Compare to check 2 strings to find their alphabetical sort order
                    // It does this by returning an integer either -1 or 1 to determine the sortorder of the individual item compared to the other
                    // StringComparison.OrdinalIgnoreCase makes this check ignore upper and lowercase wording
                    if (string.Compare(
                        users[j].Firstname,
                        users[j + 1].Firstname,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Swap the two users
                        // Create a temp variable for the user
                        UserModel temp = users[j];

                        // Set the first user (j) to the next one (j + 1)
                        users[j] = users[j + 1];

                        // Set the next user (j + 1) to the previously saved temp var user
                        users[j + 1] = temp;
                    }
                }
            }

            // Returns our sorted collection
            return users;
        }

        // Displays a user array in a paginated format, allowing navigation through pages of users.
        static void ShowPaginatedUsers(UserModel[] filteredUsers)
        {
            // Current page in pagination
            int currentPage = 0;
            // Max number of items per page
            int usersPerPage = 12;

            // Calculates the max number of pages with a non decimal number
            // We first divide our users by our users per page then if we have a decimal number we go to the next whole number instead
            // So if 1,2 we go to 2
            int totalPages = (int)Math.Ceiling(
                filteredUsers.Length / (double)usersPerPage
            );

            // Declares and initializes a bool
            bool viewingResults = true;

            // Main pagination logic
            while (viewingResults)
            {
                Console.Clear();

                Console.WriteLine("Brugere");
                Console.WriteLine();

                // Gets the average age of users filtered
                int totalAge = 0;
                int userCount = filteredUsers.Length;
                for (int i = 0; i < filteredUsers.Length; i++)
                {
                    totalAge += filteredUsers[i].Age;
                }
                // Average age is equal to the totalAge divided by userCount if the userCount is above 0
                int averageAge = 0;
                if (userCount > 0) averageAge = totalAge / userCount;

                // Write text to the console
                Console.WriteLine($"Antal brugere fundet: {filteredUsers.Length}. Gennemsnits alder på brugere: {averageAge}");
                Console.WriteLine("Fornavn, Efternavn, Email, Telefon, Alder, By, Postnummer, Adresse, Nyheds interval");
                Console.WriteLine();

                // If the filteredUsers collection is empty
                if (filteredUsers.Length == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ingen brugere matcher dine filtre.");
                    Console.ResetColor();
                }
                // Calculate which users should be displayed
                else
                {
                    // Sets the startIndex to read the current page of users from.
                    // This is used because our page contains 12 items so we need to start at 1 and then multiply by our page
                    // this will cause it to ex if it is the second page we will know it should start at index 12
                    int startIndex = currentPage * usersPerPage;

                    // Finds the end index for our page.
                    // Gets the rounded down number that is the lowest index of our current page.
                    int endIndex = Math.Min(
                        startIndex + usersPerPage,
                        filteredUsers.Length
                    );

                    // Loops from our startIndex to our endIndex in the collection to find the users for our current page.
                    for (int i = startIndex; i < endIndex; i++)
                    {
                        // Gets the user in a tmp variable
                        UserModel user = filteredUsers[i];

                        // Write the user data
                        Console.WriteLine(
                            $"{user.Firstname}, {user.Lastname}, " +
                            $"{user.Email}, {user.PhoneNumber}, " +
                            $"{user.Age}, {user.City}, " +
                            $"{user.PostalCode}, {user.Address}, " +
                            $"{user.NewsInterval}"
                        );
                    }

                    // Write the page number
                    Console.WriteLine();
                    Console.WriteLine($"Side {currentPage + 1} af {totalPages}");
                }

                // Writes examples for controls for the current window
                Console.WriteLine();
                Console.WriteLine("Brug venstre/højre piletast til at skifte side.");
                Console.WriteLine("Tryk ESC for at gå tilbage til filtrene.");

                // Awaits a key input and saves it to a ConsoleKey variable
                ConsoleKey key = Console.ReadKey(true).Key;

                // Switches between the different inputs
                switch (key)
                {
                    // If the keypress is LeftArrow
                    case ConsoleKey.LeftArrow:
                        // If we aren't at the first page navigate back
                        if (currentPage > 0)
                            currentPage--;
                        break;

                    // If the keypress is RightArrow
                    case ConsoleKey.RightArrow:
                        // If we aren't at the last page navigate forward
                        if (currentPage < totalPages - 1)
                            currentPage++;
                        break;

                    // If the keypress is Escape
                    case ConsoleKey.Escape:
                        // Stop the loop by setting bool to false
                        viewingResults = false;
                        break;
                }
            }
        }

        // Validates if an input string only contains valid characters for a numeric sequence.
        static bool ContainsOnlyDigits(string input)
        {
            // If the input is not set to anything return out of the function
            if (string.IsNullOrEmpty(input))
                return false;

            // Loop our input string. We can do this since a string is an array of chars
            for (int i = 0; i < input.Length; i++)
            {
                // If the input[i] char is not a decimal digit
                if (!char.IsDigit(input[i]))
                    return false;
            }

            // Returns true if the input is a valid number
            return true;
        }

        // Check every registration field without LINQ
        // Validates an input collection if every value in the array is filled
        static bool AllFieldsFilled(string[] inputValues)
        {
            // Loops our array
            for (int i = 0; i < inputValues.Length; i++)
            {
                // If our string is a null or just spaces
                if (string.IsNullOrWhiteSpace(inputValues[i]))
                    return false;
            }

            // Returns true if our inputs are all filled
            return true;
        }

        // Handles user registration feature
        static void RegisterUser()
        {
            // Fields required for a new user
            string[] inputsNeeded =
            {
                "Fornavn",
                "Efternavn",
                "Alder",
                "Addresse",
                "Postnummer",
                "By",
                "Email",
                "Frekvens for nyhedsbrev (12 en gang om året, 4 hver trejde måned eller 1 hver måned)"
            };

            // Create an empty user
            UserModel createdUser = new UserModel();

            // Validate phone number
            bool validPhoneNumber = false;

            // Runs while the phone number is not valid
            while (!validPhoneNumber)
            {
                Console.Clear();

                Console.WriteLine("Registrer bruger");
                Console.WriteLine();
                Console.WriteLine("Indtast telefon nummer:");

                // Awaits input from the user and saves it to a string
                string phoneNumberInput = Console.ReadLine();

                // Check phone number format.
                // If an input string (phoneNumberInput) is a null or just contains spaces or
                // the input length isn't 8 characters or if the input does not contain only decimal digits
                if (string.IsNullOrWhiteSpace(phoneNumberInput) ||
                    phoneNumberInput.Length != 8 ||
                    !ContainsOnlyDigits(phoneNumberInput))
                {
                    Console.WriteLine("Fejl: Telefon nummeret skal være 8 cifre langt og kun indeholde tal!");
                    Console.WriteLine("Tryk på en tast for at prøve igen...");
                    Console.ReadKey();
                    continue;
                }

                // Check if phone number already exists
                bool userFound = false;

                // Loops our users
                for (int i = 0; i < users.Length; i++)
                {
                    // If any of them have a phoneNumber matching our input
                    if (users[i].PhoneNumber == phoneNumberInput)
                    {
                        // Sets the userFound variable
                        userFound = true;
                    }
                }

                // If an user with the phoneNumberInput as phoneNumber already exists in the system
                if (userFound)
                {
                    // Error
                    Console.WriteLine("Fejl: Brugeren findes allerede i systemet!");
                    Console.WriteLine("Tryk på en tast for at prøve igen...");
                    Console.ReadKey();
                }
                else
                {
                    // Set the createdUser phoneNumber to the input and sets valid variable to true
                    createdUser.PhoneNumber = phoneNumberInput;
                    validPhoneNumber = true;
                }
            }

            // Stores the input values initializing an array with a set length related to the required inputs length
            string[] inputValues = new string[inputsNeeded.Length];

            #region Initial input prompts
            // Initially prompt the user to enter all required fields
            for (int i = 0; i < inputsNeeded.Length; i++)
            {
                bool validInput = false;

                // Keep asking until the input is valid
                while (!validInput)
                {
                    Console.Clear();

                    // Prompts the user with registering a user
                    Console.WriteLine("Registrer bruger");
                    Console.WriteLine();
                    Console.WriteLine("Indtast " + inputsNeeded[i] + ":");

                    // Awaits user textual input and saves it to a string
                    string input = Console.ReadLine();

                    // Validate the input depending on the selected field
                    switch (i)
                    {
                        // Age validation
                        case 2:
                            // Tries to parse our input into an int and outs it to check if the age is a valid number above 0
                            if (int.TryParse(input, out int age) && age > 0)
                            {
                                validInput = true;
                            }
                            else
                            {
                                Console.WriteLine("Fejl: Alder skal være et gyldigt tal!");
                            }
                            break;

                        // Postal code validation
                        case 4:
                            // Tries to parse our input into an int and outs it to check if the postalCode is a valid number above 0
                            if (int.TryParse(input, out int postalCode) && postalCode > 0)
                            {
                                validInput = true;
                            }
                            else
                            {
                                Console.WriteLine("Fejl: Postnummer skal være et gyldigt tal!");
                            }
                            break;

                        // Email validation
                        case 6:
                            // The pattern our regex check needs to match
                            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                            // Simple email input validation, uses regex to check if our input has a matching pattern,
                            // this means if our input contains any text followed by a @ then some text then a . followed by some text
                            if (Regex.IsMatch(input ?? "", emailPattern))
                            {
                                validInput = true;
                            }
                            else
                            {
                                // Error
                                Console.WriteLine("Fejl: Indtast en gyldig email adresse!");
                            }
                            break;

                        // NewsInterval validation
                        case 7:
                            if (input == "12" || input == "4" || input == "1")
                            {
                                validInput = true;
                            }
                            else
                            {
                                Console.WriteLine("Fejl: Nyhedsbrev interval skal være 12, 4 eller 1!");
                            }
                            break;

                        // All other cases
                        default:
                            // If input is a non null value
                            if (!string.IsNullOrWhiteSpace(input))
                            {
                                // Valid set to true
                                validInput = true;
                            }
                            else
                            {
                                // Write text to console
                                Console.WriteLine("Fejl: Feltet må ikke være tomt!");
                            }
                            break;
                    }

                    // Save the input if it passed validation
                    if (validInput)
                    {
                        inputValues[i] = input;
                    }
                    else
                    {
                        // Prompt the user to press any key
                        Console.WriteLine();
                        Console.WriteLine("Tryk på en tast for at prøve igen...");
                        Console.ReadKey();
                    }
                }
            }
            #endregion

            // selectedIndex variable that controls which field is being selected
            int selectedIndex = 0;
            // Controls whether we are in the registration process
            bool registrationInProgress = true;

            // Runs the main registration logic
            while (registrationInProgress)
            {
                Console.Clear();

                // Prompts the user to register a new user 
                Console.WriteLine("Registrer bruger");
                Console.WriteLine();
                Console.WriteLine("Brug piletasterne til at navigere.");
                Console.WriteLine("Tryk ENTER for at redigere et felt.");
                Console.WriteLine();

                // Displays the previously validated phoneNumber
                Console.WriteLine("   Telefon nummer: " + createdUser.PhoneNumber);

                // Display registration fields
                for (int i = 0; i < inputsNeeded.Length; i++)
                {
                    // If the selectedIndex var is equal to the currently drawn input text
                    if (i == selectedIndex)
                    {
                        // Highlight and add an arrow pointer
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(" > ");
                    }
                    // Else if it is not highlighted
                    else
                    {
                        // Write a space
                        Console.Write("   ");
                    }

                    Console.Write($"{inputsNeeded[i]}: ");
                    
                    // If input at the currently selected index is not null or empty
                    if (!string.IsNullOrEmpty(inputValues[i]))
                    {
                        // Write the value
                        Console.Write(inputValues[i]);
                    }
                    // If the selected input is not filled
                    else
                    {
                        // Change foreground to gray and write accompanying text 
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[Ikke udfyldt]");
                    }

                    Console.ResetColor();
                    Console.WriteLine();
                }

                // Complete registration option
                Console.WriteLine();

                // If the selectedIndex var is equal to the currently drawn input text
                if (selectedIndex == inputsNeeded.Length)
                {
                    // Highlight and add an arrow pointer
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                // Else if it is not highlighted
                else
                {
                    // Write a space
                    Console.Write("   ");
                }

                Console.WriteLine("Afslut registrering");
                Console.ResetColor();

                // Awaits user input and saves it as a console key object
                ConsoleKey key = Console.ReadKey(true).Key;

                // Switches between different keypress cases
                switch (key)
                {
                    // If UpArrow has been pressed
                    case ConsoleKey.UpArrow:
                        // Navigate up
                        selectedIndex--;

                        // If we have reached the start of the collection go to the last element
                        if (selectedIndex < 0)
                            selectedIndex = inputsNeeded.Length;

                        break;

                    // If DownArrow has been pressed
                    case ConsoleKey.DownArrow:
                        // Navigate down
                        selectedIndex++;

                        // If we have reached the bottom of the collection go to the first element
                        if (selectedIndex > inputsNeeded.Length)
                            selectedIndex = 0;

                        break;

                    // If Enter has been pressed
                    case ConsoleKey.Enter:

                        // Edit selected field
                        if (selectedIndex < inputsNeeded.Length)
                        {
                            bool validInput = false;

                            // While validInput == false
                            while (!validInput)
                            {
                                Console.Clear();

                                Console.WriteLine($"Indtast {inputsNeeded[selectedIndex]}:");

                                // Await textual input from the user
                                string input = Console.ReadLine();

                                // Switch between the different input cases
                                switch (selectedIndex)
                                {
                                    // Age field validation
                                    case 2:
                                        // Parse the input into an int and out an age variable to check if it is valid
                                        if (int.TryParse(input, out int age) && age > 0)
                                        {
                                            // Set validInput bool to true
                                            validInput = true;
                                        }
                                        else
                                        {
                                            // Error
                                            Console.WriteLine("Fejl: Alder skal være et gyldigt tal!");
                                        }
                                        break;

                                    // Postal code field validation
                                    case 4:
                                        // Parse the input into an int and out an postalCode variable to check if it is valid
                                        if (int.TryParse(input, out int postalCode) && postalCode > 0)
                                        {
                                            // Set validInput bool to true
                                            validInput = true;
                                        }
                                        else
                                        {
                                            // Error
                                            Console.WriteLine("Fejl: Postnummer skal være et gyldigt tal!");
                                        }

                                        break;

                                    // Email field validation
                                    case 6:
                                        // The pattern our regex check needs to match
                                        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                                        
                                        // Simple email input validation, uses regex to check if our input has a matching pattern,
                                        // this means if our input contains any text followed by a @ then some text then a . followed by some text
                                        if (Regex.IsMatch(input ?? "", emailPattern))
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            // Error
                                            Console.WriteLine("Fejl: Indtast en gyldig email adresse!");
                                        }

                                        break;

                                    // Newsletter interval field validation
                                    case 7:
                                        // If our input is any of the valid values
                                        if (input == "12" || input == "4" || input == "1")
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            // Error
                                            Console.WriteLine("Fejl: Nyhedsbrev interval skal være 12, 4 eller 1!");
                                        }

                                        break;

                                    // All other cases
                                    default:
                                        // If the field is not empty
                                        if (!string.IsNullOrWhiteSpace(input))
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            // Error
                                            Console.WriteLine("Fejl: Feltet må ikke være tomt!");
                                        }

                                        break;
                                }

                                // If the input has been set as valid
                                if (validInput)
                                {
                                    // Set the value of the inputValues on the selectedIndex to our current input value
                                    inputValues[selectedIndex] = input;
                                }
                                else
                                {
                                    // Else if the input was not valid try again
                                    Console.WriteLine();
                                    Console.WriteLine("Tryk på en tast for at prøve igen...");
                                    Console.ReadKey();
                                }
                            }
                        }

                        // Complete registration
                        else
                        {
                            // Check whether all fields have been completed
                            if (!AllFieldsFilled(inputValues))
                            {
                                Console.Clear();

                                Console.WriteLine("Fejl: Alle felter skal udfyldes");
                                Console.WriteLine("Tryk på en tast for at prøve igen...");
                                Console.ReadKey();
                            }
                            else
                            {
                                // Assign values to UserModel
                                createdUser.Firstname = inputValues[0];
                                createdUser.Lastname = inputValues[1];
                                createdUser.Age = int.Parse(inputValues[2]);
                                createdUser.Address = inputValues[3];
                                createdUser.PostalCode = inputValues[4];
                                createdUser.City = inputValues[5];
                                createdUser.Email = inputValues[6];
                                createdUser.NewsInterval = int.Parse(inputValues[7]);

                                // Expand the array and add the user
                                // .Resize is a function that specifies the existing array and what the new size should be
                                // We do this since an array can't be extended dynamically unlike a list
                                Array.Resize(ref users, users.Length + 1);
                                // Add the new user to the last index of the array length - 1 is because
                                // length returns the actual count not the index the item should be at
                                users[users.Length - 1] = createdUser;

                                // Set bool to false
                                registrationInProgress = false;

                                // Writes to the console success message
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Brugeren er blevet registreret!");
                                Console.ResetColor();

                                // Prompts the user to press any key to continue
                                Console.WriteLine();
                                Console.WriteLine("Tryk på en tast for at fortsætte...");
                                Console.ReadKey();
                            }
                        }

                        break;
                }
            }
        }


        // Generates a specified amount of dummy users
        static UserModel[] GenerateDummyUsers(int amount)
        {
            // Create a random object
            Random random = new Random();

            #region Dummy data
            // Collections of dummy data
            string[] firstnames =
            {
                "John", "Jane", "Bob", "Alice", "Charlie",
                "Mikkel", "Sofie", "Oliver", "Emma", "William",
                "Clara", "Noah", "Freja", "Lucas", "Ida",
                "Oscar", "Alma", "Emil", "Ella", "Magnus"
            };

            string[] lastnames =
            {
                "Doe", "Smith", "Johnson", "Williams", "Brown",
                "Andersen", "Nielsen", "Larsen", "Christensen",
                "Pedersen", "Madsen", "Jensen", "Olsen",
                "Thomsen", "Poulsen", "Mortensen", "Knudsen",
                "Jørgensen", "Christiansen", "Rasmussen", "Mørk"
            };

            string[] cities =
            {
                "København", "Aarhus", "Odense", "Billund",
                "Aalborg", "Roskilde", "Esbjerg", "Herning",
                "Horsens", "Kolding"
            };

            string[] postalCodes =
            {
                "1000", "8000", "5000", "7190",
                "9000", "4000", "6700", "7400",
                "8700", "6000"
            };

            string[] streets =
            {
                "Parkvej", "Skovvej", "Søndergade",
                "Møllegade", "Bredgade", "Vestergade",
                "Nørregade", "Østergade", "Stationsvej",
                "Skolegade"
            };
            #endregion

            int[] newsIntervals = { 12, 4, 1 };

            // Collection of users to be returned
            UserModel[] tmpUsers = new UserModel[amount];

            // Generate the requested amount of users by looping until the amount has been reached
            for (int i = 0; i < amount; i++)
            {
                // Select random names using the random object and setting the max random integer to the possible random values in the array
                string firstname = firstnames[random.Next(firstnames.Length)];
                string lastname = lastnames[random.Next(lastnames.Length)];

                // Generate an email address
                string email = $"{firstname}.{lastname}{i + 1}@example.com".ToLower();

                // Generate a unique phone number
                string phoneNumber = (10000000 + i).ToString();

                // Generate a random age between 18 and 80
                int age = random.Next(18, 81);

                // Use the same index for city and postal code
                int cityIndex = random.Next(cities.Length);

                string city = cities[cityIndex];
                string postalCode = postalCodes[cityIndex];

                // Generate a random address
                string address = streets[random.Next(streets.Length)]
                                 + " " + random.Next(1, 150);

                // Select a random newsletter interval
                int newsInterval = newsIntervals[random.Next(newsIntervals.Length)];

                // Create a new user
                UserModel newUser = new UserModel(
                    firstname,
                    lastname,
                    email,
                    phoneNumber,
                    age,
                    city,
                    postalCode,
                    address,
                    newsInterval
                );

                // Store the new user at the current array index
                tmpUsers[i] = newUser;
            }

            return tmpUsers;
        }

        #endregion
    }
}
