using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;

namespace Bloggie.Web.Repositories
{
    public interface IBlogPostRepository
    {
        Task<IEnumerable<BlogPost>> GetAllBlogPostsAsync();

        Task<BlogPost> GetBlogPostAsync(Guid id);

        Task<BlogPost> AddBlogPostAsync(AddBlogPostRequest addBlogPostRequest);

        Task<BlogPost?> EditBlogPostAsync(EditBlogPostRequest editBlogPostRequest);

        Task<BlogPost?> DeleteBlogPostAsync(Guid id);
    }
}
