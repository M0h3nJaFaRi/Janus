namespace Janus.Application.Contracts.Ingestion.Automation.Enums;

public enum RecurringSuggestionStatusApi : byte { Pending = 0, Dismissed = 1 }

public enum ReconciliationSessionStatusApi : byte { Open = 0, Closed = 1 }

public enum AnomalyFlagKindApi : byte { CategoryAmount = 0, DuplicateTransaction = 1 }

public enum AnomalyFlagStatusApi : byte { Open = 0, Dismissed = 1 }