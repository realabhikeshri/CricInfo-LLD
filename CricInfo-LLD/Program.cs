using CricInfo_LLD.Enums;
using CricInfo_LLD.Models;
using CricInfo_LLD.Services;

var teamA = new Team("India", new List<Player>
{
    new Player("Rohit"),
    new Player("Virat")
});

var teamB = new Team("Australia", new List<Player>
{
    new Player("Smith"),
    new Player("Warner")
});

var matchService = new MatchService();
var scoringService = new ScoringService();

var match = matchService.CreateMatch(teamA, teamB);
matchService.StartMatch(match);

scoringService.AddBall(match, BallType.Normal, 4);
scoringService.AddBall(match, BallType.Normal, 1);
scoringService.AddBall(match, BallType.Normal, 0, true);

Console.WriteLine($"Score: {match.CurrentInnings!.TotalRuns}/{match.CurrentInnings.Wickets}");
