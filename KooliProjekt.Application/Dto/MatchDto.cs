using System;

namespace KooliProjekt.Application.Dto
{
    /// <summary>
    /// Mängu vaade: kuupäev, turniir, mõlema võistkonna nimi ja skoor.
    /// Identifikaatorid jäävad alles, et klient saaks seotud vaateid avada.
    /// </summary>
    public class MatchDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int RoundId { get; set; }
        public int TournamentId { get; set; }
        public string TournamentName { get; set; }
        public int Team1Id { get; set; }
        public string Team1Name { get; set; }
        public int Team2Id { get; set; }
        public string Team2Name { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
    }
}
