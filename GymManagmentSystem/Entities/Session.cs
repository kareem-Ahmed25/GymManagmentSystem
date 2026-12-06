using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagmentSystem.Entities
{
    public class Session:BaseEntity
    {
        public int Capacity{ get; set; }
        public string Description { get; set; } = default!;
        public DateTime StartDate{ get; set; }
        public DateTime EndDate{ get; set; }


        #region RelationShips

        public int TrainerId{ get; set; }
        [InverseProperty("TrainerSessions")]
        public Trainer Trainer{ get; set; }


        #endregion


    }
}
