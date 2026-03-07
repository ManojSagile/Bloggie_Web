using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bloggie.Web.Controllers
{
    public class AdminTagController : Controller
    {
        private readonly BloggieDbContext _bloggieDbContext;

        public AdminTagController(BloggieDbContext bloggieDbContext) 
        {
            _bloggieDbContext = bloggieDbContext;
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(AddTagRequest addTagRequest)
        {
            //addTagRequest is not equal means not same as Tag Class.Now we have to Map addTagRequest to Tag Model because DbContext only knows Tag Properties
            Tag tag = new Tag
            {
                Name = addTagRequest.Name,
                DisplayName = addTagRequest.DisplayName,
            };

            if(addTagRequest != null)
            {
                _bloggieDbContext.Tags.Add(tag);
                _bloggieDbContext.SaveChanges();
            }

            return RedirectToAction("List");
        }

        [HttpGet]
        public IActionResult List()
        {
            var tags = _bloggieDbContext.Tags.ToList();
            return View(tags);
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var tag = _bloggieDbContext.Tags.FirstOrDefault(x => x.Id == id);

            if(tag != null)
            {
                EditTagRequest existedTag = new EditTagRequest
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    DisplayName = tag.DisplayName
                };

                return View(existedTag);
            }

            return View(null);
        }

        [HttpPost]
        public IActionResult Edit(EditTagRequest editTagRequest)
        {
            var id = editTagRequest.Id;

            var existedTag = _bloggieDbContext.Tags.FirstOrDefault(x => x.Id == id);

            if(existedTag!=null)
            {
                //If Id Exist in the DB We will simply load the new details to Tags table properties and then Save the Changes
                existedTag.Name = editTagRequest.Name;
                existedTag.DisplayName = editTagRequest.DisplayName;

                _bloggieDbContext.SaveChanges();

                return RedirectToAction("List");
            }
            //IF no id Exist in the DB 
            return View("Edit", new {id=editTagRequest.Id});
        }

        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var tag = _bloggieDbContext.Tags.FirstOrDefault(x => x.Id == id);

            if(tag != null)
            {
                _bloggieDbContext.Remove(tag);
                _bloggieDbContext.SaveChanges();

                return RedirectToAction("List");
            }
            return RedirectToAction("Edit", new {id=id});
        }
    }
}

