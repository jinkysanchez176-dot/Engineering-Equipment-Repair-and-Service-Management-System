
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Globalization;

class Account
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    public bool IsActive { get; set; }
    public string Department { get; set; }

    public Account(string username, string passwordHash, string role, string department = "")
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        Department = department;
        IsActive = true;
    }
}

class RepairRecord
{
    public int RecordId { get; set; }
    public string TrackingCode { get; set; }
    public string RequesterType { get; set; }
    public string RequesterName { get; set; }
    public string Department { get; set; }
    public string ServiceType { get; set; }
    public string Problem { get; set; }
    public string Description { get; set; }
    public string AssignedTo { get; set; }
    public string Status { get; set; }
    public string LatestUpdate { get; set; }
    public string RepairActions { get; set; }
    public string Diagnosis { get; set; }
    public string PartsReplaced { get; set; }
    public DateTime DateSubmitted { get; set; }

    public RepairRecord()
    {
        Status = "Pending";
        LatestUpdate = "Your request is awaiting assessment.";
        RepairActions = "Not yet recorded";
        Diagnosis = "Not yet determined";
        PartsReplaced = "None";
    }

    public void DisplayRecord()
    {
        Console.WriteLine("\nRecord ID: " + RecordId);
        Console.WriteLine("Requester: " + RequesterName);
        Console.WriteLine("Requester Type: " + RequesterType);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("Service: " + ServiceType);
        Console.WriteLine("Problem: " + Problem);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Assigned To: " + AssignedTo);
        Console.WriteLine("Status: " + Status);
        Console.WriteLine("Date Submitted: " + DateSubmitted.ToString("dd/MM/yyyy"));
        Console.WriteLine("Latest Update: " + LatestUpdate);
        Console.WriteLine("Diagnosis: " + Diagnosis);
        Console.WriteLine("Repair Actions: " + RepairActions);
        Console.WriteLine("Parts Replaced: " + PartsReplaced);
        Console.WriteLine("-----------------------------------");
    }
}

class RepairUpdate
{
    public int RecordId { get; set; }
    public DateTime UpdateDate { get; set; }
    public string UpdatedBy { get; set; }
    public string Action { get; set; }
    public string Details { get; set; }

    public RepairUpdate(int recordId, DateTime updateDate, string updatedBy, string action, string details)
    {
        RecordId = recordId;
        UpdateDate = updateDate;
        UpdatedBy = updatedBy;
        Action = action;
        Details = details;
    }
}

class FileManager
{
    private static string folderPath = @"C:\Users\liezl\Cpe txt\Computer and Machines Troubleshooting System";

    private static string recordsFile = @"C:\Users\liezl\Cpe txt\Computer and Machines Troubleshooting System\RepaireRecords.txt";

    private static string accountsFile = @"C:\Users\liezl\Cpe txt\Computer and Machines Troubleshooting System\Accounts.txt";

    private static string historyFile = @"C:\Users\liezl\Cpe txt\Computer and Machines Troubleshooting System\RepaireUpdate.txt";

    private static string Encode(string value)
    {
        return Convert.ToBase64String(
            Encoding.UTF8.GetBytes(value ?? "")
        );
    }

    private static string Decode(string value)
    {
        return Encoding.UTF8.GetString(
            Convert.FromBase64String(value)
        );
    }

    public static void InitializeFiles()
    {
        Directory.CreateDirectory(folderPath);

        if (!File.Exists(recordsFile))
            File.Create(recordsFile).Close();

        if (!File.Exists(accountsFile))
            File.Create(accountsFile).Close();

        if (!File.Exists(historyFile))
            File.Create(historyFile).Close();
    }

    private static string CleanField(string value)
    {
        return (value ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
    }

    private static string GetValue(string field)
    {
        int separator = field.IndexOf(':');

        if (separator < 0)
            return field.Trim();

        return field.Substring(separator + 1).Trim();
    }

    public static void SaveRecords(List<RepairRecord> records)
    {
        List<string> lines = new List<string>();

        foreach (RepairRecord record in records)
        {
            string line =
                "ID: " + record.RecordId +
                " | Tracking Code: " + CleanField(record.TrackingCode) +
                " | Requester Type: " + CleanField(record.RequesterType) +
                " | Name: " + CleanField(record.RequesterName) +
                " | Department: " + CleanField(record.Department) +
                " | Service: " + CleanField(record.ServiceType) +
                " | Problem: " + CleanField(record.Problem) +
                " | Description: " + CleanField(record.Description) +
                " | Assigned To: " + CleanField(record.AssignedTo) +
                " | Status: " + CleanField(record.Status) +
                " | Latest Update: " + CleanField(record.LatestUpdate) +
                " | Repair Actions: " + CleanField(record.RepairActions) +
                " | Date: " + record.DateSubmitted.ToString("dd/MM/yyyy") +
                " | Diagnosis: " + CleanField(record.Diagnosis) +
                " | Parts Replaced: " + CleanField(record.PartsReplaced);

            lines.Add(line);
        }

        File.WriteAllLines(recordsFile, lines);
    }

    public static List<RepairRecord> LoadRecords()
    {
        List<RepairRecord> records = new List<RepairRecord>();

        foreach (string line in File.ReadAllLines(recordsFile))
        {
            try
            {
                string[] parts = line.Split('|');
                RepairRecord record = new RepairRecord();

                if (parts[1].Trim().StartsWith("Tracking Code:"))
                {
                    record.RecordId = int.Parse(GetValue(parts[0]));
                    record.TrackingCode = GetValue(parts[1]);
                    record.RequesterType = GetValue(parts[2]);
                    record.RequesterName = GetValue(parts[3]);
                    record.Department = GetValue(parts[4]);
                    record.ServiceType = GetValue(parts[5]);
                    record.Problem = GetValue(parts[6]);
                    record.Description = GetValue(parts[7]);
                    record.AssignedTo = GetValue(parts[8]);
                    record.Status = GetValue(parts[9]);
                    record.LatestUpdate = GetValue(parts[10]);
                    record.RepairActions = GetValue(parts[11]);
                    record.DateSubmitted = DateTime.ParseExact(
                        GetValue(parts[12]),
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture
                    );

                    if (parts.Length > 13)
                        record.Diagnosis = GetValue(parts[13]);

                    if (parts.Length > 14)
                        record.PartsReplaced = GetValue(parts[14]);
                }
                else
                {
                    record.RecordId = int.Parse(parts[0]);
                    record.TrackingCode = Decode(parts[1]);
                    record.RequesterType = Decode(parts[2]);
                    record.RequesterName = Decode(parts[3]);
                    record.Department = Decode(parts[4]);
                    record.ServiceType = Decode(parts[5]);
                    record.Problem = Decode(parts[6]);
                    record.Description = Decode(parts[7]);
                    record.AssignedTo = Decode(parts[8]);
                    record.Status = Decode(parts[9]);
                    record.LatestUpdate = Decode(parts[10]);
                    record.RepairActions = Decode(parts[11]);
                    record.DateSubmitted = DateTime.Parse(parts[12]);
                }

                records.Add(record);
            }
            catch
            {
                Console.WriteLine("A repair record could not be loaded.");
            }
        }

        return records;
    }

    public static void SaveHistory(List<RepairUpdate> updates)
    {
        List<string> lines = new List<string>();

        foreach (RepairUpdate update in updates)
        {
            string line =
                "PLAIN|" +
                update.RecordId + "|" +
                update.UpdateDate.ToString("o") + "|" +
                CleanField(update.UpdatedBy) + "|" +
                CleanField(update.Action) + "|" +
                CleanField(update.Details);

            lines.Add(line);
        }

        File.WriteAllLines(historyFile, lines);
    }

    public static List<RepairUpdate> LoadHistory()
    {
        List<RepairUpdate> updates = new List<RepairUpdate>();

        foreach (string line in File.ReadAllLines(historyFile))
        {
            try
            {
                string[] parts = line.Split('|');

                if (parts.Length == 6 && parts[0] == "PLAIN")
                {
                    RepairUpdate update = new RepairUpdate(
                        int.Parse(parts[1]),
                        DateTime.Parse(parts[2], CultureInfo.InvariantCulture),
                        parts[3],
                        parts[4],
                        parts[5]
                    );

                    updates.Add(update);
                }
                else if (parts.Length == 5)
                {
                    // Read older history entries that were saved using Base64.
                    RepairUpdate update = new RepairUpdate(
                        int.Parse(parts[0]),
                        DateTime.Parse(parts[1], CultureInfo.InvariantCulture),
                        Decode(parts[2]),
                        Decode(parts[3]),
                        Decode(parts[4])
                    );

                    updates.Add(update);
                }
            }
            catch
            {
                Console.WriteLine("A repair update history entry could not be loaded.");
            }
        }

        return updates;
    }

    public static void SaveAccounts(List<Account> accounts)
    {
        List<string> lines = new List<string>();

        foreach (Account account in accounts)
        {
            string line =
                "Username: " + CleanField(account.Username) +
                " | Password Hash: " + CleanField(account.PasswordHash) +
                " | Role: " + CleanField(account.Role) +
                " | Status: " + (account.IsActive ? "Active" : "Inactive") +
                " | Department: " + CleanField(account.Department);

            lines.Add(line);
        }

        File.WriteAllLines(accountsFile, lines);
    }

    public static List<Account> LoadAccounts()
    {
        List<Account> accounts = new List<Account>();

        foreach (string line in File.ReadAllLines(accountsFile))
        {
            try
            {
                string[] parts = line.Split('|');
                Account account;

                if (parts[0].Trim().StartsWith("Username:"))
                {
                    account = new Account(
                        GetValue(parts[0]),
                        GetValue(parts[1]),
                        GetValue(parts[2])
                    );

                    account.IsActive = GetValue(parts[3]) == "Active";
                    if (parts.Length > 4)
                        account.Department = GetValue(parts[4]);
                }
                else
                {
                    account = new Account(
                        Decode(parts[0]),
                        Decode(parts[1]),
                        Decode(parts[2])
                    );

                    account.IsActive = bool.Parse(parts[3]);
                }

                accounts.Add(account);
            }
            catch
            {
                Console.WriteLine("An account could not be loaded.");
            }
        }

        return accounts;
    }
}

class Program
{
    static List<RepairRecord> records = new List<RepairRecord>();
    static List<Account> accounts = new List<Account>();
    static List<RepairUpdate> repairUpdates = new List<RepairUpdate>();

    static string[] departments = { "CpE", "EE", "ME" };

    static string[] computerProblems =
    {
        "Computer won't turn on",
        "No display / Blank screen",
        "Slow computer performance",
        "No internet connection",
        "Keyboard or mouse not working",
        "System error / Blue screen",
        "Other"
    };

    static string[] machines =
    {
        "Trotec Q500",
        "Epson SureColor SC-T3130X",
        "Bambu Lab X1 Carbon",
        "Carvera",
        "STJ-50F",
        "Lathe Machine",
        "Drill Press",
        "Other"
    };

    static string[] cpeLabItems =
    {
        "Digital Trainer",
        "DC Regulated Power Supply",
        "MDA-WinPIC2",
        "Soldering Iron",
        "Soldering Pump",
        "Soldering Stand",
        "Resistors",
        "Ceramic Capacitors",
        "Electrolytic Capacitors",
        "Diodes (1N4001 / 1N4007)",
        "LEDs",
        "Transistors (BC337 / C9012)",
        "4001 NOR Gate IC",
        "555 Timer IC",
        "Operational Amplifier (LM741 / LM324)",
        "7805 Voltage Regulator",
        "PIC16F877",
        "Female Jumper Wires",
        "Switches (DIP / Slide / Tact)",
        "Other"
    };

    static void Main()
    {
        FileManager.InitializeFiles();

        records = FileManager.LoadRecords();
        accounts = FileManager.LoadAccounts();
        repairUpdates = FileManager.LoadHistory();

        FileManager.SaveRecords(records);
        FileManager.SaveAccounts(accounts);
        FileManager.SaveHistory(repairUpdates);

        if (accounts.Count == 0)
        {
            accounts.Add(new Account(
                "admin",
                HashPassword("admin123"),
                "Admin"
            ));

            FileManager.SaveAccounts(accounts);

            Console.WriteLine("Initial Admin account created.");
            Console.WriteLine("Username: admin");
            Console.WriteLine("Password: admin123");
        }

        while (true)
        {
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine(" ENGINEERING EQUIPMENT REPAIR AND SERVICE");
            Console.WriteLine("             MANAGEMENT SYSTEM");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("1. Admin (TSG)");
            Console.WriteLine("2. Staff");
            Console.WriteLine("3. NAS");
            Console.WriteLine("4. Department Head");
            Console.WriteLine("5. Student");
            Console.WriteLine("6. Instructor");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                Login("Admin");
            else if (choice == "2")
                Login("Staff");
            else if (choice == "3")
                Login("NAS");
            else if (choice == "4")
                Login("Department Head");
            else if (choice == "5")
                RequesterMenu("Student");
            else if (choice == "6")
                RequesterMenu("Instructor");
            else if (choice == "7")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password)
            );

            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }

    static void ViewServices()
    {
        Console.WriteLine("\n------------------------------- AVAILABLE SERVICES -------------------------------");

        Console.WriteLine("+------------------------------------------+------------------------------------------+");
        Console.WriteLine("| " + FitText("SERVICE", 40) + " | " + FitText("COVERED ITEMS", 40) + " |");
        Console.WriteLine("+------------------------------------------+------------------------------------------+");

        PrintServiceRows("Computer Troubleshooting and Repair", computerProblems);
        PrintServiceRows("Machine Troubleshooting and Repair", machines);
        PrintServiceRows("CPE Laboratory Equipment and Components", cpeLabItems);
    }

    static void PrintServiceRows(string serviceName, string[] items)
    {
        for (int i = 0; i < items.Length; i++)
        {
            string service = i == 0 ? serviceName : "";

            Console.WriteLine(
                "| " + FitText(service, 40) +
                " | " + FitText(items[i], 40) + " |"
            );
        }

        Console.WriteLine("+------------------------------------------+------------------------------------------+");
    }

    static string ReadPassword()
    {
        StringBuilder password = new StringBuilder();
        ConsoleKeyInfo key;

        while (true)
        {
            key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }

        return password.ToString();
    }

    static void Login(string selectedRole)
    {
        Console.WriteLine("\n--------- " + selectedRole.ToUpper() + " LOGIN ----------");

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = ReadPassword();

        string passwordHash = HashPassword(password);
        Account loggedIn = null;

        foreach (Account account in accounts)
        {
            if (account.Username == username &&
                account.PasswordHash == passwordHash &&
                account.Role == selectedRole &&
                account.IsActive)
            {
                loggedIn = account;
                break;
            }
        }

        if (loggedIn == null)
        {
            Console.WriteLine("Invalid username or password, or account is inactive.");
            return;
        }

        Console.WriteLine("\nLogin successful!");

        if (selectedRole == "Admin")
            AdminMenu();
        else if (selectedRole == "Staff")
            StaffMenu();
        else if (selectedRole == "NAS")
            NASMenu();
        else if (selectedRole == "Department Head")
            DepartmentHeadMenu(loggedIn.Department);
    }

    static void RequesterMenu(string requesterType)
    {
        while (true)
        {
            Console.WriteLine("\n---------- " + requesterType.ToUpper() + " PORTAL ---------");
            Console.WriteLine("1. View Services");
            Console.WriteLine("2. Submit Repair Request");
            Console.WriteLine("3. Track Repair Request");
            Console.WriteLine("4. Back");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewServices();
            else if (choice == "2")
                CreateRequest(requesterType);
            else if (choice == "3")
                TrackRequest();
            else if (choice == "4")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void CreateRequest(string requesterType)
    {
        Console.Write("\nEnter your name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }

        Console.WriteLine("\nSelect your department:");

        for (int i = 0; i < departments.Length; i++)
            Console.WriteLine((i + 1) + ". " + departments[i]);

        Console.Write("Enter choice: ");

        if (!int.TryParse(Console.ReadLine(), out int departmentChoice) ||
            departmentChoice < 1 ||
            departmentChoice > departments.Length)
        {
            Console.WriteLine("Invalid department.");
            return;
        }

        string department = departments[departmentChoice - 1];

        Console.WriteLine("\nSelect Service:");
        Console.WriteLine("1. Computer Troubleshooting and Repair");
        Console.WriteLine("2. Machine Troubleshooting and Repair");
        Console.WriteLine("3. CPE Laboratory Equipment and Components");
        Console.Write("Enter choice: ");

        string serviceChoice = Console.ReadLine();

        string serviceType;
        string problem;
        string description = "";
        string assignedTo;

        if (serviceChoice == "1")
        {
            serviceType = "Computer Troubleshooting and Repair";

            Console.WriteLine("\nSelect Computer Problem:");

            for (int i = 0; i < computerProblems.Length; i++)
                Console.WriteLine((i + 1) + ". " + computerProblems[i]);

            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int problemChoice) ||
                problemChoice < 1 ||
                problemChoice > computerProblems.Length)
            {
                Console.WriteLine("Invalid problem.");
                return;
            }

            problem = computerProblems[problemChoice - 1];

            if (problem == "Other")
            {
                Console.Write("Enter the computer problem: ");
                problem = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(problem))
                {
                    Console.WriteLine("Problem name is required.");
                    return;
                }

                Console.Write("Describe the problem: ");
                description = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(description))
                {
                    Console.WriteLine("Please describe the problem.");
                    return;
                }

                assignedTo = "NAS";
            }
            else
            {
                ShowSolutions(problemChoice);

                Console.Write("\nDid any of these solutions fix the problem? (Y/N): ");
                string answer = Console.ReadLine();

                if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Glad the problem was resolved. No repair request was submitted.");
                    return;
                }
                else if (answer.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    assignedTo = "NAS";
                }
                else
                {
                    Console.WriteLine("Invalid answer. Please submit your request again.");
                    return;
                }
            }
        }
        else if (serviceChoice == "2" || serviceChoice == "3")
        {
            string[] selectedItems;
            string itemType;

            if (serviceChoice == "2")
            {
                serviceType = "Machine Troubleshooting and Repair";
                selectedItems = machines;
                itemType = "machine";
            }
            else
            {
                serviceType = "CPE Laboratory Equipment and Components";
                selectedItems = cpeLabItems;
                itemType = "equipment or component";
            }

            Console.WriteLine("\nSelect " + itemType + ":");

            for (int i = 0; i < selectedItems.Length; i++)
                Console.WriteLine((i + 1) + ". " + selectedItems[i]);

            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int itemChoice) ||
                itemChoice < 1 ||
                itemChoice > selectedItems.Length)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            problem = selectedItems[itemChoice - 1];

            if (problem == "Other")
            {
                Console.Write("Enter " + itemType + " name: ");
                problem = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(problem))
                {
                    Console.WriteLine("Name is required.");
                    return;
                }
            }

            Console.Write("Describe the problem: ");
            description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Please describe the problem.");
                return;
            }

            assignedTo = "NAS";
        }
        else
        {
            Console.WriteLine("Invalid service.");
            return;
        }

        Console.Write("\nEnter submission date (dd/MM/yyyy): ");
        string dateInput = Console.ReadLine();

        DateTime submittedDate;

        if (!DateTime.TryParseExact(
            dateInput,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out submittedDate))
        {
            Console.WriteLine("Invalid date. Please use dd/MM/yyyy format.");
            return;
        }

        int nextId = 1;

        foreach (RepairRecord record in records)
        {
            if (record.RecordId >= nextId)
                nextId = record.RecordId + 1;
        }

        RepairRecord newRecord = new RepairRecord();

        newRecord.RecordId = nextId;

        if (requesterType == "Student")
            newRecord.TrackingCode = "S" + nextId.ToString("D2");
        else
            newRecord.TrackingCode = "I" + nextId.ToString("D2");

        newRecord.RequesterType = requesterType;
        newRecord.RequesterName = name;
        newRecord.Department = department;
        newRecord.ServiceType = serviceType;
        newRecord.Problem = problem;
        newRecord.Description = description;
        newRecord.AssignedTo = assignedTo;
        newRecord.DateSubmitted = submittedDate;

        records.Add(newRecord);
        FileManager.SaveRecords(records);

        AddRepairUpdate(
            newRecord.RecordId,
            requesterType,
            "Request Submitted",
            "Repair request submitted and assigned to NAS."
        );

        Console.WriteLine("\nYour repair request has been submitted.");
        Console.WriteLine("Record ID: " + newRecord.RecordId);
        Console.WriteLine("Tracking Code: " + newRecord.TrackingCode);
        Console.WriteLine("Keep your tracking code to check your request.");
    }

    static void ShowSolutions(int choice)
    {
        Console.WriteLine("\n---------- SUGGESTED TROUBLESHOOTING SOLUTIONS ----------");

        if (choice == 1)
        {
            Console.WriteLine("Computer won't turn on:");
            Console.WriteLine("1. Check if the power cable is properly connected.");
            Console.WriteLine("2. Make sure the electrical outlet is working.");
            Console.WriteLine("3. Check if the computer's power switch is turned on.");
            Console.WriteLine("4. Check the power cable for visible damage.");
            Console.WriteLine("5. Try using another working outlet.");
        }
        else if (choice == 2)
        {
            Console.WriteLine("No display / Blank screen:");
            Console.WriteLine("1. Make sure the monitor is turned on.");
            Console.WriteLine("2. Check if the monitor cable is properly connected.");
            Console.WriteLine("3. Check if the correct monitor input is selected.");
            Console.WriteLine("4. Check the display cable for visible damage.");
            Console.WriteLine("5. Restart the computer and monitor.");
        }
        else if (choice == 3)
        {
            Console.WriteLine("Slow computer performance:");
            Console.WriteLine("1. Close applications that are not being used.");
            Console.WriteLine("2. Restart the computer.");
            Console.WriteLine("3. Check if the computer has enough available storage.");
            Console.WriteLine("4. Close unnecessary startup applications.");
            Console.WriteLine("5. Run a scan using the installed antivirus software.");
        }
        else if (choice == 4)
        {
            Console.WriteLine("No internet connection:");
            Console.WriteLine("1. Check if the network cable is properly connected.");
            Console.WriteLine("2. Make sure Wi-Fi is turned on and connected.");
            Console.WriteLine("3. Restart the computer's network connection.");
            Console.WriteLine("4. Check if other computers can access the internet.");
            Console.WriteLine("5. Restart the router if you are authorized to do so.");
        }
        else if (choice == 5)
        {
            Console.WriteLine("Keyboard or mouse not working:");
            Console.WriteLine("1. Check if the keyboard or mouse is properly connected.");
            Console.WriteLine("2. Try connecting it to another USB port.");
            Console.WriteLine("3. Restart the computer.");
            Console.WriteLine("4. Check the keyboard or mouse for visible damage.");
            Console.WriteLine("5. Test it on another computer if available.");
        }
        else if (choice == 6)
        {
            Console.WriteLine("System error / Blue screen:");
            Console.WriteLine("1. Restart the computer if it is safe to do so.");
            Console.WriteLine("2. Disconnect recently connected external devices.");
            Console.WriteLine("3. Check whether new software or drivers were recently installed.");
            Console.WriteLine("4. Use the available Windows recovery options if needed.");
            Console.WriteLine("5. Ask NAS for assistance if the error happens again.");
        }

        Console.WriteLine("\nIf the problem continues after trying these steps, submit a repair request.");
    }

    static void AdminMenu()
    {
        while (true)
        {
            Console.WriteLine("\n---------- ADMIN (TSG) ----------");
            Console.WriteLine("1. View Services");
            Console.WriteLine("2. Manage Accounts");
            Console.WriteLine("3. View All Repair Records");
            Console.WriteLine("4. View Reports");
            Console.WriteLine("5. View Record Details");
            Console.WriteLine("6. Delete Repair Record");
            Console.WriteLine("7. Logout");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewServices();
            else if (choice == "2")
                ManageAccounts();
            else if (choice == "3")
                ViewAllRecords();
            else if (choice == "4")
                ViewReports();
            else if (choice == "5")
                ViewRecordDetails();
            else if (choice == "6")
                DeleteRepairRecord();
            else if (choice == "7")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void DeleteRepairRecord()
    {
        Console.WriteLine("\n---------- DELETE REPAIR RECORD ----------");

        if (records.Count == 0)
        {
            Console.WriteLine("No repair records available to delete.");
            return;
        }

        PrintRecordTable(records, "REPAIR RECORDS");

        Console.Write("\nEnter the Record ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid Record ID.");
            return;
        }

        RepairRecord selectedRecord = null;

        foreach (RepairRecord record in records)
        {
            if (record.RecordId == recordId)
            {
                selectedRecord = record;
                break;
            }
        }

        if (selectedRecord == null)
        {
            Console.WriteLine("Record not found. No record was deleted.");
            return;
        }

        Console.WriteLine("\nSelected record:");
        DisplayRecordDetails(selectedRecord);

        Console.Write("Are you sure you want to permanently delete this repair record? (Y/N): ");
        string answer = Console.ReadLine();

        if (!string.Equals(answer, "Y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Delete operation cancelled.");
            return;
        }

        records.Remove(selectedRecord);
        repairUpdates.RemoveAll(update => update.RecordId == recordId);

        FileManager.SaveRecords(records);
        FileManager.SaveHistory(repairUpdates);

        Console.WriteLine("Repair record and its related update history were deleted successfully.");
    }

    static void StaffMenu()
    {
        while (true)
        {
            Console.WriteLine("\n---------- STAFF MENU ----------");
            Console.WriteLine("1. View Services");
            Console.WriteLine("2. View Job Orders");
            Console.WriteLine("3. View Job Order Details");
            Console.WriteLine("4. Update Job Order");
            Console.WriteLine("5. Logout");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewServices();
            else if (choice == "2")
                ViewStaffAssignedRecords();
            else if (choice == "3")
                ViewStaffJobOrderDetails();
            else if (choice == "4")
                UpdateRepairRequest("Staff");
            else if (choice == "5")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void NASMenu()
    {
        while (true)
        {
            Console.WriteLine("\n---------- NAS MENU ----------");
            Console.WriteLine("1. View Services");
            Console.WriteLine("2. View Requests and Follow-up");
            Console.WriteLine("3. Update Assigned Request");
            Console.WriteLine("4. Logout");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewServices();
            else if (choice == "2")
                ViewAssignedRecords();
            else if (choice == "3")
                UpdateRepairRequest("NAS");
            else if (choice == "4")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void DepartmentHeadMenu(string department)
    {
        while (true)
        {
            Console.WriteLine("\n---------- DEPARTMENT HEAD MENU ----------");
            Console.WriteLine("Department: " + department);
            Console.WriteLine("1. View Services");
            Console.WriteLine("2. View Department Repair Requests");
            Console.WriteLine("3. View Department Reports");
            Console.WriteLine("4. View Request Details");
            Console.WriteLine("5. Logout");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewServices();
            else if (choice == "2")
                ViewDepartmentRecords(department);
            else if (choice == "3")
                ViewDepartmentReports(department);
            else if (choice == "4")
                ViewDepartmentRecordDetails(department);
            else if (choice == "5")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void ViewDepartmentRecords(string department)
    {
        List<RepairRecord> departmentRecords = new List<RepairRecord>();

        foreach (RepairRecord record in records)
        {
            if (record.Department == department)
                departmentRecords.Add(record);
        }

        PrintRecordTable(departmentRecords, department + " DEPARTMENT REPAIR REQUESTS");
    }

    static void ViewDepartmentReports(string department)
    {
        int total = 0;
        int pending = 0;
        int underAssessment = 0;
        int referred = 0;
        int inProgress = 0;
        int completed = 0;

        foreach (RepairRecord record in records)
        {
            if (record.Department == department)
            {
                total++;

                if (record.Status.IndexOf("Pending", StringComparison.OrdinalIgnoreCase) >= 0)
                    pending++;
                else if (record.Status.IndexOf("Assessment", StringComparison.OrdinalIgnoreCase) >= 0)
                    underAssessment++;
                else if (record.Status.IndexOf("Referred", StringComparison.OrdinalIgnoreCase) >= 0)
                    referred++;
                else if (record.Status.IndexOf("Progress", StringComparison.OrdinalIgnoreCase) >= 0)
                    inProgress++;
                else if (record.Status.IndexOf("Completed", StringComparison.OrdinalIgnoreCase) >= 0)
                    completed++;
            }
        }

        Console.WriteLine("\n---------- " + department + " DEPARTMENT REPORT ----------");
        Console.WriteLine("Total Repair Requests : " + total);
        Console.WriteLine("Pending               : " + pending);
        Console.WriteLine("Under Assessment      : " + underAssessment);
        Console.WriteLine("Referred to Staff     : " + referred);
        Console.WriteLine("In Progress           : " + inProgress);
        Console.WriteLine("Completed             : " + completed);
    }

    static void ViewDepartmentRecordDetails(string department)
    {
        Console.Write("\nEnter Record ID: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid Record ID.");
            return;
        }

        foreach (RepairRecord record in records)
        {
            if (record.RecordId == recordId && record.Department == department)
            {
                DisplayRecordDetails(record);
                return;
            }
        }

        Console.WriteLine("Record not found in your assigned department.");
    }

    static void ManageAccounts()
    {
        while (true)
        {
            Console.WriteLine("\n---------- MANAGE ACCOUNTS ----------");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. View Active Accounts");
            Console.WriteLine("3. View Inactive Accounts");
            Console.WriteLine("4. Change Account Password");
            Console.WriteLine("5. Deactivate Account");
            Console.WriteLine("6. Back");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                CreateAccount();
            else if (choice == "2")
                ViewAccounts(true);
            else if (choice == "3")
                ViewAccounts(false);
            else if (choice == "4")
                ChangeAccountPassword();
            else if (choice == "5")
                DeactivateAccount();
            else if (choice == "6")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static string SelectDepartment()
    {
        Console.WriteLine("\nSelect Department:");

        for (int i = 0; i < departments.Length; i++)
            Console.WriteLine((i + 1) + ". " + departments[i]);

        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        if (!int.TryParse(choice, out int departmentChoice) ||
            departmentChoice < 1 || departmentChoice > departments.Length)
        {
            Console.WriteLine("Invalid department.");
            return "";
        }

        return departments[departmentChoice - 1];
    }

    static void CreateAccount()
    {
        Console.WriteLine("\n---------- CREATE ACCOUNT ----------");

        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username is required.");
            return;
        }

        foreach (Account account in accounts)
        {
            if (account.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Username already exists.");
                return;
            }
        }

        Console.WriteLine("\nSelect Role:");
        Console.WriteLine("1. Staff");
        Console.WriteLine("2. NAS");
        Console.WriteLine("3. Department Head");
        Console.Write("Enter choice: ");

        string roleChoice = Console.ReadLine();
        string role;

        if (roleChoice == "1")
            role = "Staff";
        else if (roleChoice == "2")
            role = "NAS";
        else if (roleChoice == "3")
            role = "Department Head";
        else
        {
            Console.WriteLine("Invalid role.");
            return;
        }

        string department = "";

        if (role == "Department Head")
        {
            department = SelectDepartment();
            if (string.IsNullOrWhiteSpace(department))
                return;
        }

        Console.Write("Enter password: ");
        string password = ReadPassword();

        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Password is required.");
            return;
        }

        Account newAccount = new Account(
            username,
            HashPassword(password),
            role,
            department
        );

        accounts.Add(newAccount);
        FileManager.SaveAccounts(accounts);

        Console.WriteLine("Account created successfully.");
    }

    static void ViewAccounts(bool showActive)
    {
        string heading = showActive
            ? "ACTIVE ACCOUNTS"
            : "INACTIVE ACCOUNTS";

        Console.WriteLine("\n---------- " + heading + " ----------");

        List<Account> selectedAccounts = new List<Account>();

        foreach (Account account in accounts)
        {
            if (account.IsActive == showActive)
                selectedAccounts.Add(account);
        }

        if (selectedAccounts.Count == 0)
        {
            Console.WriteLine("No " + heading.ToLower() + " found.");
            return;
        }

        Console.WriteLine(
            "+-----+----------------------+----------------------+-----------------+------------+------------+"
        );
        Console.WriteLine(
            "| No. | Username             | Password             | Role            | Department | Status     |"
        );
        Console.WriteLine(
            "+-----+----------------------+----------------------+-----------------+------------+------------+"
        );

        for (int i = 0; i < selectedAccounts.Count; i++)
        {
            Account account = selectedAccounts[i];

            string status = account.IsActive ? "Active" : "Inactive";

            Console.WriteLine(
                "| " + (i + 1).ToString().PadRight(3) +
                " | " + FitText(account.Username, 20) +
                " | " + FitText("********", 20) +
                " | " + FitText(account.Role, 15) +
                " | " + FitText(account.Department, 10) +
                " | " + FitText(status, 10) + " |"
            );
        }

        Console.WriteLine(
            "+-----+----------------------+----------------------+-----------------+------------+------------+"
        );
    }

    static void ChangeAccountPassword()
    {
        Console.WriteLine("\n---------- CHANGE ACCOUNT PASSWORD ----------");

        ViewAccounts(true);

        Console.Write("\nEnter the username of the Staff, NAS, or Department Head account: ");
        string username = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username is required.");
            return;
        }

        Account selectedAccount = null;

        foreach (Account account in accounts)
        {
            if (account.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                selectedAccount = account;
                break;
            }
        }

        if (selectedAccount == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        if (!selectedAccount.IsActive)
        {
            Console.WriteLine("This account is inactive. Activate it before changing its password.");
            return;
        }

        if (selectedAccount.Role != "Staff" && selectedAccount.Role != "NAS" &&
            selectedAccount.Role != "Department Head")
        {
            Console.WriteLine("This account role cannot be changed here.");
            return;
        }

        Console.Write("Enter new password: ");
        string newPassword = ReadPassword();

        if (string.IsNullOrWhiteSpace(newPassword))
        {
            Console.WriteLine("Password is required.");
            return;
        }

        Console.Write("Confirm new password: ");
        string confirmPassword = ReadPassword();

        if (newPassword != confirmPassword)
        {
            Console.WriteLine("Passwords do not match. Password was not changed.");
            return;
        }

        selectedAccount.PasswordHash = HashPassword(newPassword);
        FileManager.SaveAccounts(accounts);

        Console.WriteLine("Account password changed successfully.");
    }

    static void DeactivateAccount()
    {
        Console.WriteLine("\n---------- DEACTIVATE ACCOUNT ----------");

        ViewAccounts(true);

        Console.Write("\nEnter the username of the account to deactivate: ");
        string username = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username is required.");
            return;
        }

        Account selectedAccount = null;

        foreach (Account account in accounts)
        {
            if (account.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                selectedAccount = account;
                break;
            }
        }

        if (selectedAccount == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        if (!selectedAccount.IsActive)
        {
            Console.WriteLine("This account is already inactive.");
            return;
        }

        if (selectedAccount.Role == "Admin")
        {
            Console.WriteLine("Admin account cannot be deactivated here.");
            return;
        }

        Console.Write("Are you sure you want to deactivate this account? (Y/N): ");
        string answer = Console.ReadLine();

        if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            selectedAccount.IsActive = false;
            FileManager.SaveAccounts(accounts);

            Console.WriteLine("Account deactivated successfully.");
            Console.WriteLine("The account is now listed under Inactive Accounts.");
        }
        else
        {
            Console.WriteLine("Deactivation cancelled.");
        }
    }

    static string FitText(string value, int width)
    {
        if (value == null)
            value = "";

        if (value.Length > width)
            value = value.Substring(0, width - 3) + "...";

        return value.PadRight(width);
    }

    static void PrintRecordTable(List<RepairRecord> recordList, string heading)
    {
        Console.WriteLine("\n---------- " + heading + " ----------");

        if (recordList.Count == 0)
        {
            Console.WriteLine("No repair records found.");
            return;
        }

        Console.WriteLine(
            "+-----+----------+----------------------+--------------+------------+----------+----------------------+----------------------+------------+"
        );
        Console.WriteLine(
            "| ID  | Tracking | Requester            | Type         | Department | Service  | Problem / Machine    | Status               | Assigned   |"
        );
        Console.WriteLine(
            "+-----+----------+----------------------+--------------+------------+----------+----------------------+----------------------+------------+"
        );

        foreach (RepairRecord record in recordList)
        {
            string service;

            if (record.ServiceType.Contains("Computer"))
                service = "Computer";
            else if (record.ServiceType.Contains("CPE"))
                service = "CPE Lab";
            else
                service = "Machine";

            Console.WriteLine(
                "| " + record.RecordId.ToString().PadRight(3) +
                " | " + FitText(record.TrackingCode, 8) +
                " | " + FitText(record.RequesterName, 20) +
                " | " + FitText(record.RequesterType, 12) +
                " | " + FitText(record.Department, 10) +
                " | " + FitText(service, 8) +
                " | " + FitText(record.Problem, 20) +
                " | " + FitText(record.Status, 20) +
                " | " + FitText(record.AssignedTo, 10) + " |"
            );
        }

        Console.WriteLine(
            "+-----+----------+----------------------+--------------+------------+----------+----------------------+----------------------+------------+"
        );
    }

    static void ViewAllRecords()
    {
        PrintRecordTable(records, "ALL REPAIR RECORDS");
    }

    static void ViewAssignedRecords()
    {
        PrintRecordTable(records, "REQUESTS FOR NAS FOLLOW-UP");
    }

    static void ViewStaffAssignedRecords()
    {
        List<RepairRecord> jobOrders = new List<RepairRecord>();

        foreach (RepairRecord record in records)
        {
            if (record.AssignedTo == "Staff")
                jobOrders.Add(record);
        }

        PrintRecordTable(jobOrders, "JOB ORDERS ASSIGNED TO STAFF");
    }

    static void ViewStaffJobOrderDetails()
    {
        List<RepairRecord> jobOrders = new List<RepairRecord>();

        foreach (RepairRecord record in records)
        {
            if (record.AssignedTo == "Staff")
                jobOrders.Add(record);
        }

        if (jobOrders.Count == 0)
        {
            Console.WriteLine("No job orders are currently assigned to Staff.");
            return;
        }

        PrintRecordTable(jobOrders, "JOB ORDERS ASSIGNED TO STAFF");
        Console.Write("\nEnter Job Order ID: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid Job Order ID.");
            return;
        }

        foreach (RepairRecord record in jobOrders)
        {
            if (record.RecordId == recordId)
            {
                DisplayRecordDetails(record);
                return;
            }
        }

        Console.WriteLine("Job Order not found in Staff assignments.");
    }

    static void AddRepairUpdate(int recordId, string updatedBy, string action, string details)
    {
        RepairUpdate update = new RepairUpdate(
            recordId,
            DateTime.Now,
            updatedBy,
            action,
            details
        );

        repairUpdates.Add(update);
        FileManager.SaveHistory(repairUpdates);
    }

    static void DisplayRepairHistory(int recordId)
    {
        Console.WriteLine("\n---------- REPAIR UPDATE HISTORY ----------");
        bool found = false;

        foreach (RepairUpdate update in repairUpdates)
        {
            if (update.RecordId == recordId)
            {
                found = true;
                Console.WriteLine("Date and Time : " + update.UpdateDate.ToString("dd/MM/yyyy hh:mm tt"));
                Console.WriteLine("Updated By    : " + update.UpdatedBy);
                Console.WriteLine("Action        : " + update.Action);
                Console.WriteLine("Details       : " + update.Details);
                Console.WriteLine("-------------------------------------------");
            }
        }

        if (!found)
            Console.WriteLine("No update history is available for this request yet.");
    }

    static void DisplayRecordDetails(RepairRecord record)
    {
        Console.WriteLine("\n---------- REPAIR RECORD DETAILS ----------");
        Console.WriteLine("Record ID       : " + record.RecordId);
        Console.WriteLine("Tracking Code   : " + record.TrackingCode);
        Console.WriteLine("Requester Type  : " + record.RequesterType);
        Console.WriteLine("Requester Name  : " + record.RequesterName);
        Console.WriteLine("Department      : " + record.Department);
        Console.WriteLine("Service Type    : " + record.ServiceType);
        Console.WriteLine("Problem/Equipment: " + record.Problem);
        Console.WriteLine("Description     : " + record.Description);
        Console.WriteLine("Assigned To     : " + record.AssignedTo);
        Console.WriteLine("Status          : " + record.Status);
        Console.WriteLine("Date Submitted  : " + record.DateSubmitted.ToString("dd/MM/yyyy"));
        Console.WriteLine("Latest Update   : " + record.LatestUpdate);
        Console.WriteLine("Diagnosis       : " + record.Diagnosis);
        Console.WriteLine("Repair Actions  : " + record.RepairActions);
        Console.WriteLine("Parts Replaced  : " + record.PartsReplaced);
        DisplayRepairHistory(record.RecordId);
        Console.WriteLine("---------------------------------------------------------------");
    }

    static void DisplayRequesterTrackingDetails(RepairRecord record)
    {
        Console.WriteLine("\n---------- REPAIR REQUEST TRACKING ----------");
        Console.WriteLine("Tracking Code   : " + record.TrackingCode);
        Console.WriteLine("Requester Name  : " + record.RequesterName);
        Console.WriteLine("Department      : " + record.Department);
        Console.WriteLine("Service Type    : " + record.ServiceType);
        Console.WriteLine("Problem/Equipment: " + record.Problem);
        Console.WriteLine("Description     : " + record.Description);
        Console.WriteLine("Date Submitted  : " + record.DateSubmitted.ToString("dd/MM/yyyy"));
        Console.WriteLine("Status          : " + record.Status);
        Console.WriteLine("Latest Update   : " + record.LatestUpdate);
        Console.WriteLine("Diagnosis       : " + record.Diagnosis);
        Console.WriteLine("Repair Actions  : " + record.RepairActions);
        Console.WriteLine("Parts Replaced  : " + record.PartsReplaced);
        DisplayRepairHistory(record.RecordId);
        Console.WriteLine("---------------------------------------------------------------");
    }

    static void ViewRecordDetails()
    {
        Console.Write("\nEnter Record ID: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid Record ID.");
            return;
        }

        foreach (RepairRecord record in records)
        {
            if (record.RecordId == recordId)
            {
                DisplayRecordDetails(record);
                return;
            }
        }

        Console.WriteLine("Record not found.");
    }

    static void TrackRequest()
    {
        Console.WriteLine("\n---------- TRACK REPAIR REQUEST ----------");

        Console.Write("Enter your tracking code: ");
        string code = Console.ReadLine();

        foreach (RepairRecord record in records)
        {
            if (string.Equals(
                record.TrackingCode,
                code,
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nYour repair request was found.");
                DisplayRequesterTrackingDetails(record);
                return;
            }
        }

        Console.WriteLine("No repair request found with that tracking code.");
    }

    static void UpdateRepairRequest(string role)
    {
        Console.WriteLine("\n---------- UPDATE REPAIR REQUEST ----------");

        List<RepairRecord> availableRecords = new List<RepairRecord>();

        foreach (RepairRecord record in records)
        {
            if (record.AssignedTo == role)
                availableRecords.Add(record);
        }

        if (availableRecords.Count == 0)
        {
            Console.WriteLine("No requests are currently assigned to " + role + ".");
            return;
        }

        PrintRecordTable(availableRecords, role.ToUpper() + " ASSIGNED REQUESTS");

        Console.Write("\nEnter Record ID to update: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid Record ID.");
            return;
        }

        RepairRecord selectedRecord = null;

        foreach (RepairRecord record in availableRecords)
        {
            if (record.RecordId == recordId)
            {
                selectedRecord = record;
                break;
            }
        }

        if (selectedRecord == null)
        {
            Console.WriteLine("Record not found in your assigned requests.");
            return;
        }

        DisplayRecordDetails(selectedRecord);
        string historyAction = "";
        string historyDetails = "";

        if (role == "NAS")
        {
            Console.WriteLine("\nSelect Update:");
            Console.WriteLine("1. Under NAS Assessment");
            Console.WriteLine("2. In Progress (Basic Assistance)");
            Console.WriteLine("3. Refer to Staff");
            Console.WriteLine("4. Completed");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                selectedRecord.Status = "Under NAS Assessment";
                selectedRecord.LatestUpdate = "Your request is being assessed.";
                historyAction = "NAS Assessment";
                historyDetails = "Request placed under NAS assessment.";
            }
            else if (choice == "2")
            {
                selectedRecord.Status = "In Progress";
                selectedRecord.LatestUpdate = "Your request is currently being handled.";
                historyAction = "Basic Assistance";
                historyDetails = "NAS is handling the request through basic assistance.";
            }
            else if (choice == "3")
            {
                selectedRecord.Status = "Referred to Staff";
                selectedRecord.AssignedTo = "Staff";
                selectedRecord.LatestUpdate = "Your request requires technical inspection and has been referred to Staff.";
                historyAction = "Referred to Staff";
                historyDetails = "Referral Reason: Requires Technical Inspection.";
            }
            else if (choice == "4")
            {
                selectedRecord.Status = "Completed";
                selectedRecord.LatestUpdate = "Your repair request has been completed.";
                historyAction = "Request Completed by NAS";
                historyDetails = "NAS marked the request as completed after authorized assistance.";
            }
            else
            {
                Console.WriteLine("Invalid update choice.");
                return;
            }

            Console.Write("Enter assessment notes (or press Enter to skip): ");
            string notes = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(notes))
            {
                if (selectedRecord.RepairActions == "Not yet recorded")
                    selectedRecord.RepairActions = "NAS assessment: " + notes;
                else
                    selectedRecord.RepairActions += " | NAS assessment: " + notes;

                historyDetails += " Assessment Notes: " + notes;
            }
        }
        else if (role == "Staff")
        {
            Console.WriteLine("\nSelect Update:");
            Console.WriteLine("1. Under Staff Assessment");
            Console.WriteLine("2. In Progress");
            Console.WriteLine("3. Awaiting Parts");
            Console.WriteLine("4. Completed");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                selectedRecord.Status = "Under Staff Assessment";
                selectedRecord.LatestUpdate = "Your request is undergoing technical assessment.";
                historyAction = "Technical Assessment";
                historyDetails = "Staff started the technical assessment.";
            }
            else if (choice == "2")
            {
                selectedRecord.Status = "In Progress";
                selectedRecord.LatestUpdate = "Your repair request is currently being handled.";
                historyAction = "Repair In Progress";
                historyDetails = "Staff is currently working on the repair.";
            }
            else if (choice == "3")
            {
                selectedRecord.Status = "Awaiting Parts";
                selectedRecord.LatestUpdate = "Your repair request is waiting for the necessary parts.";
                historyAction = "Awaiting Parts";
                historyDetails = "Repair is waiting for the necessary parts.";
            }
            else if (choice == "4")
            {
                selectedRecord.Status = "Completed";
                selectedRecord.LatestUpdate = "Your repair request has been completed.";
                historyAction = "Repair Completed";
                historyDetails = "Staff marked the repair request as completed.";
            }
            else
            {
                Console.WriteLine("Invalid update choice.");
                return;
            }

            Console.Write("Enter diagnosis (or press Enter if not yet determined): ");
            string diagnosis = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(diagnosis))
            {
                selectedRecord.Diagnosis = diagnosis;
                historyDetails += " Diagnosis: " + diagnosis;
            }

            Console.Write("Enter repair actions performed (or press Enter to skip): ");
            string actions = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(actions))
            {
                if (selectedRecord.RepairActions == "Not yet recorded")
                    selectedRecord.RepairActions = "Staff repair: " + actions;
                else
                    selectedRecord.RepairActions += " | Staff repair: " + actions;

                historyDetails += " Repair Actions: " + actions;
            }

            Console.Write("Enter parts replaced (or type None): ");
            string parts = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(parts))
            {
                selectedRecord.PartsReplaced = parts;
                historyDetails += " Parts Replaced: " + parts;
            }
        }
        else
        {
            Console.WriteLine("Invalid role.");
            return;
        }

        FileManager.SaveRecords(records);
        AddRepairUpdate(selectedRecord.RecordId, role, historyAction, historyDetails);
        Console.WriteLine("Repair request updated successfully.");
    }

    static void ViewReports()
    {
        while (true)
        {
            Console.WriteLine("\n---------- REPAIR REPORTS ----------");
            Console.WriteLine("1. Repair Record Summary");
            Console.WriteLine("2. Visual Bar Chart by Year and Department (2024-2026)");
            Console.WriteLine("3. Back");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
                ViewRecordSummary();
            else if (choice == "2")
                DisplayDepartmentBarChart();
            else if (choice == "3")
                break;
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    static void ViewRecordSummary()
    {
        Console.WriteLine("\n---------- REPAIR RECORD SUMMARY ---------");

        Console.WriteLine("Total Repair Requests: " + records.Count);

        int studentCount = 0;
        int instructorCount = 0;

        foreach (RepairRecord record in records)
        {
            if (record.RequesterType == "Student")
                studentCount++;
            else if (record.RequesterType == "Instructor")
                instructorCount++;
        }

        Console.WriteLine("Student Requests: " + studentCount);
        Console.WriteLine("Instructor Requests: " + instructorCount);

        Console.WriteLine("\nRequests by Department:");

        foreach (string department in departments)
        {
            int count = 0;

            foreach (RepairRecord record in records)
            {
                if (record.Department == department)
                    count++;
            }

            Console.WriteLine(department + ": " + count);
        }
    }

    static void DisplayDepartmentBarChart()
    {
        int[] years = { 2024, 2025, 2026 };

        Console.WriteLine("\n---------- REPAIR REQUESTS BY YEAR AND DEPARTMENT ----------");
        Console.WriteLine("Each █ represents 1 repair request.");
        Console.WriteLine("Number of Requests");
        Console.WriteLine("------------------------------------------------------------");

        foreach (int year in years)
        {
            Console.WriteLine("\nYEAR: " + year);

            int yearTotal = 0;

            foreach (string department in departments)
            {
                int count = 0;

                foreach (RepairRecord record in records)
                {
                    if (record.DateSubmitted.Year == year &&
                        record.Department == department)
                    {
                        count++;
                    }
                }

                yearTotal += count;

                Console.Write(department.PadRight(5) + "| ");

                for (int i = 0; i < count; i++)
                {
                    Console.Write("█");
                }

                Console.WriteLine(" " + count);
            }

            Console.WriteLine("Total requests for " + year + ": " + yearTotal);
        }

        Console.WriteLine("\n--------------------------------------------------------------");

        Console.WriteLine("\n---------- DETAILED REPAIR REQUEST BREAKDOWN ---------");

        foreach (int year in years)
        {
            Console.WriteLine("\n\nYEAR: " + year);
            Console.WriteLine("-----------------------------------------------------------");

            foreach (string department in departments)
            {
                int departmentTotal = 0;

                foreach (RepairRecord record in records)
                {
                    if (record.DateSubmitted.Year == year &&
                        record.Department == department)
                    {
                        departmentTotal++;
                    }
                }

                if (departmentTotal == 0)
                    continue;

                Console.WriteLine("\nDEPARTMENT: " + department);
                Console.WriteLine("Total Requests: " + departmentTotal);

                PrintCategoryBreakdown(
                    year,
                    department,
                    "Computer Troubleshooting and Repair",
                    "COMPUTER PROBLEMS"
                );

                PrintCategoryBreakdown(
                    year,
                    department,
                    "Machine Troubleshooting and Repair",
                    "MACHINES"
                );

                PrintCategoryBreakdown(
                    year,
                    department,
                    "CPE Laboratory Equipment and Components",
                    "CPE LABORATORY EQUIPMENT AND COMPONENTS"
                );
            }
        }

        Console.WriteLine("\n--------------------------------------------------");
    }

    static void PrintCategoryBreakdown(
        int year,
        string department,
        string serviceType,
        string categoryName)
    {
        List<string> problemNames = new List<string>();
        List<int> problemCounts = new List<int>();

        foreach (RepairRecord record in records)
        {
            if (record.DateSubmitted.Year == year &&
                record.Department == department &&
                record.ServiceType == serviceType)
            {
                string problem = record.Problem;

                if (string.IsNullOrWhiteSpace(problem))
                    problem = "Unspecified request";

                int problemIndex = -1;

                for (int i = 0; i < problemNames.Count; i++)
                {
                    if (string.Equals(
                        problemNames[i],
                        problem,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        problemIndex = i;
                        break;
                    }
                }

                if (problemIndex == -1)
                {
                    problemNames.Add(problem);
                    problemCounts.Add(1);
                }
                else
                {
                    problemCounts[problemIndex]++;
                }
            }
        }

        if (problemNames.Count == 0)
            return;

        Console.WriteLine("\n  " + categoryName + ":");

        for (int i = 0; i < problemNames.Count; i++)
        {
            Console.WriteLine(
                "    - " + problemNames[i] +
                " : " + problemCounts[i] + " request(s)"
            );
        }
    }
}
