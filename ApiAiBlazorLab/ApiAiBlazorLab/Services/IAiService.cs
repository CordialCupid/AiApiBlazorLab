namespace ApiAiBlazorLab.Services
{
    public interface IAiService
    {
        public Task<string> AskAsync(string prompt);
    }
}
