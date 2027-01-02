using System;

namespace InfoStander
{
    internal class Program
    {
        // ==================================================
        // ARRAYS AND GLOBAL VARIABLES
        // ==================================================

        // We use multiple arrays to store information about each user.
        //
        // Each array contains 20 predefined users.
        //
        // The same index in each array belongs to the same user.
        // For example:
        // firstnames[0], lastnames[0] and ages[0]
        // all contain information about the first user.
        //
        // Static means that the variables can be accessed
        // from all static methods inside the Program class.

        static string[] firstnames =
        {
            "John", "Jane", "Bob", "Alice", "Charlie",
            "Mikkel", "Sofie", "Oliver", "Emma", "William",
            "Clara", "Noah", "Freja", "Lucas", "Ida",
            "Oscar", "Alma", "Emil", "Ella", "Magnus"
        };

        // Stores the last name of each user.
        static string[] lastnames =
        {
            "Doe", "Smith", "Johnson", "Williams", "Brown",
            "Andersen", "Nielsen", "Larsen", "Christensen",
            "Pedersen", "Madsen", "Jensen", "Olsen",
            "Thomsen", "Poulsen", "Mortensen", "Knudsen",
            "Jørgensen", "Christiansen", "Rasmussen"
        };

        // Stores the email address of each user.
        static string[] emails =
        {
            "john@example.com",
            "jane@example.com",
            "bob@example.com",
            "alice@example.com",
            "charlie@example.com",
            "mikkel@example.com",
            "sofie@example.com",
            "oliver@example.com",
            "emma@example.com",
            "william@example.com",
            "clara@example.com",
            "noah@example.com",
            "freja@example.com",
            "lucas@example.com",
            "ida@example.com",
            "oscar@example.com",
            "alma@example.com",
            "emil@example.com",
            "ella@example.com",
            "magnus@example.com"
        };

        // Phone numbers are stored as strings instead of integers
        // because we do not need to perform calculations with them.
        // Strings also allow numbers to start with zero.
        static string[] phones =
        {
            "10000000", "10000001", "10000002", "10000003",
            "10000004", "10000005", "10000006", "10000007",
            "10000008", "10000009", "10000010", "10000011",
            "10000012", "10000013", "10000014", "10000015",
            "10000016", "10000017", "10000018", "10000019"
        };

        // Ages are stored as integers because we need to
        // perform calculations such as calculating the average age.
        static int[] ages =
        {
            25, 32, 45, 28, 51,
            22, 34, 19, 26, 40,
            31, 24, 36, 48, 29,
            55, 62, 21, 33, 70
        };

        // Stores the city where each user lives.
        static string[] cities =
        {
            "København", "Aarhus", "Odense", "Billund",
            "Aalborg", "Roskilde", "Esbjerg", "Herning",
            "Horsens", "Kolding", "København", "Aarhus",
            "Odense", "Billund", "Aalborg", "Roskilde",
            "Esbjerg", "Herning", "Horsens", "Kolding"
        };

        // Postal codes are stored as strings because they
        // are identifiers rather than values used in calculations.
        static string[] postalCodes =
        {
            "1000", "8000", "5000", "7190", "9000",
            "4000", "6700", "7400", "8700", "6000",
            "1000", "8000", "5000", "7190", "9000",
            "4000", "6700", "7400", "8700", "6000"
        };

        // Stores the street name and house number of each user.
        static string[] addresses =
        {
            "Parkvej 1",
            "Skovvej 2",
            "Søndergade 3",
            "Møllegade 4",
            "Bredgade 5",
            "Vestergade 6",
            "Nørregade 7",
            "Østergade 8",
            "Stationsvej 9",
            "Skolegade 10",
            "Parkvej 11",
            "Skovvej 12",
            "Søndergade 13",
            "Møllegade 14",
            "Bredgade 15",
            "Vestergade 16",
            "Nørregade 17",
            "Østergade 18",
            "Stationsvej 19",
            "Skolegade 20"
        };

        // Stores how often each user wants to receive newsletters.
        //
        // The program uses the following codes:
        // 1  = Once a year
        // 4  = 4 times a year (quarterly)
        // 12 = 12 times a year (monthly)
        static int[] newsIntervals =
        {
            1, 4, 12, 1, 4,
            12, 1, 4, 12, 1,
            4, 12, 1, 4, 12,
            1, 4, 12, 1, 4
        };

        // This array contains the names of all available fields.
        //
        // It is used in the registration menu and search menu.
        // This means we do not have to manually write every
        // field name each time we display a menu.
        //
        // The indexes are important:
        // Index 0 = First name
        // Index 1 = Last name
        // Index 2 = Email
        // Index 3 = Phone number
        // Index 4 = Age
        // Index 5 = City
        // Index 6 = Postal code
        // Index 7 = Address
        // Index 8 = Newsletter frequency

        static string[] fields =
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

        // Stores the administrator password.
        // The password is required to access the search menu.
        //
        // A hardcoded password is suitable for a simple school
        // project, but should not be used in a real secure system.
        static string adminPassword = "ab12345!";


        // ==================================================
        // MAIN METHOD AND MAIN MENU
        // ==================================================

        // Main is the first method executed when the program starts.
        //
        // Void means that the method does not return a value.
        // The args parameter can contain command-line arguments.
        static void Main(string[] args)
        {
            // A boolean variable can either be true or false.
            // This variable determines whether the program
            // should continue running.
            bool running = true;

            // The while loop repeats as long as running is true.
            // This allows the user to return to the main menu
            // after completing another part of the program.
            while (running)
            {
                // Removes previous text from the console.
                Console.Clear();

                // Displays the title and available menu options.
                // \n creates a new line in the console.
                Console.WriteLine("Info Stander\n");

                Console.WriteLine(
                    "1. Registrer bruger\n" +
                    "2. Find brugere\n" +
                    "3. Gå ud"
                );

                // ReadChoice reads the number entered by the user.
                //
                // A switch statement executes different code
                // depending on the value returned by ReadChoice.
                switch (ReadChoice())
                {
                    case 1:

                        // Opens the registration method.
                        RegisterUser();

                        // Break exits the switch statement.
                        break;

                    case 2:

                        // Checks whether the administrator
                        // entered the correct password.
                        //
                        // The search menu only opens if
                        // VerifyPassword returns true.
                        if (VerifyPassword())
                        {
                            OpenUserSearchMenu();
                        }

                        break;

                    case 3:

                        // Changes running to false.
                        // This stops the while loop and
                        // causes the program to end.
                        running = false;

                        break;

                    default:

                        // Default runs if the user enters
                        // a number that is not a menu option.
                        Console.WriteLine("Ugyldigt valg.");

                        Pause();

                        break;
                }
            }
        }


        // ==================================================
        // READ MENU CHOICE
        // ==================================================

        // This method reads the user's menu selection.
        //
        // The return type int means that the method
        // returns an integer to the method that called it.
        static int ReadChoice()
        {
            Console.Write("Vælg et tal: ");

            // Creates an integer variable that will store
            // the converted user input.
            int choice;

            // Console.ReadLine reads the user's input as a string.
            //
            // int.TryParse attempts to convert that string
            // into an integer.
            //
            // If the conversion succeeds, TryParse returns true
            // and stores the converted number in choice.
            //
            // Unlike int.Parse, TryParse does not crash the
            // program if the user enters letters instead of numbers.
            if (int.TryParse(Console.ReadLine(), out choice))
            {
                return choice;
            }

            // If the conversion fails, return -1.
            // This is treated as an invalid menu selection.
            return -1;
        }


        // ==================================================
        // PAUSE METHOD
        // ==================================================

        // This method pauses the program until the user presses Enter.
        //
        // It gives the user time to read messages before
        // the console is cleared again.
        static void Pause()
        {
            Console.WriteLine("Tryk Enter for at fortsætte...");

            Console.ReadLine();
        }


        // ==================================================
        // ADMINISTRATOR PASSWORD
        // ==================================================

        // This method checks the administrator password.
        //
        // The return type bool means that the method
        // returns either true or false.
        static bool VerifyPassword()
        {
            Console.Clear();

            Console.Write("Indtast adgangskode: ");

            // The == operator compares two values.
            //
            // If the entered password matches adminPassword,
            // the method returns true.
            //
            // The comparison is case-sensitive.
            if (Console.ReadLine() == adminPassword)
            {
                return true;
            }

            // If the password is incorrect, display an error.
            Console.WriteLine("Forkert adgangskode.");

            Pause();

            // Returning false prevents the search menu from opening.
            return false;
        }


        // ==================================================
        // CHECK IF A STRING ONLY CONTAINS NUMBERS
        // ==================================================

        // This method receives a string as a parameter.
        //
        // It checks whether every character in the string
        // is a digit between 0 and 9.
        //
        // This is used when validating phone numbers.
        static bool ContainsOnlyDigits(string input)
        {
            // Rejects the input if it is null or empty.
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            // A for loop consists of three parts:
            //
            // int i = 0       Starts the counter at zero.
            // i < input.Length Continues while i is below the length.
            // i++             Increases i by one after each iteration.
            //
            // This loop checks every character in the string.
            for (int i = 0; i < input.Length; i++)
            {
                // input[i] accesses the character at index i.
                //
                // The || operator means OR.
                //
                // If the character is below '0' OR above '9',
                // it is not a valid digit.
                if (input[i] < '0' || input[i] > '9')
                {
                    return false;
                }
            }

            // If the loop finishes without finding an invalid
            // character, the entire string contains only digits.
            return true;
        }


        // ==================================================
        // SIMPLE EMAIL VALIDATION
        // ==================================================

        // This method checks whether an email address
        // has a basic valid format.
        //
        // Regular expressions (Regex) are not used.
        // Instead, we use simple built-in string methods.
        //
        // This method checks the format only.
        // It cannot determine whether the email account exists.
        static bool ValidEmail(string email)
        {
            // IndexOf finds the position of the first @ character.
            //
            // If the character does not exist,
            // IndexOf returns -1.
            int at = email.IndexOf('@');

            // LastIndexOf finds the position of the last dot.
            int dot = email.LastIndexOf('.');

            // Reject the email if:
            //
            // 1. The @ character does not exist.
            // 2. The @ character is the first character.
            // 3. The email contains multiple @ characters.
            if (at <= 0 || at != email.LastIndexOf('@'))
            {
                return false;
            }

            // Reject the email if:
            //
            // 1. There is no character between @ and the last dot.
            // 2. The dot is missing or incorrectly positioned.
            // 3. The dot is the final character.
            if (dot <= at + 1 || dot == email.Length - 1)
            {
                return false;
            }

            // Loop through every character in the email.
            for (int i = 0; i < email.Length; i++)
            {
                // IsWhiteSpace checks for spaces, tabs
                // and other whitespace characters.
                //
                // Email addresses should not contain whitespace.
                if (char.IsWhiteSpace(email[i]))
                {
                    return false;
                }
            }

            // If all checks are passed, accept the email.
            return true;
        }


        // ==================================================
        // READ AND VALIDATE USER INFORMATION
        // ==================================================

        // This method reads information for a specific field.
        //
        // The field parameter determines which information
        // the user is currently entering.
        //
        // For example:
        // ReadField(0) asks for a first name.
        // ReadField(2) asks for an email address.
        // ReadField(4) asks for an age.
        //
        // The method is reused when registering and editing
        // information to avoid repeating validation code.
        static string ReadField(int field)
        {
            // while (true) creates a loop that continues
            // until a return statement exits the method.
            //
            // This ensures the user must enter valid information
            // before continuing to the next field.
            while (true)
            {
                // Uses the field index to find the correct
                // field name in the fields array.
                Console.Write("Indtast " + fields[field] + ": ");

                // Field 8 represents newsletter frequency.
                // Display the available options for this field.
                if (field == 8)
                {
                    Console.Write(
                        "(1 gang i året, 4 gange i året, 12 gange i året) "
                    );
                }

                // Reads the user's input.
                //
                // The ?? operator is called the
                // null-coalescing operator.
                //
                // If Console.ReadLine returns null,
                // an empty string is used instead.
                string input = Console.ReadLine() ?? "";

                // Initially, input is valid if it is not empty
                // and does not consist entirely of whitespace.
                //
                // The ! operator means NOT.
                bool valid = !string.IsNullOrWhiteSpace(input);

                // Temporary variable used when checking
                // whether input can be converted into an integer.
                int number;

                // Different fields require different
                // types of validation.
                switch (field)
                {
                    case 2:

                        // Field 2 is the email address.
                        // Calls our simple email validation method.
                        valid = ValidEmail(input);

                        break;

                    case 3:

                        // Field 3 is the phone number.
                        //
                        // The phone number must contain
                        // exactly eight characters.
                        //
                        // The && operator means AND.
                        // Both conditions must be true.
                        valid =
                            input.Length == 8 &&
                            ContainsOnlyDigits(input);

                        // Loop through all existing phone numbers.
                        // This prevents duplicate registrations.
                        for (int i = 0; i < phones.Length; i++)
                        {
                            // If the phone number already exists,
                            // the new input is considered invalid.
                            if (phones[i] == input)
                            {
                                valid = false;
                            }
                        }

                        break;

                    case 4:
                    case 6:

                        // Field 4 is age.
                        // Field 6 is postal code.
                        //
                        // Both fields use the same validation.
                        // The input must be a positive integer.
                        //
                        // TryParse checks whether the conversion
                        // is possible without causing an exception.
                        valid =
                            int.TryParse(input, out number) &&
                            number > 0;

                        break;

                    case 8:

                        // Field 8 is newsletter frequency.
                        //
                        // Only the values 1, 4 and 12 are accepted.
                        valid =
                            input == "1" ||
                            input == "4" ||
                            input == "12";

                        break;
                }

                // If the input passed validation,
                // return it to the method that called ReadField.
                //
                // Returning also stops the while loop.
                if (valid)
                {
                    return input;
                }

                // Display a specific error for phone numbers.
                if (field == 3)
                {
                    Console.WriteLine(
                        "Telefonnummer skal have 8 cifre " +
                        "og må ikke findes i systemet."
                    );
                }
                else
                {
                    // Display a general error for other fields.
                    Console.WriteLine("Ugyldigt input. Prøv igen.");
                }

                // The while loop repeats and asks the user
                // to enter the information again.
            }
        }


        // ==================================================
        // REGISTER A NEW USER
        // ==================================================

        // This method collects information about a new user.
        //
        // The information is temporarily stored in an array.
        // The user can review and edit the information
        // before confirming the registration.
        // ==================================================
        // REGISTER A NEW USER
        // ==================================================

        // This method handles the registration of new users.
        // The phone number is entered and validated first to
        // prevent registering a user who already exists.
        //
        // The remaining information is temporarily stored in
        // an array until the user confirms their registration.
        static void RegisterUser()
        {
            Console.Clear();
            Console.WriteLine("Registrer bruger\n");

            // Creates a temporary array with enough positions
            // to store every required registration field.
            //
            // Using a temporary array allows the user to edit
            // or cancel without modifying our existing user arrays.
            string[] values = new string[fields.Length];

            // Ask for the phone number before any other information.
            //
            // Index 3 represents the phone number.
            // ReadField(3) checks that the phone number contains
            // exactly 8 digits and does not already exist within our phones array.
            //
            // The registration cannot continue until a valid
            // and unique phone number has been entered.
            values[3] = ReadField(3);

            // Loop through all remaining registration fields.
            for (int i = 0; i < fields.Length; i++)
            {
                // Skip the phone number because it has
                // already been entered and validated.
                //
                // Continue skips the current iteration
                // and moves to the next position in the loop.
                if (i == 3)
                {
                    continue;
                }

                // Clear the console so the user only sees
                // the field they are currently entering.
                Console.Clear();
                Console.WriteLine("Registrer bruger\n");

                // ReadField asks for and validates the input.
                // The returned value is stored at the corresponding
                // index in our temporary values array.
                values[i] = ReadField(i);
            }

            // Keep displaying the confirmation screen until
            // the user confirms or cancels their registration.
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Kontroller oplysninger\n");

                // Loop through all registration fields and display
                // their names together with the entered values.
                //
                // We use i + 1 because array indexes start at 0,
                // but our menu options should start at 1.
                for (int i = 0; i < fields.Length; i++)
                {
                    Console.WriteLine(
                        $"{i + 1}. {fields[i]}: {values[i]}"
                    );
                }

                // Display the options for confirming
                // or cancelling the registration.
                Console.WriteLine(
                    "\n10. Afslut registrering\n" +
                    "0. Annuller"
                );

                // Stores the numerical menu choice entered
                // by the user through the ReadChoice method.
                int choice = ReadChoice();

                // If the user chooses 0, return exits this method
                // and takes the user back to the main menu.
                //
                // No information is added to our user arrays.
                if (choice == 0)
                {
                    return;
                }

                // Choices between 1 and 9 allow the user
                // to edit one of their registration fields.
                if (choice >= 1 && choice <= 9)
                {
                    Console.Clear();
                    Console.WriteLine("Rediger oplysninger\n");

                    // Subtract 1 from the menu choice to convert
                    // it into the corresponding array index.
                    //
                    // ReadField validates the new information
                    // before replacing the previous value.
                    //
                    // This also prevents duplicate phone numbers
                    // if the user decides to edit their phone number.
                    values[choice - 1] = ReadField(choice - 1);
                }

                // Choice 10 confirms the registration
                // and adds the new user to our existing arrays.
                else if (choice == 10)
                {
                    // The length of the existing array determines
                    // the index where the new user will be stored.
                    //
                    // For example, if we have 20 users,
                    // the new user will be stored at index 20.
                    int index = firstnames.Length;

                    // Arrays have a fixed size in C#.
                    // Array.Resize increases their size so that
                    // there is room for one additional user.
                    //
                    // The ref keyword allows Array.Resize to replace
                    // the original array with the resized array.
                    //
                    // Every array must be resized equally because
                    // information belonging to the same user
                    // must always share the same index.
                    Array.Resize(ref firstnames, index + 1);
                    Array.Resize(ref lastnames, index + 1);
                    Array.Resize(ref emails, index + 1);
                    Array.Resize(ref phones, index + 1);
                    Array.Resize(ref ages, index + 1);
                    Array.Resize(ref cities, index + 1);
                    Array.Resize(ref postalCodes, index + 1);
                    Array.Resize(ref addresses, index + 1);
                    Array.Resize(ref newsIntervals, index + 1);

                    // Transfer the temporarily stored information
                    // into our corresponding user arrays.
                    //
                    // All information is stored at the same index
                    // so that it belongs to the same user.
                    firstnames[index] = values[0];
                    lastnames[index] = values[1];
                    emails[index] = values[2];
                    phones[index] = values[3];

                    // int.Parse converts a string into an integer.
                    // This is necessary because ages is an int array,
                    // while our temporary values array stores strings.
                    ages[index] = int.Parse(values[4]);

                    cities[index] = values[5];
                    postalCodes[index] = values[6];
                    addresses[index] = values[7];

                    // Newsletter frequency is also stored as an
                    // integer and therefore requires conversion.
                    newsIntervals[index] = int.Parse(values[8]);

                    // Inform the user that their registration
                    // has been successfully completed.
                    Console.Clear();
                    Console.WriteLine("Brugeren er blevet registreret!");

                    // Pause gives the user time to read the message.
                    Pause();

                    // Exit the registration method and
                    // return to the main menu.
                    return;
                }

                // Handle menu choices that do not correspond
                // to any of our available options.
                else
                {
                    Console.WriteLine("Ugyldigt valg.");
                    Pause();
                }
            }
        }

        // ==================================================
        // SEARCH AND FILTER MENU
        // ==================================================
        // This method allows the administrator to search
        // for users based on different types of information.
        //
        // Multiple filters can be used at the same time.
        static void OpenUserSearchMenu()
        {
            // Creates an array containing one filter
            // for each available field.
            //
            // Initially, all positions contain null.
            // This means that no filters are active.
            string[] filters = new string[fields.Length];

            // Keep displaying the search menu until
            // the administrator chooses to return.
            while (true)
            {
                Console.Clear();

                Console.WriteLine("Find og filtrer brugere\n");

                // Loop through all available search fields.
                for (int i = 0; i < fields.Length; i++)
                {
                    // The ? and : symbols form a conditional
                    // operator, also called a ternary operator.
                    //
                    // If the filter is empty, display [Alle].
                    // Otherwise, display the current filter.
                    Console.WriteLine(
                        $"{i + 1}. {fields[i]}: " +
                        $"{(string.IsNullOrWhiteSpace(filters[i]) ? "[Alle]" : filters[i])}"
                    );
                }

                // Display additional menu options.
                Console.WriteLine(
                    "10. Vis brugere\n" +
                    "11. Nulstil filtre\n" +
                    "0. Tilbage"
                );

                // Read the administrator's selection.
                int choice = ReadChoice();

                // Option 0 returns to the main menu.
                if (choice == 0)
                {
                    return;
                }

                // Options 1 to 9 allow the administrator
                // to enter a filter for a specific field.
                if (choice >= 1 && choice <= 9)
                {
                    Console.WriteLine(
                        "Indtast filter " +
                        "(tomt felt fjerner filteret):"
                    );

                    // Store the entered filter at the
                    // corresponding array index.
                    //
                    // An empty string removes the filter.
                    filters[choice - 1] = Console.ReadLine() ?? "";
                }

                // Option 10 displays all matching users.
                else if (choice == 10)
                {
                    ShowMatchingUsers(filters);
                }

                // Option 11 resets every filter.
                else if (choice == 11)
                {
                    // Creates a new empty array,
                    // replacing the previous filter array.
                    filters = new string[fields.Length];
                }
                else
                {
                    Console.WriteLine("Ugyldigt valg.");

                    Pause();
                }
            }
        }


        // ==================================================
        // CHECK WHETHER A VALUE MATCHES A FILTER
        // ==================================================

        // This method receives two strings:
        //
        // value  = The information stored about a user.
        // filter = The text the administrator is searching for.
        //
        // The method returns true if the information matches
        // the filter, or if no filter has been entered.
        static bool Matches(string value, string filter)
        {
            // If the filter is empty, every value is accepted.
            //
            // Otherwise, IndexOf searches for the filter
            // inside the user's information.
            //
            // StringComparison.OrdinalIgnoreCase means that
            // uppercase and lowercase letters are treated equally.
            //
            // For example, searching for "john" will also
            // match "John" and "JOHN".
            //
            // IndexOf returns -1 if the text cannot be found.
            // A result greater than or equal to zero means
            // that the text was found.
            return
                string.IsNullOrWhiteSpace(filter) ||
                value.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase
                ) >= 0;
        }


        // ==================================================
        // FIND AND DISPLAY MATCHING USERS
        // ==================================================

        // This method receives the filters array from
        // the search menu.
        //
        // It performs three main tasks:
        //
        // 1. Finds all users that match the selected filters.
        // 2. Calculates the number of users and average age.
        // 3. Displays the matching users across multiple pages.
        //
        // No sorting is performed.
        // Users are displayed in their original array order.
        static void ShowMatchingUsers(string[] filters)
        {
            // Creates an integer array to store the indexes
            // of users that match the filters.
            //
            // Instead of copying all the user's information,
            // we only store their original array index.
            //
            // The maximum number of matches is equal
            // to the total number of registered users.
            int[] matches = new int[firstnames.Length];

            // Counts how many users match the filters.
            int count = 0;

            // Stores the combined age of all matching users.
            // This is used to calculate the average age later.
            int totalAge = 0;

            // Loop through every registered user.
            for (int i = 0; i < firstnames.Length; i++)
            {
                // Check whether the current user matches
                // all nine available filters.
                //
                // The && operator means AND.
                // Every condition must be true before
                // the user is added to the results.
                //
                // Text fields allow partial matches.
                // Age and newsletter frequency require
                // exact matches when a filter is entered.
                if (
                    Matches(firstnames[i], filters[0]) &&
                    Matches(lastnames[i], filters[1]) &&
                    Matches(emails[i], filters[2]) &&
                    Matches(phones[i], filters[3]) &&

                    (
                        string.IsNullOrWhiteSpace(filters[4]) ||
                        ages[i].ToString() == filters[4]
                    ) &&

                    Matches(cities[i], filters[5]) &&
                    Matches(postalCodes[i], filters[6]) &&
                    Matches(addresses[i], filters[7]) &&

                    (
                        string.IsNullOrWhiteSpace(filters[8]) ||
                        newsIntervals[i].ToString() == filters[8]
                    )
                )
                {
                    // Store the original index of the
                    // matching user in the matches array.
                    matches[count] = i;

                    // Increase the number of matching users.
                    //
                    // count++ is a shorter way of writing:
                    // count = count + 1;
                    count++;

                    // Add the current user's age to totalAge.
                    //
                    // += adds a value to an existing variable.
                    totalAge += ages[i];
                }
            }

            // ==================================================
            // PAGINATION VARIABLES
            // ==================================================

            // Stores the current page number.
            //
            // Pages start at index 0 internally,
            // meaning page 0 is the first page.
            int page = 0;

            // Determines how many users are displayed per page.
            int perPage = 12;

            // Calculates the total number of pages.
            //
            // Adding perPage - 1 before dividing ensures
            // that the result is rounded up.
            //
            // For example:
            // 20 matching users and 12 users per page
            // will result in 2 pages.
            int totalPages = (count + perPage - 1) / perPage;

            // Continue displaying the results until
            // the administrator chooses to return.
            while (true)
            {
                Console.Clear();

                // Calculate the average age.
                //
                // If count is greater than zero,
                // divide totalAge by count.
                //
                // Otherwise, use zero.
                //
                // This prevents division by zero.
                //
                // Because both variables are integers,
                // decimal places are discarded.
                int averageAge = count > 0 ? totalAge / count : 0;

                // Display statistics about the matching users.
                Console.WriteLine(
                    $"Antal brugere: {count}. " +
                    $"Gennemsnitsalder: {averageAge}"
                );

                // Check whether any users matched the filters.
                if (count == 0)
                {
                    Console.WriteLine(
                        "Ingen brugere matcher dine filtre."
                    );
                }
                else
                {
                    // string.Join combines all elements
                    // of an array into a single string.
                    //
                    // In this case, each field name is
                    // separated by a comma and a space.
                    Console.WriteLine(string.Join(", ", fields));

                    // Display only the users belonging
                    // to the current page.
                    //
                    // page * perPage calculates the starting
                    // position in the matches array.
                    //
                    // Math.Min returns the smaller of two values.
                    // This prevents the loop from accessing
                    // indexes beyond the number of matches.
                    for (
                        int j = page * perPage;
                        j < Math.Min((page + 1) * perPage, count);
                        j++
                    )
                    {
                        // Retrieve the original user index
                        // from the matches array.
                        //
                        // This index is then used to access
                        // the user's information in all arrays.
                        int i = matches[j];

                        // Display all information about
                        // the current matching user.
                        Console.WriteLine(
                            $"{firstnames[i]}, " +
                            $"{lastnames[i]}, " +
                            $"{emails[i]}, " +
                            $"{phones[i]}, " +
                            $"{ages[i]}, " +
                            $"{cities[i]}, " +
                            $"{postalCodes[i]}, " +
                            $"{addresses[i]}, " +
                            $"{newsIntervals[i]}"
                        );
                    }

                    // Display the current page number.
                    //
                    // Add one because page indexes start
                    // at zero, but displayed page numbers
                    // should start at one.
                    Console.WriteLine(
                        $"Side {page + 1} af {totalPages}"
                    );
                }

                // Display the available navigation options.
                //
                // Numbers are used instead of arrow keys.
                Console.WriteLine(
                    "1. Forrige side\n" +
                    "2. Næste side\n" +
                    "0. Tilbage"
                );

                // Read the administrator's selection.
                int choice = ReadChoice();

                // Option 0 returns to the search menu.
                if (choice == 0)
                {
                    return;
                }

                // Option 1 moves to the previous page.
                //
                // page > 0 prevents the administrator
                // from moving before the first page.
                if (choice == 1 && page > 0)
                {
                    // Decrease the page number by one.
                    page--;
                }

                // Option 2 moves to the next page.
                //
                // The second condition prevents the
                // administrator from moving past the last page.
                else if (choice == 2 && page + 1 < totalPages)
                {
                    // Increase the page number by one.
                    page++;
                }
                else
                {
                    // Display an error if the selected
                    // navigation option is unavailable.
                    Console.WriteLine(
                        "Valget er ikke tilgængeligt."
                    );

                    Pause();
                }
            }
        }
    }
}