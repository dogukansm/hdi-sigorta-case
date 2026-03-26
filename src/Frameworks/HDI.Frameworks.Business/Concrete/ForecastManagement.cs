using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Forecast;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class ForecastManagement : IForecastService
    {
        private readonly IForecastRepository _forecastRepository;

        public ForecastManagement(IForecastRepository forecastRepository)
        {
            _forecastRepository = forecastRepository;
        }

        public async Task<IDataResult<List<Forecast>>> GetByStatementAsync(Guid statementId)
        {
            try
            {
                var list = await _forecastRepository.GetListAsync(x => x.FinancialStatementId == statementId);
                return new SuccessDataResult<List<Forecast>>(list);
            }
            catch (Exception e) { return new ErrorDataResult<List<Forecast>>(e.Message); }
        }

        public async Task<IDataResult<Forecast>> GetAsync(GetDto model)
        {
            try
            {
                var forecast = await _forecastRepository.GetByIdAsync(model.Id);
                if (forecast == null)
                    return new ErrorDataResult<Forecast>("Öngörü bulunamadı.");

                return new SuccessDataResult<Forecast>(forecast);
            }
            catch (Exception e) { return new ErrorDataResult<Forecast>(e.Message); }
        }

        public async Task<IResult> AddAsync(Forecast model)
        {
            try
            {
                await _forecastRepository.AddAsync(model);
                return new SuccessResult(true, "Öngörü başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateAsync(UpdateForecastDto model)
        {
            try
            {
                var forecast = await _forecastRepository.GetByIdAsync(model.Id);
                if (forecast == null)
                    return new ErrorResult("Öngörü bulunamadı.");

                if (model.ForecastDate.HasValue && forecast.ForecastDate != model.ForecastDate)
                    forecast.ForecastDate = model.ForecastDate.Value;

                if (model.PredictedRisk.HasValue && forecast.PredictedRisk != model.PredictedRisk)
                    forecast.PredictedRisk = model.PredictedRisk.Value;

                if (model.PredictedRevenue.HasValue && forecast.PredictedRevenue != model.PredictedRevenue)
                    forecast.PredictedRevenue = model.PredictedRevenue.Value;

                if (model.ForecastStatus.HasValue && forecast.ForecastStatus != model.ForecastStatus)
                    forecast.ForecastStatus = model.ForecastStatus.Value;

                if (model.Status.HasValue && forecast.Status != model.Status)
                    forecast.Status = model.Status.Value;

                await _forecastRepository.UpdateAsync(forecast);
                return new SuccessResult(true, "Öngörü başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var forecast = await _forecastRepository.GetByIdAsync(model.Id);
                if (forecast == null)
                    return new ErrorResult("Öngörü bulunamadı.");

                await _forecastRepository.DeleteAsync(forecast);
                return new SuccessResult(true, "Öngörü başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

