using System.Diagnostics;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamController : ControllerBase
    {
        private readonly IExamService _examService;
        private readonly IMapper _mapper;
        private readonly MyBackgroundService _myBackgroundService;
        public ExamController(IExamService examService, IMapper mapper, MyBackgroundService myBackgroundService)
        {
            _examService = examService;
            _mapper = mapper;
            _myBackgroundService = myBackgroundService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetAllExams })]
        public async Task<ResponseViewModel<IEnumerable<GetAllExamsViewModel>>> GetAllExams()
        {
            IEnumerable<GetAllExamsDTO> exams = await _examService.GetAllExamsAsync();
            IEnumerable<GetAllExamsViewModel> examsViewModel = _mapper.Map<IEnumerable<GetAllExamsViewModel>>(exams);
            return ResponseViewModel<IEnumerable<GetAllExamsViewModel>>.Success(examsViewModel);
        }

        [HttpGet("{Id}")]
        [Authorize(Roles = "Admin,Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.GetExam })]
        public async Task<ResponseViewModel<GetExamInfoViewModel>> GetExamById(int Id)
        {
            GetExamInfoDTO exam = await _examService.GetExamByIdAsync(Id);
            GetExamInfoViewModel examViewModel = _mapper.Map<GetExamInfoViewModel>(exam);
            return ResponseViewModel<GetExamInfoViewModel>.Success(examViewModel);
        }


        //------------------------------------ Custom Bachground Jobs -----------------------------
        //[HttpPost]
        //[Authorize(Roles = "Admin,Instructor")]
        //[TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddExam })]
        //public async Task<ResponseViewModel<string>> CreateExam(CreateExamViewModel createExamViewModel)
        //{
        //    CreateExamDTO createExamDTO = _mapper.Map<CreateExamDTO>(createExamViewModel);
        //    bool result = await _examService.CreateExamAsync(createExamDTO);
        //    if (result)
        //    {
        //        string examTitle = createExamViewModel.Title;
        //        _myBackgroundService.EnqueueFireAndForgetJob(() => 
        //        Task.Run(() => 
        //        {
        //            // Simulate sending notification (e.g., email) to students
        //            Debug.WriteLine($"Notification: A new exam '{examTitle}' has been created.");
        //        }));

        //        _myBackgroundService.SceduledDelayedJob(() =>
        //        Task.Run(() =>
        //        {
        //            // Simulate generating exam report after a delay
        //            Debug.WriteLine($"Report: Exam '{examTitle}' report has been generated.");
        //        }), TimeSpan.FromSeconds(20));

        //        return ResponseViewModel<string>.Success("Exam created successfully");


        //    }
        //    return new ResponseViewModel<string>()
        //    {
        //        IsSuccess = false,
        //        Message = "Failed to create exam"
        //    };
        //}

        // -------------------------------------------using hangfire ---------------------------

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddExam })]
        public async Task<ResponseViewModel<string>> CreateExam(CreateExamViewModel createExamViewModel)
        {
            CreateExamDTO createExamDTO = _mapper.Map<CreateExamDTO>(createExamViewModel);
            bool result = await _examService.CreateExamAsync(createExamDTO);
            if (result)
            {
                string examTitle = createExamViewModel.Title;
                // Enqueue a background job to send notification
                Hangfire.BackgroundJob.Enqueue(() => Debug.WriteLine($"Notification: A new exam '{examTitle}' has been created."));

                // Schedule a delayed job to generate exam report
                Hangfire.BackgroundJob.Schedule(() => Debug.WriteLine($"Report: Exam '{examTitle}' report has been generated."), TimeSpan.FromSeconds(3));
                
                return ResponseViewModel<string>.Success("Exam created successfully");
            }
            return new ResponseViewModel<string>()
            {
                IsSuccess = false,
                Message = "Failed to create exam"
            };
        }

        //----------------------------------------------------------------------------------------
        [HttpPut("{Id}")]
        [Authorize(Roles = "Admin,Instructor")]
        [TypeFilter<CustomAuthorizeFilter>(Arguments = new object[] { Feature.AddExam })]
        public async Task<ResponseViewModel<string>> UpdateExam(int Id, UpdateExamViewModel updateExamViewModel)
        {
            UpdateExamDTO updateExamDTO = _mapper.Map<UpdateExamDTO>(updateExamViewModel);
            bool result = await _examService.UpdateExamAsync(Id, updateExamDTO);
            if (result)
                return ResponseViewModel<string>.Success("Exam updated successfully");
            return new ResponseViewModel<string>()
            {
                IsSuccess = false,
                Message = "Failed to update exam"
            };
        }

        [HttpDelete("{Id}")]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<ResponseViewModel<string>> DeleteExam(int Id)
        {
            bool result = await _examService.DeleteExamAsync(Id);
            if (result)
                return ResponseViewModel<string>.Success("Exam deleted successfully");
            return new ResponseViewModel<string>()
            {
                IsSuccess = false,
                Message = "Failed to delete exam"
            };
        }

    }
}
