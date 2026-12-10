// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[JsonConverter(typeof(NotificationDataUnion.JsonConverter))]
[Serializable]
public record NotificationDataUnion
{
    internal NotificationDataUnion(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.EarnedRewardApproved"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.EarnedRewardApproved value)
    {
        Type = "earnedRewardApproved";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.EarnedRewardSettled"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.EarnedRewardSettled value)
    {
        Type = "earnedRewardSettled";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.EarnedRewardRejected"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.EarnedRewardRejected value)
    {
        Type = "earnedRewardRejected";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.AuditUpdate"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.AuditUpdate value)
    {
        Type = "auditUpdate";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.FileProcessingResult"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.FileProcessingResult value)
    {
        Type = "fileProcessingResult";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.PushNotificationPlacementFile"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.PushNotificationPlacementFile value)
    {
        Type = "pushNotificationPlacementFile";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.EmailNotificationPlacementFile"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.EmailNotificationPlacementFile value)
    {
        Type = "emailNotificationPlacementFile";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.PayoutReconciliationFile"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.PayoutReconciliationFile value)
    {
        Type = "payoutReconciliationFile";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.AttributionEventsFile"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.AttributionEventsFile value)
    {
        Type = "attributionEventsFile";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of NotificationDataUnion with <see cref="NotificationDataUnion.UserTransferUpdate"/>.
    /// </summary>
    public NotificationDataUnion(NotificationDataUnion.UserTransferUpdate value)
    {
        Type = "userTransferUpdate";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Type"/> is "earnedRewardApproved"
    /// </summary>
    public bool IsEarnedRewardApproved => Type == "earnedRewardApproved";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "earnedRewardSettled"
    /// </summary>
    public bool IsEarnedRewardSettled => Type == "earnedRewardSettled";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "earnedRewardRejected"
    /// </summary>
    public bool IsEarnedRewardRejected => Type == "earnedRewardRejected";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "auditUpdate"
    /// </summary>
    public bool IsAuditUpdate => Type == "auditUpdate";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "fileProcessingResult"
    /// </summary>
    public bool IsFileProcessingResult => Type == "fileProcessingResult";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "pushNotificationPlacementFile"
    /// </summary>
    public bool IsPushNotificationPlacementFile => Type == "pushNotificationPlacementFile";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "emailNotificationPlacementFile"
    /// </summary>
    public bool IsEmailNotificationPlacementFile => Type == "emailNotificationPlacementFile";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "payoutReconciliationFile"
    /// </summary>
    public bool IsPayoutReconciliationFile => Type == "payoutReconciliationFile";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "attributionEventsFile"
    /// </summary>
    public bool IsAttributionEventsFile => Type == "attributionEventsFile";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "userTransferUpdate"
    /// </summary>
    public bool IsUserTransferUpdate => Type == "userTransferUpdate";

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.EarnedRewardApprovedData"/> if <see cref="Type"/> is 'earnedRewardApproved', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'earnedRewardApproved'.</exception>
    public KardFinancial.EarnedRewardApprovedData AsEarnedRewardApproved() =>
        IsEarnedRewardApproved
            ? (KardFinancial.EarnedRewardApprovedData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'earnedRewardApproved'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.EarnedRewardSettledData"/> if <see cref="Type"/> is 'earnedRewardSettled', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'earnedRewardSettled'.</exception>
    public KardFinancial.EarnedRewardSettledData AsEarnedRewardSettled() =>
        IsEarnedRewardSettled
            ? (KardFinancial.EarnedRewardSettledData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'earnedRewardSettled'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.EarnedRewardRejectedData"/> if <see cref="Type"/> is 'earnedRewardRejected', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'earnedRewardRejected'.</exception>
    public KardFinancial.EarnedRewardRejectedData AsEarnedRewardRejected() =>
        IsEarnedRewardRejected
            ? (KardFinancial.EarnedRewardRejectedData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'earnedRewardRejected'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.AuditUpdateData"/> if <see cref="Type"/> is 'auditUpdate', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'auditUpdate'.</exception>
    public KardFinancial.AuditUpdateData AsAuditUpdate() =>
        IsAuditUpdate
            ? (KardFinancial.AuditUpdateData)Value!
            : throw new global::System.Exception("NotificationDataUnion.Type is not 'auditUpdate'");

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.FileResultData"/> if <see cref="Type"/> is 'fileProcessingResult', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'fileProcessingResult'.</exception>
    public KardFinancial.FileResultData AsFileProcessingResult() =>
        IsFileProcessingResult
            ? (KardFinancial.FileResultData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'fileProcessingResult'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.PushNotificationPlacementFileData"/> if <see cref="Type"/> is 'pushNotificationPlacementFile', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'pushNotificationPlacementFile'.</exception>
    public KardFinancial.PushNotificationPlacementFileData AsPushNotificationPlacementFile() =>
        IsPushNotificationPlacementFile
            ? (KardFinancial.PushNotificationPlacementFileData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'pushNotificationPlacementFile'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.EmailNotificationPlacementFileData"/> if <see cref="Type"/> is 'emailNotificationPlacementFile', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'emailNotificationPlacementFile'.</exception>
    public KardFinancial.EmailNotificationPlacementFileData AsEmailNotificationPlacementFile() =>
        IsEmailNotificationPlacementFile
            ? (KardFinancial.EmailNotificationPlacementFileData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'emailNotificationPlacementFile'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.PayoutReconciliationFileData"/> if <see cref="Type"/> is 'payoutReconciliationFile', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'payoutReconciliationFile'.</exception>
    public KardFinancial.PayoutReconciliationFileData AsPayoutReconciliationFile() =>
        IsPayoutReconciliationFile
            ? (KardFinancial.PayoutReconciliationFileData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'payoutReconciliationFile'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.AttributionEventsFileData"/> if <see cref="Type"/> is 'attributionEventsFile', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'attributionEventsFile'.</exception>
    public KardFinancial.AttributionEventsFileData AsAttributionEventsFile() =>
        IsAttributionEventsFile
            ? (KardFinancial.AttributionEventsFileData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'attributionEventsFile'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.UserTransferUpdateData"/> if <see cref="Type"/> is 'userTransferUpdate', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'userTransferUpdate'.</exception>
    public KardFinancial.UserTransferUpdateData AsUserTransferUpdate() =>
        IsUserTransferUpdate
            ? (KardFinancial.UserTransferUpdateData)Value!
            : throw new global::System.Exception(
                "NotificationDataUnion.Type is not 'userTransferUpdate'"
            );

    public T Match<T>(
        Func<KardFinancial.EarnedRewardApprovedData, T> onEarnedRewardApproved,
        Func<KardFinancial.EarnedRewardSettledData, T> onEarnedRewardSettled,
        Func<KardFinancial.EarnedRewardRejectedData, T> onEarnedRewardRejected,
        Func<KardFinancial.AuditUpdateData, T> onAuditUpdate,
        Func<KardFinancial.FileResultData, T> onFileProcessingResult,
        Func<KardFinancial.PushNotificationPlacementFileData, T> onPushNotificationPlacementFile,
        Func<KardFinancial.EmailNotificationPlacementFileData, T> onEmailNotificationPlacementFile,
        Func<KardFinancial.PayoutReconciliationFileData, T> onPayoutReconciliationFile,
        Func<KardFinancial.AttributionEventsFileData, T> onAttributionEventsFile,
        Func<KardFinancial.UserTransferUpdateData, T> onUserTransferUpdate,
        Func<string, object?, T> onUnknown_
    )
    {
        return Type switch
        {
            "earnedRewardApproved" => onEarnedRewardApproved(AsEarnedRewardApproved()),
            "earnedRewardSettled" => onEarnedRewardSettled(AsEarnedRewardSettled()),
            "earnedRewardRejected" => onEarnedRewardRejected(AsEarnedRewardRejected()),
            "auditUpdate" => onAuditUpdate(AsAuditUpdate()),
            "fileProcessingResult" => onFileProcessingResult(AsFileProcessingResult()),
            "pushNotificationPlacementFile" => onPushNotificationPlacementFile(
                AsPushNotificationPlacementFile()
            ),
            "emailNotificationPlacementFile" => onEmailNotificationPlacementFile(
                AsEmailNotificationPlacementFile()
            ),
            "payoutReconciliationFile" => onPayoutReconciliationFile(AsPayoutReconciliationFile()),
            "attributionEventsFile" => onAttributionEventsFile(AsAttributionEventsFile()),
            "userTransferUpdate" => onUserTransferUpdate(AsUserTransferUpdate()),
            _ => onUnknown_(Type, Value),
        };
    }

    public void Visit(
        Action<KardFinancial.EarnedRewardApprovedData> onEarnedRewardApproved,
        Action<KardFinancial.EarnedRewardSettledData> onEarnedRewardSettled,
        Action<KardFinancial.EarnedRewardRejectedData> onEarnedRewardRejected,
        Action<KardFinancial.AuditUpdateData> onAuditUpdate,
        Action<KardFinancial.FileResultData> onFileProcessingResult,
        Action<KardFinancial.PushNotificationPlacementFileData> onPushNotificationPlacementFile,
        Action<KardFinancial.EmailNotificationPlacementFileData> onEmailNotificationPlacementFile,
        Action<KardFinancial.PayoutReconciliationFileData> onPayoutReconciliationFile,
        Action<KardFinancial.AttributionEventsFileData> onAttributionEventsFile,
        Action<KardFinancial.UserTransferUpdateData> onUserTransferUpdate,
        Action<string, object?> onUnknown_
    )
    {
        switch (Type)
        {
            case "earnedRewardApproved":
                onEarnedRewardApproved(AsEarnedRewardApproved());
                break;
            case "earnedRewardSettled":
                onEarnedRewardSettled(AsEarnedRewardSettled());
                break;
            case "earnedRewardRejected":
                onEarnedRewardRejected(AsEarnedRewardRejected());
                break;
            case "auditUpdate":
                onAuditUpdate(AsAuditUpdate());
                break;
            case "fileProcessingResult":
                onFileProcessingResult(AsFileProcessingResult());
                break;
            case "pushNotificationPlacementFile":
                onPushNotificationPlacementFile(AsPushNotificationPlacementFile());
                break;
            case "emailNotificationPlacementFile":
                onEmailNotificationPlacementFile(AsEmailNotificationPlacementFile());
                break;
            case "payoutReconciliationFile":
                onPayoutReconciliationFile(AsPayoutReconciliationFile());
                break;
            case "attributionEventsFile":
                onAttributionEventsFile(AsAttributionEventsFile());
                break;
            case "userTransferUpdate":
                onUserTransferUpdate(AsUserTransferUpdate());
                break;
            default:
                onUnknown_(Type, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.EarnedRewardApprovedData"/> and returns true if successful.
    /// </summary>
    public bool TryAsEarnedRewardApproved(out KardFinancial.EarnedRewardApprovedData? value)
    {
        if (Type == "earnedRewardApproved")
        {
            value = (KardFinancial.EarnedRewardApprovedData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.EarnedRewardSettledData"/> and returns true if successful.
    /// </summary>
    public bool TryAsEarnedRewardSettled(out KardFinancial.EarnedRewardSettledData? value)
    {
        if (Type == "earnedRewardSettled")
        {
            value = (KardFinancial.EarnedRewardSettledData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.EarnedRewardRejectedData"/> and returns true if successful.
    /// </summary>
    public bool TryAsEarnedRewardRejected(out KardFinancial.EarnedRewardRejectedData? value)
    {
        if (Type == "earnedRewardRejected")
        {
            value = (KardFinancial.EarnedRewardRejectedData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.AuditUpdateData"/> and returns true if successful.
    /// </summary>
    public bool TryAsAuditUpdate(out KardFinancial.AuditUpdateData? value)
    {
        if (Type == "auditUpdate")
        {
            value = (KardFinancial.AuditUpdateData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.FileResultData"/> and returns true if successful.
    /// </summary>
    public bool TryAsFileProcessingResult(out KardFinancial.FileResultData? value)
    {
        if (Type == "fileProcessingResult")
        {
            value = (KardFinancial.FileResultData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.PushNotificationPlacementFileData"/> and returns true if successful.
    /// </summary>
    public bool TryAsPushNotificationPlacementFile(
        out KardFinancial.PushNotificationPlacementFileData? value
    )
    {
        if (Type == "pushNotificationPlacementFile")
        {
            value = (KardFinancial.PushNotificationPlacementFileData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.EmailNotificationPlacementFileData"/> and returns true if successful.
    /// </summary>
    public bool TryAsEmailNotificationPlacementFile(
        out KardFinancial.EmailNotificationPlacementFileData? value
    )
    {
        if (Type == "emailNotificationPlacementFile")
        {
            value = (KardFinancial.EmailNotificationPlacementFileData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.PayoutReconciliationFileData"/> and returns true if successful.
    /// </summary>
    public bool TryAsPayoutReconciliationFile(out KardFinancial.PayoutReconciliationFileData? value)
    {
        if (Type == "payoutReconciliationFile")
        {
            value = (KardFinancial.PayoutReconciliationFileData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.AttributionEventsFileData"/> and returns true if successful.
    /// </summary>
    public bool TryAsAttributionEventsFile(out KardFinancial.AttributionEventsFileData? value)
    {
        if (Type == "attributionEventsFile")
        {
            value = (KardFinancial.AttributionEventsFileData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.UserTransferUpdateData"/> and returns true if successful.
    /// </summary>
    public bool TryAsUserTransferUpdate(out KardFinancial.UserTransferUpdateData? value)
    {
        if (Type == "userTransferUpdate")
        {
            value = (KardFinancial.UserTransferUpdateData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.EarnedRewardApproved value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.EarnedRewardSettled value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.EarnedRewardRejected value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.AuditUpdate value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.FileProcessingResult value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.PushNotificationPlacementFile value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.EmailNotificationPlacementFile value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.PayoutReconciliationFile value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.AttributionEventsFile value
    ) => new(value);

    public static implicit operator NotificationDataUnion(
        NotificationDataUnion.UserTransferUpdate value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<NotificationDataUnion>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(NotificationDataUnion).IsAssignableFrom(typeToConvert);

        public override NotificationDataUnion Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("type", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'type'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'type' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'type' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'type' is null");

            // Strip the discriminant property to prevent it from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("type");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "earnedRewardApproved" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.EarnedRewardApprovedData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.EarnedRewardApprovedData"
                        ),
                "earnedRewardSettled" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.EarnedRewardSettledData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.EarnedRewardSettledData"
                        ),
                "earnedRewardRejected" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.EarnedRewardRejectedData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.EarnedRewardRejectedData"
                        ),
                "auditUpdate" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.AuditUpdateData?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.AuditUpdateData"
                        ),
                "fileProcessingResult" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.FileResultData?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.FileResultData"
                        ),
                "pushNotificationPlacementFile" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.PushNotificationPlacementFileData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.PushNotificationPlacementFileData"
                        ),
                "emailNotificationPlacementFile" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.EmailNotificationPlacementFileData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.EmailNotificationPlacementFileData"
                        ),
                "payoutReconciliationFile" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.PayoutReconciliationFileData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.PayoutReconciliationFileData"
                        ),
                "attributionEventsFile" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.AttributionEventsFileData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.AttributionEventsFileData"
                        ),
                "userTransferUpdate" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.UserTransferUpdateData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.UserTransferUpdateData"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            return new NotificationDataUnion(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            NotificationDataUnion value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Type switch
                {
                    "earnedRewardApproved" => JsonSerializer.SerializeToNode(value.Value, options),
                    "earnedRewardSettled" => JsonSerializer.SerializeToNode(value.Value, options),
                    "earnedRewardRejected" => JsonSerializer.SerializeToNode(value.Value, options),
                    "auditUpdate" => JsonSerializer.SerializeToNode(value.Value, options),
                    "fileProcessingResult" => JsonSerializer.SerializeToNode(value.Value, options),
                    "pushNotificationPlacementFile" => JsonSerializer.SerializeToNode(
                        value.Value,
                        options
                    ),
                    "emailNotificationPlacementFile" => JsonSerializer.SerializeToNode(
                        value.Value,
                        options
                    ),
                    "payoutReconciliationFile" => JsonSerializer.SerializeToNode(
                        value.Value,
                        options
                    ),
                    "attributionEventsFile" => JsonSerializer.SerializeToNode(value.Value, options),
                    "userTransferUpdate" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["type"] = value.Type;
            json.WriteTo(writer, options);
        }

        public override NotificationDataUnion ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new NotificationDataUnion(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            NotificationDataUnion value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Type);
        }
    }

    /// <summary>
    /// Discriminated union type for earnedRewardApproved
    /// </summary>
    [Serializable]
    public struct EarnedRewardApproved
    {
        public EarnedRewardApproved(KardFinancial.EarnedRewardApprovedData value)
        {
            Value = value;
        }

        internal KardFinancial.EarnedRewardApprovedData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.EarnedRewardApproved(
            KardFinancial.EarnedRewardApprovedData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for earnedRewardSettled
    /// </summary>
    [Serializable]
    public struct EarnedRewardSettled
    {
        public EarnedRewardSettled(KardFinancial.EarnedRewardSettledData value)
        {
            Value = value;
        }

        internal KardFinancial.EarnedRewardSettledData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.EarnedRewardSettled(
            KardFinancial.EarnedRewardSettledData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for earnedRewardRejected
    /// </summary>
    [Serializable]
    public struct EarnedRewardRejected
    {
        public EarnedRewardRejected(KardFinancial.EarnedRewardRejectedData value)
        {
            Value = value;
        }

        internal KardFinancial.EarnedRewardRejectedData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.EarnedRewardRejected(
            KardFinancial.EarnedRewardRejectedData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for auditUpdate
    /// </summary>
    [Serializable]
    public struct AuditUpdate
    {
        public AuditUpdate(KardFinancial.AuditUpdateData value)
        {
            Value = value;
        }

        internal KardFinancial.AuditUpdateData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.AuditUpdate(
            KardFinancial.AuditUpdateData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for fileProcessingResult
    /// </summary>
    [Serializable]
    public struct FileProcessingResult
    {
        public FileProcessingResult(KardFinancial.FileResultData value)
        {
            Value = value;
        }

        internal KardFinancial.FileResultData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.FileProcessingResult(
            KardFinancial.FileResultData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for pushNotificationPlacementFile
    /// </summary>
    [Serializable]
    public struct PushNotificationPlacementFile
    {
        public PushNotificationPlacementFile(KardFinancial.PushNotificationPlacementFileData value)
        {
            Value = value;
        }

        internal KardFinancial.PushNotificationPlacementFileData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.PushNotificationPlacementFile(
            KardFinancial.PushNotificationPlacementFileData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for emailNotificationPlacementFile
    /// </summary>
    [Serializable]
    public struct EmailNotificationPlacementFile
    {
        public EmailNotificationPlacementFile(
            KardFinancial.EmailNotificationPlacementFileData value
        )
        {
            Value = value;
        }

        internal KardFinancial.EmailNotificationPlacementFileData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.EmailNotificationPlacementFile(
            KardFinancial.EmailNotificationPlacementFileData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for payoutReconciliationFile
    /// </summary>
    [Serializable]
    public struct PayoutReconciliationFile
    {
        public PayoutReconciliationFile(KardFinancial.PayoutReconciliationFileData value)
        {
            Value = value;
        }

        internal KardFinancial.PayoutReconciliationFileData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.PayoutReconciliationFile(
            KardFinancial.PayoutReconciliationFileData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for attributionEventsFile
    /// </summary>
    [Serializable]
    public struct AttributionEventsFile
    {
        public AttributionEventsFile(KardFinancial.AttributionEventsFileData value)
        {
            Value = value;
        }

        internal KardFinancial.AttributionEventsFileData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.AttributionEventsFile(
            KardFinancial.AttributionEventsFileData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for userTransferUpdate
    /// </summary>
    [Serializable]
    public struct UserTransferUpdate
    {
        public UserTransferUpdate(KardFinancial.UserTransferUpdateData value)
        {
            Value = value;
        }

        internal KardFinancial.UserTransferUpdateData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator NotificationDataUnion.UserTransferUpdate(
            KardFinancial.UserTransferUpdateData value
        ) => new(value);
    }
}
