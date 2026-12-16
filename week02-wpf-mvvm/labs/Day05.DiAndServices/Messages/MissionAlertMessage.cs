namespace Day05.DiAndServices.Messages;

public sealed record MissionAlertMessage(
    string Severity,
    string SourcePanel,
    string Message,
    string Timestamp);