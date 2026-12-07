# Janus — هم‌ترازی با Architecture-Standards

**مرجع کامل (فارسی):** [architecture-standards.md](/cursor/stores/bc-8d1588a4-2add-43b6-b6c7-ef6b81d52d41/docs/architecture-standards.md)  
**قرارداد Janus موجود:** [domain-model-conventions.md](/cursor/stores/bc-8d1588a4-2add-43b6-b6c7-ef6b81d52d41/docs/domain-model-conventions.md)

## تصمیم‌های Janus (روی استاندارد ۱.۰)

| موضوع | استاندارد ۱.۰ | Janus |
|--------|----------------|--------|
| رویداد دامنه | فقط Aggregate Root نگه می‌دارد؛ `IDomainEvent` با `EventId` / `OccurredOnUtc` / `SchemaVersion` | هر aggregate **و** هر entity داخلی: `{Name}Created` / `Edited` / `Deleted`؛ payload طبق قرارداد Janus (`AggregateRootId`, `EntityId` در صورت entity, `OccurredAt` UTC). رویداد entity از API دامنه همان aggregate ثبت می‌شود (نه Application مستقیم). |
| API عمومی تغییر | `Create`, `Update(T)`, `Delete()` | همان؛ متدهای دامنه‌ای تخصصی (مثلاً `PostJournalEntry`) استثنای آگاهانه. |
| Property | `private set` + `internal Set{Property}` + `HasChanges` | اجباری برای aggregate/entity قابل ویرایش. |
| Collection | `DomainCollection<T>` + `IReadOnlyList<T>` | اجباری؛ بدون `List<T>` به‌عنوان backing عمومی. |
| ارتباط aggregate | فقط FK | بدون navigation بین rootها. |
| Concurrency | `Version` + optimistic | روی entityهای مشمول؛ EF `IsConcurrencyToken`. |
| Handler | tracking + `Update` روی instance اصلی | بدون جایگزینی instance در repository. |
| UoW / تراکنش / Outbox | قوانین ۳۸–۴۴ | در Application/Infrastructure Janus؛ handler خود commit نمی‌کند. |

## چک‌لیست اعمال روی کد موجود

1. **Common.Domain:** `Entity`/`AggregateRoot` — `Touch`, `MarkAsRemoved`, `Version`, `DomainCollection`, جمع‌آوری رویداد.
2. **هر aggregate root در solution:** `Create` / `Update` / `Delete`, `HasChanges`, `internal Set*`, collections مطابق §۲۹–۳۰.
3. **Value objects:** immutable + `Create` + `ValueObject` base.
4. **Application handlers (mutating):** الگوی tracking + factory + `Update` روی tracked entity.
5. **EF:** mapping `DomainCollection`, `Version`, بدون public setter navigation.

گزارش فاصله (gap) قبل از refactor: `internal/architecture-standards-gap-audit.md` در store (worker).