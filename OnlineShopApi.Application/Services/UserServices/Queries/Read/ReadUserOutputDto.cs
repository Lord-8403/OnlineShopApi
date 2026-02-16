namespace OnlineShopApi.Application.Services.UserServices.Queries.Read
{
    public class ReadUserOutputDto
    {
        public List<ReadUserDto>? Users { get; set; }
        public ReadUserInputDto? Filter { get; set; }
        public int RowsCount { get; set; }
        public int PageStartRow { get; set; }
    }
}
