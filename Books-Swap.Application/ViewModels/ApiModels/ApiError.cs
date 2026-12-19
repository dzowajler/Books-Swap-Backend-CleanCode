namespace Books_Swap_Backend_CleanCode.ViewModels.ApiModels
{
    public class ApiError : ApiResponse
    {
        public IEnumerable<string> ProblemDetails { get; set; }
    }
}
