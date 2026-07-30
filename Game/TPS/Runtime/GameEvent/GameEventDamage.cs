// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventDamage : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityDamageComponent.EntityDamageData data;
  private List<GameObject> triggers;

  public override string GameEventTag => nameof (GameEventDamage);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this.triggers = new List<GameObject>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityDamageComponent.EntityDamageData>((object) this._interactiveUnit, this.GameEventTag, new Action<EntityDamageComponent.EntityDamageData>(this.InitData));
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityDamageComponent.EntityDamageData>((object) this._interactiveUnit, this.GameEventTag, new Action<EntityDamageComponent.EntityDamageData>(this.InitData));
    if (this.triggers != null)
    {
      foreach (object trigger in this.triggers)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>(trigger, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnterFuc));
      this.triggers = (List<GameObject>) null;
    }
    this._interactiveUnit = (InteractiveUnit) null;
  }

  private void InitData(EntityDamageComponent.EntityDamageData data)
  {
    this.data = data;
    foreach (string n in data.triggerPath)
    {
      Transform transform = this._interactiveUnit.beObject.transform.Find(n);
      if (!(bool) (UnityEngine.Object) transform)
      {
        LogManager.LogError($"{this._interactiveUnit.beObject.name} 找不到 {n}");
      }
      else
      {
        this.triggers.Add(transform.gameObject);
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) transform.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnterFuc));
      }
    }
  }

  private void OnCharacterEnterFuc(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null)
      return;
    InteractiveObject beObject = this._interactiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    float num = this.data.damage;
    if (double.IsNaN((double) num))
    {
      num = 0.0f;
      LogManager.UnitLogError((BaseUnit) characterObject.beUnit, "[伤害事件],伤害为NaN");
    }
    ElementInfo oneElementInfo = ElementInfo.CreateOneElementInfo(ElementFlag.ELMT0, num);
    BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((BeUnit) beObject.GetLinkEntity());
    BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse((BeUnit) characterObject.beUnit);
    DamageProcessInfo damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.hurtBox = characterObject.HurtBox;
    damageProcessInfo.attackerSnapShot = beUnitSnapShot1;
    damageProcessInfo.receiverSnapShot = beUnitSnapShot2;
    damageProcessInfo.elementInfo = oneElementInfo;
    damageProcessInfo.criticalInfo = new CriticalInfo();
    damageProcessInfo.AddHurtBox(characterObject.HurtBox);
    Singleton<DamageInfoManager>.instance.Add(damageProcessInfo);
    damageProcessInfo.Recycle();
    if (!this.data.teleport)
      return;
    Singleton<TeamManager>.instance.TryDelayRespawn(0.0f);
  }
}
