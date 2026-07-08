using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.HomePage.Commands.Content
{
    public class ContentService : IContentService
    {
        private readonly IMainContext _mainContext;
        public ContentService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto Content(ContentInputDto model)
        {
            var result = new GenericResultDto();

            try
            {
                var currentContent = _mainContext.HomeContents.AsQueryable();

                if (currentContent.Any())
                {
                    _mainContext.HomeContents.RemoveRange(currentContent);
                }

                var currentSocial = _mainContext.SocialAddresses.AsQueryable();

                if (currentSocial.Any())
                {
                    _mainContext.SocialAddresses.RemoveRange(currentSocial);
                }

                foreach (var item in model.Options)
                {
                    var option = new HomeContents
                    {
                        Title = item.Title,
                        Description = item.Deciption,
                        Icon = item.Icon
                    };

                    _mainContext.HomeContents.Add(option);
                }

                var socials = new SocialAddress
                {
                    Instagram = model.Instagram,
                    Telegram = model.Telegram,
                    Whatsapp = model.Whatsapp,
                    Aparat = model.Aparat,
                    Youtube = model.Youtube,
                    LinkedIn = model.LinkedIn,
                    Twitter = model.Twitter
                };

                _mainContext.SocialAddresses.Add(socials);
                _mainContext.SaveChanges();

                return result.OperationSuccessful("محتوای جدید ذخیره شد");
            }
            catch (Exception ex)
            {
                return result.OperationFailed($"Error: {ex.Message}");
            }
        }
    }

    public class ContentInputDto
    {
        public List<Option> Options { get; set; }
        public string Instagram { get; set; }
        public string Telegram { get; set; }
        public string Whatsapp { get; set; }
        public string Aparat { get; set; }
        public string Youtube { get; set; }
        public string LinkedIn { get; set; }
        public string Twitter { get; set; }
    }

    public class Option
    {
        public string Title { get; set; }
        public string Deciption { get; set; }
        public string Icon { get; set; }
    }
}
