using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AspNetFoaD2025.Models;
using PagedList;

namespace AspNetFoaD2025.Controllers
{
    public class ColisController : Controller
    {
        private BdTrakingContext db = new BdTrakingContext();

        // GET: Colis
        public ActionResult Index(string Libelle, int? page)
        {
            ViewBag.Libelle = string.IsNullOrEmpty(Libelle) ? "" : Libelle;
            var liste = db.Colis.AsQueryable();

            if (!string.IsNullOrEmpty(Libelle))
            {
                liste = liste.Where(a => a.LibelleColis.ToLower().Contains(Libelle.ToLower()));
            }

            page = page ?? 1;
            int pageSize = 4;
            int pageNumber = (page ?? 1);

            // Affichage du message de succès (TempData)
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.Message = TempData["SuccessMessage"].ToString();
            }

            return View(liste.OrderBy(c => c.IdColis).ToPagedList(pageNumber, pageSize));
        }

        // GET: Colis/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Colis colis = db.Colis.Find(id);
            if (colis == null) return HttpNotFound();

            return View(colis);
        }

        // GET: Colis/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Colis/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdColis,LibelleColis,DescriptionColis,PoidsColis,CodeColis,TypeColis")] Colis colis)
        {
            if (ModelState.IsValid)
            {
                db.Colis.Add(colis);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Le colis a été créé avec succès !";
                return RedirectToAction("Index");
            }
            return View(colis);
        }

        // GET: Colis/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Colis colis = db.Colis.Find(id);
            if (colis == null) return HttpNotFound();

            return View(colis);
        }

        // POST: Colis/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdColis,LibelleColis,DescriptionColis,PoidsColis,CodeColis,TypeColis")] Colis colis)
        {
            if (ModelState.IsValid)
            {
                db.Entry(colis).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Le colis a été modifié avec succès !";
                return RedirectToAction("Index");
            }
            return View(colis);
        }

        // GET: Colis/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Colis colis = db.Colis.Find(id);
            if (colis == null) return HttpNotFound();

            return View(colis);
        }

        // POST: Colis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Colis colis = db.Colis.Find(id);
            db.Colis.Remove(colis);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Le colis a été supprimé avec succès !";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}

//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.Entity;
//using System.Linq;
//using System.Net;
//using System.Web;
//using PagedList.Mvc;
//using System.Web.Mvc;
//using AspNetFoaD2025.Models;
//using PagedList;

//namespace AspNetFoaD2025.Controllers
//{
//    public class ColisController : Controller
//    {
//        private BdTrakingContext db = new BdTrakingContext();

//        // GET: Colis
//        public ActionResult Index(string Libelle , int? page)
//        {
//            ViewBag.Libelle = string.IsNullOrEmpty(Libelle)?"" :Libelle;
//            var liste = db.Colis.ToList();
//              if(!string.IsNullOrEmpty(Libelle))
//            {
//                liste = liste.Where(a => a.LibelleColis.ToLower().Contains(Libelle)).ToList();

//            }
//            page = page.HasValue ? page : 1;
//            int pageSize = 4;
//            int pageNumber = (page ?? 1);

//            return View(liste.ToPagedList(pageNumber,pageSize));
//        }

//        // GET: Colis/Details/5
//        public ActionResult Details(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            Colis colis = db.Colis.Find(id);
//            if (colis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(colis);
//        }

//        // GET: Colis/Create
//        public ActionResult Create()
//        {
//            return View();
//        }

//        // POST: Colis/Create
//        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
//        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Create([Bind(Include = "IdColis,LibelleColis,DescriptionColis,PoidsColis,CodeColis,TypeColis")] Colis colis)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Colis.Add(colis);
//                db.SaveChanges();
//                TempData["SuccessMessage"] = "Le colis a été créé avec succès !";
//                return RedirectToAction("Index");
//            }

//            return View(colis);
//        }

//        // GET: Colis/Edit/5
//        public ActionResult Edit(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            Colis colis = db.Colis.Find(id);
//            if (colis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(colis);
//        }

//        // POST: Colis/Edit/5
//        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
//        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Edit([Bind(Include = "IdColis,LibelleColis,DescriptionColis,PoidsColis,CodeColis,TypeColis")] Colis colis)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Entry(colis).State = EntityState.Modified;
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//            return View(colis);
//        }

//        // GET: Colis/Delete/5
//        public ActionResult Delete(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            Colis colis = db.Colis.Find(id);
//            if (colis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(colis);
//        }

//        // POST: Colis/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public ActionResult DeleteConfirmed(int id)
//        {
//            Colis colis = db.Colis.Find(id);
//            db.Colis.Remove(colis);
//            db.SaveChanges();
//            return RedirectToAction("Index");
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing)
//            {
//                db.Dispose();
//            }
//            base.Dispose(disposing);
//        }
//    }
//}
