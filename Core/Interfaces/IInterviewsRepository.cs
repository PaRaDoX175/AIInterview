public interface IInterviewsRepository
{
    Task Add(PassedInterview interview);
    Task Update(PassedInterview interview);
    Task<List<PassedInterview>> GetListForUser(string userId);
    Task<List<PassedInterview>> GetWholeList();
    Task<PassedInterview> GetById(Guid id);
}