// Decompiled with JetBrains decompiler
// Type: InteractionUseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPSData;

#nullable disable
public class InteractionUseComponent : EntityComponentBase
{
  public UseInterType useType;
  private bool firstInit;
  private int interID;

  public override void OnAwake(int uid) => base.OnAwake(uid);

  public override IComponent Copy()
  {
    InteractionUseComponent interactionUseComponent = ReferencePool.Acquire<InteractionUseComponent>();
    interactionUseComponent.useType = this.useType;
    return (IComponent) interactionUseComponent;
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || (UnityEngine.Object) this.m_Entity.beObject == (UnityEngine.Object) null)
    {
      LogManager.LogError("Entity ==null,无法获取relic数据 ");
      return false;
    }
    if (this.useType == UseInterType.RelicDrop)
    {
      this.interID = this.m_Entity.GetAttrValueNoThousand(EntityAttr.AttrType.RelicID);
      if (Singleton<ExcelDataLoader>.instance.Get<BuffSht>(this.interID) == null)
      {
        LogManager.LogError($"@策划 没有获取到buffSht数据 RelicID={this.interID}");
        return false;
      }
    }
    else if (this.useType == UseInterType.Fungus)
    {
      int valueOrDefault = this.m_Entity?.EntitySht?.Fungus ?? default;
      if (valueOrDefault == 0)
        return false;
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(valueOrDefault);
      if (fungusSht == null)
      {
        LogManager.LogError($"@策划 没有获取到FungusSht数据 ID={valueOrDefault},entityID={this.m_Entity?.ExcelID}");
        return false;
      }
      this.interID = fungusSht.ID;
    }
    if (!this.firstInit)
    {
      this.firstInit = true;
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    }
    GlobalEvent.DispatchEvent("UIShowUseInter", (object) this.interID, (object) this.m_Entity.UID, (object) (int) this.useType);
    return false;
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    GlobalEvent.DispatchEvent("UIHideUseInter", (object) this.interID, (object) this.m_Entity?.UID, (object) (int) this.useType);
  }

  public override bool OnExit()
  {
    this.firstInit = false;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    return true;
  }
}
