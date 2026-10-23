namespace KooliProjekt.Application.Dto
{
    /// <summary>
    /// Turniir koos mängude arvuga, et kasutaja näeks kohe kui aktiivne hooaeg on.
    /// </summary>
    public class TournamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MatchCount { get; set; }
    }
}
