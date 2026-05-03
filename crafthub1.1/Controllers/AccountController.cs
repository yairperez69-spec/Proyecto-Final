using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using crafthub1._1.Models;
using System.Data.Entity;

namespace crafthub1._1.Controllers
{
    public class AccountController : Controller
    {
        private Model1 db = new Model1();

        // --- SECCIÓN DE LOGIN ---

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string correo, string password)
        {
            // Buscamos al cliente por correo y contraseña
            var cliente = db.Clientes.FirstOrDefault(c => c.CorreoGmail == correo && c.Password == password);

            if (cliente != null)
            {
                // Verificación de cuenta confirmada
                if (cliente.CuentaConfirmada == false)
                {
                    ViewBag.Error = "Debes confirmar tu cuenta por correo antes de ingresar.";
                    return View();
                }

                // Guardamos datos en la Sesión para el Navbar y el proceso de compra
                Session["ClienteID"] = cliente.ClienteID;
                Session["ClienteNombre"] = cliente.NombreCompleto;

                // Redirigimos al catálogo de productos directamente
                return RedirectToAction("Index", "Productos");
            }

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        // --- SECCIÓN DE REGISTRO ---

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NombreCompleto,CorreoGmail,Telefono,DireccionEnvio,Password")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                // 1. Validación de dominio Gmail
                if (!cliente.CorreoGmail.ToLower().EndsWith("@gmail.com"))
                {
                    ModelState.AddModelError("CorreoGmail", "Se requiere una cuenta de Gmail válida.");
                    return View(cliente);
                }

                // 2. Validación de correo duplicado (Mejora de seguridad)
                if (db.Clientes.Any(c => c.CorreoGmail == cliente.CorreoGmail))
                {
                    ModelState.AddModelError("CorreoGmail", "Este correo ya está registrado.");
                    return View(cliente);
                }

                // Configuración de nuevo registro
                string codigo = new Random().Next(100000, 999999).ToString();
                cliente.CodigoVerificacion = codigo;
                cliente.CuentaConfirmada = false;
                cliente.FechaRegistro = DateTime.Now;

                try
                {
                    // Envío de código vía EmailService
                    EmailService.EnviarCodigo(cliente.CorreoGmail, codigo);

                    db.Clientes.Add(cliente);
                    db.SaveChanges();

                    return RedirectToAction("ConfirmarCodigo", new { correo = cliente.CorreoGmail });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al procesar el registro: " + ex.Message);
                }
            }
            return View(cliente);
        }

        // --- SECCIÓN DE VERIFICACIÓN ---

        public ActionResult ConfirmarCodigo(string correo)
        {
            ViewBag.Correo = correo;
            return View();
        }

        [HttpPost]
        public ActionResult ConfirmarCodigo(string correo, string codigoIngresado)
        {
            var cliente = db.Clientes.FirstOrDefault(c => c.CorreoGmail == correo && c.CodigoVerificacion == codigoIngresado);

            if (cliente != null)
            {
                cliente.CuentaConfirmada = true;
                db.SaveChanges();
                return RedirectToAction("Login");
            }

            ViewBag.Error = "El código ingresado es incorrecto.";
            ViewBag.Correo = correo;
            return View();
        }

        // --- CERRAR SESIÓN ---

        public ActionResult Logout()
        {
            // Limpia completamente la sesión para actualizar el Layout
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Productos");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}