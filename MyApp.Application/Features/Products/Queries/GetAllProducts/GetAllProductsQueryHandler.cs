using MediatR;
using MyApp.Application.DTOs;
using MyApp.Application.Features.Products.Queries;
using MyApp.Deomain.Entities;
using MyApp.Deomain.Interfaces;

namespace MyApp.Application.Features.Products.Handler
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IRepository<Product> _repository;

        public GetAllProductsQueryHandler(IRepository<Product> repository)
        {
            _repository= repository;
        }
        public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync();
            return products.Select( p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price =p.Price
            });
        }
    }
}
