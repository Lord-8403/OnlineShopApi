using Microsoft.AspNetCore.Http;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.ProductServices.Commonds.Create
{
    public class CreateProductInputDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }
        public int Entity { get; set; }
        public string? AssetId { get; set; }
        public string? CategoryId { get; set; }
    }
}
