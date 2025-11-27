using Microsoft.AspNetCore.Mvc;
using SinavPortali.Models;
using SinavPortali.Repositories;

namespace SinavPortali.Controllers
{
    public class AdminController : Controller
    {
        // 1. Vezneleri Tanımlıyoruz (Kategori, Sınav ve SORU)
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IGenericRepository<Exam> _examRepo;
        private readonly IGenericRepository<Question> _questionRepo; // Yeni eklenen

        // 2. Constructor: Hepsini içeri alıyoruz
        public AdminController(IGenericRepository<Category> categoryRepo,
                               IGenericRepository<Exam> examRepo,
                               IGenericRepository<Question> questionRepo)
        {
            _categoryRepo = categoryRepo;
            _examRepo = examRepo;
            _questionRepo = questionRepo;
        }

        // --- ANA SAYFA ---
        public IActionResult Index()
        {
            return View();
        }

        // ==========================================
        //              DERS İŞLEMLERİ
        // ==========================================

        public IActionResult Categories()
        {
            var values = _categoryRepo.GetAll();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(Category p)
        {
            _categoryRepo.Add(p);
            return RedirectToAction("Categories");
        }

        public IActionResult DeleteCategory(int id)
        {
            _categoryRepo.Delete(id);
            return RedirectToAction("Categories");
        }

        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            var value = _categoryRepo.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category p)
        {
            _categoryRepo.Update(p);
            return RedirectToAction("Categories");
        }


        // ==========================================
        //             SINAV İŞLEMLERİ 
        // ==========================================

        // 1. Sınavları Listele
        public IActionResult Exams()
        {
            // Buraya "Category" yazdık ki Ders bilgisini de getirsin!
            var values = _examRepo.GetAll("Category");
            return View(values);
        }

        // 2. Sınav Ekleme Sayfasını Getir (Dropdown doldurur)
        [HttpGet]
        public IActionResult CreateExam()
        {
            // Dersleri (Kategorileri) çekip çantaya (ViewBag) koyuyoruz
            // Böylece sayfadaki açılır listede gösterebileceğiz.
            ViewBag.Dersler = _categoryRepo.GetAll();
            return View();
        }

        // 3. Sınavı Kaydet
        [HttpPost]
        public IActionResult CreateExam(Exam p)
        {
            p.CreatedDate = DateTime.Now; // Oluşturulma tarihini ayarla
            _examRepo.Add(p);             // Kaydet
            return RedirectToAction("Exams");
        }

        // 4. Sınav Sil
        public IActionResult DeleteExam(int id)
        {
            _examRepo.Delete(id);
            return RedirectToAction("Exams");
        }
        // 1. Güncelleme Sayfasını Getir
        [HttpGet]
        public IActionResult UpdateExam(int id)
        {
            // Güncellenecek sınavı bul
            var exam = _examRepo.GetById(id);

            // Dropdown için dersleri yine çantaya koyuyoruz
            ViewBag.Dersler = _categoryRepo.GetAll();

            return View(exam);
        }

        // 2. Değişiklikleri Kaydet
        [HttpPost]
        public IActionResult UpdateExam(Exam p)
        {
            // Vezneye "Bunu güncelle" diyoruz
            _examRepo.Update(p);
            return RedirectToAction("Exams");
        }

        // ==========================================
        //             SORU İŞLEMLERİ 
        // ==========================================

        // 1. Soruları Listele
        public IActionResult Questions()
        {
            // Soruları getirirken yanına "Exam" (Sınav) bilgisini de koy
            var values = _questionRepo.GetAll("Exam");
            return View(values);
        }

        // 2. Soru Ekleme Sayfası
        [HttpGet]
        public IActionResult CreateQuestion()
        {
            // Dropdown için Sınavları çekiyoruz
            ViewBag.Sinavlar = _examRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult CreateQuestion(Question p)
        {
            _questionRepo.Add(p);
            return RedirectToAction("Questions");
        }

        // 3. Soru Silme
        public IActionResult DeleteQuestion(int id)
        {
            _questionRepo.Delete(id);
            return RedirectToAction("Questions");
        }

        // 4. Soru Güncelleme
        [HttpGet]
        public IActionResult UpdateQuestion(int id)
        {
            var value = _questionRepo.GetById(id);
            ViewBag.Sinavlar = _examRepo.GetAll(); // Dropdown için
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateQuestion(Question p)
        {
            _questionRepo.Update(p);
            return RedirectToAction("Questions");
        }
    }

}