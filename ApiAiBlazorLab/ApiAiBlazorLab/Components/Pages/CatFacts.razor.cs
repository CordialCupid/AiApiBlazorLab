using ApiAiBlazorLab.Services;
using Microsoft.AspNetCore.Components;

namespace ApiAiBlazorLab.Components.Pages
{
    public partial class CatFacts
    {
        [Inject]
        ICatFactService _catFacts { get; set; }

        private string Fact = string.Empty;
        private bool IsLoading = false;

        private async Task LoadFact()
        {
            IsLoading = true;
            Fact = string.Empty;
            Fact = await _catFacts.GetRandomFactAsync();
            IsLoading = false;
        }
    }
}
