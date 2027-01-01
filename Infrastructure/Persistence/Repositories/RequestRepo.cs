namespace Persistence.Repositories
{
    public class RequestRepo(MonqizDbContext _dbContext) : IRequestRepo
    {
        public async Task<List<Guid>> AcceptedRequestsWithHospital(Guid hospitalId)
        {
            var query = _dbContext.Requests
                .Where(x => x.HospitalId == hospitalId && x.Status == RequestStatus.Pending);

            var requestIds = await query.Select(x => x.Id).ToListAsync();

            if (requestIds.Count > 0)
                await query.ExecuteUpdateAsync(x => x.SetProperty(y => y.Status, RequestStatus.Approved));

            return requestIds;
        }

        public async Task DeleteRequestsWithHospital(Guid hospitalId)
            => await _dbContext.Requests.Where(x => x.HospitalId == hospitalId)
                .ExecuteDeleteAsync();
    }
}