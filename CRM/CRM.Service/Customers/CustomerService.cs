using System.Net;
using CRM.DataAccess;
using CRM.Model.ApplicationModels;
using CRM.Model.Customers;
using CRM.Model.InputModels.Customers;
using CRM.Model.ViewModels.Customers;
using Microsoft.EntityFrameworkCore;

namespace CRM.Service.Customers;


public class CustomerService(ApplicationDbContext context):ICustomerService
{
    public async Task<ResponseModel<IReadOnlyList<CustomerViewModel>>> GetAllCustomersAsync()
    {
        var customers = await context.Customers
            .AsNoTracking()
            .Select(c => new CustomerViewModel
            {
                Id = c.Id,
                CompanyId = c.CompanyId,
                CompanyName = c.Company != null ? c.Company.Name : null,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber
            })
            .ToListAsync();


        return new ResponseModel<IReadOnlyList<CustomerViewModel>>
        {
            IsSuccess = true,
            Message = "Customers loaded successfully",
            Data = customers
        };
    }

    public async Task<ResponseModel<CustomerViewModel>> GetCustomerByIdAsync(Guid id)
    {
        var customer = await context.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CustomerViewModel
            {
                Id = c.Id,
                CompanyId = c.CompanyId,
                CompanyName = c.Company != null ? c.Company.Name : null,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber
            })
            .FirstOrDefaultAsync();

        if (customer is null)
        {
            return new ResponseModel<CustomerViewModel>
            {
                IsSuccess = false,
                Message = "Customer not found"
            };
        }

        return new ResponseModel<CustomerViewModel>
        {
            IsSuccess = true,
            Message = "Customer loaded successfully",
            Data = customer
        };
    }

    public async Task<ResponseModel<CustomerViewModel>> CreateCustomer(CustomerCreateInputModel model)
    {
        ArgumentNullException.ThrowIfNull(model.FirstName);
        ArgumentNullException.ThrowIfNull(model.LastName);

        var normalizedEmail = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.ToLowerInvariant();
        if (normalizedEmail is not null)
        {
            if (await context.Customers.AnyAsync(c => c.Email == normalizedEmail))
            {
                return new ResponseModel<CustomerViewModel>
                {
                    IsSuccess = false,
                    Message = "Customer with this email already exists"
                };
            }
        }
        
        var phoneExists = await context.Customers.AnyAsync(c => c.PhoneNumber == model.PhoneNumber);
        if (phoneExists)
        {
            return new ResponseModel<CustomerViewModel>
            {
                IsSuccess = false,
                Message = "Customer with this phone number already exists"
            };
        }

        var companyExists = await context.Companies.AnyAsync(c => c.Id == model.CompanyId);
        if (!companyExists)
        {
            return new ResponseModel<CustomerViewModel>
            {
                IsSuccess = false,
                Message = "Company not found"
            };
        }

        var customer = new CustomerModel
        {
            Id = Guid.NewGuid(),
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            CompanyId = model.CompanyId
        };

        context.Customers.Add(customer);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return new ResponseModel<CustomerViewModel>
            {
                IsSuccess = false,
                Message = "Database failed to add a new customer"
            };
        }
        return new ResponseModel<CustomerViewModel>
        {
            IsSuccess = true,
            Message = "Customer created successfully",
            Data = new CustomerViewModel
            {
                Id=customer.Id,
                FirstName=customer.FirstName,
                LastName=customer.LastName,
                Email=customer.Email,
                PhoneNumber=customer.PhoneNumber,
                CompanyId = customer.CompanyId
            }
        };

    }

    public async Task<ResponseModel<HttpStatusCode>> UpdateCustomer(Guid id, CustomerUpdateInputModel model)
    {
        var customerToUpdate = await context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customerToUpdate is null)
        {
            return new ResponseModel<HttpStatusCode>
            {
                IsSuccess = false,
                Message = "Customer not found",
                Data = HttpStatusCode.NotFound
            };
        }

        if (!string.IsNullOrEmpty(model.FirstName))
        {
            customerToUpdate.FirstName = model.FirstName;
        }

        if (!string.IsNullOrEmpty(model.LastName))
        {
            customerToUpdate.LastName = model.LastName;
        }

        if (!string.IsNullOrEmpty(model.Email))
        {
            if (await context.Customers.AnyAsync(c => c.Id != id && c.Email == model.Email))
            {
                return new ResponseModel<HttpStatusCode>
                {
                    IsSuccess = false,
                    Message = "Customer with this email already exists",
                    Data = HttpStatusCode.Conflict
                };
            }
            customerToUpdate.Email = model.Email;
        }

        if (!string.IsNullOrEmpty(model.PhoneNumber))
        {
            if (await context.Customers.AnyAsync(c =>
                    c.Id != id && c.PhoneNumber != null && c.PhoneNumber == model.PhoneNumber))
            {
                return new ResponseModel<HttpStatusCode>
                {
                    IsSuccess = false,
                    Message = "Customer with this phone number already exists",
                    Data = HttpStatusCode.Conflict
                };
            }
            customerToUpdate.PhoneNumber = model.PhoneNumber;
        }

        if (model.CompanyId is null)
        {
            customerToUpdate.CompanyId = null;
        }
        else
        {
            var companyIdExists = await context.Companies.AnyAsync(c => c.Id == model.CompanyId);
            if (!companyIdExists)
            {
                return new ResponseModel<HttpStatusCode>
                {
                    IsSuccess = false,
                    Message = "Company not found",
                    Data = HttpStatusCode.NotFound
                };
            }

            customerToUpdate.CompanyId = model.CompanyId;
        }
        
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ResponseModel<HttpStatusCode>
            {
                IsSuccess = false,
                Message = "Database failed to update a customer",
                Data = HttpStatusCode.Conflict
            };
        }

        return new ResponseModel<HttpStatusCode>
        {
            IsSuccess = true,
            Message = "Customer updated successfully",
        };
    }

    public async  Task<ResponseModel<bool>> DeleteCustomer(Guid id)
    {
        var customerToDelete = await context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customerToDelete is null)
        {
            return new ResponseModel<bool>
            {
                IsSuccess = false,
                Message = "Customer not found"
            };
        }

        context.Customers.Remove(customerToDelete);

        await context.SaveChangesAsync();

        return new ResponseModel<bool>
        {
            IsSuccess = true,
            Message = "Customer deleted successfully"
        };

    }
}
