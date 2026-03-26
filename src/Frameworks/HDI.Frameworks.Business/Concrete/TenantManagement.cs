using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Tenant;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{ 
    public class TenantManagement : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;

        public TenantManagement(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<IDataResult<List<Tenant>>> GetAllAsync()
        {
            try
            {
                var tenants = await _tenantRepository.GetListAsync();
                return new SuccessDataResult<List<Tenant>>(tenants);
            }
            catch (Exception e) { return new ErrorDataResult<List<Tenant>>(e.Message); }
        }

        public async Task<IDataResult<Tenant>> GetAsync(GetDto model)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdAsync(model.Id);
                if (tenant == null)
                    return new ErrorDataResult<Tenant>("Tenant bulunamadı.");

                return new SuccessDataResult<Tenant>(tenant);
            }
            catch (Exception e) { return new ErrorDataResult<Tenant>(e.Message); }
        }

        public async Task<IResult> AddAsync(Tenant model)
        {
            try
            {
                var exists = await _tenantRepository.AnyAsync(x => x.Code == model.Code);
                if (exists)
                    return new ErrorResult("Bu kod zaten kullanımda.");

                await _tenantRepository.AddAsync(model);
                return new SuccessResult(true, "Tenant başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateAsync(UpdateTenantDto model)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdAsync(model.Id);
                if (tenant == null)
                    return new ErrorResult("Tenant bulunamadı.");

                if (!string.IsNullOrWhiteSpace(model.Name) && tenant.Name != model.Name)
                    tenant.Name = model.Name;

                if (!string.IsNullOrWhiteSpace(model.Code) && tenant.Code != model.Code)
                {
                    var exists = await _tenantRepository.AnyAsync(x => x.Code == model.Code);
                    if (exists)
                        return new ErrorResult("Bu kod zaten kullanımda.");

                    tenant.Code = model.Code;
                }

                if (!string.IsNullOrWhiteSpace(model.Domain) && tenant.Domain != model.Domain)
                    tenant.Domain = model.Domain;

                if (!string.IsNullOrWhiteSpace(model.Description) && tenant.Description != model.Description)
                    tenant.Description = model.Description;

                if (model.Status.HasValue && tenant.Status != model.Status)
                    tenant.Status = model.Status.Value;

                await _tenantRepository.UpdateAsync(tenant);
                return new SuccessResult(true, "Tenant başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var tenant = await _tenantRepository.GetByIdAsync(model.Id);
                if (tenant == null)
                    return new ErrorResult("Tenant bulunamadı.");

                await _tenantRepository.DeleteAsync(tenant);
                return new SuccessResult(true, "Tenant başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}