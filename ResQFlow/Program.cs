using ResQFlow;

public class Program
{
    /*
    ==========================================================================================
        ACTUAL PARTS OF THE MAIN FILE
    ==========================================================================================
    */

    private class LoginCredentials
    {

        public string Username {get;}
        public string Password {get;}

        public LoginCredentials(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

    }



    private List<Operator> operators;
    private Operator? loggedUser;
    private DispatchSystem system;
    private const uint PAGE_SIZE = 5; // configures how many incidents are shown on information pages

    public Program(List<Operator> operators)
    {
        this.operators = operators;
        this.system = new DispatchSystem();
    }

    public static void Main(string[] args)
    {
        List<Operator> operators = new List<Operator>
        {
            new Operator("operator1", "test"),
            new Operator("operator2", "something"),
        };
        Program app = new Program(operators);
        app.RunApp();
    }


    /// <summary>
    /// Main function of the application
    /// </summary>
    private void RunApp()
    {
        if (!TryLoggingIn())
        {
            Environment.Exit(0);
        }
        showMainMenu();
    }


    private void ShowHeader(string headerName)
    {
        Console.WriteLine("====================");
        Console.WriteLine(headerName);
        Console.WriteLine("====================");
    }

    /// <summary>
    /// Controls the overall flow of logging in, such as the amount of retries, messages
    /// </summary>
    /// <returns>
    /// True if the user was logged in successfully, false othewise.
    /// </returns>
    private bool TryLoggingIn()
    {
        const uint MAX_TRIES = 3;
        uint currentTries = 0;
        while (currentTries < MAX_TRIES)
        {
            currentTries++;
            LoginCredentials credentials = ShowLogin();
            Operator? foundOperator = AttemptLogIn(credentials);

            if (foundOperator != null)
            {
                Console.WriteLine("====================");
                Console.WriteLine("You are logged in!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                this.loggedUser = foundOperator;
                return true;
            }
            if (currentTries < MAX_TRIES)
            {
                Console.WriteLine("====================");
                Console.WriteLine("Incorrect username or password");
                Console.WriteLine("Try again!");
                Console.ReadKey();

            }
        }

        Console.WriteLine("====================");
        Console.WriteLine("You have exceeded the number of tries");
        Console.WriteLine("Goodbye");
        return false;

    }

    /// <summary>
    /// Tries to find a valid operator given the credentials
    /// </summary>
    /// <param name="credentials">Credentials from the login</param>
    /// <returns>Found operator or null</returns>
    private Operator? AttemptLogIn(LoginCredentials credentials)
    {
        return this.operators.Find(op => op.Name == credentials.Username && op.Password == credentials.Password);
    }

    /// <summary>
    /// Shows the main login page. Allows the user to write his credentials.
    /// </summary>
    /// <returns>
    /// The login credentials obtained from the user
    /// </returns>
    private LoginCredentials ShowLogin()
    {

        Console.Clear();
        ShowHeader("LOGIN");
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        // password should preferably not be seen but due to the project simplicity this is ignored
        string password = Console.ReadLine() ?? "";
        return new LoginCredentials(username, password);
    }


    /// <summary>
    /// Returns the currently logged in users name.
    /// </summary>
    /// <remarks>Due to the logged in user being possibly null, this simplifies allows us to get
    /// the name without checking for null each time </remarks>
    private string GetLoggedUsername()
    {
        ArgumentNullException.ThrowIfNull(this.loggedUser);
        return this.loggedUser.Name;
    }

    /// <summary>
    /// Shows the main menu. The main entry point of the app where they can navigate to any
    /// other part or exit
    /// </summary>
    private void showMainMenu()
    {
        bool isRunning = true;

        while (isRunning)
        {
            bool callArrivedWhileWaiting = false;
            Action handleNewCall = () => callArrivedWhileWaiting = true;
            this.system.OnNewCallArrived += handleNewCall;

            Console.Clear();
            ShowHeader($"Welcome to the main menu---Logged in as: {GetLoggedUsername()}");
            Console.WriteLine("1. Show History");
            Console.WriteLine("2. Show Active Incidents");
            Console.WriteLine("3. Show Information");
            Console.WriteLine("4. Log Out");
            Console.WriteLine("0. Exit");
            Console.WriteLine("--------------------------");
            Console.Write("Pick an option: ");

            string input = ReadLineWithCallRefresh(ref callArrivedWhileWaiting);
            this.system.OnNewCallArrived -= handleNewCall;

            if (callArrivedWhileWaiting && string.IsNullOrEmpty(input))
            {
                continue;
            }

            if (!uint.TryParse(input, out uint number))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.ReadKey();
                continue;
            }

            switch (number)
            {
                case 0:
                    Console.WriteLine("Logging out...");
                    isRunning = false;
                    break;
                case 1:
                    ShowHistoryMenu();
                    break;
                case 2:
                    ShowActiveIncidentMenu();
                    break;
                case 3:
                    ShowInformationMenu();
                    break;
                case 4:
                    this.loggedUser = null;
                    isRunning = TryLoggingIn();
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter a valid number");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private string ReadLineWithCallRefresh(ref bool callArrivedWhileWaiting)
    {
        System.Text.StringBuilder buffer = new System.Text.StringBuilder();

        while (true)
        {
            this.system.UpdateIncidents();

            if (callArrivedWhileWaiting && buffer.Length == 0)
            {
                callArrivedWhileWaiting = false;
                return string.Empty;
            }

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return buffer.ToString();
                }
                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (buffer.Length > 0)
                    {
                        buffer.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    buffer.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }
            }
            else
            {
                System.Threading.Thread.Sleep(100);
            }
        }
    }


    /// <summary>
    /// Simplifies the process of asking for user input so it looks the same each time.
    /// </summary>
    /// <param name="question">What to ask the user?</param>
    /// <returns>Result from the user or empty string.</returns>
    private string GetUserInput(string question)
    {
        Console.WriteLine("--------------------------");
        Console.Write(question);
        return Console.ReadLine() ?? "";
    }

    /// <summary>
    /// Shows the menu that contains information about the application. Maybe credits?
    /// </summary>
    private void ShowInformationMenu()
    {
        Console.Clear();
        ShowHeader("App Information");
        Console.WriteLine("ResQFlow project for Semester 1 Software Engineering");
        Console.WriteLine("Credits: Group 1");
        Console.WriteLine("Richard, Rares, Camilla, Svetoslav, Fabio, Xenia");
        Console.WriteLine("Enter any key to return to main menu!");
        Console.ReadKey();
    }

    /// <summary>
    /// Shows all the incidents that are currently active. Allows the user to pick a specific incident
    /// to handle what to send to it
    /// </summary>
    private void ShowActiveIncidentMenu()
    {
        uint currentPage = 1;
        while (true)
        {
            IIncident[] activeIncidents = this.system.GetActiveIncidents().Cast<IIncident>().ToArray();
            Console.Clear();
            ShowHeader($"Active Incident---Logged in as: {GetLoggedUsername()}");
            if (activeIncidents.Length == 0)
            {
                Console.WriteLine("No Active incidents!");
                Console.ReadKey();
                return;
            }


            var (startIndex, endIndex) = ShowPaginatedResults(activeIncidents, currentPage, (incident, number) =>
            {
                string rejectedTag = incident.IsRejected ? " [REJECTED]" : "";
                Console.WriteLine($"{number}: #{incident.Id} - {incident.Title} | {incident.Status} ({incident.AssignedPriority}){rejectedTag}");
            });
            Console.WriteLine("0: Exit to Main menu");
            string input = GetUserInput("Pick an option: ");
            if (!uint.TryParse(input, out uint choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;
                case PAGE_SIZE + 1:
                    if (currentPage > 1) currentPage--;
                    break;
                case PAGE_SIZE + 2:
                    if (endIndex < activeIncidents.Length) currentPage++;
                    break;
                default:
                    if (choice <= endIndex - startIndex)
                    {
                        IIncident selectedIncident = activeIncidents[startIndex + choice - 1];
                        ShowIncidentDispatchMenu(selectedIncident);
                    } else
                    {
                        Console.WriteLine("Invalid input");
                        Console.ReadKey();
                    }
                    break;
            }
        }
    }

    private List<EmergencyUnit> SelectUnits(
        EmergencyUnit[] units)
    {
        uint currentPage = 1;
        var selectedUnits = new List<EmergencyUnit>();

        while (true)
        {
            Console.Clear();
            ShowHeader("Available Units");

            if (units.Length == 0)
            {
                Console.WriteLine("No units available.");
                Console.ReadKey();
                return selectedUnits;
            }

            Console.WriteLine("0. Confirm selection");
            Console.WriteLine("--------------------------------");

            var (startIndex, endIndex) = ShowPaginatedResults(
                units,
                currentPage,
                (unit, number) =>
                {
                    string status = selectedUnits.Contains(unit) ? "[SELECTED]" : "";
                    Console.WriteLine(
                        $"{number}. ID: {unit.unitId} | {unit.GetType().Name} | {unit.plate} | {status}"
                    );
                }
            );

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Selected units: {selectedUnits.Count}");
            Console.WriteLine("Enter unit numbers separated by commas (e.g. 1, 3, 5).");
            string input = GetUserInput("Selection: ");

            if (input == "0")
                return selectedUnits;

            if (input == (PAGE_SIZE + 1).ToString())
            {
                if (currentPage > 1)
                    currentPage--;

                continue;
            }

            if (input == (PAGE_SIZE + 2).ToString())
            {
                if (endIndex < units.Length)
                    currentPage++;

                continue;
            }

            foreach (string selection in input.Split(','))
            {
                if (!uint.TryParse(selection.Trim(), out uint choice))
                    continue;

                if (choice < 1 || choice > endIndex - startIndex)
                    continue;

                EmergencyUnit unit = units[(int)(startIndex + choice - 1)];

                if (!selectedUnits.Contains(unit))
                    selectedUnits.Add(unit);
                else
                    selectedUnits.Remove(unit);
            }
        }
    }

    private void ShowIncidentDispatchMenu(IIncident incident)
    {
        while (true)
        {
            Console.Clear();

            ShowHeader($"Dispatch Management - Incident #{incident.Id}");
            ShowIncidentInformation(incident);
            Console.WriteLine("--------------------------------");

            if (incident.Status == IncidentStatus.FINISHED || incident.IsRejected)
            {
                Console.WriteLine("This incident is closed. Press any key to go back...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("1: Assign units");
            Console.WriteLine("2: Remove assigned units");
            Console.WriteLine("3: Assign priority (1-4)");
            Console.WriteLine("0: Return to active incidents");

            string input = GetUserInput("Pick an option: ");

            if (!uint.TryParse(input, out uint choice))
            {
                Console.WriteLine("Invalid input.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;

                case 1:
                { /* C# for some reason doesn't allow you to declare variables with the same name between cases as it
                 doesn't consider these cases to be different scopes. Adding brackets fixes this leading to the
                 weirdest syntax I have ever seen in coding... */
                    // Prompt for priority if still unassigned
                    if (incident.AssignedPriority == "Unassigned")
                    {
                        AssignIncidentPriority(incident);
                        // if the user selects wrong input. just go back rather than allowing the user to continue
                        if (incident.AssignedPriority == "Unassigned") break;
                    }

                    // Assign units
                    EmergencyUnit[] units = this.system.GetAvailableUnits();
                    // updates the system, so the incident may have just finished
                    if (incident.Status == IncidentStatus.FINISHED)
                    {
                        Console.WriteLine("This incident has already been finished. No units can be assigned.");
                        Console.ReadKey();
                        return;
                    }
                    List<EmergencyUnit> pickedUnits = SelectUnits(units);
                    if (pickedUnits.Count == 0) break;
                    if (incident is Incident concreteIncident)
                    {
                        // this repeats in case 2 so that's why the case comment at the top
                        Dispatch? dispatch = this.system.GetDispatchById((uint)incident.Id);
                        if (dispatch != null)
                        {
                            // if dispatch was already done, add units to it rather than trying to create a new one
                            pickedUnits.ForEach((EmergencyUnit unit) => dispatch.assignUnit(unit));
                        } else
                        {
                            this.system.CreateDispatch(concreteIncident, pickedUnits);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Unsupported incident type.");
                        Console.ReadKey();
                    }
                    break;
                }
                case 2:
                {
                    Dispatch? dispatch = this.system.GetDispatchById((uint)incident.Id);
                    if (dispatch == null)
                    {
                        Console.WriteLine("No dispatch exists for this incident yet.");
                        Console.ReadKey();
                        break;
                    }
                    ShowRemoveUnits(dispatch);
                    break;
                }
                case 3:
                    AssignIncidentPriority(incident);
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void AssignIncidentPriority(IIncident incident)
    {
        Console.WriteLine("Priority Levels: 1 (Critical) | 2 (High) | 3 (Medium) | 4 (Low)");
        string priorityInput = GetUserInput("Enter priority (1-4): ");

        if (int.TryParse(priorityInput, out int priority) && priority >= 1 && priority <= 4)
        {
            incident.SetAssignedPriority($"Priority {priority}");
            Console.WriteLine($"Priority updated to {incident.AssignedPriority}.");
        }
        else
        {
            Console.WriteLine("Invalid priority. Please enter a number from 1 to 4.");
        }

        Console.ReadKey();
    }

    private void ShowRemoveUnits(Dispatch dispatch)
    {
        uint currentPage = 1;
        var selectedUnits = new List<EmergencyUnit>();

        while (true)
        {
            Console.Clear();
            ShowHeader($"Remove Units - Incident #{dispatch.incident.Id}");

            if (dispatch.assignedUnits.Count == 0)
            {
                Console.WriteLine("No units assigned to this incident.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("0. Confirm removal");
            Console.WriteLine("--------------------------------");

            var (startIndex, endIndex) = ShowPaginatedResults(
                dispatch.assignedUnits.ToArray(),
                currentPage,
                (unit, number) =>
                {
                    string status = selectedUnits.Contains(unit)
                        ? "[MARKED FOR REMOVAL]"
                        : "";

                    Console.WriteLine(
                        $"{number}. ID: {unit.unitId} | {unit.GetType().Name} | {unit.plate} {status}"
                    );
                }
            );

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Units marked for removal: {selectedUnits.Count}");
            Console.WriteLine("Enter unit numbers separated by commas (e.g. 1, 3, 5).");

            string input = GetUserInput("Selection: ");

            if (input == "0")
            {
                if (selectedUnits.Count == 0)
                    return;

                // Perform the actual removal
                foreach (EmergencyUnit unit in selectedUnits)
                {
                    dispatch.ComeBackUnit(unit);
                }

                return;
            }

            if (input == (PAGE_SIZE + 1).ToString())
            {
                if (currentPage > 1)
                    currentPage--;

                continue;
            }

            if (input == (PAGE_SIZE + 2).ToString())
            {
                if (endIndex < dispatch.assignedUnits.Count)
                    currentPage++;

                continue;
            }

            foreach (string selection in input.Split(','))
            {
                if (!uint.TryParse(selection.Trim(), out uint choice))
                    continue;

                if (choice < 1 || choice > endIndex - startIndex)
                    continue;

                EmergencyUnit unit = dispatch.assignedUnits[
                    (int)(startIndex + choice - 1)
                ];

                if (!selectedUnits.Contains(unit))
                    selectedUnits.Add(unit);
                else
                    selectedUnits.Remove(unit);
            }
        }
    }

    private void ShowIncidentInformation(IIncident incident)
    {
        Console.WriteLine($"ID: {incident.Id}");
        Console.WriteLine($"Title: {incident.Title}");
        Console.WriteLine($"Location: {incident.Location}");
        Console.WriteLine($"Priority: {incident.AssignedPriority}");
        Console.WriteLine($"Status: {incident.Status}");
        Console.WriteLine($"Rejected: {incident.IsRejected}");
        Console.WriteLine($"Caller: {incident.CallerName} ({incident.CallerPhone})");
        Console.WriteLine($"Call Time: {incident.CallTimestamp}");
        Console.WriteLine($"Description: {incident.Description}");
        Console.WriteLine($"Dispatch Notes: {incident.DispatchNotes}");
    }

    /// <summary>
    /// Function that takes in array of anything and creates a paging functionality with it
    /// </summary>
    /// <returns>The start index from where the page starts
    /// The end index from where the page ends</returns>
    private (uint StartIndex, uint EndIndex) ShowPaginatedResults<T>(
        T[] results,
        uint pageNum,
        Action<T, uint> displayItem,
        uint itemsPerPage = PAGE_SIZE
        )
    {
        if (results == null || results.Length == 0 || itemsPerPage == 0) return (0,0);

        uint pageCount = (uint) Math.Ceiling(results.Length / (double) itemsPerPage);

        // invalid page number
        if (pageNum < 1 || pageNum > pageCount)
        {
            return (0, 0);
        }

        uint startIndex = (uint)((pageNum - 1) * PAGE_SIZE);
        uint endIndex = (uint) Math.Min(startIndex + PAGE_SIZE, results.Length);
        for (uint i = startIndex; i < endIndex; i++)
        {
            displayItem(results[i], i - startIndex + 1);
        }

        if (pageNum > 1)
        {
            Console.WriteLine($"{PAGE_SIZE + 1}. Previous Page");
        }

        if (pageNum < pageCount)
        {
            Console.WriteLine($"{PAGE_SIZE + 2}. Next Page");
        }

        return (startIndex, endIndex);

    }

    /// <summary>
    /// Shows all the incidents that have been handled. Allows the user to pick a specific incident
    /// to show more information about it.
    /// </summary>
    private void ShowHistoryMenu()
    {
        uint currentPage = 1;
        IIncident[] finishedIncidents = this.system.GetFinishedIncidents().Cast<IIncident>().ToArray();
        while (true)
        {
            Console.Clear();
            ShowHeader($"History---Logged in as: {GetLoggedUsername()}");
            if (finishedIncidents.Length == 0)
            {
                Console.WriteLine("No finished incidents yet!");
                Console.ReadKey();
                return;
            }


            var (startIndex, endIndex) = ShowPaginatedResults(finishedIncidents, currentPage, (incident, number) =>
            {
                Console.WriteLine($"{number}: #{incident.Id} - {incident.Title} ({incident.CallTimestamp})");
            });
            Console.WriteLine("0: Exit to Main menu");
            string input = GetUserInput("Pick an option: ");
            if (!uint.TryParse(input, out uint choice))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;
                case PAGE_SIZE + 1:
                    if (currentPage > 1) currentPage--;
                    break;
                case PAGE_SIZE + 2:
                    if (endIndex < finishedIncidents.Length) currentPage++;
                    break;
                default:
                    if (choice <= endIndex - startIndex)
                    {
                        IIncident selectedIncident = finishedIncidents[startIndex + choice - 1];
                        Console.Clear();
                        ShowHeader($"Incident #{selectedIncident.Id}---Logged in as: {GetLoggedUsername()}");
                        ShowIncidentInformation(selectedIncident);
                        Console.WriteLine("Enter any key to return to the previous menu...");
                        Console.ReadKey();
                    } else
                    {
                        Console.WriteLine("Invalid input");
                        Console.ReadKey();
                    }
                    break;
            }
        }
    }
}