using Code_Pulse.Models.Domain;

namespace Code_Pulse.Interface
{
    public interface ICategoryRepository
    {
        Task<Category> CreateAsync(Category category);
    }
}
