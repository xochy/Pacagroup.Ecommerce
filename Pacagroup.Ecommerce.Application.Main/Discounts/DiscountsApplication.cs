using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Application.Validator;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.UseCases.Discounts
{
    public class DiscountsApplication : IDiscountsApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly DiscountDTOValidator _validator;

        public DiscountsApplication(IUnitOfWork unitOfWork, IMapper mapper, DiscountDTOValidator validator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<Response<bool>> Create(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            try
            {
                var validation = await _validator.ValidateAsync(discountDTO, cancellationToken);

                if (!validation.IsValid)
                {
                    response.Message = "Validation errors";
                    response.Errors = validation.Errors;
                    return response;
                }

                var discount = _mapper.Map<Discount>(discountDTO);
                await _unitOfWork.Discounts.InsertAsync(discount);

                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Record created successfully";
                }
            }
            catch (Exception e)
            {
                response.IsSuccess = true;
                response.Message = e.Message; 
            }

            return response;
        }

        public async Task<Response<bool>> Update(DiscountDTO discountDTO, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            try
            {
                var validation = await _validator.ValidateAsync(discountDTO, cancellationToken);

                if (!validation.IsValid)
                {
                    response.Message = "Validation errors";
                    response.Errors = validation.Errors;
                    return response;
                }

                var discount = _mapper.Map<Discount>(discountDTO);
                await _unitOfWork.Discounts.UpdateAsync(discount);

                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Record Updated successfully";
                }
            }
            catch (Exception e)
            {
                response.IsSuccess = true;
                response.Message = e.Message;
            }

            return response;
        }

        public async Task<Response<bool>> Delete(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<bool>();

            try
            {
                await _unitOfWork.Discounts.DeleteAsync(id.ToString());
                response.Data = await _unitOfWork.Save(cancellationToken) > 0;

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = "Record deleted successfully";
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }

        public async Task<Response<DiscountDTO>> Get(int id, CancellationToken cancellationToken = default)
        {
            var response = new Response<DiscountDTO>();

            try
            {
                var discount = await _unitOfWork.Discounts.GetAsync(id, cancellationToken);

                if(discount is null)
                {
                    response.IsSuccess = true;
                    response.Message = "Record does not exist";
                    return response;
                }

                response.Data = _mapper.Map<DiscountDTO>(discount);
                response.IsSuccess = true;
                response.Message = "Record found successfully";
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }

        public async Task<Response<List<DiscountDTO>>> GetAll(CancellationToken cancellationToken = default)
        {
            var response = new Response<List<DiscountDTO>>();
            try
            {
                var discounts = await _unitOfWork.Discounts.GetAllAsync(cancellationToken);
                response.Data = _mapper.Map<List<DiscountDTO>>(discounts);

                if (response.Data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Records found successfully";
                }
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }
    }
}
