using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorService instructorService;
        private readonly IMapper mapper;
        public InstructorController(IInstructorService instructorService, IMapper mapper)
        {
            this.instructorService = instructorService;
            this.mapper = mapper;
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetAllInstructors })]
        public async Task<ResponseViewModel<IEnumerable<GetAllInstructorsViewModels>>> GetAll()
        {
            IEnumerable<GetAllInstructorsDTO> instructors = await instructorService.GetAllInstructors();
            IEnumerable<GetAllInstructorsViewModels> allInstructors =
                mapper.Map<IEnumerable<GetAllInstructorsViewModels>>(instructors);
            return new SuccessResponseViewModel<IEnumerable<GetAllInstructorsViewModels>>(allInstructors, "");
        }

        [HttpGet]
        [Route("api/[controller]/{id}")]
        [Authorize(Roles = "Admin, Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetInstructor })]
        public async Task<ResponseViewModel<GetInstuctorInfoViewModel?>> GetInstructorById(int id)
        {
            GetInstructorInfoDTO instructor = await instructorService.GetInstructorById(id);
            if (instructor == null)
            {
                return new ResponseViewModel<GetInstuctorInfoViewModel?>
                { Data = null, IsSuccess = false, Message = "Not Found", ErrorCode = ErrorCode.InstructorNotFound };
            }
            GetInstuctorInfoViewModel result = mapper.Map<GetInstuctorInfoViewModel?>(instructor);
            return new SuccessResponseViewModel<GetInstuctorInfoViewModel>(result, "");
        }

        // add function
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddInstructor })]
        public async Task<ResponseViewModel<CreateInstructorViewModel>> AddInstructor(CreateInstructorViewModel instructor)
        {
            CreateInstructorDTO instructorDTO = mapper.Map<CreateInstructorDTO>(instructor);
            await instructorService.AddInstructor(instructorDTO);
            return new SuccessResponseViewModel<CreateInstructorViewModel>(instructor, "Instructor added successfully");
        }

        [HttpPut]
        [Route("Update/{id}")]
        [Authorize(Roles = "Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.UpdateInstructor })]
        public async Task<ResponseViewModel<UpdateInstructorViewModel>> UpdateInstructor(int id, UpdateInstructorViewModel instructor)
        {
            UpdateInstructorDTO instructorDTO = mapper.Map<UpdateInstructorDTO>(instructor);
            bool isUpdated = await instructorService.UpdateInstructor(id, instructorDTO);
            if (!isUpdated)
            {
                return new ResponseViewModel<UpdateInstructorViewModel>
                { Data = null, IsSuccess = false, Message = "Not Found", ErrorCode = ErrorCode.InstructorNotFound };
            }
            return new SuccessResponseViewModel<UpdateInstructorViewModel>(instructor, "Instructor updated successfully");
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.DeleteInstructor })]
        public async Task<ResponseViewModel<string>> DeleteInstructor(int id)
        {
            bool isDeleted = await instructorService.DeleteInstructor(id);
            if (!isDeleted)
            {
                return new ResponseViewModel<string>
                { Data = null, IsSuccess = false, Message = "Not Found", ErrorCode = ErrorCode.InstructorNotFound };
            }
            return new SuccessResponseViewModel<string>(null, "Instructor deleted successfully");
        }
    }
}