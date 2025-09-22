using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JWTConsoleClient
{
	internal class LoginResultDto
	{
	  public bool isSuccess { set; get; }
	  public string message { set; get; }
      public string name { set; get; }
      public string token { set; get; }
	}
}
