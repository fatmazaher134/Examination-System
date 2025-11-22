namespace ExaminationSystem.ViewModels
{
    public class SuccessResponseViewModel<T> : ResponseViewModel<T>
    {
        public SuccessResponseViewModel(T data, string message)
        {
            Data = data;
            IsSuccess = true;
            Message = message;
            ErrorCode = ErrorCode.NoError;
        }
    }
}
