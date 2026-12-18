using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public static class PredictionScore
    {
        public static int Calculate(int predicted1, int predicted2, int actual1, int actual2)
        {
            if (predicted1 == actual1 && predicted2 == actual2)
            {
                return 5;
            }

            if (Math.Sign(predicted1 - predicted2) == Math.Sign(actual1 - actual2))
            {
                return 2;
            }

            return 0;
        }

        public static async Task UpdateTournamentScore(
            IPredictionRepository predictions,
            IScoreboardRepository scoreboards,
            int userId,
            int tournamentId,
            CancellationToken cancellationToken)
        {
            var mine = await predictions.List(item => item.UserId == userId, cancellationToken);
            var total = mine
                .Where(item => item.Match != null && item.Match.TournamentId == tournamentId)
                .Sum(item => item.Points);

            var rows = await scoreboards.List(
                item => item.UserId == userId && item.TournamentId == tournamentId,
                cancellationToken);
            var row = rows.FirstOrDefault();

            if (row == null)
            {
                scoreboards.Add(new Scoreboard
                {
                    UserId = userId,
                    TournamentId = tournamentId,
                    Score = total
                });
                return;
            }

            row.Score = total;
        }
    }
}
