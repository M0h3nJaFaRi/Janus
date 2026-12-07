# استانداردهای معماری Domain و Application

**نسخه:** 1.0\
**وضعیت:** تجمیع تصمیم‌های تأییدشده\
**زبان:** فارسی\
**دامنه کاربرد:** معماری عمومی سرویس‌ها؛ هر سرویس مالک یک دیتابیس اختصاصی
است.

------------------------------------------------------------------------

## مقدمه و اصول کلی

این سند مجموعه قوانین معماری تأییدشده برای طراحی Domain Model،
Aggregateها، Repositoryها، Domain Events، مدیریت تراکنش و کنترل هم‌زمانی
را مشخص می‌کند.

### فرض‌های معماری

-   هر سرویس یک دیتابیس اختصاصی دارد.
-   هر سرویس مسئول مدیریت تراکنش‌های دیتابیس خودش است.
-   تراکنش توزیع‌شده بین چند سرویس یا چند دیتابیس در محدوده این استاندارد
    نیست.
-   ارتباط بین سرویس‌ها در صورت نیاز از طریق Integration Event و
    پیام‌رسانی انجام می‌شود.
-   Repository مسئول Persistence است؛ قواعد کسب‌وکار در Domain قرار
    می‌گیرند.
-   در تمام مثال‌ها، نام‌ها صرفاً نمونه هستند و نام‌گذاری نهایی باید با
    قراردادهای پروژه هماهنگ شود.

# بخش اول: Domain Model

## قانون ۱ --- محدودیت متدهای عمومی تغییر وضعیت

Domain Model به‌صورت پیش‌فرض حداکثر سه متد عمومی برای تغییر وضعیت دارد:

-   `Create(...)`: متد Factory استاتیک برای ساخت Instance.
-   `Update(Entity entity)`: اعمال تغییرات روی Instance فعلی.
-   `Delete()`: انجام Soft Delete.

Constructor باید `private` باشد تا ساخت مستقیم خارج از مدل کنترل شود.

> عملیات تخصصی دامنه ممکن است به API عمومی اختصاصی نیاز داشته باشند؛ این
> موارد باید به‌عنوان استثنای آگاهانه و با توجه به Invariantهای Aggregate
> طراحی شوند، نه اینکه هر Setter به متد عمومی تبدیل شود.

## قانون ۲ --- عدم وجود Setter عمومی

تمام Propertyهایی که امکان تغییر دارند باید Setter غیرعمومی داشته باشند؛
الگوی پیش‌فرض:

``` csharp
public string Code { get; private set; }
```

استفاده از `public set` برای Propertyهای Domain Model مجاز نیست.

## قانون ۳ --- متد اختصاصی برای هر Property قابل تغییر

برای هر Property قابل تغییر باید یک متد اختصاصی با نام
`Set{PropertyName}` تعریف شود.

-   سطح دسترسی متد `internal` است.
-   متد مسئول Validation و Assignment همان Property است.
-   متد باید خود Instance را برگرداند تا Fluent Chaining امکان‌پذیر باشد.

``` csharp
internal Account SetCode(string code)
{
    if (string.IsNullOrWhiteSpace(code))
        throw new ArgumentException("Account code is required.", nameof(code));

    Code = code;
    return this;
}
```

## قانون ۴ --- استفاده مشترک از Property Methods در Create و Update

متدهای `Create` و `Update` باید از همان Property Methods استفاده کنند.
Validation یا Assignment یک Property نباید در چند محل تکرار شود.

## قانون ۵ --- مدیریت System Properties

System Properties توسط Database یا Base Entity مدیریت می‌شوند و برای آن‌ها
Property Setter اختصاصی تعریف نمی‌شود.

  Property       مسئول مدیریت
  -------------- ---------------------------------------------
  `Id`           Database؛ در صورت استفاده از Auto Increment
  `CreatedAt`    Database و سازوکار ساخت در Base Entity
  `ModifiedAt`   متد `Touch` در Base Entity
  `DeletedAt`    متد `MarkAsRemoved` در Base Entity

## قانون ۶ --- تشخیص تغییرات با HasChanges

هر Domain Model باید متد `internal HasChanges(Entity entity)` داشته
باشد.

-   این متد Propertyهای قابل ویرایش را مقایسه می‌کند.
-   اگر هیچ تغییری وجود نداشته باشد، `Update` باید بدون تغییر وضعیت و
    بدون فراخوانی `Touch` خاتمه پیدا کند.

## قانون ۷ --- Full Update به‌عنوان رفتار فعلی

رفتار فعلی `Update` از نوع Full Update است؛ ورودی باید تمام Propertyهای
قابل ویرایش را در بر بگیرد.

## قانون ۸ --- آمادگی برای Partial Update

طراحی Property Methods باید به‌گونه‌ای باشد که در آینده بتوان از آن‌ها برای
Partial Update نیز استفاده کرد.

Validation و Assignment هر Property باید مستقل از سناریوی Create یا
Update باقی بماند. در طراحی Partial Update باید تفاوت «عدم ارسال
Property» و «ارسال مقدار null» به‌صورت صریح قابل تشخیص باشد.

## قانون ۹ --- حذف فقط به‌صورت Soft Delete

عملیات `Delete()` در Domain Model فقط Soft Delete انجام می‌دهد. منطق اصلی
تغییر وضعیت حذف در Base Entity و از طریق `MarkAsRemoved` مدیریت می‌شود.

## قانون ۱۰ --- تفکیک Property Validation و Domain Invariant

-   Validation ذاتی هر Property در متد اختصاصی همان Property انجام
    می‌شود.
-   قواعدی که به چند Property، وضعیت قبلی یا روابط Aggregate وابسته‌اند،
    در سطح Domain Model یا Aggregate Root اعمال می‌شوند.

## قانون ۱۱ --- ممنوعیت تغییر مستقیم از Application Handler

Application Handler مجاز به تغییر مستقیم Propertyهای Domain Model نیست.
تمام تغییرات باید از طریق API تعریف‌شده در Domain Model انجام شوند.

## قانون ۱۲ --- ساخت مدل در Handler برای Create و Update

Handler در سناریوهای Create و Update، Instance ورودی را از طریق Factory
مربوط به Domain Model می‌سازد.

## قانون ۱۳ --- دریافت Entity اصلی به‌صورت Tracking در Update

در Update، Handler ابتدا Entity اصلی را از Repository با EF Core
Tracking دریافت می‌کند؛ سپس Instance جدید را می‌سازد و اطلاعات آن را با
فراخوانی `Update` روی Instance اصلی اعمال می‌کند.

## قانون ۱۴ --- عدم ارسال Instance جدید به Repository برای Update

Handler نباید Instance جدید ساخته‌شده را مستقیماً برای Update به
Repository بدهد. تغییرات باید روی Instance اصلی که توسط EF Core Tracking
شده است اعمال شوند.

## قانون ۱۵ --- Commit در Unit of Work

Unit of Work در انتهای Use Case مسئول ذخیره تغییرات و Commit است.
Repository نباید مستقلاً `SaveChanges` یا Commit انجام دهد.

## قانون ۱۶ --- قرارداد مشترک Repository

قرارداد مشترک Repository حداقل باید عملیات `Add` و `Update` را پوشش دهد.

## قانون ۱۷ --- تفاوت Repositoryها در Fetch Strategy

تفاوت Repositoryهای مختلف باید عمدتاً در نحوه دریافت داده، Fetch Strategy
و کلیدهای جست‌وجو باشد، نه در منطق Persistence مشترک.

## قانون ۱۸ --- عدم مسئولیت Repository در Business Validation

Repository مسئول Business Validation نیست. قواعد کسب‌وکار و اعتبارسنجی
دامنه باید در Domain Model و Aggregate اعمال شوند.

### نمونه یکپارچه Domain Model

نمونه زیر نحوه ترکیب Factory، Property Methods، `HasChanges` و Soft
Delete را نشان می‌دهد:

``` csharp
public sealed class Account : AggregateRoot<ulong>
{
    private Account() { }

    public string Code { get; private set; }
    public string Type { get; private set; }
    public bool IsSystem { get; private set; }

    public static Account Create(string code, string type, bool isSystem)
    {
        return new Account()
            .SetCode(code)
            .SetType(type)
            .SetIsSystem(isSystem);
    }

    public void Update(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (!HasChanges(account))
            return;

        SetCode(account.Code);
        SetType(account.Type);
        SetIsSystem(account.IsSystem);

        Touch();
    }

    public void Delete() => MarkAsRemoved();

    internal Account SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Account code is required.", nameof(code));

        Code = code;
        return this;
    }

    internal Account SetType(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Account type is required.", nameof(type));

        Type = type;
        return this;
    }

    internal Account SetIsSystem(bool isSystem)
    {
        IsSystem = isSystem;
        return this;
    }

    internal bool HasChanges(Account account)
    {
        return Code != account.Code
            || Type != account.Type
            || IsSystem != account.IsSystem;
    }
}
```

------------------------------------------------------------------------

# بخش دوم: ValueObject

## قانون ۱۹ --- ارث‌بری از ValueObject Base Class

تمام ValueObjectها باید از کلاس پایه Abstract با نام `ValueObject`
ارث‌بری کنند.

## قانون ۲۰ --- Immutable بودن ValueObject

ValueObjectها Immutable هستند:

-   Propertyها Setter عمومی یا خصوصی برای تغییر پس از ساخت ندارند.
-   تغییر مقدار یک ValueObject با ساخت Instance جدید و جایگزینی آن در
    Entity انجام می‌شود.
-   برابری ValueObjectها بر اساس مقادیر اجزای آن‌ها (Value Equality) است،
    نه Reference.

## قانون ۲۱ --- Validation در Factory خود ValueObject

Validation ذاتی و مستقل ValueObject باید داخل Factory همان ValueObject
انجام شود.

قواعدی که به چند ValueObject یا وضعیت Aggregate وابسته‌اند، در سطح Domain
Model یا Aggregate Root باقی می‌مانند.

## قانون ۲۲ --- تغییر ValueObject با Replace

برای تغییر یک ValueObject در Entity باید Instance جدید ساخته و جایگزین
Instance قبلی شود.

``` csharp
public Money Balance { get; private set; }

internal Account SetBalance(Money balance)
{
    ArgumentNullException.ThrowIfNull(balance);
    Balance = balance;
    return this;
}
```

### نمونه ValueObject

``` csharp
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money() { }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));

        return new Money(amount, currency.Trim().ToUpperInvariant());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
```

> پیاده‌سازی نهایی `ValueObject` باید Equality و HashCode صحیح، Null
> Safety و رفتار اجزای مرکب یا Collectionها را پوشش دهد. سازگاری
> Constructor و Propertyها با EF Core نیز باید در Mapping بررسی شود.

------------------------------------------------------------------------

# بخش سوم: Navigation Properties و Aggregate Boundaries

## قانون ۲۳ --- مالکیت Entityهای داخلی

Aggregate Root مالک Entityهای داخلی Aggregate خود است و مسئول کنترل چرخه
عمر آن‌هاست.

## قانون ۲۴ --- تغییر Entity داخلی فقط از طریق Aggregate Root

تمام تغییرات Entityهای داخلی باید از طریق API مربوط به Aggregate Root
انجام شوند. Application Layer نباید Entity داخلی را مستقل از Root تغییر
دهد.

## قانون ۲۵ --- ارتباط Aggregateها فقط با Foreign Key

ارتباط بین دو Aggregate Root باید از طریق Foreign Key برقرار شود.
Navigation Property مستقیم بین Aggregate Rootها تعریف نمی‌شود.

``` csharp
public ulong UserId { get; private set; }
```

به‌جای Navigation مستقیم مانند:

``` csharp
public User User { get; private set; }
```

## قانون ۲۶ --- Collection Navigation با Interface فقط‌خواندنی

Collection Navigation باید به‌صورت فقط‌خواندنی در معرض مصرف‌کننده قرار
بگیرد و Backing Field اختصاصی داشته باشد. الگوی نهایی مدیریت Collection
در قانون‌های ۲۹ و بعد از آن با `DomainCollection<T>` مشخص شده است.

## قانون ۲۷ --- عدم وجود Public Setter برای Navigation

Navigation Propertyها نباید Public Setter داشته باشند. در صورت نیاز EF
Core می‌تواند از Private Setter یا Field Access استفاده کند.

## قانون ۲۸ --- Repository فقط برای Aggregate Root

Repository مستقل برای Entityهای داخلی Aggregate تعریف نمی‌شود. عملیات
دریافت و Persistence آن‌ها از طریق Aggregate Root انجام می‌شود.

------------------------------------------------------------------------

# بخش چهارم: Collection Properties

## قانون ۲۹ --- استفاده اجباری از DomainCollection

تمام Collectionهای متعلق به Domain Model و Aggregate Root باید با کلاس
`DomainCollection<T>` مدیریت شوند.

استفاده مستقیم از `List<T>`، `HashSet<T>` یا Collectionهای دیگر به‌عنوان
Backing Field، بدون استثنای معماری تأییدشده، مجاز نیست.

پیاده‌سازی استاندارد مورد استفاده:

``` csharp
public sealed class DomainCollection<T> : IReadOnlyList<T>, ICollection<T>
{
    private readonly List<T> _items = [];

    public T this[int index] => _items[index];

    public int Count => _items.Count;

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Adds an item.
    /// </summary>
    public void Add(T item) => _items.Add(item);

    /// <summary>
    /// Removes an item.
    /// </summary>
    public bool Remove(T item) => _items.Remove(item);

    /// <summary>
    /// Clears all items.
    /// </summary>
    public void Clear() => _items.Clear();

    public bool Contains(T item) => _items.Contains(item);

    public void CopyTo(T[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

    public bool IsReadOnly => false;

    bool ICollection<T>.Remove(T item) => Remove(item);
}
```

## قانون ۳۰ --- الگوی تعریف Collection در Aggregate Root

تمام Collectionها باید با Backing Field از نوع `DomainCollection<T>` و
Property عمومی از نوع `IReadOnlyList<T>` تعریف شوند.

``` csharp
private readonly DomainCollection<AssetValuation> _valuations;

public IReadOnlyList<AssetValuation> Valuations => _valuations;
```

قواعد:

-   Backing Field از نوع `DomainCollection<T>` است.
-   دسترسی عمومی فقط از طریق `IReadOnlyList<T>` انجام می‌شود.
-   Collection دارای Public Setter نیست.
-   خود `DomainCollection<T>` نباید به‌صورت Public Property منتشر شود؛
    زیرا متدهای تغییردهنده آن Public هستند.

## قانون ۳۱ --- تغییر Collection فقط از طریق Aggregate Root

عملیات افزودن، حذف و پاک‌سازی اعضای Collection باید از طریق API مربوط به
Aggregate Root انجام شود.

Application Layer نباید مستقیماً متدهای تغییردهنده `DomainCollection<T>`
را فراخوانی کند.

## قانون ۳۲ --- استفاده یکسان برای Entity و ValueObject Collectionها

استاندارد `DomainCollection<T>` هم برای Collectionهای Entityهای داخلی و
هم برای Collectionهای ValueObject اجباری است.

``` csharp
private readonly DomainCollection<Money> _balances;

public IReadOnlyList<Money> Balances => _balances;
```

ValueObjectهای داخل Collection همچنان Immutable هستند و تغییر آن‌ها با
جایگزینی Instance انجام می‌شود.

## قانون ۳۳ --- جداسازی Collection از Business Rule و Lifecycle

`DomainCollection<T>` مسئول نگهداری اعضا و عملیات پایه Collection است؛
این کلاس نباید مسئول Business Rule یا Lifecycle اعضا باشد.

تصمیم درباره مواردی مانند Duplicate، اعتبار افزودن، Soft Delete یا حذف
فیزیکی باید در Aggregate Root و مطابق قواعد دامنه گرفته شود.

## قانون ۳۴ --- Cascade Soft Delete در Aggregate

هرگاه یک Aggregate Root به حالت Soft Delete منتقل شود:

1.  تمام Entityهای داخلی متعلق به آن Aggregate نیز باید Soft Delete
    شوند.
2.  تمام Aggregate Rootهای زیرمجموعه که تحت مالکیت آن Aggregate قرار
    دارند نیز باید Soft Delete شوند.
3.  این عملیات باید به‌صورت بازگشتی انجام شود؛ یعنی Entityها و
    Aggregateهای زیرمجموعه آن‌ها نیز حذف شوند.
4.  حذف باید از طریق منطق Domain انجام شود، نه با حذف مستقیم رکوردها در
    Repository یا Database.
5.  وضعیت حذف اعضای تحت مالکیت باید با وضعیت حذف Aggregate والد سازگار
    باشد.

نمونه ساختاری:

``` text
Portfolio (Aggregate Root)
├── PortfolioAsset (Entity)
├── PortfolioValuation (Entity)
└── PortfolioAccount (Child Aggregate Root)
    ├── AccountTransaction (Entity)
    └── AccountPosition (Entity)
```

با اجرای `portfolio.Delete()`، تمام موارد فوق باید Soft Delete شوند.

> در این استاندارد، Aggregate Root زیرمجموعه به‌عنوان یک استثنای صریح از
> استقلال معمول Aggregateها در نظر گرفته شده است: مالکیت و وابستگی چرخه
> عمر آن به والد باعث Cascade Soft Delete می‌شود.

------------------------------------------------------------------------

# بخش پنجم: Domain Events

## قانون ۳۵ --- قرارداد مشترک Domain Event

تمام Domain Eventها باید قرارداد `IDomainEvent` را پیاده‌سازی کنند.

قرارداد مصوب:

``` csharp
public interface IDomainEvent
{
    /// <summary>
    /// Unique identifier of this event instance.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// UTC time when the event occurred.
    /// </summary>
    DateTimeOffset OccurredOnUtc { get; }

    /// <summary>
    /// Payload schema version for consumers.
    /// </summary>
    uint SchemaVersion { get; }
}
```

معانی Properties:

-   `EventId`: شناسه یکتای هر نمونه رویداد.
-   `OccurredOnUtc`: زمان وقوع رویداد بر اساس UTC.
-   `SchemaVersion`: نسخه Schema مربوط به Payload برای مصرف‌کنندگان.

## قانون ۳۶ --- پیاده‌سازی Domain Event با Interface و Record

تمام Domain Eventها باید:

-   `sealed record` باشند.
-   قرارداد `IDomainEvent` را پیاده‌سازی کنند.
-   Immutable باشند.
-   اطلاعات لازم برای توصیف اتفاق رخ‌داده را نگهداری کنند.

نمونه پیشنهادی:

``` csharp
public sealed record AccountCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();

    public DateTimeOffset OccurredOnUtc { get; } = DateTimeOffset.UtcNow;

    public uint SchemaVersion { get; } = 1;

    public ulong AccountId { get; }

    public string Code { get; }

    public AccountCreatedEvent(ulong accountId, string code)
    {
        AccountId = accountId;
        Code = code;
    }
}
```

Propertyهای رویداد با Getter-only تعریف می‌شوند تا پس از ساخت امکان تغییر
آن‌ها وجود نداشته باشد. نسخه Schema باید هنگام تغییر سازگارنبودنی ساختار
Payload به‌صورت آگاهانه افزایش یابد.

## قانون ۳۷ --- مالکیت و نگهداری Domain Event فقط در Aggregate Root

1.  فقط Aggregate Root مجاز به نگهداری Domain Event است.
2.  Entityهای داخلی Collection مستقلی برای Domain Event ندارند.
3.  رویدادهای ناشی از عملیات Entityهای داخلی باید توسط Aggregate Root
    ثبت شوند.
4.  ثبت رویداد از طریق متدی مانند `AddDomainEvent` در Base Aggregate
    Root انجام می‌شود.
5.  Application Layer مسئول جمع‌آوری رویدادهای Aggregate Rootها و پردازش
    آن‌ها است.

نمونه:

``` csharp
public abstract class AggregateRoot<TKey> : Entity<TKey>
{
    private readonly DomainCollection<IDomainEvent> _domainEvents = [];

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
```

## قانون ۳۸ --- استفاده از Transactional Outbox

برای انتشار قابل‌اعتماد پیام‌ها از Transactional Outbox Pattern استفاده
می‌شود.

1.  تغییرات Aggregate Root و ثبت پیام‌های Outbox باید در یک تراکنش
    دیتابیس انجام شوند.
2.  تغییرات اصلی و Outbox Messageها باید با یک Commit ذخیره شوند.
3.  انتشار پیام به Message Broker نباید مستقیماً وابسته به اجرای Handler
    درخواست باشد.
4.  یک Background Worker مسئول خواندن و انتشار پیام‌های Outbox است.
5.  پیام‌های Outbox باید وضعیت پردازش داشته باشند.
6.  مصرف‌کنندگان باید در برابر دریافت پیام تکراری مقاوم باشند.
7.  خطاهای انتشار باید با Retry Policy و مدیریت پیام‌های ناموفق کنترل
    شوند.

### تفکیک Domain Event و Integration Event

-   **Domain Event:** بیانگر اتفاقی است که در مدل دامنه رخ داده است.
-   **Integration Event:** پیامی است که برای اطلاع‌رسانی به سرویس‌ها یا
    سیستم‌های مستقل منتشر می‌شود.

Domain Event مستقیماً به Message Broker ارسال نمی‌شود. در صورت نیاز، به
Integration Event تبدیل می‌شود و پیام خروجی در Outbox قرار می‌گیرد.

جریان مفهومی:

``` text
Application Handler
    -> Aggregate Root
    -> Domain Events
    -> Unit of Work
    -> Database Transaction
        -> Save Aggregate Changes
        -> Save Outbox Messages
    -> Commit
    -> Outbox Background Worker
    -> Message Broker
    -> Consumers
```

## قانون ۳۹ --- پاک‌سازی Domain Events پس از ثبت موفق Outbox

1.  Domain Events پس از تبدیل به پیام‌های موردنیاز Outbox و ثبت موفق آن‌ها
    در دیتابیس پاک می‌شوند.
2.  ذخیره تغییرات Aggregate و Outbox Messages باید در یک تراکنش واحد
    انجام شود.
3.  پاک‌سازی Collection رویدادها فقط پس از Commit موفق انجام می‌شود.
4.  در صورت شکست تراکنش، تغییرات Aggregate و Outbox نباید Commit شوند.
5.  انتشار پیام به Broker مستقل از چرخه عمر Domain Events و بر عهده
    Outbox Worker است.

------------------------------------------------------------------------

# بخش ششم: Transaction Management

## فرض‌های این بخش

-   هر سرویس یک دیتابیس اختصاصی دارد.
-   هر سرویس مالک تراکنش‌های دیتابیس خودش است.
-   تراکنش توزیع‌شده بین چند سرویس یا دیتابیس در این استاندارد وجود
    ندارد.

## قانون ۴۰ --- مرز تراکنش برای هر Command Handler

هر Command Handler یک Use Case مستقل است و اجرای آن باید در محدوده یک
تراکنش دیتابیس انجام شود.

-   شروع تراکنش به‌صورت خودکار انجام می‌شود.
-   تمام Repositoryهای استفاده‌شده در Handler باید از همان تراکنش و Unit
    of Work استفاده کنند.
-   Repository مجاز به ایجاد یا Commit تراکنش مستقل نیست.
-   در صورت موفقیت Handler و عملیات Persistence، تراکنش Commit می‌شود.
-   در صورت بروز Exception پیش از Commit، تراکنش Rollback می‌شود.

## قانون ۴۱ --- مدیریت تراکنش با MediatR Pipeline Behavior

مدیریت تراکنش باید از طریق `IPipelineBehavior<TRequest, TResponse>`
انجام شود.

-   Handler مسئول شروع، Commit یا Rollback تراکنش نیست.
-   Transaction Behavior چرخه عمر تراکنش را مدیریت می‌کند.
-   Handler فقط منطق Application و فراخوانی Repositoryها را انجام می‌دهد.
-   ذخیره تغییرات و Outbox باید با Commit نهایی هماهنگ باشند.

## قانون ۴۲ --- عدم استفاده پیش‌فرض از تراکنش صریح برای Query Handler

Query Handlerها به‌صورت پیش‌فرض بدون تراکنش صریح اجرا می‌شوند.

در صورت نیاز خاص به Consistent Snapshot یا Read-Only Transaction می‌توان
برای Query مشخصی استثنا تعریف کرد؛ اما این رفتار پیش‌فرض نیست.

## قانون ۴۳ --- مدیریت متمرکز Unit of Work

Unit of Work مسئول هماهنگی Persistence و Commit نهایی است.

-   Repositoryها `SaveChangesAsync` اجرا نمی‌کنند.
-   تمام تغییرات یک Use Case در یک Commit نهایی ذخیره می‌شوند.
-   Outbox Messageها در همان تراکنش ذخیره می‌شوند.
-   Commit مستقل از Repository مجاز نیست.

## قانون ۴۴ --- ممنوعیت Nested Transaction

در یک Use Case نباید تراکنش مستقل و تو در تو برای عملیات مرتبط ایجاد
شود.

تمام عملیات دیتابیسی باید از تراکنش جاری استفاده کنند. اگر چند سرویس
Application در یک جریان فراخوانی می‌شوند، نباید هرکدام بدون مرزبندی مستقل
تراکنش جداگانه ایجاد کنند.

### ترتیب اجرای پیشنهادی

``` text
MediatR Command
    -> Transaction Behavior
    -> Begin Transaction
    -> Command Handler
    -> Domain Changes
    -> Collect Domain Events
    -> Create Outbox Messages
    -> SaveChangesAsync
    -> Commit Transaction
    -> Clear Domain Events
```

در صورت شکست هر مرحله پیش از Commit، تراکنش Rollback می‌شود. پاک‌سازی
Domain Events فقط پس از Commit موفق انجام می‌شود.

------------------------------------------------------------------------

# بخش هفتم: Concurrency Control

## قانون ۴۵ --- استفاده از Optimistic Concurrency

استراتژی پیش‌فرض کنترل هم‌زمانی، Optimistic Concurrency است.

تمام Entityهایی که امکان تغییر هم‌زمان آن‌ها وجود دارد باید از مکانیزم
کنترل نسخه پشتیبانی کنند.

1.  هر رکورد مشمول کنترل هم‌زمانی باید Concurrency Token داشته باشد.
2.  مقدار نسخه هنگام Update بررسی شود.
3.  اگر رکورد از زمان خواندن تا زمان Update توسط درخواست دیگری تغییر
    کرده باشد، عملیات ناموفق شود.
4.  از Lost Update جلوگیری شود.
5.  خطای هم‌زمانی از سایر خطاهای Persistence تفکیک شود.

## قانون ۴۶ --- استفاده از Version Number

Concurrency Token استاندارد، Property عددی `Version` است.

``` csharp
public ulong Version { get; private set; }
```

قواعد:

1.  مقدار اولیه Version برابر `1` است.
2.  با هر Update موفق، مقدار Version یک واحد افزایش پیدا می‌کند.
3.  مقدار Version توسط مکانیزم Persistence مدیریت می‌شود، نه Application
    Handler.
4.  هنگام Update، مقدار Version خوانده‌شده باید با مقدار فعلی دیتابیس
    مطابقت داشته باشد.
5.  در صورت عدم تطابق، عملیات باید با خطای Concurrency Conflict مواجه
    شود.

نمونه پیکربندی EF Core:

``` csharp
builder.Property(x => x.Version)
       .HasColumnName("version")
       .HasColumnType("BIGINT UNSIGNED")
       .IsRequired()
       .IsConcurrencyToken();
```

> `IsConcurrencyToken()` به‌تنهایی Version را افزایش نمی‌دهد. افزایش نسخه
> باید در مکانیزم Persistence پیاده‌سازی شود. دستور Update باید شرط
> Version قبلی را در `WHERE` لحاظ کند و Version جدید را به‌صورت اتمیک ثبت
> کند تا دو درخواست با نسخه یکسان هم‌زمان موفق نشوند.

## قانون ۴۷ --- Reject در زمان Concurrency Conflict و عدم Retry خودکار

در صورت تشخیص تغییر هم‌زمان Entity:

1.  عملیات جاری باید رد شود.
2.  Retry خودکار انجام نمی‌شود.
3.  تراکنش جاری باید Rollback شود.
4.  خطای Concurrency باید به‌صورت مشخص گزارش شود.
5.  Application Layer مسئول تبدیل خطای Persistence به خطای قابل‌فهم برای
    مصرف‌کننده است.
6.  تلاش مجدد، در صورت نیاز، بر عهده Client یا فراخواننده Use Case خواهد
    بود.

در EF Core، خطای معمول این وضعیت `DbUpdateConcurrencyException` است و
باید در مرز مناسب به خطای Concurrency دامنه Application تبدیل شود.

------------------------------------------------------------------------

# چک‌لیست نهایی قوانین

  --------------------------------------------------------------------------
                         شماره موضوع                 استاندارد
  ---------------------------- --------------------- -----------------------
                             ۱ API عمومی Domain      Create، Update، Delete؛
                               Model                 با استثنای کنترل‌شده
                                                     برای عملیات تخصصی دامنه

                             ۲ Setterها              عدم وجود Public Setter

                             ۳ Property Methods      متد داخلی Set برای هر
                                                     Property قابل تغییر

                             ۴ استفاده مجدد از       اشتراک Property Methods
                               Validation            بین Create و Update

                             ۵ System Properties     مدیریت توسط
                                                     Database/Base Entity

                             ۶ تشخیص تغییرات         `HasChanges`

                             ۷ Update                Full Update

                             ۸ توسعه‌پذیری            آمادگی برای Partial
                                                     Update

                             ۹ Delete                Soft Delete

                            ۱۰ Validation            تفکیک Property
                                                     Validation و Domain
                                                     Invariant

                            ۱۱ Application Handler   عدم تغییر مستقیم
                                                     Property

                            ۱۲ ساخت مدل              استفاده از Factory در
                                                     Handler

                            ۱۳ Update Tracking       دریافت Entity اصلی با
                                                     Tracking

                            ۱۴ Persistence Update    تغییر Instance اصلی، نه
                                                     جایگزینی آن

                            ۱۵ Unit of Work          Commit در انتهای Use
                                                     Case

                            ۱۶ Repository Contract   حداقل Add و Update

                            ۱۷ Repository Strategy   تفاوت در Fetch Strategy
                                                     و کلید جست‌وجو

                            ۱۸ Business Validation   خارج از مسئولیت
                                                     Repository

                            ۱۹ ValueObject           Abstract Base Class

                            ۲۰ ValueObject           Immutable

                            ۲۱ ValueObject           Validation در Factory

                            ۲۲ ValueObject           تغییر با Replace

                            ۲۳ Aggregate             مالکیت Entityهای داخلی
                                                     توسط Root

                            ۲۴ Aggregate             تغییر Entity داخلی از
                                                     طریق Root

                            ۲۵ ارتباط Aggregateها    فقط Foreign Key

                            ۲۶ Navigation Collection فقط‌خواندنی

                            ۲۷ Navigation Setter     بدون Public Setter

                            ۲۸ Repository            فقط برای Aggregate Root

                            ۲۹ Collection            استفاده اجباری از
                                                     `DomainCollection<T>`

                            ۳۰ Collection Exposure   Backing Field از نوع
                                                     DomainCollection و
                                                     Property از نوع
                                                     IReadOnlyList

                            ۳۱ Collection Mutation   تغییر فقط از طریق
                                                     Aggregate Root

                            ۳۲ Collection Type       یکسان برای Entity و
                                                     ValueObject

                            ۳۳ Collection            عدم مدیریت Business
                               Responsibility        Rule و Lifecycle در
                                                     DomainCollection

                            ۳۴ Cascade Delete        Soft Delete بازگشتی
                                                     Entityها و Aggregateهای
                                                     زیرمجموعه

                            ۳۵ Domain Event Contract `IDomainEvent`

                            ۳۶ Domain Event          `sealed record` و
                               Implementation        Interface

                            ۳۷ Event Ownership       فقط Aggregate Root

                            ۳۸ Reliable Publishing   Transactional Outbox

                            ۳۹ Event Cleanup         پس از ثبت Outbox و
                                                     Commit موفق

                            ۴۰ Transaction Boundary  هر Command Handler یک
                                                     تراکنش

                            ۴۱ Transaction Pipeline  MediatR Pipeline
                                                     Behavior

                            ۴۲ Query Transaction     بدون تراکنش صریح به‌صورت
                                                     پیش‌فرض

                            ۴۳ Unit of Work          مدیریت متمرکز Commit

                            ۴۴ Nested Transaction    ممنوع

                            ۴۵ Concurrency Strategy  Optimistic Concurrency

                            ۴۶ Concurrency Token     Version Number

                            ۴۷ Conflict Handling     Reject بدون Retry
                                                     خودکار
  --------------------------------------------------------------------------

------------------------------------------------------------------------

## مواردی که در زمان پیاده‌سازی باید دقیق‌تر طراحی شوند

این موارد با تصمیم‌های معماری فعلی تعارض ندارند، اما جزئیات پیاده‌سازی
آن‌ها هنوز در این سند نهایی نشده است:

1.  سیاست Duplicate برای هر Collection و نحوه تشخیص کلید طبیعی اعضا.
2.  جزئیات Add/Remove و Lifecycle هر نوع Entity داخلی.
3.  استراتژی Diff-Based Update برای Collectionها و نحوه تطبیق اعضای
    موجود و جدید.
4.  Mapping دقیق `DomainCollection<T>` و Backing Fieldها در EF Core.
5.  نحوه تولید و تبدیل Domain Event به Integration Event و ساخت Outbox
    Message.
6.  نحوه پیاده‌سازی اتمیک افزایش `Version` در Provider دیتابیس مورد
    استفاده.
7.  نحوه برخورد با خطاهای Commit با نتیجه نامشخص و هماهنگی آن با پاک‌سازی
    Domain Events.
