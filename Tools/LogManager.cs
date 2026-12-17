namespace Tools;

public static class LogManager
{
    private const string LogDirectory = "Log";
    public static string GetCurrentDirectoryPath()
    {
        string currentPath = Directory.GetCurrentDirectory();

        Console.WriteLine(currentPath);

        string monthFolder = DateTime.Now.ToString("yyyy-MM");

        return Path.Combine(currentPath, LogDirectory, monthFolder);

    }
    public static string GetCurrentFilePath()
    {
        string fileName = DateTime.Now.ToString("yyyy-MM-dd") + ".log";

        return Path.Combine(GetCurrentDirectoryPath(), fileName);
    }
    public static void WriteToLog(
    string project,
    string funcName,
    string message)
    {
        Directory.CreateDirectory(GetCurrentDirectoryPath());
        Console.WriteLine(GetCurrentDirectoryPath());
        string logMessage =
            $"{DateTime.Now}\t{project}.{funcName}:\t{message}";

        File.AppendAllText(
            GetCurrentFilePath(),
            logMessage + Environment.NewLine);
    }
    public static void CleanLog()
    {
        string logPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            LogDirectory);

        if (!Directory.Exists(logPath))
            return;

        DateTime twoMonthsAgo = DateTime.Now.AddMonths(-2);

        string[] directories = Directory.GetDirectories(logPath);

        foreach (string directory in directories)
        {
            string folderName = Path.GetFileName(directory);

            DateTime folderDate =
                DateTime.ParseExact(
                    folderName,
                    "yyyy-MM",
                    System.Globalization.CultureInfo.InvariantCulture);

            if (folderDate < new DateTime(
                twoMonthsAgo.Year,
                twoMonthsAgo.Month,
                1))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
