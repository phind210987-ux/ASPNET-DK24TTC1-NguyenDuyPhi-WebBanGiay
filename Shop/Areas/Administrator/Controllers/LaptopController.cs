using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using Shop.Areas.Administrator.Data.excel;
using Shop.Areas.Administrator.Data.message;
using Shop.EF;

namespace Shop.Areas.Administrator.Controllers
{
    public class GiayController : Controller
    {
        private DataModel db = new DataModel();

        // GET: Administrator/Giay
        public ActionResult Index()
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                var ShopLaptops = db.ShopLaptops.Include(l => l.Hang).Include(l => l.NhuCau);
                return View(ShopLaptops.ToList());
            }
        }

        // GET: Administrator/Giay/Details/5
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
                    Notification.set_flash("Không tìm thấy Giay !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Giay Giay = db.ShopLaptops.Find(id);
                if (Giay == null)
                {
                    Notification.set_flash("Không tìm thấy Giay !", "warning");
                    return HttpNotFound();
                }
                return View(Giay);
            }
        }

        // GET: Administrator/Giay/Create
        public ActionResult Create()
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                ViewBag.mahang = new SelectList(db.Hangs, "mahang", "tenhang");
                ViewBag.manhucau = new SelectList(db.NhuCaus, "manhucau", "tennhucau");
                return View();
            }
        }

        // POST: Administrator/Giay/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "maGiay,tenGiay,giaban,mota,hinh,mahang,manhucau,cpu,gpu,ram,hardware,manhinh,ngaycapnhat,soluongton,pin,trangthai")] Giay Giay)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (ModelState.IsValid)
                {
                    if (Giay.tenGiay == null || Giay.tenGiay.Equals(""))
                    {
                        Notification.set_flash("Vui lòng nhập tên Giay!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.giaban == null)
                    {
                        Notification.set_flash("Vui lòng nhập giá bán!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.giaban <= 0)
                    {
                        Notification.set_flash("Giá bán Giay phải > 0đ!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.soluongton < 0)
                    {
                        Notification.set_flash("Số lượng tồn phải >= 0!", "danger");
                        return RedirectToAction("Index");
                    }
                    db.ShopLaptops.Add(Giay);
                    db.SaveChanges();
                    Notification.set_flash("Thêm mới Giay thành công !", "success");
                    return RedirectToAction("Index");
                }

                ViewBag.mahang = new SelectList(db.Hangs, "mahang", "tenhang", Giay.mahang);
                ViewBag.manhucau = new SelectList(db.NhuCaus, "manhucau", "tennhucau", Giay.manhucau);
                return View(Giay);
            }
        }

        // GET: Administrator/Giay/Edit/5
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
                    Notification.set_flash("Không tìm thấy Giay !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Giay Giay = db.ShopLaptops.Find(id);
                if (Giay == null)
                {
                    Notification.set_flash("Không tìm thấy giày !", "warning");
                    return HttpNotFound();
                }
                ViewBag.mahang = new SelectList(db.Hangs, "mahang", "tenhang", Giay.mahang);
                ViewBag.manhucau = new SelectList(db.NhuCaus, "manhucau", "tennhucau", Giay.manhucau);
                return View(Giay);
            }
        }

        // POST: Administrator/Giay/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "maGiay,tenGiay,giaban,mota,hinh,mahang,manhucau,cpu,gpu,ram,hardware,manhinh,ngaycapnhat,soluongton,pin,trangthai")] Giay Giay)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                if (ModelState.IsValid)
                {
                    if (Giay.tenGiay == null || Giay.tenGiay.Equals(""))
                    {
                        Notification.set_flash("Vui lòng nhập tên Giay!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.giaban == null)
                    {
                        Notification.set_flash("Vui lòng nhập giá bán!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.giaban <= 0)
                    {
                        Notification.set_flash("Giá bán Giay phải > 0đ!", "danger");
                        return RedirectToAction("Index");
                    }
                    if (Giay.soluongton < 0)
                    {
                        Notification.set_flash("Số lượng tồn phải >= 0!", "danger");
                        return RedirectToAction("Index");
                    }
                    db.Entry(Giay).State = EntityState.Modified;
                    db.SaveChanges();
                    Notification.set_flash("Cập nhật giày thành công !", "success");
                    return RedirectToAction("Index");
                }
                ViewBag.mahang = new SelectList(db.Hangs, "mahang", "tenhang", Giay.mahang);
                ViewBag.manhucau = new SelectList(db.NhuCaus, "manhucau", "tennhucau", Giay.manhucau);
                return View(Giay);
            }
        }

        // GET: Administrator/Giay/Delete/5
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
                    Notification.set_flash("Không tìm thấy giày !", "warning");
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Giay Giay = db.ShopLaptops.Find(id);
                if (Giay == null)
                {
                    Notification.set_flash("Không tìm thấy giày !", "warning");
                    return HttpNotFound();
                }
                return View(Giay);
            }
        }

        // POST: Administrator/Giay/Delete/5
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
                Giay Giay = db.ShopLaptops.Find(id);
                db.ShopLaptops.Remove(Giay);
                db.SaveChanges();
                Notification.set_flash("Xóa Giay thành công !", "success");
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

        public string ProcessUpload(HttpPostedFileBase file)
        {
            if (file == null)
            {
                return "";
            }
            file.SaveAs(Server.MapPath("~/Content/images/" + file.FileName));
            return file.FileName;
        }

        //EPPlus Excel
        public ActionResult GetShopLaptopsFromExcel(HttpPostedFileBase fileExcel)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                List<Giay> list = new List<Giay>();
                if (fileExcel != null)
                {
                    try
                    {
                        using (ExcelPackage package = new ExcelPackage(fileExcel.InputStream))
                        {
                            ExcelWorkbook workbook = package.Workbook;
                            if (workbook != null)
                            {
                                ExcelWorksheet worksheet = workbook.Worksheets.FirstOrDefault();
                                if (worksheet != null)
                                {
                                    list = worksheet.ReadExcelToList<Giay>();
                                    foreach (var item in list)
                                    {
                                        ViewBag.listGiay = item.tenGiay;
                                    }
                                    //ViewBag.listGiay = list;
                                    return RedirectToAction("ExcelDonHangImport","Giay");
                                    //Your code
                                }
                            }
                        }

                    }
                    catch (Exception)
                    {
                        //Save error log
                    }
                }
                return RedirectToAction("Index");
            }
        }


        public ActionResult ExcelDonHangImport()
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                return View();
            }
        }

        //Làm nhập file Excel
        /// <summary>
        /// giải thích
        /// Sử dụng: SqlClient + OleDb
        /// </summary>
        /// <param name="postedFile"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ImportDonHang(HttpPostedFileBase postedFile)
        {
            if (Session["taikhoanadmin"] == null)
            {
                return RedirectToAction("Error401", "MainPage");
            }
            else
            {
                try
                {
                    string filePath = string.Empty;
                    if (postedFile != null)
                    {
                        string path = Server.MapPath("~/Upload/");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                                                
                        filePath = path + Path.GetFileName(postedFile.FileName);
                        string extension = Path.GetExtension(postedFile.FileName);
                        postedFile.SaveAs(filePath);

                        string conString = string.Empty;
                        switch (extension)
                        {
                            case ".xls":
                                conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                                break;
                            case ".xlsx":
                                conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                                break;
                        }

                        DataTable dtExcel = new DataTable();
                        conString = string.Format(conString, filePath);
                        using (OleDbConnection connExcel = new OleDbConnection(conString))
                        {
                            using (OleDbCommand cmdExcel = new OleDbCommand())
                            {
                                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                                {
                                    cmdExcel.Connection = connExcel;
                                    connExcel.Open();
                                    DataTable dtExcelSchema;
                                    dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                    connExcel.Close();

                                    connExcel.Open();
                                    cmdExcel.CommandText = "SELECT *from [" + sheetName + "]";
                                    odaExcel.SelectCommand = cmdExcel;
                                    odaExcel.Fill(dtExcel);
                                    connExcel.Close();
                                }
                            }
                        }
                        conString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(conString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                sqlBulkCopy.DestinationTableName = "[dbo].[Giay]";
                                sqlBulkCopy.ColumnMappings.Add("maGiay", "maGiay");
                                sqlBulkCopy.ColumnMappings.Add("tenGiay", "tenGiay");
                                sqlBulkCopy.ColumnMappings.Add("giaban", "giaban");
                                sqlBulkCopy.ColumnMappings.Add("mota", "mota");
                                sqlBulkCopy.ColumnMappings.Add("hinh", "hinh");
                                sqlBulkCopy.ColumnMappings.Add("mahang", "mahang");
                                sqlBulkCopy.ColumnMappings.Add("manhucau", "manhucau");
                                sqlBulkCopy.ColumnMappings.Add("cpu", "cpu");
                                sqlBulkCopy.ColumnMappings.Add("gpu", "gpu");
                                sqlBulkCopy.ColumnMappings.Add("ram", "ram");
                                sqlBulkCopy.ColumnMappings.Add("hardware", "hardware");
                                sqlBulkCopy.ColumnMappings.Add("manhinh", "manhinh");
                                sqlBulkCopy.ColumnMappings.Add("ngaycapnhat", "ngaycapnhat");
                                sqlBulkCopy.ColumnMappings.Add("soluongton", "soluongton");
                                sqlBulkCopy.ColumnMappings.Add("pin", "pin");
                                sqlBulkCopy.ColumnMappings.Add("trangthai", "trangthai");
                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcel);
                                con.Close();
                            }
                        }

                    }
                    Notification.set_flash("Nhập Excel Giay thành công!", "success");
                    return RedirectToAction("Index","Giay");
                }
                catch (Exception)
                {
                    Notification.set_flash("Lỗi nhập File Excel!", "danger");
                    return RedirectToAction("Index", "Giay");
                }
            }
        }


    }
}
