
namespace FileCompress.Core.Models;

public record class CompressionResult(
    bool IsSuccess,
    long InitialSize,
    long FinalSize,
    float ReductionPercentage
);