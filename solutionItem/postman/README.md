# Janus — Postman

## Swagger (اجرای local)

با پروفایل **Development**:

```powershell
cd src/Hosts/Api/Janus.Api
dotnet run
```

- **Swagger UI:** [http://localhost:5001/swagger](http://localhost:5001/swagger) یا [https://localhost:7001/swagger](https://localhost:7001/swagger)
- **OpenAPI JSON:** `http://localhost:5001/swagger/v1/swagger.json`

نیازمند `ASPNETCORE_ENVIRONMENT=Development` و در `appsettings.Development.json`:

- `Framework:Swagger:Enabled` = true
- `Infrastructure:Acl:DevAuthEnabled` = true (هدر `X-User-Id` برای auth محلی)

## ثبت‌نام کاربر (Development)

```http
POST /api/v1/users/register
X-API-Key: mobile-app-sample-key-1
Idempotency-Key: <uuid>
Content-Type: application/json

{
  "displayName": "موحّد",
  "email": "you@example.com",
  "phone": null,
  "preferredLocale": "fa-IR"
}
```

پاسخ **`201`** شامل `id` (GUID) است — همان را در Environment به‌عنوان `devUserId` بگذار و برای `/api/v1/users/me` هدر `X-User-Id` بفرست.

## Import در Postman

1. **Environment:** `Janus-Local.postman_environment.json`
2. **Collection:** `Janus.postman_collection.json`

متغیرها:

| متغیر | کاربرد |
|--------|--------|
| `baseUrl` | `http://localhost:5001` |
| `devUserId` | **GUID** کاربر از جدول `Users` → هدر `X-User-Id` (مقدار `1` معتبر نیست) |
| `ledgerId` | GUID دفتر برای routeهای `/api/v1/ledgers/{ledgerId}/...` |

روی درخواست‌های POST/PUT/PATCH/DELETE در صورت نیاز `Idempotency-Key` (UUID) بفرست.

## به‌روزرسانی کالکشن از OpenAPI

API باید بالا باشد:

```powershell
./Export-PostmanCollection.ps1
# یا
./Export-PostmanCollection.ps1 -BaseUrl http://localhost:5001
```

فایل `openapi-v1.json` هم ذخیره می‌شود.