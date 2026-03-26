using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.FinancialStatement;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class FinancialStatementManagement : IFinancialStatementService
    {
        private readonly IFinancialStatementRepository _financialStatementRepository;

        public FinancialStatementManagement(IFinancialStatementRepository financialStatementRepository)
        {
            _financialStatementRepository = financialStatementRepository;
        }

        public async Task<IDataResult<List<FinancialStatement>>> GetAllAsync()
        {
            try
            {
                var list = await _financialStatementRepository.GetListAsync();
                return new SuccessDataResult<List<FinancialStatement>>(list);
            }
            catch (Exception e) { return new ErrorDataResult<List<FinancialStatement>>(e.Message); }
        }

        public async Task<IDataResult<List<FinancialStatement>>> GetByAgreementAsync(Guid agreementId)
        {
            try
            {
                var list = await _financialStatementRepository.GetListAsync(x => x.AgreementId == agreementId);
                return new SuccessDataResult<List<FinancialStatement>>(list);
            }
            catch (Exception e) { return new ErrorDataResult<List<FinancialStatement>>(e.Message); }
        }

        public async Task<IDataResult<FinancialStatement>> GetAsync(GetDto model)
        {
            try
            {
                var statement = await _financialStatementRepository.GetByIdAsync(model.Id);
                if (statement == null)
                    return new ErrorDataResult<FinancialStatement>("Mali tablo bulunamadı.");

                return new SuccessDataResult<FinancialStatement>(statement);
            }
            catch (Exception e) { return new ErrorDataResult<FinancialStatement>(e.Message); }
        }

        public async Task<IResult> AddAsync(FinancialStatement model)
        {
            try
            {
                await _financialStatementRepository.AddAsync(model);
                return new SuccessResult(true, "Mali tablo başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateAsync(UpdateFinancialStatementDto model)
        {
            try
            {
                var statement = await _financialStatementRepository.GetByIdAsync(model.Id);
                if (statement == null)
                    return new ErrorResult("Mali tablo bulunamadı.");

                if (model.PeriodStart.HasValue && statement.PeriodStart != model.PeriodStart)
                    statement.PeriodStart = model.PeriodStart.Value;

                if (model.PeriodEnd.HasValue && statement.PeriodEnd != model.PeriodEnd)
                    statement.PeriodEnd = model.PeriodEnd.Value;

                if (model.TotalRisk.HasValue && statement.TotalRisk != model.TotalRisk)
                    statement.TotalRisk = model.TotalRisk.Value;

                if (model.TotalRevenue.HasValue && statement.TotalRevenue != model.TotalRevenue)
                    statement.TotalRevenue = model.TotalRevenue.Value;

                if (model.NetProfit.HasValue && statement.NetProfit != model.NetProfit)
                    statement.NetProfit = model.NetProfit.Value;

                if (model.Status.HasValue && statement.Status != model.Status)
                    statement.Status = model.Status.Value;

                await _financialStatementRepository.UpdateAsync(statement);
                return new SuccessResult(true, "Mali tablo başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var statement = await _financialStatementRepository.GetByIdAsync(model.Id);
                if (statement == null)
                    return new ErrorResult("Mali tablo bulunamadı.");

                await _financialStatementRepository.DeleteAsync(statement);
                return new SuccessResult(true, "Mali tablo başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

