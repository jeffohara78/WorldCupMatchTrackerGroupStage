namespace WorldCupMatchTracker.Services;

public class MatchAnalysisService
{
    public string DetermineWinner(string homeTeam, string awayTeam, int homeScore, int awayScore)
    {
        if (homeScore > awayScore)
            return homeTeam;

        if (awayScore > homeScore)
            return awayTeam;

        return "Draw";
    }

    public string GetMatchSummary(string homeTeam, string awayTeam, int homeScore, int awayScore)
    {
        if (homeScore > awayScore)
            return $"{homeTeam} deafeated {awayTeam}";

        if (awayScore > homeScore)
            return $"{awayTeam} defeated {homeTeam}";

        return $"{homeTeam} and {awayTeam} finished in a draw.";
    }
}