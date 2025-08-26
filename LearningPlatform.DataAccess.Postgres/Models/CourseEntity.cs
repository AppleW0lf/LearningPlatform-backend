namespace LearningPlatform.DataAccess.Postgres.Models
{
    public class CourseEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;

        //(1 курс - много уроков) (one-to-many)
        public List<LessonEntity> Lessons { get; set; } = [];

        //(one-to-one)
        public Guid AuthorId { get; set; }

        public AuthorEntity? Author { get; set; }

        // (many-to-many)
        public List<StudentEntity> Students { get; set; } = [];
    }
}