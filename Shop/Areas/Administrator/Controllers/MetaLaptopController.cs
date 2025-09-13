using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Shop.Areas.Administrator.Data.message;
using Shop.EF;

namespace Shop.Areas.Administrator.Controllers
{
    public class MetaGiayController : Controller
    {
        private DataModel db = new DataModel();

        // GET: Administrator/MetaGiay
        public ActionResult Index()
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                var metaShopLaptops = db.MetaShopLaptops.Include(m => m.Giay);
                return View(metaShopLaptops.ToList());
            }
        }

        // GET: Administrator/MetaGiay/Details/5
        public ActionResult Details(int? id)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (id == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                MetaGiay metaGiay = db.MetaShopLaptops.Find(id);
                if (metaGiay == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return HttpNotFound();
                }
                return View(metaGiay);
            }
        }

        // GET: Administrator/MetaGiay/Create
        public ActionResult Create()
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                ViewBag.maGiay = new SelectList(db.ShopLaptops, "maGiay", "tenGiay");
                return View();
            }
        }

        // POST: Administrator/MetaGiay/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "mameta,keymeta,valuemeta,maGiay")] MetaGiay metaGiay)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (ModelState.IsValid)
                {
                    db.MetaShopLaptops.Add(metaGiay);
                    db.SaveChanges();
                    Notification.set_flash("Thêm mới METAGiay thành công !", "success");
                    return RedirectToAction("Index");
                }

                ViewBag.maGiay = new SelectList(db.ShopLaptops, "maGiay", "tenGiay", metaGiay.maGiay);
                return View(metaGiay);
            }
        }

        // GET: Administrator/MetaGiay/Edit/5
        public ActionResult Edit(int? id)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (id == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                MetaGiay metaGiay = db.MetaShopLaptops.Find(id);
                if (metaGiay == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return HttpNotFound();
                }
                ViewBag.maGiay = new SelectList(db.ShopLaptops, "maGiay", "tenGiay", metaGiay.maGiay);
                return View(metaGiay);
            }
        }

        // POST: Administrator/MetaGiay/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "mameta,keymeta,valuemeta,maGiay")] MetaGiay metaGiay)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (ModelState.IsValid)
                {
                    db.Entry(metaGiay).State = EntityState.Modified;
                    db.SaveChanges();
                    Notification.set_flash("Cập nhật METAGiay thành công !", "success");
                    return RedirectToAction("Index");
                }
                ViewBag.maGiay = new SelectList(db.ShopLaptops, "maGiay", "tenGiay", metaGiay.maGiay);
                return View(metaGiay);
            }
        }

        // GET: Administrator/MetaGiay/Delete/5
        public ActionResult Delete(int? id)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (id == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                MetaGiay metaGiay = db.MetaShopLaptops.Find(id);
                if (metaGiay == null)
                {
                    Notification.set_flash("Không tìm thấy META-Giay !", "warning");
                    return HttpNotFound();
                }
                return View(metaGiay);
            }
        }

        // POST: Administrator/MetaGiay/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                MetaGiay metaGiay = db.MetaShopLaptops.Find(id);
                db.MetaShopLaptops.Remove(metaGiay);
                db.SaveChanges();
                Notification.set_flash("Xóa METAGiay thành công !", "success");
                return RedirectToAction("Index");
            }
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
