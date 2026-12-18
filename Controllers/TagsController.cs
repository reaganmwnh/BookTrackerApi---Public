using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {

        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        /// <summary>
        /// Returns list of all tags stored in the BookTracker database
        /// </summary>
        [HttpGet("get-all-tags")]
        public async Task<ActionResult<List<string>>> GetAllTags()
        {
            return await _tagService.GetAllTagsAsync();
        }
    }
}