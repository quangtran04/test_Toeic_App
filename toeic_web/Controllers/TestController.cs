using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using toeic_web.Models;

namespace toeic_web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly SupabaseDbContext _context;

        public TestController(SupabaseDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "API is working!" });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.NguoiDungs.ToListAsync();
            return Ok(users);
        }

        // API: GET api/test/bai-doc/{maBaiDoc}
        [HttpGet("bai-doc/{maBaiDoc}")]
        public async Task<IActionResult> GetBaiDocWithQuestionsAndAnswers(string maBaiDoc)
        {
            var baiDoc = await _context.Set<BaiDoc>()
                .Include(b => b.CauHoiDocs)
                    .ThenInclude(ch => ch.DapAnDocs)
                .FirstOrDefaultAsync(b => b.MaBaiDoc == maBaiDoc);

            if (baiDoc == null)
                return NotFound();

            var result = new
            {
                noi_dung = baiDoc.NoiDung,
                cau_hoi = baiDoc.CauHoiDocs.Select(ch => new
                {
                    ma_cau_hoi = ch.MaCauHoi,
                    noi_dung_cau_hoi = ch.NoiDungCauHoi,
                    dap_an = ch.DapAnDocs
                        .OrderBy(d => d.NhanDapAn)
                        .Select(d => new
                        {
                            nhan_dap_an = d.NhanDapAn,
                            noi_dung_dap_an = d.NoiDungDapAn
                        })
                })
            };

            return Ok(result);
        }

        [HttpGet("bai-nghe/{maBaiNghe}")]
        public async Task<IActionResult> GetBaiNgheWithQuestionsAndAnswers(string maBaiNghe)
        {
            var baiNghe = await _context.Set<BaiNghe>()
                .Include(b => b.CauHoiNghes)
                    .ThenInclude(ch => ch.DapAnNghes)
                .FirstOrDefaultAsync(b => b.MaBaiNghe == maBaiNghe);

            if (baiNghe == null)
                return NotFound();

            var result = new
            {
                // Giả sử BaiNghe có trường NoiDung, nếu không hãy thay bằng trường phù hợp
                noi_dung = baiNghe.TieuDe,
                cau_hoi = baiNghe.CauHoiNghes.Select(ch => new
                {
                    ma_cau_hoi = ch.MaCauHoi,
                    noi_dung_cau_hoi = ch.NoiDungCauHoi,
                    dap_an = ch.DapAnNghes
                        .OrderBy(d => d.NhanDapAn)
                        .Select(d => new
                        {
                            nhan_dap_an = d.NhanDapAn,
                            noi_dung_dap_an = d.NoiDungDapAn
                        })
                })
            };

            return Ok(result);
        }

        // API: GET api/test/bai-viet/{maBaiViet}
        [HttpGet("bai-viet/{maBaiViet}")]
        public async Task<IActionResult> GetBaiViet(string maBaiViet)
        {
            var baiViet = await _context.BaiViets
                .FirstOrDefaultAsync(b => b.MaBaiViet == maBaiViet);

            if (baiViet == null)
                return NotFound();

            var result = new
            {
                tieu_de = baiViet.TieuDe,
                de_bai = baiViet.DeBai,
                bai_mau = baiViet.BaiMau
            };

            return Ok(result);
        }

        [HttpGet("lo-trinh/{maLoTrinh}")]
        public async Task<IActionResult> GetLoTrinh(string maLoTrinh)
        {
            var loTrinh = await _context.LoTrinhCoSans
                .Where(l => l.MaLoTrinh == maLoTrinh)
                .Select(l => new
                {
                    ten_lo_trinh = l.TenLoTrinh,
                    mo_ta = l.MoTa
                })
                .FirstOrDefaultAsync();

            if (loTrinh == null)
                return NotFound();

            var kynangtrongtam = await _context.KyNangTrongTams
                .Where(k => k.MaLoTrinh == maLoTrinh)
                .Select(k => new
                {
                    ten_ky_nang = k.TenKyNang,
                    muc_do_quan_trong = k.MucDoQuanTrong
                })
                .ToListAsync();

            var chu_de_bai_hoc = await _context.ChuDeBaiHocs
                .Where(c => c.MaLoTrinh == maLoTrinh)
                .Select(c => c.TenChuDe)
                .ToListAsync();

            return Ok(new
            {
                loTrinh.ten_lo_trinh,
                loTrinh.mo_ta,
                kynangtrongtam,
                chu_de_bai_hoc
            });
        }
    }
}