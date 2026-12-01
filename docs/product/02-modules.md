# ماژول‌های Janus و فیچرهای هر ماژول

ساختار کد: هر ماژول به‌صورت پوشه/namespace داخل پروژه‌های لایه‌ای پیاده می‌شود (مثلاً `Janus.Domain.Obligations`؛ جزئیات در `PROJECT_RULES.md`).

معماری پیشنهادی: **Modular Monolith** در .NET با MySQL. هر ماژول مرز مشخص دارد و فقط از طریق رابط‌های تعریف‌شده با دیگران صحبت می‌کند. شناسهٔ فیچرها با `01-feature-base.md` یکی است.

---
## 1. Identity & Workspace (IDN) — مایل‌استون M0
**هدف:** کاربر، دفتر (ledger) و عضویت‌ها.
**موجودیت‌ها:** User, Session, Ledger (type, base_currency, encryption_mode رزروشده), LedgerMember (role).
**قواعد:** همهٔ ماژول‌ها `ledger_id` دارند؛ مجوزها فقط بر پایهٔ نقش در LedgerMember.
**فیچرها:** احراز هویت و نشست (IDN-01)، چند دفتر (IDN-02)، عضویت و نقش‌ها (IDN-03).

## 2. Ledger Core (LED) — M0 تا M1
**هدف:** قلب حسابداری: حساب‌ها، تراکنش‌ها، دفتر کل دوطرفه.
**موجودیت‌ها:** Account, JournalEntry, JournalLine, Currency, ExchangeRate, Category, Tag, Payee, CustomField.
**قواعد:** تراکنش کاربر یک نمای سادهٔ JournalEntry است؛ ثبت‌شده‌ها تغییرناپذیرند و اصلاح با entry معکوس انجام می‌شود؛ مجموع ردیف‌ها صفر.
**فیچرها:** حساب‌ها (LED-01)، درآمد/هزینه (LED-02)، انتقال (LED-03)، دسته‌بندی (LED-04)، تگ (LED-05)، اسپلیت (LED-06)، چندارزی (LED-07)، دفتر کل دوطرفه (LED-08)، تقویم شمسی و ریال/تومان (LED-09)، تراکنش تکراری (LED-10)، داخل/خارج بودجه (LED-11)، کارت اعتباری و BNPL (LED-12)، فیلد سفارشی (LED-13)، نرمال‌سازی پذیرنده (LED-14)، ویرایش گروهی و Undo (LED-15)، جستجو و فیلتر ذخیره‌شده (LED-16).

## 3. Budgeting (BUD) — M2 (و M6 برای هوشمندسازی)
**هدف:** بودجه، پاکت‌ها، اهداف و پس‌انداز.
**موجودیت‌ها:** BudgetPeriod, BudgetAllocation, Envelope, Goal, GoalTemplate, SinkingFund, RoundUpRule.
**قواعد:** دورهٔ بودجه بر پایهٔ ماه شمسی؛ rollover صریح؛ هشدار سقف سمت کلاینت (سرور فقط درصد پیشرفت را می‌دهد).
**فیچرها:** BUD-01 تا BUD-09 در M2؛ بازتوزیع بودجه (BUD-10) و سن پول (BUD-11) در M6.

## 4. Obligations (OBL) — M3 (هستهٔ تمایز)
**هدف:** هر تعهد پولی آینده یا گذشته: اقساط، چک، سفته، ضمانت‌نامه، قبض، اشتراک، بیمه.
**موجودیت‌ها:** Obligation (پایه)، InstallmentPlan/Installment، Cheque، ChequeBook/ChequeLeaf، PromissoryNote، BankGuarantee، Bill، Subscription، InsurancePolicy، Reminder.
**قواعد:** هر نوع ماشین حالت (State Machine) دارد؛ تغییر حالت (مثل «پاس شد») تراکنش دفتر کل می‌سازد؛ یادآورها idempotent و با منطقهٔ زمانی Asia/Tehran.
**فیچرها:** OBL-01 تا OBL-14 (اقساط، چک صادره/دریافتی، سفته، ضمانت‌نامه، دسته‌چک، قبض، اشتراک، بیمه، یادآور، پیش‌بینی نقدینگی، رأس‌گیری، سری چک، اقساط دریافتی).

## 5. Assets & Net Worth (AST) — M4 (و M7)
**هدف:** دارایی‌ها، ارزش‌گذاری، سود و زیان، ارزش خالص.
**موجودیت‌ها:** Asset, AssetLot, Disposal, Valuation, DepreciationSchedule, InflationIndex, GoldAttributes.
**قواعد:** سود و زیان بر پایهٔ لات و FIFO؛ ارزش‌گذاری‌ها append-only تا As-of دقیق باشد؛ نرخ‌های ارز و طلا تاریخی با قاعدهٔ carry-forward.
**فیچرها:** AST-01 تا AST-09 در M4؛ XIRR، تخصیص، درآمد پرتفوی، بازنشستگی (AST-10 تا 13) در M7.

## 6. Projects (PRJ) — M6
**هدف:** گروه‌بندی تراکنش‌ها برای سفر/پروژه/رویداد با بودجه و ارز مستقل.
**فیچر:** PRJ-01.

## 7. Counterparties & Collaboration (CPT) — M6
**هدف:** اشخاص، قرض و طلب، حساب مشترک، تسهیم هزینه.
**موجودیت‌ها:** Counterparty, LoanLedgerEntry, Invitation, ExpenseShare, Settlement.
**فیچرها:** CPT-01 تا CPT-04.

## 8. Ingestion & Automation (ING) — M1 (ایمپورت) و M5
**هدف:** ورود داده و کاهش کار دستی.
**موجودیت‌ها:** ImportProfile, ImportBatch, SmsTemplatePack, Rule, RuleExecution, ReconciliationSession, AnomalyFlag.
**قواعد:** ایمپورت idempotent با hash ردیف؛ پارس پیامک سمت کلاینت با الگوهای نسخه‌دار از سرور؛ موتور قانون سمت سرور با حالت آزمایشی (dry-run).
**فیچرها:** ING-01 تا ING-06 (ING-07 OCR مسدود).

## 9. Reporting (RPT) — M1 تا M6 (و M7)
**هدف:** نماها و گزارش‌های تجمیعی.
**قواعد:** گزارش‌ها از دفتر کل و تعهدات خوانده می‌شوند (read-only)، As-of با تاریخ مؤثر؛ خروجی Excel/PDF.
**فیچرها:** RPT-01 تا RPT-12.

## 10. Planning (PLN) — M6
**هدف:** ابزارهای تصمیم‌یار بر پایهٔ موتور پیش‌بینی (فقط‌خواندنی؛ داده‌ای جز Wishlist ذخیره نمی‌کند).
**فیچرها:** PLN-01 تا PLN-06.

## 11. Platform (PLT) — برش‌عرضی
**هدف:** audit/change log، soft delete، قفل ماه، بکاپ، API/Webhook، sync، اعلان، (و در آینده E2EE).
**فیچرها:** PLT-01 تا PLT-10.

## 12. Client-side Features (CLT)
**هدف:** رفتارهایی که سمت کلاینت اجرا می‌شوند: قفل اپ، پنهان‌کردن مبالغ، هشدار سقف بودجه، اعلان محلی، پارس پیامک.
**فیچرها:** CLT-01، CLT-02، BUD-03، بخش کلاینتی ING-02 و OBL-10.

---
### وابستگی ماژول‌ها
`IDN ← LED ← (BUD, OBL, AST, PRJ, CPT) ← (ING, RPT, PLN)`؛ ماژول PLT در همهٔ لایه‌ها نفوذ دارد.
