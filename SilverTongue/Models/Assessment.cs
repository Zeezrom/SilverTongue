namespace SilverTongue.Models;

/// <summary>
/// Types of final assessments available.
/// </summary>
public enum AssessmentType
{
    /// <summary>
    /// Final vocabulary assessment.
    /// </summary>
    Vocabulary,

    /// <summary>
    /// Final grammar assessment.
    /// </summary>
    Grammar
}

/// <summary>
/// Represents the result of a final assessment.
/// Stored in ProgressData keyed by assessment type string.
/// </summary>
public class Assessment
{
    /// <summary>
    /// Indicates whether the assessment has been completed.
    /// </summary>
    public bool Completed { get; set; }

    /// <summary>
    /// The score achieved (nullable until assessment is completed).
    /// </summary>
    public int? Score { get; set; }
}
