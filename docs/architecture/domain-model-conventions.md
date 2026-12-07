# Janus — قرارداد Domain Model (Reggie / Common.Domain)

**منبع:** تصمیم مالک (۱۴۰۴/۱۲/۱).

## Base types

| نقش | کلاس پایه |
|-----|-----------|
| Aggregate root | `AggregateRoot` |
| Entity | `Entity` |
| Value object | `ValueObject` |
| مجموعه فرزند داخل aggregate | `DomainCollection<TEntity>` |

## مدل دامنه (ساخت و مستندات)

1. **نوع:** `///` انگلیسی روی کلاس aggregate/entity/value object.
2. **اعضای public:** هر property و متد public همان `///` انگلیسی.
3. **ساخت:** فقط **یک constructor `private`** + **`public static Create(...)`** (یا `Create` overloadهای مجاز). هیچ `public` constructor. مصرف‌کنندگان فقط از `Create` نمونه بسازند.
4. **بدون مقدار پیش‌فرض روی property:** initializer روی property ممنوع؛ مقادیر پیش‌فرض را در `Create` به‌عنوان پارامتر با default یا منطق صریح اعمال کن و داخل constructor خصوصی ست کن.

EF/materialization: اگر persistence به parameterless نیاز دارد، فقط با `private` + `Activator`/factory داخلی Infra یا الگوی تأییدشده در Common — نه public ctor.

## Domain events

هر **Aggregate root** و هر **Entity** داخل aggregate سه رویداد دارد (در پوشه `Events/` همان aggregate):

| رویداد | نام |
|--------|-----|
| ایجاد | `{ModelName}Created` |
| ویرایش | `{ModelName}Edited` |
| حذف | `{ModelName}Deleted` |

**Payload:**
- **Aggregate:** `AggregateRootId` + `OccurredAt` (UTC).
- **Entity:** `AggregateRootId` + `EntityId` + `OccurredAt`.

- از `Create` / متدهای mutating دامین، رویداد مناسب را raise کن (`AddDomainEvent` یا قرارداد Common.Domain).
- کامنت `///` انگلیسی روی هر record/class رویداد و پارامترهای public.

## ساختار پوشه (هر ماژول دامین)

```
Models/
  Core/
    Aggregate/
      {Name}/                 # مثلاً Ledgers
        Enums/
        Entities/
        Repository/           # فقط interface در Domain
        ValueObjects/
        Events/
      {Name}.cs               # ریشه aggregate (مثلاً Ledger.cs)
```

- رویدادها: `{Aggregate}Created`, `Edited`, `Deleted` یا نام دامنه‌ای دقیق.
- ریپازیتوری در Domain فقط قرارداد؛ پیاده‌سازی در Infrastructure.

## Enums (همهٔ پروژه)

1. **زیربنا:** تعداد اعضا ≤ ۲۵۵ → `: byte`؛ ≤ ۶۵۵۳۵ → `: ushort`؛ وگرنه `: uint`.
2. **enum:** کامنت XML انگلیسی (`///`) روی خود enum.
3. **هر member:** کامنت XML انگلیسی.
4. **هر member:** `[Description("متن فارسی")]` از `System.ComponentModel` (توضیح UI/کاربر).

```csharp
/// <summary>Ledger membership role.</summary>
public enum LedgerMemberRole : byte
{
    /// <summary>Owner with full control.</summary>
    [Description("مالک")]
    Owner = 0,
}
```

- اعضا از ۰ پیوسته مگر ADR خلافش را بگوید؛ از `int` خام پرهیز کن.

## استانداردهای معماری (قوانین ۱–۴۷)

مرجع تجمیعی: [architecture-standards.md](/cursor/stores/bc-8d1588a4-2add-43b6-b6c7-ef6b81d52d41/docs/architecture-standards.md).  
هم‌ترازی Janus با استثناها: [janus-architecture-standards-alignment.md](/cursor/stores/bc-8d1588a4-2add-43b6-b6c7-ef6b81d52d41/docs/janus-architecture-standards-alignment.md).

خلاصه اجباری روی هر aggregate/entity قابل تغییر:

1. **API عمومی:** `public static Create(...)`، `public void Update(TModel input)` (full update)، `public void Delete()` → soft delete (`MarkAsRemoved`).
2. **Property:** فقط `private set`؛ برای هر property قابل تغییر `internal T Set{Name}(...)` با validation همان property و fluent `return this`.
3. **`internal bool HasChanges(TModel input)`** — اگر false، `Update` بدون `Touch` و بدون رویداد ویرایش.
4. **`Create` و `Update`** فقط از همان `Set*` استفاده کنند (بدون تکرار validation).
5. **System fields:** `Id`, `CreatedAt` توسط persistence/base؛ `ModifiedAt` با `Touch`؛ حذف با `MarkAsRemoved`.
6. **Collection:** backing `DomainCollection<T>`، expose `IReadOnlyList<T>`؛ mutate فقط از API root.
7. **Value object:** immutable، factory `Create`، جایگزینی با assign نه mutate.
8. **بین aggregateها:** فقط id (FK)، نه navigation root-to-root.
9. **Concurrency:** where applicable `Version` با optimistic token در EF.

Application: handler برای update ابتدا tracked entity از repository، سپس `input = TModel.Create(...)` از contract، سپس `tracked.Update(input)`؛ هرگز instance جدید را به‌جای tracked persist نکن.

## Workerها

قبل از کد، namespaceهای دقیق را از `Common.Domain` و رفرنس‌های solution بخوان. همه اسلایس‌های M0+ این layout را رعایت کنند.