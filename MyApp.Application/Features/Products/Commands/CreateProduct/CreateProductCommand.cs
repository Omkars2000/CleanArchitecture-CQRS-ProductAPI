
using MediatR;

namespace MyApp.Application.Features.Products.Commands
{
    public class CreateProductCommand:IRequest<int>
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }
}
