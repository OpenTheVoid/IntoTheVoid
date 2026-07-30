// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.GateObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using System;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class GateObject : MonoBehaviour
{
  private SpriteRenderer m_icon;
  private SpriteRenderer m_StateIcon;
  private GameObject peaceEffect;
  private GameObject battleEffect;
  private Action<GateObject> m_colliderCBFun;
  private List<Sprite> _sprite;

  public BoxCollider m_collider { private set; get; }

  public GateType m_gateType { private set; get; }

  public LevelLootSht m_levelLoopSht { private set; get; }

  public Action<GateObject> colliderCBFun => this.m_colliderCBFun;

  public bool isValid => this.m_gateType != 0;

  public void Init(Action<GateObject> cbFun)
  {
    this.m_collider = this.gameObject.SafeAddComponent<BoxCollider>();
    this.m_collider.isTrigger = true;
    this.m_icon = this.transform.Find("RewardTypeIcon")?.GetComponent<SpriteRenderer>();
    this.m_StateIcon = this.transform.Find("RoomState")?.GetComponent<SpriteRenderer>();
    this.peaceEffect = this.transform.Find("PortalPeace")?.gameObject;
    this.battleEffect = this.transform.Find("PortalBattle")?.gameObject;
    this.m_colliderCBFun = cbFun;
    ObservableExtensions.Subscribe<Collider>(Observable.Where<Collider>(ObservableTriggerExtensions.OnTriggerEnterAsObservable((Component) this.m_collider), new Func<Collider, bool>(this.IsCharacter)), (Action<Collider>) (col =>
    {
      Action<GateObject> colliderCbFun = this.m_colliderCBFun;
      if (colliderCbFun == null)
        return;
      colliderCbFun(this);
    }));
  }

  private bool IsCharacter(Collider other)
  {
    return (UnityEngine.Object) other != (UnityEngine.Object) null && LayerMaskExtensions.Contains((LayerMask) (1 << LayerManager.Character), other.gameObject.layer);
  }

  public void SetLevelLoot(LevelLootSht lootSht, int stateIcon = 0)
  {
    if (lootSht == null)
    {
      this.SetGateType(GateType.InvalidGate);
    }
    else
    {
      this.m_levelLoopSht = lootSht;
      if (this.m_gateType == GateType.EndGate)
        return;
      this.SetSpriteRender(this.m_icon, this.m_levelLoopSht.GetLevelLootIcon());
    }
  }

  private void SetSpriteRender(SpriteRenderer spriteRender, int iconID)
  {
    if (!(bool) (UnityEngine.Object) spriteRender || iconID <= 0)
      return;
    ResourceManager.LoadIcon(iconID, (CallBack<Sprite>) (sprite =>
    {
      spriteRender.sprite = sprite;
      if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
        return;
      if (this._sprite == null)
        this._sprite = new List<Sprite>();
      this._sprite.Add(sprite);
    }));
  }

  public void SetGateType(GateType gateType)
  {
    this.m_gateType = gateType;
    if (!this.isValid)
      this.ShowOrHideGate(false);
    if ((bool) (UnityEngine.Object) this.peaceEffect)
      this.peaceEffect.CustomActive(gateType != GateType.BattleGate);
    if (!(bool) (UnityEngine.Object) this.battleEffect)
      return;
    this.battleEffect.CustomActive(gateType == GateType.BattleGate);
  }

  public void ShowOrHideGate(bool isShow) => this.gameObject.CustomActive(isShow);

  public void ShowGateWithPlayEffect(int effectID, float showTime, Action cbFun = null)
  {
    CommonEntityObject comEntityObject = (CommonEntityObject) null;
    EntityExtension.ShowCommonEntity(effectID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      comEntityObject = entity;
      entity.CachedTransform.parent = this.transform;
      entity.CachedTransform.localPosition = Vector3.zero;
      entity.CachedTransform.localEulerAngles = Vector3.zero;
    }));
    Timing.CallDelayed(showTime, (Action) (() =>
    {
      if ((bool) (UnityEngine.Object) comEntityObject && GameEntry.Entity.HasEntity(comEntityObject.Id))
        GameEntry.Entity.HideEntity(comEntityObject.Id);
      this.ShowOrHideGate(true);
      Action action = cbFun;
      if (action == null)
        return;
      action();
    }));
  }

  private void OnDestroy()
  {
    ObservableTriggerTrigger component = this.m_collider.GetComponent<ObservableTriggerTrigger>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.Dispose();
    this.m_colliderCBFun = (Action<GateObject>) null;
    if (this._sprite == null)
      return;
    for (int index = 0; index < this._sprite.Count; ++index)
    {
      if ((UnityEngine.Object) this._sprite[index] != (UnityEngine.Object) null)
        GameEntry.Resource.UnloadAsset((object) this._sprite[index]);
    }
    this._sprite = (List<Sprite>) null;
  }
}
