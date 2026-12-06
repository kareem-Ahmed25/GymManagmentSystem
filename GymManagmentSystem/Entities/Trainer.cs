using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; } = default!;
        public Specialities Specialities { get; set; }




        #region RelationShips
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();


        #endregion



    }
}
