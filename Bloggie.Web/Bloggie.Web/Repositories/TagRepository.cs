using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.Web.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly BloggieDbContext _bloggieDbContext;

        public TagRepository(BloggieDbContext bloggieDbContext)
        {
            _bloggieDbContext = bloggieDbContext;
        }

        public async  Task<Tag> AddTagAsync(AddTagRequest addTagRequest)
        {
            Tag tag = new Tag
            {
                Name = addTagRequest.Name,
                DisplayName = addTagRequest.DisplayName,
            };

            if (addTagRequest != null)
            {
                await _bloggieDbContext.Tags.AddAsync(tag);
                await _bloggieDbContext.SaveChangesAsync();
            }

            return tag;
        }

        public async Task<Tag?> DeleteTagAsync(Guid id)
        {
            var tag = await _bloggieDbContext.Tags.FirstOrDefaultAsync(x => x.Id == id);

            if (tag != null)
            {
                _bloggieDbContext.Remove(tag);

                await _bloggieDbContext.SaveChangesAsync();

                return tag;
            }
            return null;
        }

        public async Task<Tag?> EditTagAsync(EditTagRequest editTagRequest)
        {
            var id = editTagRequest.Id;

            var existedTag =await _bloggieDbContext.Tags.FirstOrDefaultAsync(x => x.Id == id);

            if (existedTag != null)
            {
                //If Id Exist in the DB We will simply load the new details to Tags table properties and then Save the Changes

                existedTag.Name = editTagRequest.Name;
                existedTag.DisplayName = editTagRequest.DisplayName;

                await _bloggieDbContext.SaveChangesAsync();

                return existedTag;
            }

            return null;
        }

        public async Task<IEnumerable<Tag>> GetAllTagsAsync()
        {
            return await _bloggieDbContext.Tags.ToListAsync();
        }

        public async Task<Tag?> GetTagAsync(Guid id)
        {
            return await _bloggieDbContext.Tags.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
