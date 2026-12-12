using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Features.Products.Commands;
using MyApp.Application.Features.Products.Queries;

namespace MyApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        { var products = _mediator.Send(new GetAllProductsQuery());
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var poductId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAllProducts), new { id = poductId }, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllProducts(int id)
        {
            var products = _mediator.Send(new GetProductByIdQuery(id));
            return Ok(products);
        }
    }
}
