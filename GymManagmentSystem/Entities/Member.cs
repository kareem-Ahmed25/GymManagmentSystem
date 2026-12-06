namespace GymManagmentSystem.Entities
{
    public class Member: GymUser
    {
        public string? Photo{ get; set; }



        #region RelationShips
        public ICollection<MemberShip> MemberShipSubscriptions { get; set; } = new HashSet<MemberShip>();


        #endregion

    }
}
