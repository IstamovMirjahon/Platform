namespace Platform.Domain.Models.Errors;

public class UserError(string code, string message) : Error(code, message)
{
    public static Error CheckRegisterEmail = new(
       "CheckRegisterEmail.Failed",
       "Bu email oldin ro'yhatdan o'tgan");
    public static Error CheckSignInEmail = new(
    "CheckSignInEmail.Failed",
    "Hali ro'yhatdan o'tmagansiz, iltimos Register qiling");
    public static Error CheckSignInPassword = new(
    "CheckSignInPessword.Failed",
    "Parol xato!");
    public static Error CheckVerificationEmail = new(
    "CheckVerificationEmail.Failed",
    "Email topilmadi!");
    public static Error CheckVerificationCode = new(
    "CheckVerificationCode.Failed",
    "Tasdiqlash kodi noto‘g‘ri");
    public static Error CheckVerificationCodeDate = new(
    "CheckVerificationCodeDate.Failed",
    "Tasdiqlash kodi muddati o‘tgan");
    public static Error CheckRefreshToken = new(
    "Refresh token noto‘g‘ri",
    "Berilgan refresh token bazada topilmadi.");
    public static Error CheckRefreshTokenDate = new(
    "Refresh token eskirgan",
    "Yangi login qilish talab etiladi.");
    public static Error CheckUserByRefreshToken = new(
    "Foydalanuvchi topilmadi",
    "Berilgan refresh tokenga mos foydalanuvchi yo‘q.");
    public static Error CheckUserByEmail = new(
    "Foydalanuvchi topilmadi",
    "Berilgan emailga mos foydalanuvchi yo‘q.");
    public static Error CheckUserById = new(
    "Foydalanuvchi topilmadi",
    "Berilgan Id ga mos foydalanuvchi yo‘q.");
};
