namespace Domain.Interfaces
{
    public interface IRequestRepo
    {
        Task DeleteRequestsWithHospital(Guid hospitalId);

        Task<List<Guid>> AcceptedRequestsWithHospital(Guid hospitalId);
    }
}