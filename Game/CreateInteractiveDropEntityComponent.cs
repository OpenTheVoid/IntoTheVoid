// Decompiled with JetBrains decompiler
// Type: CreateInteractiveDropEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class CreateInteractiveDropEntityComponent : CommonComponentBase
{
  public InteractionDropType m_DropType;
  public SharedPBool m_IsInteractObject;
  public SharedPBool getOutFromDrop;

  public override void OnAwake(int uid) => this.m_IsInteractObject?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CreateInteractiveDropEntityComponent dropEntityComponent = ReferencePool.Acquire<CreateInteractiveDropEntityComponent>();
    dropEntityComponent.m_IsInteractObject = this.m_IsInteractObject?.Copy();
    dropEntityComponent.getOutFromDrop = this.getOutFromDrop?.Copy();
    dropEntityComponent.m_DropType = this.m_DropType;
    return (IComponent) dropEntityComponent;
  }

  public override void Clear()
  {
    SharedPBool isInteractObject = this.m_IsInteractObject;
    if (isInteractObject != null)
      ((IReference) isInteractObject).Release();
    SharedPBool getOutFromDrop = this.getOutFromDrop;
    if (getOutFromDrop == null)
      return;
    ((IReference) getOutFromDrop).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster is InteractiveUnit caster)
    {
      bool flag1 = false;
      if (this.getOutFromDrop != null)
        flag1 = this.getOutFromDrop.Value;
      int num;
      if (this.m_DropType != InteractionDropType.Drop2)
      {
        SharedPBool isInteractObject = this.m_IsInteractObject;
        num = (isInteractObject != null ? (isInteractObject.Value ? 1 : 0) : 0) == 0 ? 1 : 0;
      }
      else
        num = 1;
      bool flag2 = num != 0;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<InteractionDropType, bool, bool>((object) caster, "ShowInteractionDropEntity", this.m_DropType, flag2, flag1);
    }
    return true;
  }

  public override bool OnExit() => true;
}
