using Janus.Application.Contracts.Obligations;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Application.Obligations;

internal static class ObligationApiMapping
{
    public static ObligationDirection ToDomain(this ObligationDirectionApi direction) => (ObligationDirection)direction;

    public static ObligationDirectionApi ToApi(this ObligationDirection direction) => (ObligationDirectionApi)direction;

    public static InstallmentStatusApi ToApi(this InstallmentStatus status) => (InstallmentStatusApi)status;

    public static IssuedChequeStatusApi ToApi(this IssuedChequeStatus status) => (IssuedChequeStatusApi)status;

    public static ReceivedChequeStatusApi ToApi(this ReceivedChequeStatus status) => (ReceivedChequeStatusApi)status;

    public static PayablePromissoryNoteStatusApi ToApi(this PayablePromissoryNoteStatus status) => (PayablePromissoryNoteStatusApi)status;

    public static ReceivablePromissoryNoteStatusApi ToApi(this ReceivablePromissoryNoteStatus status) => (ReceivablePromissoryNoteStatusApi)status;

    public static BankGuaranteeStatusApi ToApi(this BankGuaranteeStatus status) => (BankGuaranteeStatusApi)status;

    public static ChequeLeafStatusApi ToApi(this ChequeLeafStatus status) => (ChequeLeafStatusApi)status;

    public static UtilityBillStatusApi ToApi(this UtilityBillStatus status) => (UtilityBillStatusApi)status;

    public static SubscriptionStatusApi ToApi(this SubscriptionStatus status) => (SubscriptionStatusApi)status;

    public static InsurancePolicyStatusApi ToApi(this InsurancePolicyStatus status) => (InsurancePolicyStatusApi)status;
}