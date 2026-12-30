namespace Persistence.Repositories
{
    public class GenericRepo<TEntity>(MonqizDbContext _dbContext) : IGenericRepo<TEntity> where TEntity : class
    {
        public async Task AddAsync(TEntity entity) => await _dbContext.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<TEntity> entities) => await _dbContext.AddRangeAsync(entities);

        public void Delete(TEntity entity) => _dbContext.Remove(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false)
            => withTracking is true ? await _dbContext.Set<TEntity>().ToListAsync() :
            await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(Guid Id)
            => await _dbContext.Set<TEntity>().FindAsync(Id);

        public void Update(TEntity entity) => _dbContext.Update(entity);

        #region Specifcations

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification, bool withTracking = false)
        {
            var set = _dbContext.Set<TEntity>();
            return withTracking is true ? await SpecificationCreateQueries.CreateQuery(specification, set).ToListAsync() :
                await SpecificationCreateQueries.CreateQuery(specification, set).AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity> specification, bool withTracking = true)
        {
            var set = _dbContext.Set<TEntity>();
            var query = SpecificationCreateQueries.CreateQuery(specification, set);
            return withTracking
                ? await query.FirstOrDefaultAsync()
                : await query.AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<int> GetCountAsync(ISpecification<TEntity> specification)
        {
            var set = _dbContext.Set<TEntity>();
            return await SpecificationCreateQueries.CreateQuery(specification, set).CountAsync();
        }

        #endregion Specifcations
    }
}