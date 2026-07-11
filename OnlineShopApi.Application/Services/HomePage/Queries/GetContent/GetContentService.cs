using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.HomePage.Queries.GetContent
{
    public class GetContentService : IGetContentService
    {
        private readonly IMainContext _mainContext;
        public GetContentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto<GetcontentDto> GetContent()
        {
            var result = new GenericResultDto<GetcontentDto>();

            try
            {
                var boxes = _mainContext.HomeContents
                    .Select(h => new Box
                    {
                        Title = h.Title,
                        Discription = h.Description,
                        Icon = h.Icon
                    })
                    .ToList();

                var social = _mainContext.SocialAddresses
                    .FirstOrDefault(s => !s.IsDeleted);

                var query = new GetcontentDto
                {
                    Boxes = boxes,
                    Instagram = social?.Instagram,
                    Telegram = social?.Telegram,
                    Whatsapp = social?.Whatsapp,
                    Aparat = social?.Aparat,
                    Youtube = social?.Youtube,
                    LinkedIn = social?.LinkedIn,
                    Twitter = social?.Twitter
                };

                return result.OperationSuccessful(query);
            }
            catch (Exception ex)
            {
                return result.OperationFailed($"خطا: {ex.Message}");
            }
        }
    }

    public class GetcontentDto
    {
        public List<Box>? Boxes { get; set; }
        public string? Instagram { get; set; }
        public string? Telegram { get; set; }
        public string? Whatsapp { get; set; }
        public string? Aparat { get; set; }
        public string? Youtube { get; set; }
        public string? LinkedIn { get; set; }
        public string? Twitter { get; set; }
    }

    public class Box
    {
        public string? Title { get; set; }
        public string? Discription { get; set; }
        public string? Icon { get; set; }
    }
}
