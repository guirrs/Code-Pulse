using Code_Pulse.Data;
using Code_Pulse.Interface;
using Code_Pulse.Models.Domain;

namespace Code_Pulse.Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Category> CreateAsync (Category category)
        {
            await _context.Categories.AddAsync (category);
            await _context.SaveChangesAsync();

            return category;
        }
    }
}
