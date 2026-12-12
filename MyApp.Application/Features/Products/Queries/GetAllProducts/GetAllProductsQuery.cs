using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyApp.Application.DTOs;

namespace MyApp.Application.Features.Products.Queries
{
    public class GetAllProductsQuery:IRequest<IEnumerable<ProductDto>>
    {
        public GetAllProductsQuery()
        {

        }
    }
}
