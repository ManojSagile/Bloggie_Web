using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bloggie.Web.Controllers
{
    public class AdminBlogPostsController : Controller
    {

        private readonly BloggieDbContext _bloggieDbContext;

        public AdminBlogPostsController(BloggieDbContext bloggieDbContext)
        {
            _bloggieDbContext = bloggieDbContext;
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(AddBlogPostRequest addBlogPostRequest)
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

            _bloggieDbContext.BlogPosts.Add(blogPost);
            _bloggieDbContext.SaveChanges();

            return RedirectToAction("List");
        }

        [HttpGet]
        public IActionResult List()
        {
            var blogPosts = _bloggieDbContext.BlogPosts.ToList();

            return View(blogPosts);
        }
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var blogPost = _bloggieDbContext.BlogPosts.FirstOrDefault(x => x.Id == id);
            EditBlogPostRequest existedBlogPost = new EditBlogPostRequest
            {
                Id = blogPost.Id,
                Heading = blogPost.Heading,
                PageTitle = blogPost.PageTitle,
                Content = blogPost.Content,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageUrl = blogPost.FeaturedImageUrl,
                UrlHandle = blogPost.UrlHandle,
                PublishDate = blogPost.PublishDate,
                Visible = blogPost.Visible,
            };

            return View(existedBlogPost);
        }

        [HttpPost]
        public IActionResult Edit(EditBlogPostRequest editBlogPostRequest)
        {
            var id = editBlogPostRequest.Id;
            if (id != null)
            {
                var existedBlogPost = _bloggieDbContext.BlogPosts.FirstOrDefault(x => x.Id == id);

                existedBlogPost.Heading = editBlogPostRequest.Heading;
                existedBlogPost.PageTitle = editBlogPostRequest.PageTitle;
                existedBlogPost.Content = editBlogPostRequest.Content;
                existedBlogPost.ShortDescription = editBlogPostRequest.ShortDescription;
                existedBlogPost.FeaturedImageUrl = editBlogPostRequest.FeaturedImageUrl;
                existedBlogPost.UrlHandle = editBlogPostRequest.UrlHandle;
                existedBlogPost.PublishDate = editBlogPostRequest.PublishDate;
                existedBlogPost.Visible = editBlogPostRequest.Visible;

                _bloggieDbContext.SaveChanges();

                return RedirectToAction("List");
            }
            return RedirectToAction("Edit", new { id = id });
        }

        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var existedBlogPost = _bloggieDbContext.BlogPosts.FirstOrDefault(x => x.Id == id);
            if (existedBlogPost != null)
            {
                _bloggieDbContext.BlogPosts.Remove(existedBlogPost);
                _bloggieDbContext.SaveChanges();
                return RedirectToAction("List");

            }
            return RedirectToAction("Edit", new { id = id });
        }
    }
}
