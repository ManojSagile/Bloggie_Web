using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;

namespace Bloggie.Web.Repositories
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetAllTagsAsync();

        Task<Tag> GetTagAsync(Guid id);

        Task<Tag> AddTagAsync(AddTagRequest addTagRequest);

        Task<Tag?> EditTagAsync(EditTagRequest editTagRequest);

        Task<Tag?> DeleteTagAsync(Guid id);
    }
}
