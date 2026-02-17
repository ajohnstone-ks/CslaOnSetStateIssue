using Csla.Configuration;
using Remoting.Controllers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<DataPortalController>();

builder
	.Services
	.AddCsla(x =>
		{
			x
				.AddAspNetCore()
				.DataPortal(y =>
					{
						y
							.AddServerSideDataPortal();
					}
				);
		}
	);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseRouting();

// Since we have controllers, map them here
app.MapControllers();

// Configure the HTTP request pipeline.
await app.RunAsync();