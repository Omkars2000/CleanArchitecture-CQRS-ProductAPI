
using MediatR;
using MyApp.Application.DTOs;

namespace MyApp.Application.Features.Products.Queries
{
     public record GetProductByIdQuery(int Id):IRequest<ProductDto>;
    //public class GetProductByIdQuery : IRequest<ProductDto>
    //{
    //    public GetProductByIdQuery(int id)
    //    {
    //        Id = id;
    //    }

    //    public int Id { get; }
    //}
}
