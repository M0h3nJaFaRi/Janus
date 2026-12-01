# Janus — بک‌لاگ پیاده‌سازی M0–M7

منبع: `00-context.md`, `01-feature-base.md`, `02-modules.md`, `03-roadmap.md`, `04-planning.md`, `PROJECT_RULES.md`, و پرامپت‌های `prompts/M0–M7`.  
هم‌ترازی GitHub: milestoneهای **M1–M7** روی [Janus Roadmap (Project #3)](https://github.com/users/M0h3nJaFaRi/projects/3).

## گردش کار ثابت هر مایل‌استون

از `04-planning.md` — برای **هر** M این زیرکارها را به‌عنوان الگو در نظر بگیر (می‌تواند یک Epic + زیر‌تسک باشد):

| # | تسک | خروجی |
|---|-----|--------|
| T1 | Spec کوتاه فیچرهای اسکوپ | `docs/feature/Mx-spec.md` |
| T2 | ADRهای تصمیم برگشت‌ناپذیر | `docs/adr/` |
| T3 | Schema + migration | EF migrations |
| T4 | Domain + unit/property tests | `Janus.Domain.*` |
| T5 | Application handlers + auth | `Janus.Application.*` |
| T6 | API + OpenAPI | `Janus.Api` |
| T7 | Integration tests (Testcontainers) | `*.IntegrationTests` |
| T8 | گزارش/خروجی مرتبط (در صورت اسکوپ) | RPT / read-side |
| T9 | دمو + جمع‌بندی ریسک | یادداشت انتشار |

**تعریف Done:** کد + تست + OpenAPI + مستندات + ADR (در صورت نیاز) + عبور architecture tests (`PROJECT_RULES`).

---

## M0 — Foundation & Platform

**هدف:** زیرساخت فنی؛ بدون فیچر کاربری کامل.  
**معیار پایان (`03-roadmap`):** تست دفتر کل (جمع صفر)، ایزولاسیون tenant، audit کامل، ADRهای تصمیمات.

### فیچرها (ID)

`IDN-01..03`, `LED-07..09` (بک‌اند), `PLT-01`, `PLT-02`, بذر `PLT-06` (UUIDv7, row_version, change_log), رزرو E2EE/attachment.

### تسک‌های پیشنهادی (Epic)

| تسک | شرح |
|-----|------|
| M0-T1 | Resolve PROJECT_RULES P1–P7 با مالک (ADR یا reject) |
| M0-T2 | ADR: money، ID (UUIDv7)، multi-currency posting، EF provider، scheduler |
| M0-T3 | اسکیمای هویت/workspace + ledger core + audit/change_log |
| M0-T4 | موتور دفتر کل دوطرفه + invariantها + property tests |
| M0-T5 | چندارزی + نرخ + Jalali/ریال-تومان (LED-09) |
| M0-T6 | API حداقلی ledger/member + idempotency + ProblemDetails |
| M0-T7 | Scheduler: integrity verification job |
| M0-T8 | CI + architecture tests + persistence integration (P3/P5) |
| M0-T9 | docker-compose MySQL/Redis + README اجرا |

**پرامپت:** `M0-foundations.md`

---

## M1 — Simple ledger (جایگزین اکسل)

**هدف:** vertical slice روزمره؛ بتا محدود پس از M1.  
**معیار پایان:** ۵ کاربر آزمایشی یک ماه؛ ایمپورت اکسل موفق.

### فیچرها

`LED-01..06`, `ING-01`, `RPT-01`, `RPT-02`, `RPT-08`, `PLT-04`, `PLT-10`, `CLT-01`, `CLT-02` (پشتیبانی API).

### تسک‌ها

| تسک | فیچر / موضوع |
|-----|----------------|
| M1-T1 | Spec + نمونه داده Jalali/چندارزی |
| M1-T2 | حساب‌ها و تراکنش درآمد/هزینه/انتقال (LED-01..03) |
| M1-T3 | دسته، تگ، اسپلیت (LED-04..06) |
| M1-T4 | ایمپورت Excel/CSV idempotent (ING-01) |
| M1-T5 | گزارش‌های هزینه/درآمد (RPT-01, RPT-02) |
| M1-T6 | Export Excel/PDF + بکاپ (RPT-08, PLT-04) |
| M1-T7 | i18n/fa-en در API (PLT-10) |
| M1-T8 | قرارداد کلاینت CLT-01/02 (بدون UI) |
| M1-T9 | تست عملکرد ایمپورت ۵۰k سطر |

**وابستگی:** M0 کامل.

**پرامپت:** `M1-simple-ledger.md`

---

## M2 — Budgeting

**هدف:** بودجه شمسی، تکرار، قفل ماه.  
**معیار پایان:** دوره شمسی دقیق؛ recurring idempotent؛ قفل ماه.

### فیچرها

`BUD-01..09`, `LED-10`, `LED-12`, `PLT-03`, `RPT-03`.

### تسک‌ها

| تسک | موضوع |
|-----|--------|
| M2-T1 | ADR allocation/rollover |
| M2-T2 | BudgetPeriod شمسی + allocation |
| M2-T3 | Envelope، goals، sinking، round-up (BUD-02..09) |
| M2-T4 | تراکنش تکراری + job تولید (LED-10) |
| M2-T5 | کارت اعتباری/BNPL (LED-12) |
| M2-T6 | قفل ماه (PLT-03) |
| M2-T7 | RPT-03 مقایسه دوره‌ها |
| M2-T8 | تست‌های concurrent posting تحت قفل |

**وابستگی:** M1 (تراکنش پایدار). می‌تواند با M3 همپوشانی داشته باشد پس از LED-10.

**پرامپت:** `M2-budgeting.md`

---

## M3 — Obligations & cash flow (تمایز)

**هدف:** تعهدات + پیش‌بینی نقدینگی؛ **بتای عمومی**.  
**معیار پایان:** پیش‌بینی قابل اعتماد برای کاربر واقعی.

### فیچرها

`OBL-01..14`, `PLT-07`.

### تسک‌ها (گروه‌بندی دامنه)

| تسک | محتوا |
|-----|--------|
| M3-T1 | ADR obligation hierarchy + forecast assumptions |
| M3-T2 | اقساط (OBL-01, OBL-14) |
| M3-T3 | چک صادره/دریافتی + state machines (OBL-02, OBL-03) |
| M3-T4 | سفته، ضمانت‌نامه (OBL-04, OBL-05) |
| M3-T5 | دسته‌چک + سری چک (OBL-06, OBL-13) |
| M3-T6 | قبض، اشتراک، بیمه (OBL-07..09) |
| M3-T7 | یادآور چندمرحله‌ای + outbox (OBL-10, PLT-07) |
| M3-T8 | رأس‌گیری (OBL-12) + تست وکتور |
| M3-T9 | موتور پیش‌بینی نقدینگی (OBL-11) + golden scenarios |
| M3-T10 | API/OpenAPI کامل Obligations |

**مسیر بحرانی:** M0 ← M1 ← **M3** (با وابستگی recurring از M2).

**پرامپت:** `M3-obligations-cashflow.md`

---

## M4 — Assets & net worth

**هدف:** دارایی، FIFO، As-of، ارزش خالص.

### فیچرها

`AST-01..09`, `LED-11`, `RPT-04..07`, `RPT-09`.

### تسک‌ها

| تسک | موضوع |
|-----|--------|
| M4-T1 | ADR lots/FIFO + valuation As-of |
| M4-T2 | ثبت دارایی و P&L (AST-01..03) |
| M4-T3 | پرتفوی FIFO (AST-04) |
| M4-T4 | استهلاک، سود سپرده (AST-05, AST-06) |
| M4-T5 | ارزش خالص چندمبنایی (AST-07, AST-08) |
| M4-T6 | طلا/سکه (AST-09) |
| M4-T7 | LED-11 on/off budget |
| M4-T8 | گزارش‌های ترازنامه، روند، مالیاتی (RPT-04..07, RPT-09) |
| M4-T9 | golden dataset + spreadsheet parity |

**پرامپت:** `M4-assets-networth.md`

---

## M5 — Ingestion & automation

**هدف:** قوانین، sync، webhook، جستجو.

### فیچرها

`ING-02..06`, `LED-14..16`, `PLT-05`, `PLT-06`.

### تسک‌ها

| تسک | موضوع |
|-----|--------|
| M5-T1 | ADR rules engine + sync conflict |
| M5-T2 | کتابخانه الگوی پیامک (ING-02) |
| M5-T3 | موتور قانون dry-run (ING-03) |
| M5-T4 | تشخیص دوره‌ای + مغایرت + anomaly (ING-04..06) |
| M5-T5 | payee normalize، bulk edit/undo، search (LED-14..16) |
| M5-T6 | API/webhook (PLT-05) |
| M5-T7 | offline sync (PLT-06) |

**پرامپت:** `M5-ingestion-automation.md`

---

## M6 — Collaboration & planning

**هدف:** اشتراک دفتر، تسهیم، ابزار تصمیم‌یار.

### فیچرها

`CPT-01..04`, `PRJ-01`, `PLN-01..06`, `BUD-10`, `BUD-11`, `RPT-10`, `RPT-11`, تکمیل `IDN-03` UI.

### تسک‌ها

| تسک | موضوع |
|-----|--------|
| M6-T1 | ADR permission matrix |
| M6-T2 | Counterparties & loans (CPT-01) |
| M6-T3 | حساب مشترک + نقش‌ها (CPT-02, CPT-03, IDN-03) |
| M6-T4 | تسهیم هزینه (CPT-04) |
| M6-T5 | پروژه/سفر (PRJ-01) |
| M6-T6 | موتور planning read-only (PLN-01..06) |
| M6-T7 | BUD-10, BUD-11 |
| M6-T8 | RPT-10 health score, RPT-11 خلاصه خودکار |
| M6-T9 | تست exhaust permissions + فرمول‌ها |

**پرامپت:** `M6-collaboration-planning.md`

---

## M7 — Advanced (ترک‌های جدا)

**هدف:** تحلیل پیشرفته؛ موارد مسدود تا فایل‌استوریج.

### ترک‌ها

| ترک | فیچرها | وضعیت |
|-----|--------|--------|
| M7-A | AST-10..13 (XIRR، تخصیص، بازنشستگی) | پیاده‌سازی |
| M7-B | LED-13, RPT-12, PLT-08 | پیاده‌سازی |
| M7-C | PLT-09 E2EE, ING-07 OCR, DOC-01 | طراحی/مسدود |

### تسک‌ها

| تسک | موضوع |
|-----|--------|
| M7-T1 | XIRR و بنچمارک (AST-10) |
| M7-T2 | تخصیص/بازتعادل (AST-11) |
| M7-T3 | درآمد پرتفوی (AST-12) |
| M7-T4 | شبیه‌سازی بازنشستگی (AST-13) |
| M7-T5 | فیلد سفارشی (LED-13) |
| M7-T6 | گزارش‌ساز (RPT-12) |
| M7-T7 | API محتوای آموزشی (PLT-08) |
| M7-T8 | ADR-only برای E2EE/OCR/DOC |

**پرامپت:** `M7-advanced.md`

---

## نگاشت برچسب GitHub (پیشنهاد)

برای هر Issue:

- **Milestone:** M0–M7 (همان نام GitHub)
- **Labels:** `area:*` ماژول، `type:feat`, `priority:*`, و در صورت نیاز `status:ready`

## Issueهای Epic (۸ عدد)

در GitHub یک Issue والد per milestone با چک‌لیست T1–Tn و جدول فیچر-ID در بدنه؛ زیرکارها یا Issue جدا با label milestone یا sub-issue checklist.

---

## مسیر بحرانی و تصمیم‌های محصول

```
M0 → M1 → M3 (بتای عمومی)
M2 || M3 بعد از LED-10
M4–M7 بر اساس بازخورد پس از M3
```

- بتا خصوصی پس از **M1**؛ بتای عمومی پس از **M3**.

## فایل‌های منبع در Context

آپلود این Project: `/cursor/stores/self/uploads/` — پیشنهاد commit در repo: `docs/product/` و `prompts/`.