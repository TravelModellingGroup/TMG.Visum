namespace TMG.Visum.TransitAssignment;

/// <summary>
/// The parameters that define a Surface Transit Speed
/// Updating class.
/// </summary>
public sealed class STSUParameters
{
    /// <summary>
    /// The duration per boarding to add to dwell time, in seconds.
    /// </summary>
    public required float BoardingDuration { get; init; }

    /// <summary>
    /// The duration per alighting to add to dwell time, in seconds.
    /// </summary>
    public required float AlightingDuration { get; init; }

    /// <summary>
    /// The dwell time that is added if the vehicle stops.
    /// </summary>
    public required float StopDuration { get; init; }

    /// <summary>
    /// The speed to set to the segment relative to the
    /// auto speed on the link.
    /// </summary>
    public required float AutoCorrelation { get; init; }

    /// <summary>
    /// 
    /// </summary>
    public required string AutoDemandSegment { get; init; }

    /// <summary>
    /// The default speed for EROW's unless overridden.
    /// </summary>
    public required float DefaultEROWSpeed { get; init; }

    /// <summary>
    /// The full path to the filter file to use for this model.
    /// </summary>
    public string FilterFileName { get; init; } = string.Empty;

    /// <summary>
    /// The name of the boolean Link attribute to determine whether the link contains an exclusive bus facility
    /// </summary>
    public required string ExclusiveFacilityAttributeName {  get; init; }

    /// <summary>
    /// The name of an extra attribute that specifies the change to apply to this segments travel time (in seconds). Times will be clamped to zero.
    /// </summary>
    public required string TransitProfileItemTimeModifierAttributeName { get; init; }

    /// <summary>
    /// The name of an extra attribute that specifies the transit speed of a Time Profile Attribute, this overrides the default EROW speed. If this attribute is not specified, or if the value is zero, the default EROW speed will be used.
    /// </summary>
    public required string ExclusiveROWSpeedAttribute { get; init; }

}
