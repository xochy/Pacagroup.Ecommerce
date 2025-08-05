using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Application.Validator;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.UseCases.Users
{
    public class UsersApplication: IUsersApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UsersDTOValidator _usersDTOValidator;

        public UsersApplication(IUnitOfWork unitOfWork, IMapper mapper, UsersDTOValidator usersDTOValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _usersDTOValidator = usersDTOValidator;
        }

        public async Task<Response<UserDTO>> Authenticate(string userName, string password)
        {
            var response = new Response<UserDTO>();
            var validation = _usersDTOValidator.Validate(new UserDTO { UserName = userName, Password = password });

            if (!validation.IsValid)
            {
                response.Message = "Validation error.";
                response.Errors = validation.Errors;
                return response;
            }

            try
            {
                var user = await _unitOfWork.Users.Authenticate(userName, password);

                response.Data = _mapper.Map<UserDTO>(user);

                if (response.Data == null)
                {
                    response.IsSuccess = true;
                    response.Message = "Invalid username or password.";
                    return response;
                }

                response.IsSuccess = true;
                response.Message = "User authenticated successfully.";
            }
            catch (InvalidOperationException)
            {
                response.IsSuccess = true;
                response.Message = "User cannot be found.";
            }
            catch (Exception e)
            {
                response.Message = e.Message;
            }

            return response;
        }
    }
}
