namespace LearningPlatform.DataAccess.Postgres.Models
{
    public class AuthorEntity
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public Guid CourseId { get; set; }

        //(one-to-one)
        public CourseEntity? Course { get; set; }
    }
}