namespace WorldCupMatchTracker.Models;

public class Match
{
    public int Id { get; set; }

    public string HomeTeam { get; set; } = "";
    public string AwayTeam { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string Stadium { get; set; } = "";
    public string MatchDate { get; set; } = "";
    public string MatchTime { get; set; } = "";

    public string Status { get; set; } = "Scheduled";
    public string Winner { get; set; } = "Not decided yet";

    public int HomeScore { get; set; }
    public int AwayScore { get; set; }

    public DateTime DateAdded {  get; set; } = DateTime.Now;
}