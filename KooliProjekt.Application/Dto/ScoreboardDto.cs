namespace KooliProjekt.Application.Dto
{
    /// <summary>
    /// Edetabeli rida: kasutaja, turniir ja kogupunktid.
    /// </summary>
    public class ScoreboardDto
    {
        public int Id { get; set; }
        public int TournamentId { get; set; }
        public string TournamentName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int Score { get; set; }
    }
}
