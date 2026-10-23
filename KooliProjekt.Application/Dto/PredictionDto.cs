using System;

namespace KooliProjekt.Application.Dto
{
    /// <summary>
    /// Ennustus koos mängu kontekstiga: kes ennustas, millist mängu,
    /// milline oli ennustus ja milline tegelik skoor ning mitu punkti tuli.
    /// </summary>
    public class PredictionDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int MatchId { get; set; }
        public DateTime MatchDate { get; set; }
        public string Team1Name { get; set; }
        public string Team2Name { get; set; }
        public int PredictedTeam1Score { get; set; }
        public int PredictedTeam2Score { get; set; }
        public int ActualTeam1Score { get; set; }
        public int ActualTeam2Score { get; set; }
        public int Points { get; set; }
    }
}
