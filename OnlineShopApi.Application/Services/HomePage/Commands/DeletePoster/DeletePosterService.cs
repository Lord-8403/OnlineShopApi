using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.HomePage.Commands.DeletePoster
{
    public class DeletePosterService : IDeletePosterService
    {
        private readonly IMainContext _mainContext;
        public DeletePosterService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public GenericResultDto DeletePoster(DeletePosterInputDto model)
        {
            var result = new GenericResultDto();

            var poster = _mainContext.Assets.SingleOrDefault(p => p.Id == model.PosterId);

            if (poster is null)
            {
                return result.OperationFailed("پوستری با این شناسه پیدا نشد");
            }

            _mainContext.Assets.Remove(poster);
            _mainContext.SaveChanges();

            return result.OperationSuccessful("پوستر حذف شد");
        }
    }

    public class DeletePosterInputDto
    {
        public string PosterId { get; set; }
    }
}
