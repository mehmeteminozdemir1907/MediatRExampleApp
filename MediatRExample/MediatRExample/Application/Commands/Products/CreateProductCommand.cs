using MediatR;

namespace MediatRExample.Application.Commands.Products
{
	public class CreateProductCommand : IRequest<CreateProductResponse>
	{
		public string Name { get; set; }

		public decimal Price { get; set; }

		public int Stock { get; set; }
	}
}