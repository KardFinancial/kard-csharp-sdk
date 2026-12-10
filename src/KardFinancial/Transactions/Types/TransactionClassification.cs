using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[JsonConverter(typeof(TransactionClassification.TransactionClassificationSerializer))]
[Serializable]
public readonly record struct TransactionClassification : IStringEnum
{
    public static readonly TransactionClassification Purchase = new(Values.Purchase);

    public static readonly TransactionClassification CashAdvance = new(Values.CashAdvance);

    public static readonly TransactionClassification BalanceTransfer = new(Values.BalanceTransfer);

    public static readonly TransactionClassification InstallmentLoan = new(Values.InstallmentLoan);

    public static readonly TransactionClassification Payment = new(Values.Payment);

    public static readonly TransactionClassification ReturnedPayment = new(Values.ReturnedPayment);

    public static readonly TransactionClassification CreditBalanceRefund = new(
        Values.CreditBalanceRefund
    );

    public static readonly TransactionClassification ProgramFee = new(Values.ProgramFee);

    public static readonly TransactionClassification LateFee = new(Values.LateFee);

    public static readonly TransactionClassification OverLimitFee = new(Values.OverLimitFee);

    public static readonly TransactionClassification ReturnedPaymentFee = new(
        Values.ReturnedPaymentFee
    );

    public static readonly TransactionClassification Interest = new(Values.Interest);

    public static readonly TransactionClassification Dispute = new(Values.Dispute);

    public static readonly TransactionClassification Promotion = new(Values.Promotion);

    public static readonly TransactionClassification Adjustment = new(Values.Adjustment);

    public TransactionClassification(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static TransactionClassification FromCustom(string value)
    {
        return new TransactionClassification(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(TransactionClassification value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(TransactionClassification value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(TransactionClassification value) => value.Value;

    public static explicit operator TransactionClassification(string value) => new(value);

    internal class TransactionClassificationSerializer : JsonConverter<TransactionClassification>
    {
        public override TransactionClassification Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new TransactionClassification(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TransactionClassification value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override TransactionClassification ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new TransactionClassification(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TransactionClassification value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Purchase = "PURCHASE";

        public const string CashAdvance = "CASH_ADVANCE";

        public const string BalanceTransfer = "BALANCE_TRANSFER";

        public const string InstallmentLoan = "INSTALLMENT_LOAN";

        public const string Payment = "PAYMENT";

        public const string ReturnedPayment = "RETURNED_PAYMENT";

        public const string CreditBalanceRefund = "CREDIT_BALANCE_REFUND";

        public const string ProgramFee = "PROGRAM_FEE";

        public const string LateFee = "LATE_FEE";

        public const string OverLimitFee = "OVER_LIMIT_FEE";

        public const string ReturnedPaymentFee = "RETURNED_PAYMENT_FEE";

        public const string Interest = "INTEREST";

        public const string Dispute = "DISPUTE";

        public const string Promotion = "PROMOTION";

        public const string Adjustment = "ADJUSTMENT";
    }
}
