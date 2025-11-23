using ApiAiBlazorLab.Services;
using Microsoft.AspNetCore.Components;

namespace ApiAiBlazorLab.Components.Pages
{
    public partial class AiChat
    {
        [Inject]
        IAiService _aI { get; set; }

        private string Prompt = string.Empty;
        private string Response = string.Empty;
        private bool IsBusy = false;

        private async Task Send()
        {
            if (string.IsNullOrEmpty(Prompt))
            {
                Response = "Enter a prompt.";
                return;
            }

            IsBusy = true;
            Response = "";

            Response = await _aI.AskAsync(Prompt);

            IsBusy = false;
        }
    }
}
