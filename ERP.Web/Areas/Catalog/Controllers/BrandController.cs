using AspNetCoreHero.Results;
using ERP.Application.DTOs.Entities;
using ERP.Application.Interfaces.ViewManagers;
using ERP.Language;
using ERP.Web.Abstractions;
using ERP.Web.Areas.Catalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Web.Areas.Catalog.Controllers
{
    [Area("Catalog")]
    public class BrandController : BaseController<BrandController>
    {
        private readonly IBrandViewManager _viewManager;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BrandController(IBrandViewManager viewManager, IStringLocalizer<SharedResource> localizer)
        {
            _viewManager = viewManager;
            _localizer = localizer;
        }
        public IActionResult Index()
        {
            var model = new BrandViewModel();
            return View(model);
        }

        public async Task<IActionResult> LoadAll()
        {
            var response = await _viewManager.LoadAll();

            if (response.Succeeded)
            {
                var viewModel = _mapper.Map<IReadOnlyList<BrandViewModel>>(response.Data);
                return PartialView("_ViewAll", viewModel);
            }
            return null;
        }

        public async Task<JsonResult> OnGetCreateOrEdit(int id = 0)
        {
            if (id == 0)
            {
                var brandViewModel = new BrandViewModel();
                return new JsonResult(new { isValid = true, html = await _viewRenderer.RenderViewToStringAsync("_CreateOrEdit", brandViewModel) });
            }
            else
            {
                var response = await _viewManager.GetByIdAsync(id);
                if (response.Succeeded)
                {
                    var brandViewModel = _mapper.Map<BrandViewModel>(response.Data);
                    return new JsonResult(new { isValid = true, html = await _viewRenderer.RenderViewToStringAsync("_CreateOrEdit", brandViewModel) });
                }
                return null;
            }
        }

        [HttpPost]
        public async Task<JsonResult> OnPostCreateOrEdit(int id, BrandViewModel brandViewModel)
        {
            if (ModelState.IsValid)
            {
                if (id == 0)
                {
                    var brandDto = _mapper.Map<BrandDTO>(brandViewModel);
                    var result = await _viewManager.CreateAsync(brandDto);
                    if (result.Succeeded)
                    {
                        id = result.Data;
                        _notify.Success(_localizer["Brand with ID {0} Created.", result.Data]);
                    }
                    else _notify.Error(result.Message);
                }
                else
                {
                    var brandDto = _mapper.Map<BrandDTO>(brandViewModel);
                    var result = await _viewManager.UpdateAsync(brandDto);
                    if (result.Succeeded) _notify.Information(_localizer["Brand with ID {0} Updated.", result.Data]);
                }
                var response = await _viewManager.LoadAll();
                if (response.Succeeded)
                {
                    var viewModel = _mapper.Map<List<BrandViewModel>>(response.Data);
                    var html = await _viewRenderer.RenderViewToStringAsync("_ViewAll", viewModel);
                    return new JsonResult(new { isValid = true, html = html });
                }
                else
                {
                    _notify.Error(response.Message);
                    return null;
                }
            }
            else
            {
                var html = await _viewRenderer.RenderViewToStringAsync("_CreateOrEdit", brandViewModel);
                return new JsonResult(new { isValid = false, html = html });
            }
        }

        [HttpPost]
        public async Task<JsonResult> OnPostDelete(int id)
        {
            Result<int> deleteResult = await _viewManager.DeleteAsync(id);

            if (deleteResult.Succeeded)
            {
                _notify.Information(_localizer["Brand with ID {0} Deleted.", id]);

                var response = await _viewManager.LoadAll();

                if (response.Succeeded)
                {
                    var viewModel = _mapper.Map<IReadOnlyList<BrandViewModel>>(response.Data);
                    var html = await _viewRenderer.RenderViewToStringAsync("_ViewAll", viewModel);
                    return new JsonResult(new { isValid = true, html = html });
                }
                else
                {
                    _notify.Error(response.Message);
                    return new JsonResult(new { isValid = false });
                }
            }
            else
            {
                _notify.Error(deleteResult.Message);
                return new JsonResult(new { isValid = false });
            }
        }
    }
}