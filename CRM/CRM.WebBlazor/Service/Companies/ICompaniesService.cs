using System.Net;
using CRM.Model.ApplicationModels;
using CRM.Model.InputModels.Companies;
using CRM.Model.ViewModels.Companies;

namespace CRM.WebBlazor.Service.Companies;

public interface ICompaniesService
{
    Task<ResponseModel<IReadOnlyList<CompanyViewModel>>> GetAllCompaniesAsync();
    Task<ResponseModel<CompanyViewModel>> GetCompanyByIdAsync(Guid? id);
    Task<ResponseModel<CompanyViewModel>>GetCompanyByNameAsync(string companyName);
    Task<ResponseModel<CompanyViewModel>> CreateCompanyAsync(CompanyCreateInputModel model);
    Task<ResponseModel<HttpStatusCode>> UpdateCompanyAsync(Guid id,CompanyUpdateInputModel model);
    Task<ResponseModel<bool>> DeleteCompanyAsync(Guid id);
}