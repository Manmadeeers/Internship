using CRM.Model.ApplicationModels;
using CRM.Model.InputModels.Companies;
using CRM.Model.ViewModels.Companies;

namespace CRM.WebBlazor.Service.Companies;

public class CompaniesService(AuthenticatedHttpClientService httpClientService):ICompaniesService
{
    public async Task<ResponseModel<IReadOnlyList<CompanyViewModel>>> GetAllCompaniesAsync()
    {
        return await httpClientService.GetAsync<IReadOnlyList<CompanyViewModel>>("/api/companies");
    }

    public async Task<ResponseModel<CompanyViewModel>> GetCompanyByIdAsync(Guid? id)
    {
        if (id is null)
        {
            return new ResponseModel<CompanyViewModel>
            {
                IsSuccess = true,
                Message = "Company is null",
                Data = null
            };
        }
        return await httpClientService.GetAsync<CompanyViewModel>($"/api/companies/{id}");
    }

    public async Task<ResponseModel<CompanyViewModel>> GetCompanyByNameAsync(string companyName)
    {
        return await httpClientService.GetAsync<CompanyViewModel>($"/api/companies/{companyName}");
    }

    public async Task<ResponseModel<CompanyViewModel>> CreateCompanyAsync(CompanyCreateInputModel model)
    {
        return await httpClientService.PostAsync<CompanyCreateInputModel, CompanyViewModel>("/api/companies/",model);
    }

    public Task<ResponseModel<bool>> UpdateCompanyAsync(Guid id, CompanyUpdateInputModel model)
    {
        throw new NotImplementedException();
    }

    public Task<ResponseModel<bool>> DeleteCompanyAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}