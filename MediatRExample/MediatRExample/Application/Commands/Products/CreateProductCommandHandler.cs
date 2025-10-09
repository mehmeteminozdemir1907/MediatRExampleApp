using MediatR;

namespace MediatRExample.Application.Commands.Products
{
	public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
	{
		private readonly ILogger<CreateProductCommandHandler> logger;

		public CreateProductCommandHandler(ILogger<CreateProductCommandHandler> logger)
		{
			this.logger = logger;
		}

		public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
		{
			this.logger.LogInformation("CreateProduct handler started for product: {ProductName}", request.Name);

			await Task.Delay(500, cancellationToken);

			var productId = Guid.NewGuid();

			this.logger.LogInformation("Product created successfully: {ProductId}, Name: {ProductName}, Price: {Price}, Stock: {Stock}",
				productId, request.Name, request.Price, request.Stock);

			return new CreateProductResponse
			{
				Success = true,
				Message = $"Product '{request.Name}' created successfully.",
				ProductId = productId
			};
		}
	}
}