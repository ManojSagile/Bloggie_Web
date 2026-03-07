using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.EditModels;
using Bloggie.Web.Models.ViewModels;
using Bloggie.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Bloggie.Web.Controllers
{
    public class AdminTagController : Controller
    {
        private readonly ITagRepository _tagRepository;

        public AdminTagController(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddTagRequest addTagRequest)
        {

            //addTagRequest is not equal means not same as Tag Class.Now we have to Map addTagRequest to Tag Model because DbContext only knows Tag Properties
            var tag = await _tagRepository.AddTagAsync(addTagRequest);

            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var tags = await _tagRepository.GetAllTagsAsync();
            return View(tags);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var tag = await _tagRepository.GetTagAsync(id);

            if (tag != null)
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
        public async Task<IActionResult> Edit(EditTagRequest editTagRequest)
        {
            var editedTag = await _tagRepository.EditTagAsync(editTagRequest);

            if (editedTag != null)
            {
                //If Id Exist in the DB We will simply load the new details to Tags table properties and then Save the Changes
                
                return RedirectToAction("List");
            }
            //IF no id Exist in the DB 
            return View("Edit", new {id=editTagRequest.Id});
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var tag = await _tagRepository.DeleteTagAsync(id);

            if (tag != null)
            {
               
                return RedirectToAction("List");
            }
            return RedirectToAction("Edit", new {id=id});
        }
    }
}

