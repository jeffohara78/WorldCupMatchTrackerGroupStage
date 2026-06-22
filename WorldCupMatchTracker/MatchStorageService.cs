using System.Text.Json;
using WorldCupMatchTracker.Models;

namespace WorldCupMatchTracker.Services;

public class MatchStorageService
{
    private readonly string _filePath = "matches.json";

    public List<Match> LoadMatches()
    { 
        if (!File.Exists(_filePath))
            return new List<Match>();

        string json = File.ReadAllText(_filePath);

        return JsonSerializer.Deserialize<List<Match>>(json) ?? new List<Match>();
    }

    public void SaveMatches(List<Match> matches)
    { 
        string json = JsonSerializer.Serialize(matches, new JsonSerializerOptions
        { WriteIndented = true });

        File.WriteAllText(_filePath, json);
    }
}