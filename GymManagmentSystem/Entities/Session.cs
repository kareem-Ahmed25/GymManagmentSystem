namespace GymManagmentSystem.Entities
{
    public class Session:BaseEntity
    {
        public int Capacity{ get; set; }
        public string Description { get; set; } = default!;
        public DateTime StartDate{ get; set; }
        public DateTime EndDate{ get; set; }
    }
}
