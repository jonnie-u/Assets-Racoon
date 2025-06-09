namespace AssetsRacoon.Editor.MVVM.Models
{
    public class ProcessingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string[] ProcessedFiles { get; set; }

        public ProcessingResult(bool success, string message, string[] processedFiles = null)
        {
            Success = success;
            Message = message;
            ProcessedFiles = processedFiles ?? new string[0];
        }

        public static ProcessingResult CreateSuccess(string message, string[] processedFiles = null)
        {
            return new ProcessingResult(true, message, processedFiles);
        }

        public static ProcessingResult CreateFailure(string message)
        {
            return new ProcessingResult(false, message);
        }
    }
}