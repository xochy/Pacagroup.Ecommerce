using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Transversal.Common;
using System.Text;
using System.Text.Json;

namespace Pacagroup.Ecommerce.Application.UseCases.Categories
{
    public class CategoriesApplication : ICategoriesApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDistributedCache _distributedCache;

        public CategoriesApplication(IUnitOfWork unitOfWork, IMapper mapper, IDistributedCache distributedCache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _distributedCache = distributedCache;
        }

        public async Task<Response<IEnumerable<CategoryDTO>>> GetAllAsync()
        {
            var response = new Response<IEnumerable<CategoryDTO>>();
            var cacheKey = "categoriesList";

            try
            {
                var cachedCategories = await _distributedCache.GetAsync(cacheKey);

                if (cachedCategories != null)
                {
                    response.Data = JsonSerializer.Deserialize<IEnumerable<CategoryDTO>>(cachedCategories);
                }
                else
                {
                    var categories = await _unitOfWork.Categories.GetAllAsync();
                    response.Data = _mapper.Map<IEnumerable<CategoryDTO>>(categories);

                    if (response.Data != null)
                    {
                        var serializedCategories = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response.Data));
                        var cacheOptions = new DistributedCacheEntryOptions
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30), // Cache for 30 minutes
                            SlidingExpiration = TimeSpan.FromMinutes(10) // Sliding expiration of 10 minutes
                        };

                        await _distributedCache.SetAsync(cacheKey, serializedCategories, cacheOptions);
                    }
                }

                if (response.Data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Categories retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Message = $"An error occurred while retrieving categories: {ex.Message}";
            }

            return response;
        }
    }
}
