using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Forecast;
using HDI.Frameworks.Entity.Enum;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class ForecastAuditManagement : IForecastAuditService
    {
        private readonly IForecastAuditRepository _forecastAuditRepository;
        private readonly IForecastRepository _forecastRepository;

        public ForecastAuditManagement(
            IForecastAuditRepository forecastAuditRepository,
            IForecastRepository forecastRepository)
        {
            _forecastAuditRepository = forecastAuditRepository;
            _forecastRepository = forecastRepository;
        }

        public async Task<IDataResult<ForecastAudit>> GetByForecastAsync(Guid forecastId)
        {
            try
            {
                var audit = await _forecastAuditRepository.GetAsync(x => x.ForecastId == forecastId);
                if (audit == null)
                    return new ErrorDataResult<ForecastAudit>("Denetim kaydı bulunamadı.");

                return new SuccessDataResult<ForecastAudit>(audit);
            }
            catch (Exception e) { return new ErrorDataResult<ForecastAudit>(e.Message); }
        }

        public async Task<IResult> AuditAsync(AuditForecastDto model)
        {
            try
            {
                var forecast = await _forecastRepository.GetByIdAsync(model.ForecastId);
                if (forecast == null)
                    return new ErrorResult("Öngörü bulunamadı.");
                 
                var deviationPercent = forecast.PredictedRisk > 0
                    ? Math.Abs((model.ActualRisk - forecast.PredictedRisk) / forecast.PredictedRisk * 100)
                    : 0;

                var audit = new ForecastAudit
                {
                    ForecastId = model.ForecastId,
                    ActualRisk = model.ActualRisk,
                    ActualRevenue = model.ActualRevenue,
                    DeviationPercent = deviationPercent,
                    AuditNotes = model.AuditNotes
                };

                await _forecastAuditRepository.AddAsync(audit);
                 
                forecast.ForecastStatus = deviationPercent > 10
                    ? ForecastStatus.Deviated
                    : ForecastStatus.Verified;

                await _forecastRepository.UpdateAsync(forecast);

                return new SuccessResult(true, "Öngörü denetimi başarıyla tamamlandı.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

