# Janus — Postman & Bruno

## مسیرها

| ابزار | مسیر |
|--------|------|
| **Postman** | `solutionItem/postman/Janus.postman_collection.json` |
| **Environment** | `solutionItem/postman/Janus-Local.postman_environment.json` |
| **Bruno** | `solutionItem/bruno/Janus/` |

## تولید / به‌روزرسانی

```powershell
cd solutionItem/postman
node build-collections.mjs
# یا با OpenAPI تازه از API در حال اجرا:
./Export-PostmanCollection.ps1 -Fetch
```

## متغیرها

| متغیر | مقدار پیش‌فرض | توضیح |
|--------|----------------|--------|
| `baseUrl` | `https://localhost:7001` | آدرس API |
| `apiVersion` | `v1` | سگمنت نسخه در URL |
| `apiKey` | `mobile-app-sample-key-1` | هدر `X-API-Key` |
| `userId` | _(خالی)_ | **Auto-set** بعد از Register یا `GET .../users/me` |
| `ledgerId` | _(خالی)_ | **Auto-set** بعد از `POST .../ledgers` |

## هدرهای خودکار (هر درخواست)

- `X-API-Key: {{apiKey}}`
- `Accept-Language: en-US`
- `Idempotency-Key` — UUID جدید هر بار
- `X-User-Id: {{userId}}` وقتی `userId` ست شده باشد

## الگوی URL

`{{baseUrl}}/api/{{apiVersion}}/users/me`

## شروع سریع

1. Import کالکشن + Environment در Postman (یا باز کردن پوشه Bruno).
2. **Users → Register platform user** (یا register در فولدر Users).
3. **GET users/me** — `userId` خودکار پر می‌شود.
4. **POST ledgers** — `ledgerId` خودکار پر می‌شود.

## Swagger

`https://localhost:7001/swagger` — نیازمند `ASPNETCORE_ENVIRONMENT=Development` و `DevAuthEnabled`.