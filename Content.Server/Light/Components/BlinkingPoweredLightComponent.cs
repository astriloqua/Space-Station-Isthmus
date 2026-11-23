using System.ComponentModel;
using Content.Server.Light.EntitySystems;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;
using Component = Robust.Shared.GameObjects.Component;


namespace Content.Server.Light.Components;

/// <summary>
///  Causes <see cref="PoweredLightComponent"/> to blink
/// </summary>
[RegisterComponent, AutoGenerateComponentPause, Access(typeof(PoweredLightSystem))]
public sealed partial class BlinkingPoweredLightComponent : Component
{
    /// <summary>
    /// Time on which the blinking stops and component is cleared, or null for infinite blinking.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan? StopBlinkingTime;
}
