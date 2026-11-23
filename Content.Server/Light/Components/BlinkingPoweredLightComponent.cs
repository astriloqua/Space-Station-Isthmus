using Content.Server.Light.EntitySystems;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.Light.Components;

/// <summary>
/// Makes an entity with <see cref="PoweredLightComponent"/> toggle itself on and off.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause, Access(typeof(PoweredLightSystem))]
public sealed partial class BlinkingPoweredLightComponent : Component
{
    /// <summary>
    /// The time at which this component will remove itself, stopping the blinking.
    /// If null then this light will keep blinking forever.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer))]
    [AutoPausedField]
    public TimeSpan? StopBlinkingTime;
}
