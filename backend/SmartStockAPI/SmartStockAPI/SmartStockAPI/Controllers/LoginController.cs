using System.Web.Http;
using SmartStockAPI.Data;
using SmartStockAPI.Models;

namespace SmartStockAPI.Controllers
{
    public class LoginController : ApiController
    {
        public IHttpActionResult Post([FromBody] Usuario u)
        {
            if (u == null || string.IsNullOrEmpty(u.Correo) || string.IsNullOrEmpty(u.Clave))
                return BadRequest("Debe enviar correo y clave.");

            var usuario = UsuarioData.Login(u.Correo, u.Clave);
            if (usuario == null)
                return Unauthorized();

            return Ok(usuario);
        }
    }
}