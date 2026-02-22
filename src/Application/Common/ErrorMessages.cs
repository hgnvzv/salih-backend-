namespace RestaurantWasteSolution.Application.Common
{
    /// <summary>
    /// Arabic error messages for all API responses
    /// </summary>
    public static class ErrorMessages
    {
        // Authentication Errors
        public const string InvalidCredentials = "البريد الإلكتروني أو كلمة المرور غير صحيحة";
        public const string AccountNotActive = "الحساب غير مفعل. يرجى التحقق من بريدك الإلكتروني";
        public const string AccountSuspended = "الحساب موقوف. يرجى التواصل مع الدعم";
        public const string AccountBanned = "الحساب محظور بشكل دائم";
        public const string TokenExpired = "انتهت صلاحية الجلسة. يرجى تسجيل الدخول مرة أخرى";
        public const string Unauthorized = "غير مصرح لك بالوصول إلى هذا المورد";
        public const string EmailAlreadyExists = "البريد الإلكتروني مستخدم بالفعل";
        public const string PhoneAlreadyExists = "رقم الهاتف مستخدم بالفعل";
        public const string InvalidToken = "رمز التحقق غير صالح أو منتهي الصلاحية";

        // User Errors
        public const string UserNotFound = "المستخدم غير موجود";
        public const string UserAlreadyExists = "المستخدم موجود بالفعل";
        public const string CannotDeleteOwnAccount = "لا يمكنك حذف حسابك الخاص";
        public const string RoleNotAllowed = "الدور المحدد غير مسموح به";

        // Restaurant Errors
        public const string RestaurantNotFound = "المطعم غير موجود";
        public const string RestaurantNotVerified = "المطعم غير موثق. يرجى انتظار التحقق";
        public const string RestaurantNotActive = "المطعم غير نشط حالياً";
        public const string UserNotAssociatedWithRestaurant = "المستخدم غير مرتبط بأي مطعم";
        public const string BusinessNameRequired = "اسم النشاط التجاري مطلوب";
        public const string InvalidBusinessRegistration = "رقم السجل التجاري غير صالح";

        // Listing Errors
        public const string ListingNotFound = "الإعلان غير موجود";
        public const string ListingNotActive = "الإعلان غير نشط";
        public const string ListingExpired = "انتهت صلاحية الإعلان";
        public const string InsufficientQuantity = "الكمية المطلوبة غير متوفرة";
        public const string InvalidPrice = "السعر غير صالح";
        public const string TitleRequired = "عنوان الإعلان مطلوب";
        public const string DescriptionRequired = "وصف الإعلان مطلوب";
        public const string CategoryRequired = "التصنيف مطلوب";
        public const string CannotModifyListing = "لا يمكنك تعديل هذا الإعلان";
        public const string ListingPendingApproval = "الإعلان قيد انتظار الموافقة";

        // Order Errors
        public const string OrderNotFound = "الطلب غير موجود";
        public const string OrderAlreadyProcessed = "الطلب تم معالجته بالفعل";
        public const string OrderCannotBeCancelled = "لا يمكن إلغاء هذا الطلب";
        public const string InvalidOrderStatus = "حالة الطلب غير صالحة";
        public const string PaymentRequired = "الدفع مطلوب لإتمام الطلب";
        public const string OrderAlreadyPaid = "الطلب مدفوع بالفعل";
        public const string CannotOrderOwnListing = "لا يمكنك طلب منتجك الخاص";
        public const string MinimumOrderAmount = "لم يتم الوصول إلى الحد الأدنى للطلب";

        // Payment Errors
        public const string PaymentFailed = "فشلت عملية الدفع. يرجى المحاولة مرة أخرى";
        public const string PaymentMethodNotSupported = "طريقة الدفع غير مدعومة";
        public const string InsufficientFunds = "رصيد غير كافٍ";
        public const string TransactionNotFound = "العملية غير موجودة";
        public const string RefundFailed = "فشلت عملية الاسترداد";

        // Validation Errors
        public const string InvalidEmail = "البريد الإلكتروني غير صالح";
        public const string InvalidPhone = "رقم الهاتف غير صالح";
        public const string PasswordTooShort = "كلمة المرور قصيرة جداً (8 أحرف على الأقل)";
        public const string PasswordsDoNotMatch = "كلمتا المرور غير متطابقتين";
        public const string InvalidGuid = "المعرف غير صالح";
        public const string RequiredField = "هذا الحقل مطلوب";
        public const string InvalidDate = "التاريخ غير صالح";
        public const string InvalidNumber = "الرقم غير صالح";

        // File Upload Errors
        public const string FileTooLarge = "حجم الملف كبير جداً";
        public const string InvalidFileType = "نوع الملف غير مدعوم";
        public const string UploadFailed = "فشل رفع الملف";

        // General Errors
        public const string ServerError = "حدث خطأ في النظام. يرجى المحاولة لاحقاً";
        public const string NotFound = "المورد المطلوب غير موجود";
        public const string BadRequest = "طلب غير صالح";
        public const string Conflict = "تعارض في البيانات";
        public const string TooManyRequests = "عدد محاولات كثير. يرجى الانتظار";
        public const string ServiceUnavailable = "الخدمة غير متوفرة حالياً";
    }
}
