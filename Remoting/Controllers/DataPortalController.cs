using Csla;
using Csla.Server.Hosts;
using Microsoft.AspNetCore.Mvc;

namespace Remoting.Controllers
{
	[ApiController, Route("api/[controller]")]
	public sealed class DataPortalController(ApplicationContext applicationContext, ILogger<DataPortalController> logger) : 
		HttpPortalController(applicationContext)
	{
		public override async Task PostAsync(string operation)
		{
			try
			{
				await base.PostAsync(operation);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error performing data portal operation");
				throw;
			}
		}

		[HttpGet]
		public string Get() => "DataPortal running...";
	}
}
