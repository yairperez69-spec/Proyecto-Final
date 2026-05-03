using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using crafthub1._1.Models;

namespace crafthub1._1.Controllers
{
    public class ProductosController : Controller
    {
        private Model1 db = new Model1();

        // El catálogo es público como Mercado Libre
        public ActionResult Index() => View(db.Productos.Include(p => p.Artesano).ToList());

        // GET: Productos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var producto = db.Productos.Include(p => p.Artesano).FirstOrDefault(p => p.ProductoID == id);

            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        // Acción para "Comprar ahora": Manda al Login si no hay sesión
        public ActionResult Comprar(int id)
        {
            if (Session["ClienteID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return RedirectToAction("ConfirmarPedido", new { id = id });
        }
        // Acción para "Agregar al carrito"
        public ActionResult AgregarCarrito(int id)
        {
            if (Session["ClienteID"] == null) return RedirectToAction("Login", "Account");
            return RedirectToAction("Details", new { id = id });
        }
    }
}