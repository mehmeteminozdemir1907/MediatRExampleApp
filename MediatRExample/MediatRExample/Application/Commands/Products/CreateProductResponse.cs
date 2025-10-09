namespace MediatRExample.Application.Commands.Products
{
	public class CreateProductResponse
	{
		public bool Success { get; set; }

		public string Message { get; set; }

		public Guid ProductId { get; set; }
	}
}
