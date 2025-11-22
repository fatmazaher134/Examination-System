

using ExaminationSystem.DTO.CourseDTO;
using ExaminationSystem.Filters;
using ExaminationSystem.Models;
using ExaminationSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService courseService;
        private readonly IMapper mapper;
        private readonly IMemoryCache memoryCash;
        private readonly IDistributedCache distributedCache;
        private readonly ILogger<CourseController> logger;
        public CourseController(ICourseService courseService,
            IMapper mapper,
            IMemoryCache memoryCache,
            ILogger<CourseController> logger,
            IDistributedCache distributedCache)
        {
            this.courseService = courseService;
            this.mapper = mapper;
            this.memoryCash = memoryCache;
            this.logger = logger;
            this.distributedCache = distributedCache;
        }

        // ----------------------------------------- from Database -----------------------------------------
        [HttpGet]
        [Benchmark]
        [Authorize(Roles = "Admin, Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetAllCourses })]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>> GetAll()
        {
            IEnumerable<GetAllCoursesDTO> courses = await courseService.GetAllCoursesAsync();
            IEnumerable<GetAllCoursesViewModel> allCourses = mapper.Map<IEnumerable<GetAllCoursesViewModel>>(courses);
            return new SuccessResponseViewModel<IEnumerable<GetAllCoursesViewModel>>( allCourses, "");
        }

        // -------------------------------------- from Memory Cache --------------------------------------
        [HttpGet]
        [Benchmark]
        [Authorize(Roles = "Admin, Instructor")]
        [Route("GetAllFromMemoryCache")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetAllCourses })]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>> GetAllFromMemoryCache()
        {
            IEnumerable<GetAllCoursesViewModel> allCourses;
            if (!memoryCash.TryGetValue("AllCourses", out allCourses))
            {
                logger.LogInformation("Cache miss - fetching courses from database.");
                IEnumerable<GetAllCoursesDTO> courses = await courseService.GetAllCoursesAsync();
                allCourses = mapper.Map<IEnumerable<GetAllCoursesViewModel>>(courses);
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                memoryCash.Set("AllCourses", allCourses, cacheEntryOptions);
            }
            
            else
            {
                logger.LogInformation("Cache hit - retrieved courses from memory cache.");
            }
            return new SuccessResponseViewModel<IEnumerable<GetAllCoursesViewModel>>(allCourses, "");
        }

        // remove memory cache
        [HttpGet]
        [Route("RemoveMemoryCache")]
        public IActionResult RemoveMemoryCache()
        {
            memoryCash.Remove("AllCourses");
            return Ok("Memory cache for AllCourses has been removed.");
        }


        // --------------------------------------from Distributed Cache --------------------------------------

        [HttpGet]
        [Benchmark]
        [Authorize(Roles = "Admin, Instructor")]
        [Route("GetAllFromDistributedCache")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetAllCourses })]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>> GetAllFromDistributedCache()
        {
            IEnumerable<GetAllCoursesViewModel> allCourses;
            var cachedCourses = await distributedCache.GetStringAsync("AllCourses");
            if (string.IsNullOrEmpty(cachedCourses))
            {
                logger.LogInformation("Distributed Cache miss - fetching courses from database.");
                IEnumerable<GetAllCoursesDTO> courses = await courseService.GetAllCoursesAsync();
                allCourses = mapper.Map<IEnumerable<GetAllCoursesViewModel>>(courses);
                var serializedCourses = System.Text.Json.JsonSerializer.Serialize(allCourses);
                var options = new DistributedCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                await distributedCache.SetStringAsync("AllCourses", serializedCourses, options);
            }
            else
            {
                logger.LogInformation("Distributed Cache hit - retrieved courses from distributed cache.");
                allCourses = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<GetAllCoursesViewModel>>(cachedCourses);
            }
            return new SuccessResponseViewModel<IEnumerable<GetAllCoursesViewModel>>(allCourses, "");
        }

        // remove distributed cache
        [HttpGet]
        [Route("RemoveDistributedCache")]
        public async Task<IActionResult> RemoveDistributedCache()
        {
            await distributedCache.RemoveAsync("AllCourses");
            return Ok("Distributed cache for AllCourses has been removed.");
        }

        // -----------------------------------------------------------------------------------------




        [HttpGet]
        [Route("api/[controller]/{id}")]
        [Authorize(Roles = "Instructor,Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetCourse })]
        public async Task<ResponseViewModel<GetAllCoursesViewModel?>> GetCourseById(int id)
        {
            CourseInfoDTO course = await courseService.GetCourseByIdAsync(id);

            if (course == null)
            {
                return new ResponseViewModel<GetAllCoursesViewModel?>
                { Data = null, IsSuccess = false, Message = "Not Found", ErrorCode = ErrorCode.CourseNotFound };
            }
            GetAllCoursesViewModel result =  mapper.Map<GetAllCoursesViewModel?>(course);

            return new SuccessResponseViewModel<GetAllCoursesViewModel>(result, "");


        }

        // add function 
        [HttpPost]
        [Authorize(Roles = "Admin, Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddCourse })]
        public async Task<ResponseViewModel<CourseCreateViewModel>>AddCourse(CourseCreateViewModel course) {
            CreateCourseDTO courseDTO = mapper.Map<CreateCourseDTO>(course);
            await courseService.AddCourse(courseDTO);
            return new SuccessResponseViewModel<CourseCreateViewModel>(course, "Course added successfully");

        }

        [HttpPut]
        [Route("Update/{id}")]
        [Authorize(Roles = "Admin, Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddCourse })]
        public async Task<ResponseViewModel<UpdateCourseRequestViewModel>>UpdateCourse(int id, UpdateCourseRequestViewModel course)
        {
            UpdateCourseRequestDTO courseDTO = mapper.Map<UpdateCourseRequestDTO>(course);
            bool success =  await courseService.UpdateCourse(id, courseDTO);
            if (!success)
            {
                return new ResponseViewModel<UpdateCourseRequestViewModel>() 
                {Data = course, IsSuccess = false, ErrorCode = ErrorCode.InvalidCouseID, Message = "Failed to update course" };
            }
            return new SuccessResponseViewModel<UpdateCourseRequestViewModel>(course, "Course updated successfully");
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ResponseViewModel<string>> DeleteCourse(int id)
        {
            bool success = await courseService.DeleteCourse(id);
            if (!success)
            {
                return new ResponseViewModel<string>()
                { Data = "Course failed to delete", IsSuccess = false, ErrorCode = ErrorCode.InvalidCouseID, Message = "Failed to delete course" };
            }
            return new SuccessResponseViewModel<string>("Course deleted successfully", "");
        }





    }
}
