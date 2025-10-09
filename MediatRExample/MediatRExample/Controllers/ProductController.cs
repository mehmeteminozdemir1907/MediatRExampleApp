using MediatR;
using MediatRExample.Application.Commands.Products;
using Microsoft.AspNetCore.Mvc;

namespace MediatRExample.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductController : ControllerBase
	{
		private readonly IMediator mediator;

		public ProductController(IMediator mediator)
		{
			this.mediator = mediator;
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
		{
			var result = await this.mediator.Send(command);
			return Ok(result);
		}
	}
}
