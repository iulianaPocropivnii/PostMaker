using System.Data.SqlClient;
using DAL.Abstract;
using Dapper;
using Domain;

namespace DAL.Concret
{
    public class PostRepository : IPostRepository
    {
        [Obsolete]
        public void CreatePost(Post post)
        {
            string sql = "INSERT INTO Post (Author, Content) VALUES (@Author, @Content)";

            using (var connection = new SqlConnection(DatabaseOptions.DatabaseConnectionString))
            {
                connection.Execute(sql, new { Author = post.Author, Content = post.Content });
            }
        }

        public IList<Post> GetPosts()
        {
            List<Post> posts;
            string sql = "SELECT * FROM Post WHERE CreatedAt >= DATEADD(day, -1, GETDATE()) ORDER BY CreatedAt DESC";

            using (var connection = new SqlConnection(DatabaseOptions.DatabaseConnectionString))
            {
                posts = connection.Query<Post>(sql).ToList();
            }

            return posts;
        }
    }
}
