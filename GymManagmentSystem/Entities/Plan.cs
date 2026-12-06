namespace GymManagmentSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationInDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }


        #region RelationShips
        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new HashSet<MemberShip>();


        #endregion


    }
}
