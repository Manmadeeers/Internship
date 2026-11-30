using System.Net;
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

    public async Task<ResponseModel<HttpStatusCode>> UpdateCompanyAsync(Guid id, CompanyUpdateInputModel model)
    {
        return await httpClientService.PutAsync<CompanyUpdateInputModel, HttpStatusCode>($"api/companies/{id}", model);
    }

    public async Task<ResponseModel<bool>> DeleteCompanyAsync(Guid id)
    {
        return await httpClientService.DeleteAsync<bool>($"/api/companies/{id}");
    }
}