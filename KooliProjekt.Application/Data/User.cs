using System.Collections.Generic;

namespace KooliProjekt.Application.Data
{
    /// <summary>
    /// Rakenduse kasutaja, kes ennustab jalgpallimängude skoore ja kogub punkte.
    /// </summary>
    public class User
    {
        /// <summary>Kasutaja unikaalne identifikaator.</summary>
        public int Id { get; set; }

        /// <summary>Kasutajanimi, millega kasutaja sisse logib.</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Kasutaja parooli räsi. Lihtteksti andmebaasi ei salvestata.</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>Kas kasutaja tohib teha admini toiminguid.</summary>
        public bool IsAdmin { get; set; }

        /// <summary>Selle kasutaja mänguenustused.</summary>
        public IList<Prediction> Predictions { get; set; } = new List<Prediction>();

        /// <summary>Selle kasutaja punktiseisud turniiride kaupa.</summary>
        public IList<Scoreboard> Scoreboards { get; set; } = new List<Scoreboard>();
    }
}
