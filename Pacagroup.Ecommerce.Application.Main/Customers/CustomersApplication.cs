using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.UseCases.Customers
{
    public class CustomersApplication : ICustomersApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAppLogger<CustomersApplication> _logger;

        public CustomersApplication(IUnitOfWork unitOfWork, IMapper mapper, IAppLogger<CustomersApplication> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Response<bool>> InsertAsync(CustomerDTO customerDTO)
        {
            var response = new Response<bool>();

            try
            {
                var customer = _mapper.Map<Customer>(customerDTO);
                response.Data = await _unitOfWork.Customers.InsertAsync(customer);

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Customer inserted successfully.";
                    _logger.LogInformation("Customer inserted successfully.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
                _logger.LogError($"Error inserting customer: {e.Message}");
            }

            return response;
        }

        public async Task<Response<bool>> UpdateAsync(CustomerDTO customerDTO)
        {
            var response = new Response<bool>();

            try
            {
                var customer = _mapper.Map<Customer>(customerDTO);
                response.Data = await _unitOfWork.Customers.UpdateAsync(customer);

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Customer updated successfully.";
                    _logger.LogInformation("Customer updated successfully.");
                }
                else
                {
                    response.IsSuccess = true;
                    response.Message = "Customer not found.";
                    _logger.LogWarning("Customer not found for update.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
                _logger.LogError($"Error updating customer: {e.Message}");
            }

            return response;
        }

        public async Task<Response<bool>> DeleteAsync(string customerId)
        {
            var response = new Response<bool>();

            try
            {
                response.Data = await _unitOfWork.Customers.DeleteAsync(customerId);

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Customer deleted successfully.";
                    _logger.LogInformation("Customer deleted successfully.");
                }
                else
                {
                    response.IsSuccess = true;
                    response.Message = "Customer not found.";
                    _logger.LogWarning("Customer not found for deletion.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }

        public async Task<Response<CustomerDTO>> GetAsync(string customerId)
        {
            var response = new Response<CustomerDTO>();

            try
            {
                var customer = await _unitOfWork.Customers.GetAsync(customerId);
                response.Data = _mapper.Map<CustomerDTO>(customer);

                if (response.Data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Costumer found successfully.";
                    _logger.LogInformation("Customer found successfully.");
                }
                else
                {
                    response.IsSuccess = true;
                    response.Message = "Customer not found.";
                    _logger.LogWarning("Customer not found.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
                _logger.LogError($"Error retrieving customer: {e.Message}");
            }

            return response;
        }

        public async Task<Response<IEnumerable<CustomerDTO>>> GetAllAsync()
        {
            var response = new Response<IEnumerable<CustomerDTO>>();

            try
            {
                var customers = await _unitOfWork.Customers.GetAllAsync();
                response.Data = _mapper.Map<IEnumerable<CustomerDTO>>(customers);

                if (response.Data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Costumers found successfully.";
                    _logger.LogInformation("Customers found successfully.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
                _logger.LogError($"Error retrieving customers: {e.Message}");
            }

            return response;
        }

        public async Task<ResponsePagination<IEnumerable<CustomerDTO>>> GetAllWithPaginationAsync(int pageNumber, int pageSize)
        {
            var response = new ResponsePagination<IEnumerable<CustomerDTO>>();

            try
            {
                var count = await _unitOfWork.Customers.CountAsync();
                var customers = await _unitOfWork.Customers.GetAllWithPaginationAsync(pageNumber, pageSize);

                response.Data = _mapper.Map<IEnumerable<CustomerDTO>>(customers);

                if (response.Data != null)
                {
                    response.PageNumber = pageNumber;
                    response.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                    response.TotalCount = count;
                    response.IsSuccess = true;
                    response.Message = "Customers found successfully with pagination.";
                    _logger.LogInformation("Customers found successfully with pagination.");
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
                _logger.LogError($"Error retrieving customers with pagination: {e.Message}");
            }

            return response;
        }
    }
}
