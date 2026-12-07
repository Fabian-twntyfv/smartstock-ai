using System.Collections.Generic;
using System.Web.Http;
using SmartStockAPI.Data;
using SmartStockAPI.Models;

namespace SmartStockAPI.Controllers
{
    public class UsuarioController : ApiController
    {
        public List<Usuario> Get() => UsuarioData.Listar();
        public List<Usuario> Get(int id) => UsuarioData.Obtener(id);
        public bool Post([FromBody] Usuario o) => UsuarioData.Registrar(o);
        public bool Put([FromBody] Usuario o) => UsuarioData.Actualizar(o);
        public bool Patch([FromBody] Usuario o) => UsuarioData.Actualizar(o);
        public bool Delete(int id) => UsuarioData.Eliminar(id);
    }
}
