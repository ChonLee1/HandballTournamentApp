using SQLite;

namespace HandballTournamentApp.Models
{
    /// <summary>
    /// Väzobná entita reprezentujúca vzťah medzi turnajom a tímom.
    /// Umožňuje realizovať vzťah many-to-many (viacero tímov na turnaji a tím môže byť na viacerých turnajoch).
    /// </summary>
    public class TournamentTeam
    {
        /// <summary>
        /// Jedinečný identifikátor väzby medzi turnajom a tímom.
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Identifikátor turnaja, na ktorý sa väzba vzťahuje.
        /// Cudzí kľúč odkazujúci na tabuľku Tournament.
        /// </summary>
        public int TournamentId { get; set; }

        /// <summary>
        /// Identifikátor tímu, na ktorý sa väzba vzťahuje.
        /// Cudzí kľúč odkazujúci na tabuľku Team.
        /// </summary>
        public int TeamId { get; set; }
    }
}