using System.Collections.Generic;
using System.Web.Http;
using SmartStockAPI.Data;
using SmartStockAPI.Models;

namespace SmartStockAPI.Controllers
{
    public class CategoriaController : ApiController
    {
        public List<Categoria> Get() => CategoriaData.Listar();
        public List<Categoria> Get(int id) => CategoriaData.Obtener(id);
        public bool Post([FromBody] Categoria o) => CategoriaData.Registrar(o);
        public bool Put([FromBody] Categoria o) => CategoriaData.Actualizar(o);
        public bool Patch([FromBody] Categoria o) => CategoriaData.Actualizar(o);
        public bool Delete(int id) => CategoriaData.Eliminar(id);
    }
}
