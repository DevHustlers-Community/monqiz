using Domain.Interfaces.Specification;

namespace Services.Specification.NotificationsSpecification
{
    internal class NotificationsByUserSpecification : BaseSpecification<Notifications>
    {
        public NotificationsByUserSpecification(Guid userId, bool All = true)
            : base(e => e.UserId == userId && (All || !e.IsRead))
        {
        }

        public NotificationsByUserSpecification(Guid userId, int pageIndex, int pageSize = 10, bool All = true)
            : this(userId, All)
        {
            AddOrderDesc(n => n.CreateAt);
            ApplyPagenation(pageIndex, pageSize);
        }
    }
}