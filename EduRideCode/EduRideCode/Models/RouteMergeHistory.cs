namespace EduRideCode.Models
{
    public class RouteMergeHistory
    {

        public int MergeId { get; set; }
        public int OriginalRoute1Id { get; set; }
        public int OriginalRoute2Id { get; set; }
        public int NewRouteId { get; set; }
        public int InitiatedByAdminId { get; set; }
        public DateTime MergeDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsNotifiedToStudents { get; set; }

        public Route OriginalRoute1 { get; set; }
        public Route OriginalRoute2 { get; set; }
        public Route NewRoute { get; set; }
        public Admin InitiatedByAdmin { get; set; }

        public RouteMergeHistory()
        {
            MergeDate = DateTime.Now;
            EffectiveDate = DateTime.Now;
            IsNotifiedToStudents = false;
        }

        public RouteMergeHistory(int route1Id, int route2Id, int newRouteId, int adminId)
        {
            OriginalRoute1Id = route1Id;
            OriginalRoute2Id = route2Id;
            NewRouteId = newRouteId;
            InitiatedByAdminId = adminId;
            MergeDate = DateTime.Now;
            EffectiveDate = DateTime.Now;
            IsNotifiedToStudents = false;
        }
    }
}
