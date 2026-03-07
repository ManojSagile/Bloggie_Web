using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.Web.Repositories
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly BloggieDbContext _bloggieDbContext;
        
        public BlogPostRepository(BloggieDbContext bloggieDbContext)
        {
            _bloggieDbContext=bloggieDbContext;
        }

        public async Task<BlogPost> AddBlogPostAsync(AddBlogPostRequest addBlogPostRequest)
        {
            BlogPost blogPost = new BlogPost
            {
                Heading = addBlogPostRequest.Heading,
                PageTitle = addBlogPostRequest.PageTitle,
                Content = addBlogPostRequest.Content,
                ShortDescription = addBlogPostRequest.ShortDescription,
                FeaturedImageUrl = addBlogPostRequest.FeaturedImageUrl,
                UrlHandle = addBlogPostRequest.UrlHandle,
                PublishDate = addBlogPostRequest.PublishDate,
                Visible = addBlogPostRequest.Visible,
            };

            await _bloggieDbContext.BlogPosts.AddAsync(blogPost);
            await _bloggieDbContext.SaveChangesAsync();

            return blogPost;
        }

        public async Task<BlogPost?> DeleteBlogPostAsync(Guid id)
        {
            var existedBlogPost = await _bloggieDbContext.BlogPosts.FirstOrDefaultAsync(x => x.Id == id);
            if (existedBlogPost != null)
            {
                _bloggieDbContext.BlogPosts.Remove(existedBlogPost);
                await _bloggieDbContext.SaveChangesAsync();
               
                return existedBlogPost;
            }
            return null;
        }

        public async Task<BlogPost?> EditBlogPostAsync(EditBlogPostRequest editBlogPostRequest)
        {
            var id = editBlogPostRequest.Id;

            if (id != null)
            {
                var existedBlogPost = await _bloggieDbContext.BlogPosts.FirstOrDefaultAsync(x => x.Id == id);

                existedBlogPost.Heading = editBlogPostRequest.Heading;
                existedBlogPost.PageTitle = editBlogPostRequest.PageTitle;
                existedBlogPost.Content = editBlogPostRequest.Content;
                existedBlogPost.ShortDescription = editBlogPostRequest.ShortDescription;
                existedBlogPost.FeaturedImageUrl = editBlogPostRequest.FeaturedImageUrl;
                existedBlogPost.UrlHandle = editBlogPostRequest.UrlHandle;
                existedBlogPost.PublishDate = editBlogPostRequest.PublishDate;
                existedBlogPost.Visible = editBlogPostRequest.Visible;

                await _bloggieDbContext.SaveChangesAsync();

                return existedBlogPost;
            }
            return null;
        }

        public async Task<IEnumerable<BlogPost>> GetAllBlogPostsAsync()
        {
            return await _bloggieDbContext.BlogPosts.ToListAsync();
        }

        public async Task<BlogPost?> GetBlogPostAsync(Guid id)
        {
            return await _bloggieDbContext.BlogPosts.FirstOrDefaultAsync(x => x.Id == id);

        }
    }
}
