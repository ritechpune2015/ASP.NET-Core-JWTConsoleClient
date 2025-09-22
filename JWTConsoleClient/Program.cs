using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JWTConsoleClient
{
	internal class Program
	{
		
		static async Task<LoginResultDto> Login(string baseurl)
		{
			
			HttpClient _httpClient = new HttpClient();
			_httpClient.BaseAddress = new Uri(baseurl);

			string email,password;
			Console.Write("Enter Email ID:");
			email = Console.ReadLine();
			Console.Write("Enter Password:");
			password = Console.ReadLine();

			var loginrec = new LoginDto() {
				emailID = email,
				password = password
			};

			var jsoncustrec = JsonSerializer.Serialize(loginrec);
			var content = new StringContent(jsoncustrec, Encoding.UTF8, "application/json");


			var response = await _httpClient.PostAsync("Accounts/signin",content);

			response.EnsureSuccessStatusCode();

			var result = await response.Content.ReadAsStringAsync();

			var loginres = JsonSerializer.Deserialize<LoginResultDto>(result);

			return loginres;
		}
		static async Task Main(string[] args)
		{

			string baseurl = "http://localhost:5054/api/";
			HttpClient _httpClient = new HttpClient();
			_httpClient.BaseAddress = new Uri(baseurl);

			string token = "";
		
				var res = await Login(baseurl);
				if (res.isSuccess)
				{
					Console.WriteLine($"Welcome! { res.name}");
					token = res.token;
				}
				else
				{
					Console.WriteLine(res.message);
					return;
				}

    			_httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

			var response = await _httpClient.GetAsync("ProductAPI?MinPrice=0&MaxPrice=10000&PageSize=5&PageNo=1&SortyBy=Price&isDescending=true");

			response.EnsureSuccessStatusCode();
			var result = await response.Content.ReadAsStringAsync();

			var prodlist = JsonSerializer.Deserialize<List<ProductDto>>(result);

			foreach (var temp in prodlist)
			{
				Console.WriteLine($"Prdouct ID:{temp.productID} Product Name:{temp.productName} MfgName: {temp.mfgName} Price: {temp.price}");
			}
		}
	}
}
