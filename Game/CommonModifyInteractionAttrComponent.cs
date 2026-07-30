// Decompiled with JetBrains decompiler
// Type: CommonModifyInteractionAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonModifyInteractionAttrComponent : CommonComponentBase
{
  public AttributeType AttrType;
  public CommonModifyInteractionAttrComponent.ModifyType modifyType;
  public SharedPFloat RawValue;

  public override void OnAwake(int uid) => this.RawValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonModifyInteractionAttrComponent interactionAttrComponent = ReferencePool.Acquire<CommonModifyInteractionAttrComponent>();
    interactionAttrComponent.AttrType = this.AttrType;
    interactionAttrComponent.modifyType = this.modifyType;
    interactionAttrComponent.RawValue = this.RawValue?.Copy();
    return (IComponent) interactionAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat rawValue = this.RawValue;
    if (rawValue == null)
      return;
    ((IReference) rawValue).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Run(this.Self is EntityUnit self ? (BeUnit) self.linkInteractiveUnit : (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Run(this.Self.OriginalCreator);
        break;
      case ComponentType.Buff:
        this.Run(((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return true;
  }

  private void Run(BeUnit interaction)
  {
    float num = this.RawValue.GetValue();
    if (!(interaction is InteractiveUnit interactiveUnit))
      return;
    EntityUnit linkEntity = interactiveUnit.beObject?.GetLinkEntity();
    if (linkEntity == null)
      return;
    switch (this.modifyType)
    {
      case CommonModifyInteractionAttrComponent.ModifyType.Plus:
        interaction.AddAttrValue(this.AttrType, this.RawValue.Value);
        break;
      case CommonModifyInteractionAttrComponent.ModifyType.Multiply:
        float attrValue1 = interaction.GetAttrValue(this.AttrType, AttributeStateType.Final, false);
        interaction.SetAttrValue(this.AttrType, attrValue1 * num);
        break;
      case CommonModifyInteractionAttrComponent.ModifyType.Set:
        interaction.SetAttrValue(this.AttrType, this.RawValue.Value);
        break;
      case CommonModifyInteractionAttrComponent.ModifyType.PlusInitial:
        float attrValue2 = interaction.GetAttrValue(this.AttrType, AttributeStateType.Const, false);
        interaction.SetAttrValue(this.AttrType, attrValue2 + num);
        break;
      case CommonModifyInteractionAttrComponent.ModifyType.MultiplyInitial:
        float attrValue3 = interaction.GetAttrValue(this.AttrType, AttributeStateType.Const, false);
        interaction.SetAttrValue(this.AttrType, attrValue3 * num);
        break;
    }
    if (this.AttrType != AttributeType.MoveSpd)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) linkEntity, "GameEventTrackMoveSpeedChange", interaction.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false));
  }

  public enum ModifyType : byte
  {
    Plus,
    Multiply,
    Set,
    PlusInitial,
    MultiplyInitial,
  }
}
