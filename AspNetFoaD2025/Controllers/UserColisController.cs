using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AspNetFoaD2025.Models;

namespace AspNetFoaD2025.Controllers
{
    public class UserColisController : Controller
    {
        private BdTrakingContext db = new BdTrakingContext();

        // GET: UserColis
        public ActionResult Index()
        {
            return View(db.UserColis.ToList());
        }

        // GET: UserColis/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserColis userColis = db.UserColis.Find(id);
            if (userColis == null)
            {
                return HttpNotFound();
            }
            return View(userColis);
        }

        // GET: UserColis/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserColis/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdUserColis,NomUserColis,PrenomUserColis,EmailUserColis,AdresseUserColis,StatutUserColis,CniUserColis,TelUserColis")] UserColis userColis)
        {
            if (ModelState.IsValid)
            {
                db.UserColis.Add(userColis);
                db.SaveChanges();
                TempData["SuccessMessage"] = "L'utilisateur a été créé avec succès !";
                return RedirectToAction("Index");
            }

            return View(userColis);
        }

        // GET: UserColis/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserColis userColis = db.UserColis.Find(id);
            if (userColis == null)
            {
                return HttpNotFound();
            }
            return View(userColis);
        }

        // POST: UserColis/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdUserColis,NomUserColis,PrenomUserColis,EmailUserColis,AdresseUserColis,StatutUserColis,CniUserColis,TelUserColis")] UserColis userColis)
        {
            if (ModelState.IsValid)
            {
                db.Entry(userColis).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "L'utilisateur a été mis à jour avec succès !";
                return RedirectToAction("Index");
            }
            return View(userColis);
        }

        // GET: UserColis/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserColis userColis = db.UserColis.Find(id);
            if (userColis == null)
            {
                return HttpNotFound();
            }
            return View(userColis);
        }

        // POST: UserColis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UserColis userColis = db.UserColis.Find(id);
            db.UserColis.Remove(userColis);
            db.SaveChanges();
            TempData["SuccessMessage"] = "L'utilisateur a été supprimé avec succès !";
            return RedirectToAction("Index");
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



//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.Entity;
//using System.Linq;
//using System.Net;
//using System.Web;
//using System.Web.Mvc;
//using AspNetFoaD2025.Models;

//namespace AspNetFoaD2025.Controllers
//{
//    public class UserColisController : Controller
//    {
//        private BdTrakingContext db = new BdTrakingContext();

//        // GET: UserColis
//        public ActionResult Index()
//        {
//            return View(db.UserColis.ToList());
//        }

//        // GET: UserColis/Details/5
//        public ActionResult Details(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            UserColis userColis = db.UserColis.Find(id);
//            if (userColis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(userColis);
//        }

//        // GET: UserColis/Create
//        public ActionResult Create()
//        {
//            return View();
//        }

//        // POST: UserColis/Create
//        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
//        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Create([Bind(Include = "IdUserColis,NomUserColis,PrenomUserColis,EmailUserColis,AdresseUserColis,StatutUserColis,CniUserColis,TelUserColis")] UserColis userColis)
//        {
//            if (ModelState.IsValid)
//            {
//                db.UserColis.Add(userColis);
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }

//            return View(userColis);
//        }

//        // GET: UserColis/Edit/5
//        public ActionResult Edit(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            UserColis userColis = db.UserColis.Find(id);
//            if (userColis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(userColis);
//        }

//        // POST: UserColis/Edit/5
//        // Pour vous protéger des attaques par survalidation, activez les propriétés spécifiques auxquelles vous souhaitez vous lier. Pour 
//        // plus de détails, consultez https://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Edit([Bind(Include = "IdUserColis,NomUserColis,PrenomUserColis,EmailUserColis,AdresseUserColis,StatutUserColis,CniUserColis,TelUserColis")] UserColis userColis)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Entry(userColis).State = EntityState.Modified;
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//            return View(userColis);
//        }

//        // GET: UserColis/Delete/5
//        public ActionResult Delete(int? id)
//        {
//            if (id == null)
//            {
//                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
//            }
//            UserColis userColis = db.UserColis.Find(id);
//            if (userColis == null)
//            {
//                return HttpNotFound();
//            }
//            return View(userColis);
//        }

//        // POST: UserColis/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public ActionResult DeleteConfirmed(int id)
//        {
//            UserColis userColis = db.UserColis.Find(id);
//            db.UserColis.Remove(userColis);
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
