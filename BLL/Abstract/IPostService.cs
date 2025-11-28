using DataContract;

namespace BLL.Abstract
{
    public interface IPostService
    {
        IList<PostDto> GetAllPosts();

        void CreatePost(PostDto dto);
    }
}
