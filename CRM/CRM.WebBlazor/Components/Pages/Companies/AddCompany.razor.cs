using CRM.Model.InputModels.Companies;
using MudBlazor;

namespace CRM.WebBlazor.Components.Pages.Companies;

public partial class AddCompany
{
    private MudForm _form = new();
    private CompanyCreateInputModel _model = new()
    {
        Name = string.Empty,
        WebSite = string.Empty
    };
    private bool _isValid = true;
    private string[] _errors = Array.Empty<string>();
    private string[] _submitErrors = Array.Empty<string>();
    
    
    private async Task CreateCompanyAsync()
    {
        await _form.ValidateAsync();
        if (!_form.IsValid || _loading)
        {
            return;
        }

        _loading = true;
        _submitErrors = Array.Empty<string>();


        try
        {
            NormalizeModel();

            var response = await CompaniesService.CreateCompanyAsync(_model);
            if (!response.IsSuccess)
            {
                Snackbar.Add(Localizer["message-company-add-fail"],Severity.Error);
                return;
            }

            Snackbar.Add(Localizer["message-company-added"], Severity.Success);
            NavManager.NavigateTo("/companies/panel");
        }
        catch (HttpRequestException)
        {
            _submitErrors = [Localizer["message-unable-to-create-customer"]];
        }
        catch (TaskCanceledException)
        {
            _submitErrors = [Localizer["message-unable-to-create-customer"]];
        }
        finally
        {
            _loading = false;
        }
    }
    
    private void NormalizeModel()
    {
        _model.Name = _model.Name.Trim();
        _model.WebSite = _model.WebSite.Trim();
        if (!string.IsNullOrWhiteSpace(_model.Phone))
        {
            _model.Phone = _model.Phone.Trim();
        }

        if (!string.IsNullOrWhiteSpace(_model.Email))
        {
            _model.Email = _model.Email.Trim();
        }

        if (!string.IsNullOrWhiteSpace(_model.Address))
        {
            _model.Address = _model.Address.Trim();
        }
    }
}