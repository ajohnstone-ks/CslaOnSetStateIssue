using Csla;
using Csla.Configuration;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<HttpClient>();

services
	.AddCsla(
x => 
	x.DataPortal(
		y => 
			y.AddClientSideDataPortal(
				z => z.UseHttpProxy(http => http.DataPortalUrl = "https://localhost:7279/api/dataportal")))
		.AddConsoleApp());

var provider = services.BuildServiceProvider();
var dataPortal = provider.GetRequiredService<IDataPortal<Business.MyBusinessClass>>();

Console.WriteLine($"MyString from Client = {dataPortal.Fetch().MyString}");