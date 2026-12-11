// Add namespaces for security check in Oqtane & DNN despite differences in .net core/.net Framework
// If you only target one platform, you can remove the parts you don't need
#if NETCOREAPP
using Microsoft.AspNetCore.Authorization; // .net core [AllowAnonymous] & [Authorize]
using Microsoft.AspNetCore.Mvc;           // .net core [HttpGet] / [HttpPost] etc.
#else
using System.Web.Http;                    // .net 4.5 [AllowAnonymous] / [HttpGet]
using DotNetNuke.Web.Api;                 // [DnnModuleAuthorize] & [ValidateAntiForgeryToken]
#endif
using System.Linq;        // this enables .Select(x => ...)
using System.Collections.Generic;          // To use the Dictionary

namespace AppCode.Api
{
[AllowAnonymous]                          // all commands can be accessed without a login
public class FormulasController : ControllerBase // see https://r.2sxc.org/CustomWebApi
{
  [HttpGet]                               // [HttpGet] says we're listening to GET requests
  public object OptionsFromBackend()
  {
    var results = new Dictionary<string, string>() {
      { "first", "First option from WebApi" },
      { "second", "Second option from WebApi"},
      { "third", "3rd option" }
    };
    return results;
  }

  // Note: Persons just copied from Books Controller to test functionality
  [HttpGet]                               // [HttpGet] says we're listening to GET requests
  public object Persons()
  {
    return AsItems(App.Data.GetStream("Persons"))
      .ToDictionary(x => x.Id.ToString(), p => p.String("FirstName") + " " + p.String("LastName"));
  }
}
}

// The next line is for 2sxc-internal quality checks, you can ignore this
// 2sxclint:disable:no-dnn-namespaces - 2sxclint:disable:no-web-namespace
