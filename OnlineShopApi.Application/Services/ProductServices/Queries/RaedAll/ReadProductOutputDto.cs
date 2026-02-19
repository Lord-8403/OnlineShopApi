namespace OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll
{
    public class ReadProductOutputDto
    {
        public List<ReadProductDto>? Products { get; set; }
        public ReadProductInputDto? Filter { get; set; }
        public int RowsCount { get; set; }
        public int PageStartRow { get; set; }
    }
}
