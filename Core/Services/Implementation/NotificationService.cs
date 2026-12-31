using Services.Specification.NotificationsSpecification;
using Shared.Dtos.Notifications;

namespace Services.Implementation
{
    public class NotificationService(
        IDonorMatchingService _donorMatching,
        IUnitOfWork _unitOfWork,
        INotificationRepo _notificationRepo,
        INotificationPublisher _notificationPublisher) : INotificationService
    {
        public async Task CreateNotificationToBloodDonationRequest(Guid requestId)
        {
            var specification = new RequestSpecification(requestId);
            var request = await _unitOfWork.GetGenericRepo<Request>().GetByIdAsync(specification, withTracking: false) ??
                throw new NotFoundException("Request not found.");

            var users = await _donorMatching.FindMatchingDonorsAsync(request.Hospital.Address.Id, request.CreatorUserId, request.BloodType);
            if (!users.Any())
                return;

            var listOfNotifications = users.Select(userId => new Notifications
            {
                Title = $"Blood Donation Request - {request.BloodType}",
                Message = $"A patient needs {request.UnitsNeeded} unit(s) of {request.BloodType} blood.\n" +
                    $" Hospital: {request.Hospital.Name}\n Location: {request.Hospital.Address.Governorate}/{request.Hospital.Address.City}\n" +
                    $" Location Url: {request.Hospital.LocationUrl}\n Required Before: {request.RequiredDate}\n\n" +
                    $" Your blood type is compatible with this request.\n Please check the request details if you are available to donate.",
                RequestId = request.Id,
                UserId = userId,
                CreateAt = DateTime.UtcNow,
            }).ToList();

            await _unitOfWork.GetGenericRepo<Notifications>().AddRangeAsync(listOfNotifications);
            await _unitOfWork.SaveChanagesAsync();

            var publishTasks = listOfNotifications.Select(async notification =>
            {
                try
                {
                    await _notificationPublisher.PublishAsync(
                        notification.UserId,
                        notification.ToNotificationResponse());
                }
                catch (Exception)
                {
                    // TODO: Log publish failure once ILogger is added.
                }
            });

            await Task.WhenAll(publishTasks);
        }

        public async Task<ApiResponse<bool>> DeleteNotification(Guid userId, Guid notificationId)
        {
            var notification = await _unitOfWork.GetGenericRepo<Notifications>().GetByIdAsync(notificationId) ??
                throw new NotFoundException("Not Found notification with this id");
            if (notification.UserId != userId)
                throw new ForbiddenException("You cannot access this notification.");

            _unitOfWork.GetGenericRepo<Notifications>().Delete(notification);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "This notification has been successfully deleted.");
        }

        public Task<ApiResponse<PagenatedResult<NotificationsResponse>>> GetAllNotifications(Guid userId, NotificationFilter filter)
            => GetNotificationsAsync(userId, filter, true);

        public Task<ApiResponse<PagenatedResult<NotificationsResponse>>> GetUnreadNotifications(Guid userId, NotificationFilter filter)
            => GetNotificationsAsync(userId, filter, false);

        private async Task<ApiResponse<PagenatedResult<NotificationsResponse>>> GetNotificationsAsync(
            Guid userId, NotificationFilter filter, bool all)
        {
            var specification = new NotificationsByUserSpecification(userId, filter.PageIndex, filter.PageSize, all);
            var notifications = await _unitOfWork.GetGenericRepo<Notifications>().GetAllAsync(specification);
            var result = notifications.ToNotificationResponses();

            var totalSpecification = new NotificationsByUserSpecification(userId, all);
            var totalCount = await _unitOfWork.GetGenericRepo<Notifications>().GetCountAsync(totalSpecification);

            var pagination = new PagenatedResult<NotificationsResponse>(filter.PageIndex, filter.PageSize, totalCount, result);
            return ApiResponse<PagenatedResult<NotificationsResponse>>.Success(pagination,
                "Notifications have been successfully retrieved.");
        }

        public async Task<ApiResponse<bool>> ReadAllNotifications(Guid userId)
        {
            await _notificationRepo.MarkAllAsReadAsync(userId);
            return ApiResponse<bool>.Success(true, "All notifications have been marked as read.");
        }

        public async Task<ApiResponse<bool>> DeleteAllNotifications(Guid userId)
        {
            await _notificationRepo.DeleteAllAsync(userId);
            return ApiResponse<bool>.Success(true, "All notifications have been deleted.");
        }

        public async Task<ApiResponse<bool>> ReadNotification(Guid userId, Guid notificationId)
        {
            var notification = await _unitOfWork.GetGenericRepo<Notifications>().GetByIdAsync(notificationId) ??
                throw new NotFoundException("Not Found notification with this id");
            if (notification.UserId != userId)
                throw new ForbiddenException("You cannot access this notification.");

            notification.IsRead = true;
            _unitOfWork.GetGenericRepo<Notifications>().Update(notification);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true, "This notification has been marked as read.");
        }
    }
}