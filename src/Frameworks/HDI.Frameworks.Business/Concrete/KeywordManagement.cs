using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Keyword;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class KeywordManagement : IKeywordService
    {
        private readonly IKeywordRepository _keywordRepository;

        public KeywordManagement(IKeywordRepository keywordRepository)
        {
            _keywordRepository = keywordRepository;
        }

        public async Task<IDataResult<List<Keyword>>> GetAllAsync()
        {
            try
            {
                var keywords = await _keywordRepository.GetListAsync();
                return new SuccessDataResult<List<Keyword>>(keywords);
            }
            catch (Exception e) { return new ErrorDataResult<List<Keyword>>(e.Message); }
        }

        public async Task<IDataResult<List<Keyword>>> GetByAgreementAsync(Guid agreementId)
        {
            try
            {
                var keywords = await _keywordRepository.GetListAsync(x => x.AgreementId == agreementId);
                return new SuccessDataResult<List<Keyword>>(keywords);
            }
            catch (Exception e) { return new ErrorDataResult<List<Keyword>>(e.Message); }
        }

        public async Task<IDataResult<Keyword>> GetAsync(GetDto model)
        {
            try
            {
                var keyword = await _keywordRepository.GetByIdAsync(model.Id);
                if (keyword == null) return new ErrorDataResult<Keyword>("Anahtar kelime bulunamadı.");
                return new SuccessDataResult<Keyword>(keyword);
            }
            catch (Exception e) { return new ErrorDataResult<Keyword>(e.Message); }
        }

        public async Task<IResult> AddAsync(Keyword model)
        {
            try
            {
                await _keywordRepository.AddAsync(model);
                return new SuccessResult(true, "Anahtar kelime başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateAsync(UpdateKeywordDto model)
        {
            try
            {
                var keyword = await _keywordRepository.GetByIdAsync(model.Id);
                if (keyword == null) return new ErrorResult("Anahtar kelime bulunamadı.");

                if (!string.IsNullOrWhiteSpace(model.Word) && keyword.Word != model.Word)
                    keyword.Word = model.Word;
                if (model.Weight.HasValue && keyword.Weight != model.Weight)
                    keyword.Weight = model.Weight.Value;
                if (model.Status.HasValue && keyword.Status != model.Status)
                    keyword.Status = model.Status.Value;

                await _keywordRepository.UpdateAsync(keyword);
                return new SuccessResult(true, "Anahtar kelime başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var keyword = await _keywordRepository.GetByIdAsync(model.Id);
                if (keyword == null) return new ErrorResult("Anahtar kelime bulunamadı.");
                await _keywordRepository.DeleteAsync(keyword);
                return new SuccessResult(true, "Anahtar kelime başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

