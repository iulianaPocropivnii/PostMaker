using BLL.Abstract;
using DAL.Abstract;
using DataContract;
using Domain;

namespace BLL.Concret
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public void CreatePost(PostDto dto)
        {
            var post = new Post()
            {
                Author = dto.Author,
                Content = dto.Content.Replace("\n", "<br />"),
                CreatedAt = dto.CreatedAt,
                Id = dto.Id 
            };
            _postRepository.CreatePost(post);
        }

        public IList<PostDto> GetAllPosts()
        {
            var posts = _postRepository.GetPosts();

            var dtos = posts.Select(x => new PostDto()
            {
                Author = x.Author,
                Content = x.Content,
                CreatedAt = x.CreatedAt,
                Id = x.Id
            }).ToList();

            return dtos;
        }
    }
}
