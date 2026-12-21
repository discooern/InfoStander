using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace InfoStander
{
    internal class Program
    {
        // This program was developed using C#.
        // It uses OOP principles to create a simple user management system with a console-based interface.
        // It uses all the basic programming principles such as variables, loops, conditionals, and functions to create a functional program.
        // The program allows users to log in, register, view all users, manage news subscriptions, and exit the application.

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

        // This is a static list this means it can be accessed outside the context on the Main
        static List<UserModel> users = new List<UserModel>();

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
                    case ConsoleKey.UpArrow:
                        // Decrease our index
                        selectedIndex--;

                        // If the index is below our range we loop around and set it to the last item in the sequence
                        if (selectedIndex < 0)
                        {
                            selectedIndex = options.Length - 1;
                        }
                        break;

                    case ConsoleKey.DownArrow:
                        // Increase our index
                        selectedIndex++;

                        // If the index is above our range we loop around and set it to the first item in the sequence
                        if (selectedIndex >= options.Length)
                        {
                            selectedIndex = 0;
                        }
                        break;

                    case ConsoleKey.Enter:
                        switch (selectedIndex)
                        {
                            case 0:
                                RegisterUser();
                                break;

                            // Show menu for user list
                            case 1:
                                if (VerifyPassword())
                                {
                                    OpenUserSearchMenu();
                                }
                                break;

                            // Closes the program by changing the programRunning variable to false
                            case 2:
                                programRunning = false;
                                break;
                        }
                        break;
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
            string password = Console.ReadLine();
            if (password != adminPassword)
            {
                Console.WriteLine("Forkert adgangskode. Tryk på en tast for at vende tilbage til hovedmenuen.");
                Console.ReadKey();
                return false;
            }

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

            // Stores the filter values
            string[] filterValues = new string[filterFields.Length];

            // Selected menu index
            int selectedIndex = 0;

            // Controls whether the filter menu is running
            bool menuRunning = true;

            while (menuRunning)
            {
                Console.Clear();

                Console.WriteLine("Find og filtrer brugere");
                Console.WriteLine();
                Console.WriteLine("Brug piletasterne til at navigere.");
                Console.WriteLine("Tryk ENTER for at redigere et filter.");
                Console.WriteLine();

                // Draw filter fields
                for (int i = 0; i < filterFields.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(" > ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.Write($"{filterFields[i]}: ");

                    if (!string.IsNullOrWhiteSpace(filterValues[i]))
                    {
                        Console.Write(filterValues[i]);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[Alle]");
                    }

                    Console.ResetColor();
                    Console.WriteLine();
                }

                Console.WriteLine();

                // Vis brugere option
                if (selectedIndex == filterFields.Length)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    Console.Write("   ");
                }

                Console.WriteLine("Vis brugere");
                Console.ResetColor();

                // Reset filters option
                if (selectedIndex == filterFields.Length + 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    Console.Write("   ");
                }

                Console.WriteLine("Nulstil filtre");
                Console.ResetColor();

                // Back option
                if (selectedIndex == filterFields.Length + 2)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    Console.Write("   ");
                }

                Console.WriteLine("Tilbage");
                Console.ResetColor();

                // Read keyboard input
                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;

                        if (selectedIndex < 0)
                            selectedIndex = filterFields.Length + 2;

                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex++;

                        if (selectedIndex > filterFields.Length + 2)
                            selectedIndex = 0;

                        break;

                    case ConsoleKey.Enter:

                        // Edit selected filter
                        if (selectedIndex < filterFields.Length)
                        {
                            Console.Clear();

                            Console.WriteLine($"Indtast {filterFields[selectedIndex]}:");
                            Console.WriteLine("(Lad feltet være tomt for at fjerne filteret)");
                            Console.WriteLine();

                            filterValues[selectedIndex] = Console.ReadLine();
                        }

                        // Show users
                        else if (selectedIndex == filterFields.Length)
                        {

                            // Create an empty list to store users matching the filters
                            List<UserModel> filteredUsers = new List<UserModel>();

                            // Loop through all users
                            for (int i = 0; i < users.Count; i++)
                            {
                                // Get the current user
                                UserModel user = users[i];

                                // Assume the user matches until a filter proves otherwise
                                bool matchesFilters = true;

                                // Firstname
                                if (!string.IsNullOrWhiteSpace(filterValues[0]) &&
                                    user.Firstname.IndexOf(filterValues[0], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Lastname
                                if (!string.IsNullOrWhiteSpace(filterValues[1]) &&
                                    user.Lastname.IndexOf(filterValues[1], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Email
                                if (!string.IsNullOrWhiteSpace(filterValues[2]) &&
                                    user.Email.IndexOf(filterValues[2], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Phone number
                                if (!string.IsNullOrWhiteSpace(filterValues[3]) &&
                                    !user.PhoneNumber.Contains(filterValues[3]))
                                {
                                    matchesFilters = false;
                                }

                                // Age
                                if (!string.IsNullOrWhiteSpace(filterValues[4]) &&
                                    user.Age.ToString() != filterValues[4])
                                {
                                    matchesFilters = false;
                                }

                                // City
                                if (!string.IsNullOrWhiteSpace(filterValues[5]) &&
                                    user.City.IndexOf(filterValues[5], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Postal code
                                if (!string.IsNullOrWhiteSpace(filterValues[6]) &&
                                    !user.PostalCode.Contains(filterValues[6]))
                                {
                                    matchesFilters = false;
                                }

                                // Address
                                if (!string.IsNullOrWhiteSpace(filterValues[7]) &&
                                    user.Address.IndexOf(filterValues[7], StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    matchesFilters = false;
                                }

                                // Newsletter interval
                                if (!string.IsNullOrWhiteSpace(filterValues[8]) &&
                                    user.NewsInterval.ToString() != filterValues[8])
                                {
                                    matchesFilters = false;
                                }

                                // If all filters match, add the user to the filtered list
                                if (matchesFilters)
                                {
                                    filteredUsers.Add(user);
                                }
                            }

                            filteredUsers = SortUsersByFirstname(filteredUsers);

                            // Display the filtered users
                            ShowPaginatedUsers(filteredUsers);
                        }

                        // Reset filters
                        else if (selectedIndex == filterFields.Length + 1)
                        {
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

        static List<UserModel> SortUsersByFirstname(List<UserModel> filteredUsers)
        {
            // Loop through the list
            for (int i = 0; i < filteredUsers.Count - 1; i++)
            {
                // Compare each user with the next user
                for (int j = 0; j < filteredUsers.Count - i - 1; j++)
                {
                    // Compare first names alphabetically
                    if (string.Compare(
                        filteredUsers[j].Firstname,
                        filteredUsers[j + 1].Firstname,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Swap the two users
                        UserModel temp = filteredUsers[j];

                        filteredUsers[j] = filteredUsers[j + 1];

                        filteredUsers[j + 1] = temp;
                    }
                }
            }

            return filteredUsers;
        }

        // Displays a user list in a paginated format, allowing navigation through pages of users.
        static void ShowPaginatedUsers(List<UserModel> filteredUsers)
        {
            int currentPage = 0;
            int usersPerPage = 12;

            int totalPages = (int)Math.Ceiling(
                filteredUsers.Count / (double)usersPerPage
            );

            bool viewingResults = true;

            while (viewingResults)
            {
                Console.Clear();

                Console.WriteLine("Brugere");
                Console.WriteLine();

                int totalAge = 0;
                int userCount = filteredUsers.Count;
                for (int i = 0; i < filteredUsers.Count(); i++)
                {
                    totalAge += filteredUsers[i].Age;
                }   
                int averageAge = userCount > 0 ? totalAge / userCount : 0;

                Console.WriteLine($"Antal brugere fundet: {filteredUsers.Count}. Gennemsnits alder på brugere: {averageAge}");
                Console.WriteLine("Fornavn, Efternavn, Email, Telefon, Alder, By, Postnummer, Adresse, Nyheds interval");
                Console.WriteLine();

                if (filteredUsers.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ingen brugere matcher dine filtre.");
                    Console.ResetColor();
                }
                else
                {
                    // Calculate which users should be displayed
                    int startIndex = currentPage * usersPerPage;

                    int endIndex = Math.Min(
                        startIndex + usersPerPage,
                        filteredUsers.Count
                    );

                    // Display users on the current page
                    for (int i = startIndex; i < endIndex; i++)
                    {
                        UserModel user = filteredUsers[i];

                        Console.WriteLine(
                            $"{user.Firstname}, {user.Lastname}, " +
                            $"{user.Email}, {user.PhoneNumber}, " +
                            $"{user.Age}, {user.City}, " +
                            $"{user.PostalCode}, {user.Address}, " +
                            $"{user.NewsInterval}"
                        );
                    }

                    Console.WriteLine();
                    Console.WriteLine($"Side {currentPage + 1} af {totalPages}");
                }

                Console.WriteLine();
                Console.WriteLine("Brug venstre/højre piletast til at skifte side.");
                Console.WriteLine("Tryk ESC for at gå tilbage til filtrene.");

                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.LeftArrow:

                        if (currentPage > 0)
                            currentPage--;

                        break;

                    case ConsoleKey.RightArrow:

                        if (currentPage < totalPages - 1)
                            currentPage++;

                        break;

                    case ConsoleKey.Escape:
                        viewingResults = false;
                        break;
                }
            }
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

            while (!validPhoneNumber)
            {
                Console.Clear();

                Console.WriteLine("Registrer bruger");
                Console.WriteLine();
                Console.WriteLine("Indtast telefon nummer:");

                string phoneNumberInput = Console.ReadLine();

                // Check phone number format
                if (string.IsNullOrWhiteSpace(phoneNumberInput) ||
                    phoneNumberInput.Length != 8 ||
                    !phoneNumberInput.All(char.IsDigit))
                {
                    Console.WriteLine("Fejl: Telefon nummeret skal være 8 cifre langt og kun indeholde tal!");
                    Console.WriteLine("Tryk på en tast for at prøve igen...");
                    Console.ReadKey();
                    continue;
                }

                // Check if phone number already exists
                bool userFound = false;

                for (int i = 0; i < users.Count; i++)
                {
                    if (users[i].PhoneNumber == phoneNumberInput)
                    {
                        userFound = true;
                        break;
                    }
                }

                if (userFound)
                {
                    Console.WriteLine("Fejl: Brugeren findes allerede i systemet!");
                    Console.WriteLine("Tryk på en tast for at prøve igen...");
                    Console.ReadKey();
                }
                else
                {
                    createdUser.PhoneNumber = phoneNumberInput;
                    validPhoneNumber = true;
                }
            }

            // Stores the input values
            string[] inputValues = new string[inputsNeeded.Length];

            int selectedIndex = 0;
            bool registrationInProgress = true;

            while (registrationInProgress)
            {
                Console.Clear();

                Console.WriteLine("Registrer bruger");
                Console.WriteLine();
                Console.WriteLine("Brug piletasterne til at navigere.");
                Console.WriteLine("Tryk ENTER for at redigere et felt.");
                Console.WriteLine();

                Console.WriteLine("   Telefon nummer: " + createdUser.PhoneNumber);

                // Display registration fields
                for (int i = 0; i < inputsNeeded.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(" > ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.Write($"{inputsNeeded[i]}: ");

                    if (!string.IsNullOrEmpty(inputValues[i]))
                    {
                        Console.Write(inputValues[i]);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[Ikke udfyldt]");
                    }

                    Console.ResetColor();
                    Console.WriteLine();
                }

                // Complete registration option
                Console.WriteLine();

                if (selectedIndex == inputsNeeded.Length)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" > ");
                }
                else
                {
                    Console.Write("   ");
                }

                Console.WriteLine("Afslut registrering");
                Console.ResetColor();

                // Keyboard navigation
                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:

                        selectedIndex--;

                        if (selectedIndex < 0)
                            selectedIndex = inputsNeeded.Length;

                        break;

                    case ConsoleKey.DownArrow:

                        selectedIndex++;

                        if (selectedIndex > inputsNeeded.Length)
                            selectedIndex = 0;

                        break;

                    case ConsoleKey.Enter:

                        // Edit selected field
                        if (selectedIndex < inputsNeeded.Length)
                        {
                            bool validInput = false;

                            while (!validInput)
                            {
                                Console.Clear();

                                Console.WriteLine($"Indtast {inputsNeeded[selectedIndex]}:");

                                string input = Console.ReadLine();

                                switch (selectedIndex)
                                {
                                    // Age
                                    case 2:

                                        if (int.TryParse(input, out int age) && age > 0)
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Fejl: Alder skal være et gyldigt tal!");
                                        }

                                        break;

                                    // Postal code
                                    case 4:

                                        if (int.TryParse(input, out int postalCode) && postalCode > 0)
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Fejl: Postnummer skal være et gyldigt tal!");
                                        }

                                        break;

                                    // Email
                                    case 6:

                                        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                                        if (Regex.IsMatch(input ?? "", emailPattern))
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Fejl: Indtast en gyldig email adresse!");
                                        }

                                        break;

                                    // Newsletter interval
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

                                    // All other fields
                                    default:

                                        if (!string.IsNullOrWhiteSpace(input))
                                        {
                                            validInput = true;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Fejl: Feltet må ikke være tomt!");
                                        }

                                        break;
                                }

                                if (validInput)
                                {
                                    inputValues[selectedIndex] = input;
                                }
                                else
                                {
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
                            if (inputValues.Any(value => string.IsNullOrWhiteSpace(value)))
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

                                // Add user to the list
                                users.Add(createdUser);

                                registrationInProgress = false;

                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Brugeren er blevet registreret!");
                                Console.ResetColor();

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
        static List<UserModel> GenerateDummyUsers(int amount)
        {
            // Create a random object
            Random random = new Random();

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
                "Jørgensen", "Christiansen", "Rasmussen"
            };

            string[] cities =
            {
                "Copenhagen", "Aarhus", "Odense", "Billund",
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

            int[] newsIntervals = { 12, 4, 1 };
            List<UserModel> tmpUsers = new List<UserModel>();

            // Generate the requested amount of users
            for (int i = 0; i < amount; i++)
            {
                // Select random names
                string firstname = firstnames[random.Next(firstnames.Length)];
                string lastname = lastnames[random.Next(lastnames.Length)];

                // Generate an email address
                string email = $"{firstname}.{lastname}{users.Count + 1}@example.com".ToLowerInvariant();

                // Generate a unique phone number
                string phoneNumber = (10000000 + users.Count).ToString();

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

                // Add the new user to our list
                tmpUsers.Add(newUser);
            }

            return tmpUsers;
        }

        #endregion
    }
}
