using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[JsonConverter(typeof(NotificationType.NotificationTypeSerializer))]
[Serializable]
public readonly record struct NotificationType : IStringEnum
{
    public static readonly NotificationType EarnedRewardApproved = new(Values.EarnedRewardApproved);

    public static readonly NotificationType EarnedRewardSettled = new(Values.EarnedRewardSettled);

    public static readonly NotificationType EarnedRewardRejected = new(Values.EarnedRewardRejected);

    public static readonly NotificationType AuditUpdate = new(Values.AuditUpdate);

    public static readonly NotificationType FileProcessingResult = new(Values.FileProcessingResult);

    public static readonly NotificationType PushNotificationPlacementFile = new(
        Values.PushNotificationPlacementFile
    );

    public static readonly NotificationType EmailNotificationPlacementFile = new(
        Values.EmailNotificationPlacementFile
    );

    public static readonly NotificationType PayoutReconciliationFile = new(
        Values.PayoutReconciliationFile
    );

    public static readonly NotificationType AttributionEventsFile = new(
        Values.AttributionEventsFile
    );

    public static readonly NotificationType UserTransferUpdate = new(Values.UserTransferUpdate);

    public NotificationType(string value)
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
    public static NotificationType FromCustom(string value)
    {
        return new NotificationType(value);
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

    public static bool operator ==(NotificationType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(NotificationType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(NotificationType value) => value.Value;

    public static explicit operator NotificationType(string value) => new(value);

    internal class NotificationTypeSerializer : JsonConverter<NotificationType>
    {
        public override NotificationType Read(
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
            return new NotificationType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            NotificationType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override NotificationType ReadAsPropertyName(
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
            return new NotificationType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            NotificationType value,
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
        public const string EarnedRewardApproved = "earnedRewardApproved";

        public const string EarnedRewardSettled = "earnedRewardSettled";

        public const string EarnedRewardRejected = "earnedRewardRejected";

        public const string AuditUpdate = "auditUpdate";

        public const string FileProcessingResult = "fileProcessingResult";

        public const string PushNotificationPlacementFile = "pushNotificationPlacementFile";

        public const string EmailNotificationPlacementFile = "emailNotificationPlacementFile";

        public const string PayoutReconciliationFile = "payoutReconciliationFile";

        public const string AttributionEventsFile = "attributionEventsFile";

        public const string UserTransferUpdate = "userTransferUpdate";
    }
}
