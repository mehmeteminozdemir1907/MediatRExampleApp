using MediatR;
using System.Diagnostics;

namespace MediatRExample.Application.Commands.Behaviors
{
	public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	{
		private readonly ILogger<LoggingBehavior<TRequest, TResponse>> logger;

		public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
		{
			this.logger = logger;
		}

		public async Task<TResponse> Handle(
			TRequest request,
			RequestHandlerDelegate<TResponse> next,
			CancellationToken cancellationToken)
		{
			var requestName = typeof(TRequest).Name;
			var stopwatch = Stopwatch.StartNew();

			this.logger.LogInformation("Handling {RequestName} with data: {@Request}", requestName, request);

			var response = await next();

			stopwatch.Stop();
			this.logger.LogInformation("Handled {RequestName} in {ElapsedMilliseconds}ms. Response: {@Response}",
				requestName, stopwatch.ElapsedMilliseconds, response);

			return response;
		}
	}
}
