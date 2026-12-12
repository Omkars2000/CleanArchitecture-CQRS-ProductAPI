
using MediatR;
using MyApp.Application.DTOs;
using MyApp.Deomain.Entities;
using MyApp.Deomain.Interfaces;

namespace MyApp.Application.Features.Products.Queries
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        public IRepository<Product> _repository { get; }
        public GetProductByIdQueryHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync();
            var product = products.FirstOrDefault(x => x.Id == request.Id);
           return  new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

        }
    }
}
