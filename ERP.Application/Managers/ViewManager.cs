using AspNetCoreHero.Results;
using AutoMapper;
using ERP.Application.Exceptions;
using ERP.Application.Interfaces.Services;
using ERP.Application.Interfaces.ViewManagers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Application.Managers
{
    public class ViewManager<T, TDto> : IViewManager<T, TDto> where T : class
    {
        private readonly IGenericService<T, TDto> _genericService;
        private readonly IMapper _mapper;

        public ViewManager(IGenericService<T, TDto> brandService, IMapper mapper)
        {
            _genericService = brandService;
            _mapper = mapper;
        }

        public async Task<Result<int>> CreateAsync(TDto brandToCreate)
        {
            int idCreated = await _genericService.CreateAsync(brandToCreate);
            return Result<int>.Success(idCreated);
        }

        public async Task<Result<int>> DeleteAsync(int id)
        {
            try
            {
                var idDeleted = await _genericService.DeleteAsync(id);
                return Result<int>.Success(idDeleted);
            }
            catch (ElementNotFoundException ex)
            {
                return Result<int>.Fail(ex.Message);
            }
        }

        public async Task<Result<TDto>> GetByIdAsync(int id)
        {
            T brand = await _genericService.GetByIdAsync(id);
            TDto brandDto = _mapper.Map<TDto>(brand);
            return Result<TDto>.Success(brandDto);
        }

        public async Task<Result<IReadOnlyList<TDto>>> LoadAll()
        {
            IReadOnlyList<T> brandsEntities = await _genericService.GetListAsync();
            IReadOnlyList<TDto> brandsDtos = _mapper.Map<IReadOnlyList<TDto>>(brandsEntities);
            return Result<IReadOnlyList<TDto>>.Success(brandsDtos);
        }

        public async Task<Result<int>> UpdateAsync(TDto brandToUpdate)
        {
            int result = await _genericService.UpdateAsync(brandToUpdate);
            return Result<int>.Success(result);
        }
    }
}
