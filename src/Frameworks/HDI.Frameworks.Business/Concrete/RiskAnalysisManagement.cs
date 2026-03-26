using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Enum;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class RiskAnalysisManagement : IRiskAnalysisService
    {
        private readonly IRiskAnalysisRepository _riskAnalysisRepository;
        private readonly IBusinessTopicRepository _businessTopicRepository;
        private readonly IKeywordRepository _keywordRepository;
        private readonly IKeywordMatchRepository _keywordMatchRepository;

        public RiskAnalysisManagement(
            IRiskAnalysisRepository riskAnalysisRepository,
            IBusinessTopicRepository businessTopicRepository,
            IKeywordRepository keywordRepository,
            IKeywordMatchRepository keywordMatchRepository)
        {
            _riskAnalysisRepository = riskAnalysisRepository;
            _businessTopicRepository = businessTopicRepository;
            _keywordRepository = keywordRepository;
            _keywordMatchRepository = keywordMatchRepository;
        }

        public async Task<IDataResult<List<RiskAnalysis>>> GetAllAsync()
        {
            try
            {
                var analyses = await _riskAnalysisRepository.GetListAsync();
                return new SuccessDataResult<List<RiskAnalysis>>(analyses);
            }
            catch (Exception e) { return new ErrorDataResult<List<RiskAnalysis>>(e.Message); }
        }

        public async Task<IDataResult<List<RiskAnalysis>>> GetByAgreementAsync(Guid agreementId)
        {
            try
            {
                var analyses = await _riskAnalysisRepository.GetListAsync(x => x.AgreementId == agreementId);
                return new SuccessDataResult<List<RiskAnalysis>>(analyses);
            }
            catch (Exception e) { return new ErrorDataResult<List<RiskAnalysis>>(e.Message); }
        }

        public async Task<IDataResult<RiskAnalysis>> GetAsync(GetDto model)
        {
            try
            {
                var analysis = await _riskAnalysisRepository.GetByIdAsync(model.Id);
                if (analysis == null) return new ErrorDataResult<RiskAnalysis>("Risk analizi bulunamadı.");
                return new SuccessDataResult<RiskAnalysis>(analysis);
            }
            catch (Exception e) { return new ErrorDataResult<RiskAnalysis>(e.Message); }
        }

        public async Task<IDataResult<RiskAnalysis>> CalculateAsync(Guid businessTopicId)
        {
            try
            {
                var topic = await _businessTopicRepository.GetByIdAsync(businessTopicId);
                if (topic == null) return new ErrorDataResult<RiskAnalysis>("İş konusu bulunamadı.");

                var keywords = await _keywordRepository.GetListAsync(x => x.AgreementId == topic.AgreementId);

                decimal totalRisk = 0;
                foreach (var keyword in keywords)
                {
                    var occurrenceCount = CountOccurrences(topic.Content, keyword.Word);
                    if (occurrenceCount > 0)
                    {
                        await _keywordMatchRepository.AddAsync(new KeywordMatch
                        {
                            BusinessTopicId = businessTopicId,
                            KeywordId = keyword.Id,
                            OccurrenceCount = occurrenceCount
                        });

                        totalRisk += keyword.Weight * occurrenceCount;
                    }
                }

                var riskLevel = totalRisk switch
                {
                    <= 10 => RiskLevel.Low,
                    <= 25 => RiskLevel.Medium,
                    <= 50 => RiskLevel.High,
                    _ => RiskLevel.Critical
                };

                var riskAnalysis = new RiskAnalysis
                {
                    BusinessTopicId = businessTopicId,
                    AgreementId = topic.AgreementId,
                    RiskScore = totalRisk,
                    RiskLevel = riskLevel
                };

                await _riskAnalysisRepository.AddAsync(riskAnalysis);

                topic.CalculatedRisk = totalRisk;
                topic.IsProcessed = true;
                await _businessTopicRepository.UpdateAsync(topic);

                return new SuccessDataResult<RiskAnalysis>(riskAnalysis);
            }
            catch (Exception e) { return new ErrorDataResult<RiskAnalysis>(e.Message); }
        }

        private int CountOccurrences(string content, string keyword)
        {
            if (string.IsNullOrWhiteSpace(content) || string.IsNullOrWhiteSpace(keyword))
                return 0;

            var count = 0;
            var index = 0;
            var lowerContent = content.ToLower();
            var lowerKeyword = keyword.ToLower();

            while ((index = lowerContent.IndexOf(lowerKeyword, index)) != -1)
            {
                count++;
                index += lowerKeyword.Length;
            }
            return count;
        }
    }
}

