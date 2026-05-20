using Microsoft.EntityFrameworkCore;
using quanlirapphim.Data;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Models;
using quanlirapphim.Services.Interfaces;


namespace quanlirapphim.Services.Implementations
{
    public class VoucherService : IVoucherService
    {
        private readonly AppDbContext db;

        public VoucherService(AppDbContext context)
        {
            db = context;
        }

        public async Task<ResultResponse<object>> CreateVoucher(List<VoucherRequest> vouchers)
        {
            ResultResponse<object> result =
                new ResultResponse<object>
                {
                    success = false,
                    message = "Thêm mã khuyến mãi thất bại"
                };

            if (vouchers == null || !vouchers.Any())
            {
                result.message = "Danh sách voucher trống";
                return result;
            }

            List<Khuyenmai> voucherEntities = new List<Khuyenmai>();

            foreach (VoucherRequest voucher in vouchers)
            {
                Khuyenmai newVoucher = new Khuyenmai
                {
                    TenKhuyenMai = voucher.name,
                    HinhAnh = voucher.image,
                    TuNgay = voucher.formDate,
                    DenNgay = voucher.toDate,
                    GiamGiaVe = voucher.discount,
                    NoiDung = voucher.content
                };

                voucherEntities.Add(newVoucher);
            }

            await db.Khuyenmais.AddRangeAsync(voucherEntities);

            await db.SaveChangesAsync();

            result.success = true;
            result.message = "Thêm voucher thành công";

            return result;
        }

        public async Task<ResultResponse<object>> DeleteVoucher(string voucherId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                message = "Xóa mã khuyến mãi thất bại",
                success = false
            };

            Khuyenmai isExist = await db.Khuyenmais.FirstOrDefaultAsync(x => x.MaKhuyenMai == voucherId);
            if (isExist == null)
            {
                result.message = "Mã khuyến mãi không tồn tại";
                return result;
            }
            db.Khuyenmais.Remove(isExist);

            await db.SaveChangesAsync();

            result.success = true;
            result.message = "Xóa mã khuyến mãi thành công";

            return result;
        }

        public async Task<ResultResponse<List<VoucherResponse>>> GetAllVoucher(int limit, int page, string search)
        {
            ResultResponse<List<VoucherResponse>> result = new ResultResponse<List<VoucherResponse>>
            {
                success = false,
                message = "Lấy danh sách mã khuyến mãi thất bại",
                Data = null
            };

            try
            {
                IQueryable<Khuyenmai> query = db.Khuyenmais.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.Trim().ToLower();

                    query = query.Where(x =>
                        x.NoiDung.ToLower().Contains(search));
                }

                List<VoucherResponse> data = await query
                    .OrderByDescending(x => x.MaKhuyenMai)
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .Select(x => new VoucherResponse
                    {
                        id = x.MaKhuyenMai,
                        name = x.TenKhuyenMai,
                        image = x.HinhAnh,
                        content = x.NoiDung,
                        discount = x.GiamGiaVe.Value,
                        formDate = x.TuNgay.Value,
                        toDate = x.DenNgay.Value
                    })
                    .ToListAsync();

                result.success = true;
                result.message = "Lấy danh sách mã khuyến mãi thành công";
                result.Data = data;

                return result;
            }
            catch (Exception ex)
            {
                result.message = ex.Message;
                return result;
            }
        }

        public async Task<ResultResponse<VoucherResponse>> GetVoucherDetails(string voucherId)
        {
            ResultResponse<VoucherResponse> result = new ResultResponse<VoucherResponse>
            {
                message = "Lấy mã khuyến mãi thất bại",
                success = false
            };

            Khuyenmai isExist = await db.Khuyenmais.FirstOrDefaultAsync(x => x.MaKhuyenMai == voucherId);
            if (isExist == null)
            {
                result.message = "Mã khuyến mãi không tồn tại";
                return result;
            }

            VoucherResponse data = new VoucherResponse
            {
                id = isExist.MaKhuyenMai,
                name = isExist.TenKhuyenMai,
                image = isExist.HinhAnh,
                formDate = isExist.TuNgay.Value,
                toDate = isExist.DenNgay.Value,
                discount = isExist.GiamGiaVe.Value,
                content = isExist.NoiDung
            };

            result.Data = data;
            result.success = true;
            result.message = "Lấy mã khuyến mãi thành công";

            return result;
        }

        public async Task<ResultResponse<object>> UpdateVoucher(VoucherRequest vouchers, string voucherId)
        {
            ResultResponse<object> result = new ResultResponse<object>
            {
                message = "Cập nhật mã khuyến mãi thất bại",
                success = false
            };

            Khuyenmai isExist = await db.Khuyenmais.FirstOrDefaultAsync(x => x.MaKhuyenMai == voucherId);
            if (isExist == null)
            {
                result.message = "Mã khuyến mãi không tồn tại";
                return result;
            }
            isExist.TenKhuyenMai = vouchers.name;
            isExist.HinhAnh = vouchers.image;
            isExist.GiamGiaVe = vouchers.discount;
            isExist.TuNgay = vouchers.formDate;
            isExist.DenNgay = vouchers.toDate;
            isExist.NoiDung = vouchers.content;


            await db.SaveChangesAsync();

            result.success = true;
            result.message = "Cập nhật mã khuyến mãi thành công";

            return result;
        }
    }
}
