using LearningPlatform.DataAccess.Postgres.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.DataAccess.Postgres.Repositories
{
    public class CourseRepository
    {
        private readonly LearningDbContext _dbContext;

        public CourseRepository(LearningDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<CourseEntity>> GetCoursesAsync()
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<CourseEntity>> GetCoursesWithLessonsAsync()
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .Include(c => c.Lessons)
                .ToListAsync();
        }

        public async Task<CourseEntity?> GetCoursesByIdAsync(Guid Id)
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == Id);
        }

        public async Task<List<CourseEntity>> GetCoursesByFilterAsync(string title, decimal price)
        {
            var query = _dbContext.Courses.AsNoTracking();
            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(c => c.Title.Contains(title));
            }
            if (price > 0)
            {
                query = query.Where(c => c.Price > price);
            }
            return await query.ToListAsync();
        }

        public async Task<List<CourseEntity>> GetCoursesByPageAsync(int page, int pageSize)
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task Add(Guid id, Guid authorId, string title, string description, decimal price)
        {
            var courseEntity = new CourseEntity
            {
                Id = id,
                AuthorId = authorId,
                Title = title,
                Description = description,
                Price = price
            };
            await _dbContext.AddAsync(courseEntity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task OldUpdateAsync(Guid id, Guid authorId, string title, string description, decimal price)
        {
            var courseEntity = await _dbContext.Courses.FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new Exception();
            courseEntity.Title = title;
            courseEntity.Description = description;
            courseEntity.AuthorId = authorId;
            courseEntity.Price = price;
            await _dbContext.SaveChangesAsync();
        }

        public async Task NewUpdateAsync(Guid id, Guid authorId, string title, string description, decimal price)
        {
            await _dbContext.Courses
                .Where(c => c.Id == id)
                .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Title, title)
                .SetProperty(c => c.Description, description)
                .SetProperty(c => c.Price, price)
                .SetProperty(c => c.AuthorId, authorId)
                );
        }

        public async Task DeleteAsynce(Guid id)
        {
            await _dbContext.Courses
                .Where(c => c.Id == id)
                .ExecuteDeleteAsync();
        }
    }
}