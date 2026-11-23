using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;


namespace Content.Server.Flash.Components;

[RegisterComponent, AutoGenerateComponentPause, Access(typeof(FlashSystem))]
public sealed partial class ActiveFlashComponent : Component
{
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan ActiveUntil;
}
