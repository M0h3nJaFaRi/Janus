using Janus.Application.Contracts.Platform;

namespace Janus.Application.Platform;

/// <summary>
/// Static contextual financial education content (PLT-08).
/// </summary>
internal static class FinancialEducationCatalog
{
    public static FinancialEducationContentDto Resolve(string context, string locale)
    {
        var normalizedContext = context.Trim().ToLowerInvariant();
        var normalizedLocale = NormalizeLocale(locale);

        return normalizedContext switch
        {
            "budgeting" => Build(
                "budgeting",
                normalizedLocale,
                faTitle: "بودجه‌بندی شخصی",
                enTitle: "Personal budgeting",
                faSummary: "بودجه ابزاری است برای تخصیص عمدی درآمد به نیازها، پس‌انداز و لذت — نه فقط ثبت هزینه‌ها.",
                enSummary: "A budget allocates income intentionally to needs, savings, and wants — not only expense tracking.",
                faSections:
                [
                    ("پوشش اضطراری", "حداقل ۳–۶ ماه هزینه ثابت را در حساب نقد با دسترسی آسان نگه دارید."),
                    ("دوره بودجه", "در ژانوس دوره‌ها معمولاً شمسی‌اند؛ قبل از شروع دوره تخصیص‌ها را ثبت کنید."),
                ],
                enSections:
                [
                    ("Emergency buffer", "Keep 3–6 months of fixed expenses in liquid cash."),
                    ("Budget periods", "Janus defaults to Jalali periods — set allocations before the period starts."),
                ],
                related: ["envelopes", "cash-flow", "custom-reports"]),

            "custom-fields" => Build(
                "custom-fields",
                normalizedLocale,
                faTitle: "فیلدهای سفارشی",
                enTitle: "Custom fields",
                faSummary: "فیلدهای سفارشی به شما اجازه می‌دهند اطلاعات تکمیلیِ ساخت‌یافته روی تراکنش‌ها نگه دارید.",
                enSummary: "Custom fields store structured extra data on transactions.",
                faSections:
                [
                    ("نوع داده", "متن، عدد، بله/خیر، تاریخ و انتخاب تکی پشتیبانی می‌شوند."),
                    ("گزارش‌گیری", "برای تحلیل، از گزارش‌ساز امن با ابعاد مجاز استفاده کنید."),
                ],
                enSections:
                [
                    ("Data types", "Text, number, boolean, date, and single-select are supported."),
                    ("Reporting", "Use the safe report builder with allow-listed dimensions."),
                ],
                related: ["custom-reports", "ledger-transactions"]),

            "custom-reports" => Build(
                "custom-reports",
                normalizedLocale,
                faTitle: "گزارش‌ساز امن",
                enTitle: "Safe report builder",
                faSummary: "گزارش‌ساز فقط ابعاد و سنجه‌های از پیش تأیید‌شده را می‌پذیرد — SQL خام ارسال نکنید.",
                enSummary: "The builder accepts only pre-approved dimensions and measures — never raw SQL.",
                faSections:
                [
                    ("محدودیت‌ها", "سقف ردیف و زمان اجرا برای محافظت از دفتر و سرور اعمال می‌شود."),
                    ("حریم خصوصی", "هر گزارش فقط داده همان دفتر را می‌بیند."),
                ],
                enSections:
                [
                    ("Limits", "Row caps and timeouts protect your ledger and the server."),
                    ("Privacy", "Each report sees only the active ledger's data."),
                ],
                related: ["budgeting", "custom-fields"]),

            "investing" => Build(
                "investing",
                normalizedLocale,
                faTitle: "سرمایه‌گذاری شخصی",
                enTitle: "Personal investing",
                faSummary: "نرخ بازده شخصی (XIRR) جریان نقدی شما را در طول زمان در نظر می‌گیرد.",
                enSummary: "Personal return (XIRR) accounts for the timing of your cash flows.",
                faSections:
                [
                    ("بنچمارک", "بازده را با تورم، طلا یا دلار مقایسه کنید — نه فقط درصد سالانه روی صفحه."),
                    ("تخصیص", "انحراف از تخصیص هدف سیگنال بازتعادل است، نه خطای اخلاقی."),
                ],
                enSections:
                [
                    ("Benchmarks", "Compare returns to inflation, gold, or USD — not a single headline percent."),
                    ("Allocation", "Drift from targets is a rebalance signal, not a moral failure."),
                ],
                related: ["retirement", "custom-reports"]),

            "retirement" => Build(
                "retirement",
                normalizedLocale,
                faTitle: "بازنشستگی و استقلال مالی",
                enTitle: "Retirement and FI",
                faSummary: "شبیه‌سازی مونت‌کارلو سناریوهای متعدد بازار را با بذر ثابت تکرار می‌کند.",
                enSummary: "Monte Carlo simulation replays market scenarios with a fixed seed.",
                faSections:
                [
                    ("فرضیات", "همیشه نرخ تورم، بازده مورد انتظار و برداشت ماهانه را بازبینی کنید."),
                ],
                enSections:
                [
                    ("Assumptions", "Always review inflation, expected return, and monthly withdrawal inputs."),
                ],
                related: ["investing"]),

            _ => Build(
                "getting-started",
                normalizedLocale,
                faTitle: "شروع با ژانوس",
                enTitle: "Getting started with Janus",
                faSummary: "ابتدا حساب‌ها و دسته‌بندی‌ها را بسازید، سپس تراکنش‌ها را ثبت کنید.",
                enSummary: "Create accounts and categories, then record transactions.",
                faSections:
                [
                    ("دفتر کل", "هر داده مالی به یک دفتر تعلق دارد؛ بین دفاتر جابه‌جا نمی‌شود."),
                ],
                enSections:
                [
                    ("Ledgers", "All financial data belongs to one ledger; nothing crosses ledgers."),
                ],
                related: ["budgeting", "custom-fields", "custom-reports"]),
        };
    }

    public static FinancialEducationContentDto ResolveForScreen(string screen, string locale)
    {
        var normalizedScreen = screen.Trim().ToLowerInvariant();
        return normalizedScreen switch
        {
            "allocation" => Resolve("investing", locale) with { Context = "ledger:allocation" },
            "custom-field-editor" => Resolve("custom-fields", locale) with { Context = "ledger:custom-field-editor" },
            "report-builder" => Resolve("custom-reports", locale) with { Context = "ledger:report-builder" },
            _ => Resolve("getting-started", locale) with { Context = $"ledger:{normalizedScreen}" },
        };
    }

    private static string NormalizeLocale(string locale)
    {
        var trimmed = locale.Trim();
        if (trimmed.StartsWith("fa", StringComparison.OrdinalIgnoreCase))
            return "fa";

        return "en";
    }

    private static FinancialEducationContentDto Build(
        string context,
        string locale,
        string faTitle,
        string enTitle,
        string faSummary,
        string enSummary,
        IReadOnlyList<(string Heading, string Body)> faSections,
        IReadOnlyList<(string Heading, string Body)> enSections,
        IReadOnlyList<string> related)
    {
        var isFa = locale == "fa";
        return new FinancialEducationContentDto(
            context,
            locale,
            isFa ? faTitle : enTitle,
            isFa ? faSummary : enSummary,
            (isFa ? faSections : enSections)
                .Select(s => new FinancialEducationSectionDto(s.Heading, s.Body))
                .ToList(),
            related);
    }
}