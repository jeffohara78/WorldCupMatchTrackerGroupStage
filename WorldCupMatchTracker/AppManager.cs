using System.Runtime.CompilerServices;
using WorldCupMatchTracker.Models;
using WorldCupMatchTracker.Services;

namespace WorldCupMatchTracker;

public class AppManager
{
    private readonly MatchAnalysisService _analysisService;
    private readonly MatchStorageService _storageService;

    private List<Match> _matches;
    private int _nextMatchId;

    public AppManager()
    {
        _analysisService = new MatchAnalysisService();
        _storageService = new MatchStorageService();

        _matches = _storageService.LoadMatches();

        _nextMatchId = _matches.Count > 0 ? _matches.Max(m => m.Id) + 1 : 1001;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            ShowHeader("World Cup Match Tracker");

            Console.WriteLine("1. Add New Match");
            Console.WriteLine("2. View All Matches");
            Console.WriteLine("3. View Match Details");
            Console.WriteLine("4. Enter Match Result");
            Console.WriteLine("5. Team Dashboard");
            Console.WriteLine("6. Delete Match");
            Console.WriteLine("7. Exit");
            Console.WriteLine();

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddMatch();
                    break;
                case "2":
                    ViewAllMatches();
                    break;
                case "3":
                    ViewMatchDetailsMenu();
                    break;
                case "4":
                    EnterMatchResult();
                    break;
                case "5":
                    ViewTeamDashboard();
                    break;
                case "6":
                    DeleteMatch();
                    break;
                case "7":
                    _storageService.SaveMatches(_matches);
                    running = false;
                    break;
                default:
                    ReturnToMainMenu("Invalid option. Please choose 1 through 7.");
                    break;
            }
        }
    }

    private void AddMatch()
    {
        Console.Clear();
        ShowHeader("Add New Match");

        Console.WriteLine("Enter 0 at any text prompt to return to the Main Menu.");
        Console.WriteLine();

        Console.Write("Home team: ");
        string homeTeam = ReadTextOrReturn();

        if (homeTeam == "0")
            return;

        Console.Write("Away team: ");
        string awayTeam = ReadTextOrReturn();

        if (awayTeam == "0")
            return;

        Console.Write("Group name, example Group A: ");
        string groupName = ReadTextOrReturn();

        if (groupName == "0")
            return;

        Console.Write("Stadium: ");
        string stadium = ReadTextOrReturn();

        if (stadium == "0")
            return;

        Console.Write("Match date, example 06/25/2026: ");
        string matchDate = ReadTextOrReturn();

        if (matchDate == "0")
            return;

        Console.Write("Match time, example 7:00 PM: ");
        string matchTime = ReadTextOrReturn();

        if (matchTime == "0")
            return;

        Match match = new Match
        {
            Id = _nextMatchId++,
            HomeTeam = homeTeam,
            AwayTeam = awayTeam,
            GroupName = groupName,
            Stadium = stadium,
            MatchDate = matchDate,
            MatchTime = matchTime,
            Status = "Scheduled",
            Winner = "Not decided yet",
            DateAdded = DateTime.Now
        };

        _matches.Add(match);
        _storageService.SaveMatches(_matches);

        Console.Clear();
        ShowHeader("Match Added");

        Console.WriteLine($"Match ID: {match.Id}");
        Console.WriteLine($"{match.HomeTeam} vs {match.AwayTeam}");
        Console.WriteLine($"Date: {match.MatchDate}");
        Console.WriteLine($"Time: {match.MatchTime}");
        Console.WriteLine($"Status: {match.Status}");

        ReturnToMainMenu();
    }

    private void ViewAllMatches()
    {
        Console.Clear();
        ShowHeader("All Matches");

        if (_matches.Count == 0)
        {
            ReturnToMainMenu("No matches have been added yet.");
            return;
        }

        foreach (Match match in _matches)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID:      {match.Id}");
            Console.WriteLine($"Match:   {match.HomeTeam} vs {match.AwayTeam}");
            Console.WriteLine($"Group:   {match.GroupName}");
            Console.WriteLine($"Date:    {match.MatchDate}");
            Console.WriteLine($"Time:    {match.MatchTime}");
            Console.WriteLine($"Status:  {match.Status}");

            if (match.Status == "Completed")
            {
                Console.WriteLine($"Score:   {match.HomeTeam} {match.HomeScore} - {match.AwayScore} {match.AwayTeam}");
                Console.WriteLine($"Winner:  {match.Winner}");
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine();
        }

        ReturnToMainMenu();
    }

    private void ViewMatchDetailsMenu()
    {
        Console.Clear();
        ShowHeader("View Match Details");

        if (_matches.Count == 0)
        {
            ReturnToMainMenu("No matches are available.");
            return;
        }

        Console.WriteLine("Choose a Match ID to view full details.");
        Console.WriteLine("Enter 0 to return to the Main Menu.");
        Console.WriteLine();

        foreach (Match match in _matches)
        {
            Console.WriteLine($"ID: {match.Id} | {match.HomeTeam} vs {match.AwayTeam} | {match.Status}");
        }

        Console.WriteLine();
        Console.Write("Enter Match ID: ");

        int selectedId = ReadNumberOrReturn();

        if (selectedId == 0)
            return;

        Match? selectedMatch = _matches.FirstOrDefault(m => m.Id == selectedId);

        if (selectedMatch == null)
        {
            ReturnToMainMenu("Match ID not found.");
            return;
        }

        ShowMatchDetails(selectedMatch);
    }

    private void ShowMatchDetails(Match match)
    {
        Console.Clear();
        ShowHeader($"Match Details #{match.Id}");

        Console.WriteLine($"Home Team:  {match.HomeTeam}");
        Console.WriteLine($"Away Team:  {match.AwayTeam}");
        Console.WriteLine($"Group:      {match.GroupName}");
        Console.WriteLine($"Stadium:    {match.Stadium}");
        Console.WriteLine($"Date:       {match.MatchDate}");
        Console.WriteLine($"Time:       {match.MatchTime}");
        Console.WriteLine($"Status:     {match.Status}");

        if (match.Status == "Completed")
        {
            Console.WriteLine();
            Console.WriteLine("Result");
            Console.WriteLine("------");
            Console.WriteLine($"{match.HomeTeam}: {match.HomeScore}");
            Console.WriteLine($"{match.AwayTeam}: {match.AwayScore}");
            Console.WriteLine($"Winner: {match.Winner}");
            Console.WriteLine();
            Console.WriteLine(_analysisService.GetMatchSummary(
                match.HomeTeam,
                match.AwayTeam,
                match.HomeScore,
                match.AwayScore));
        }

        ReturnToMainMenu();
    }

    private void EnterMatchResult()
    {
        Console.Clear();
        ShowHeader("Enter Match Result");

        if (_matches.Count == 0)
        {
            ReturnToMainMenu("No matches are available.");
            return;
        }

        Console.WriteLine("Choose the Match ID you want to update.");
        Console.WriteLine("Enter 0 to return to the Main Menu.");
        Console.WriteLine();

        foreach (Match match in _matches)
        {
            Console.WriteLine($"ID: {match.Id} | {match.HomeTeam} vs {match.AwayTeam} | {match.Status}");
        }

        Console.WriteLine();
        Console.Write("Enter Match ID: ");

        int selectedId = ReadNumberOrReturn();

        if (selectedId == 0)
            return;

        Match? selectedMatch = _matches.FirstOrDefault(m => m.Id == selectedId);

        if (selectedMatch == null)
        {
            ReturnToMainMenu("Match ID not found.");
            return;
        }

        Console.Clear();
        ShowHeader($"Enter Result for Match #{selectedMatch.Id}");

        // Updated: 06/22/2026
        // Scores can legally be 0 in soccer, so this section no longer uses 0 as a return option.
        // The user selected the match already, so score entry now accepts 0 as a valid score.

        Console.WriteLine($"{selectedMatch.HomeTeam} vs {selectedMatch.AwayTeam}");
        Console.WriteLine("Enter the final score for each team.");
        Console.WriteLine("Note: A score of 0 is allowed.");
        Console.WriteLine();

        Console.Write($"{selectedMatch.HomeTeam} score: ");
        int homeScore = ReadScore();

        Console.Write($"{selectedMatch.AwayTeam} score: ");
        int awayScore = ReadScore();

        selectedMatch.HomeScore = homeScore;
        selectedMatch.AwayScore = awayScore;
        selectedMatch.Status = "Completed";

        selectedMatch.Winner = _analysisService.DetermineWinner(
            selectedMatch.HomeTeam,
            selectedMatch.AwayTeam,
            selectedMatch.HomeScore,
            selectedMatch.AwayScore);

        _storageService.SaveMatches(_matches);

        Console.Clear();
        ShowHeader("Result Saved");

        Console.WriteLine($"{selectedMatch.HomeTeam} {selectedMatch.HomeScore} - {selectedMatch.AwayScore} {selectedMatch.AwayTeam}");
        Console.WriteLine($"Winner: {selectedMatch.Winner}");
        Console.WriteLine();
        Console.WriteLine(_analysisService.GetMatchSummary(
            selectedMatch.HomeTeam,
            selectedMatch.AwayTeam,
            selectedMatch.HomeScore,
            selectedMatch.AwayScore));

        ReturnToMainMenu();
    }

    private void ViewTeamDashboard()
    {
        Console.Clear();
        ShowHeader("Team Dashboard");

        if (_matches.Count == 0)
        {
            ReturnToMainMenu("No matches have been added yet.");
            return;
        }

        Console.WriteLine("Enter a team name to view its record.");
        Console.WriteLine("Enter 0 to return to the Main Menu.");
        Console.WriteLine();

        Console.Write("Team name: ");
        string teamName = ReadTextOrReturn();

        if (teamName == "0")
            return;

        List<Match> teamMatches = _matches
            .Where(m =>
                m.HomeTeam.Equals(teamName, StringComparison.OrdinalIgnoreCase) ||
                m.AwayTeam.Equals(teamName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (teamMatches.Count == 0)
        {
            ReturnToMainMenu("No matches were found for that team.");
            return;
        }

        int wins = 0;
        int losses = 0;
        int draws = 0;
        int scheduled = 0;
        int goalsFor = 0;
        int goalsAgainst = 0;

        foreach (Match match in teamMatches)
        {
            if (match.Status != "Completed")
            {
                scheduled++;
                continue;
            }

            bool isHomeTeam = match.HomeTeam.Equals(teamName, StringComparison.OrdinalIgnoreCase);

            int teamScore = isHomeTeam ? match.HomeScore : match.AwayScore;
            int opponentScore = isHomeTeam ? match.AwayScore : match.HomeScore;

            goalsFor += teamScore;
            goalsAgainst += opponentScore;

            if (teamScore > opponentScore)
            {
                wins++;
            }
            else if (teamScore < opponentScore)
            {
                losses++;
            }
            else
            {
                draws++;
            }
        }

        Console.Clear();
        ShowHeader($"{teamName} Dashboard");

        Console.WriteLine($"Matches Found:       {teamMatches.Count}");
        Console.WriteLine($"Completed Matches:   {teamMatches.Count - scheduled}");
        Console.WriteLine($"Scheduled Matches:   {scheduled}");
        Console.WriteLine();
        Console.WriteLine($"Wins:                {wins}");
        Console.WriteLine($"Losses:              {losses}");
        Console.WriteLine($"Draws:               {draws}");
        Console.WriteLine($"Goals For:           {goalsFor}");
        Console.WriteLine($"Goals Against:       {goalsAgainst}");
        Console.WriteLine($"Goal Difference:     {goalsFor - goalsAgainst}");
        Console.WriteLine();

        Console.WriteLine("Team Match List");
        Console.WriteLine("----------------");

        foreach (Match match in teamMatches)
        {
            if (match.Status == "Completed")
            {
                Console.WriteLine($"{match.HomeTeam} {match.HomeScore} - {match.AwayScore} {match.AwayTeam}");
            }
            else
            {
                Console.WriteLine($"{match.HomeTeam} vs {match.AwayTeam} | {match.MatchDate} at {match.MatchTime}");
            }
        }

        ReturnToMainMenu();
    }

    private void DeleteMatch()
    {
        Console.Clear();
        ShowHeader("Delete Match");

        if (_matches.Count == 0)
        {
            ReturnToMainMenu("No matches are available to delete.");
            return;
        }

        Console.WriteLine("Choose the Match ID you want to delete.");
        Console.WriteLine("Enter 0 to return to the Main Menu.");
        Console.WriteLine();

        foreach (Match match in _matches)
        {
            Console.WriteLine($"ID: {match.Id} | {match.HomeTeam} vs {match.AwayTeam} | {match.Status}");
        }

        Console.WriteLine();
        Console.Write("Enter Match ID to delete: ");

        int selectedId = ReadNumberOrReturn();

        if (selectedId == 0)
            return;

        Match? matchToDelete = _matches.FirstOrDefault(m => m.Id == selectedId);

        if (matchToDelete == null)
        {
            ReturnToMainMenu("Match ID not found.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"You selected: {matchToDelete.HomeTeam} vs {matchToDelete.AwayTeam}");
        Console.Write("Are you sure you want to delete this match? yes/no or 0 to return: ");

        bool confirmDelete = ReadYesNoOrReturn();

        if (!confirmDelete)
        {
            ReturnToMainMenu("Delete canceled.");
            return;
        }

        _matches.Remove(matchToDelete);
        _storageService.SaveMatches(_matches);

        ReturnToMainMenu("Match deleted successfully.");
    }

    private void ShowHeader(string title)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(title.ToUpper());
        Console.WriteLine("========================================");
        Console.WriteLine();
    }

    private string ReadTextOrReturn()
    {
        string input = Console.ReadLine() ?? "";

        if (input.Trim() == "0")
            return "0";

        return input;
    }

    private int ReadNumberOrReturn()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input == "0")
                return 0;

            if (int.TryParse(input, out int number))
                return number;

            Console.Write("Please enter a valid number, or 0 to return: ");
        }
    }

    private bool ReadYesNoOrReturn()
    {
        while (true)
        {
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "0")
                return false;

            if (input == "yes" || input == "y")
                return true;

            if (input == "no" || input == "n")
                return false;

            Console.Write("Please enter yes, no, or 0 to return: ");
        }
    }

    private void ReturnToMainMenu(string message = "")
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine(message);
            Console.WriteLine();
        }

        Console.WriteLine("Enter 0 to return to the Main Menu.");

        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input == "0")
                return;

            Console.Write("Please enter 0 to return: ");
        }
    }

    // Updated: 06/22/2026
    // Reads a valid soccer score.
    // Unlike ReadNumberOrReturn, this method allows 0 because 0 is a real score.
    private int ReadScore()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int score) && score >= 0)
                return score;

            Console.Write("Please enter a valid score of 0 or higher: ");
        }
    }
}