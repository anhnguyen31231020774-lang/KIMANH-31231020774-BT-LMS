
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using _31231020774_NguyenHoangKimAnh.Data;

namespace _31231020774_NguyenHoangKimAnh.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(
        object value,
        ValidationContext validationContext)
    {
        if (value == null ||
            !int.TryParse(value.ToString(), out int genreID))
        {
            return new ValidationResult(
                ErrorMessage ?? "Genre không hợp lệ");
        }

        var context = validationContext.GetService(
            typeof(ApplicationDbContext)) as ApplicationDbContext;

        if (context == null)
        {
            return new ValidationResult(
                "Không thể kết nối ApplicationDbContext");
        }

        if (context.Genres.Any(x => x.ID == genreID))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? "Genre không tồn tại");
    }
}
