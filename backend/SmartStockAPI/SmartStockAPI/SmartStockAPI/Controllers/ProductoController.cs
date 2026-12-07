using System.Collections.Generic;
using System.Web.Http;
using SmartStockAPI.Data;
using SmartStockAPI.Models;

namespace SmartStockAPI.Controllers
{
    public class ProductoController : ApiController
    {
        public List<Producto> Get() => ProductoData.Listar();
        public List<Producto> Get(int id) => ProductoData.Obtener(id);
        public bool Post([FromBody] Producto o) => ProductoData.Registrar(o);
        public bool Put([FromBody] Producto o) => ProductoData.Actualizar(o);
        public bool Patch([FromBody] Producto o) => ProductoData.Actualizar(o);
        public bool Delete(int id) => ProductoData.Eliminar(id);
    }
}