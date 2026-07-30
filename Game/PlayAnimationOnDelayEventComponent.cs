// Decompiled with JetBrains decompiler
// Type: PlayAnimationOnDelayEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PlayAnimationOnDelayEventComponent : EntityComponentBase
{
  public EntityTriggerType eType;
  public SharedPString parameters;
  public AnimatorParametersType parametersType;
  public SharedPFloat valueFloat;
  public SharedPBool valueBool;
  public SharedPInt valueInt;

  public override void OnAwake(int uid)
  {
    this.parameters?.SafeSetReferenceID(uid);
    this.valueFloat?.SafeSetReferenceID(uid);
    this.valueBool?.SafeSetReferenceID(uid);
    this.valueInt?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    PlayAnimationOnDelayEventComponent delayEventComponent = ReferencePool.Acquire<PlayAnimationOnDelayEventComponent>();
    delayEventComponent.eType = this.eType;
    delayEventComponent.parameters = this.parameters?.Copy();
    delayEventComponent.parametersType = this.parametersType;
    delayEventComponent.valueFloat = this.valueFloat?.Copy();
    delayEventComponent.valueBool = this.valueBool?.Copy();
    delayEventComponent.valueInt = this.valueInt?.Copy();
    return (IComponent) delayEventComponent;
  }

  public override void Clear()
  {
    SharedPString parameters = this.parameters;
    if (parameters != null)
      ((IReference) parameters).Release();
    SharedPFloat valueFloat = this.valueFloat;
    if (valueFloat != null)
      ((IReference) valueFloat).Release();
    SharedPBool valueBool = this.valueBool;
    if (valueBool != null)
      ((IReference) valueBool).Release();
    SharedPInt valueInt = this.valueInt;
    if (valueInt == null)
      return;
    ((IReference) valueInt).Release();
  }

  public override bool OnEnter()
  {
    base.OnEnter();
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityTriggerType, int>((object) this.m_Entity, "OnEntityEventDelayCall", new Action<EntityTriggerType, int>(this.PlayerAnimation));
    return true;
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityTriggerType, int>((object) this.m_Entity, "OnEntityEventDelayCall", new Action<EntityTriggerType, int>(this.PlayerAnimation));
    return true;
  }

  private void PlayerAnimation(EntityTriggerType type, int timer)
  {
    if (type != this.eType)
      return;
    Animator component = this.m_EntityObj.GetComponent<Animator>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    switch (this.parametersType)
    {
      case AnimatorParametersType.Float:
        component.SetFloat(this.parameters.Value, this.valueFloat.Value);
        break;
      case AnimatorParametersType.Bool:
        component.SetBool(this.parameters.Value, this.valueBool.Value);
        break;
      case AnimatorParametersType.Int:
        component.SetInteger(this.parameters.Value, this.valueInt.Value);
        break;
      case AnimatorParametersType.Trigger:
        component.SetTrigger(this.parameters.Value);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}
