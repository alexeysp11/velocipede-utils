using CommonUtils.Shared.DbOperations.Models.Metadata;

namespace CommonUtils.Shared.DbOperations.Tests.Models.Metadata.VelocipedeColumnInfoTests;

/// <summary>
/// Test case for testing native column types.
/// </summary>
public sealed class TestCaseNativeColumnType
{
    public required VelocipedeColumnInfo ColumnInfo { get; init; }
    public required string ExpectedNativeType { get; init; }
}
