// Decompiled with JetBrains decompiler
// Type: UIPriceComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;

#nullable disable
public class UIPriceComponent : EntityComponentBase
{
  public SharedPString des;
  public SharedPInt bGameObject;
  public SharedPInt R_Price;
  public SharedPBool bHiddenUI;
  public SharedPVector3 pos;
  public SharedPInt DynamicPrice;

  public override bool OnEnter()
  {
    string str = this.des?.Value ?? "";
    SharedPInt bGameObject = this.bGameObject;
    int resID = bGameObject != null ? bGameObject.Value : 0;
    SharedPInt dynamicPrice = this.DynamicPrice;
    int num = dynamicPrice != null ? dynamicPrice.Value : GetChest();
    SharedPBool bHiddenUi = this.bHiddenUI;
    bool flag = bHiddenUi != null && bHiddenUi.Value;
    SharedPVector3 pos = this.pos;
    Vector3 vector3 = pos != null ? pos.Value : new Vector3(0.0f, 4.5f, 0.0f);
    this.R_Price.SetValue(num);
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_Entity, "GameEventUIPrice"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_Entity, (IGameEvent) new GameEventUIPrice(resID));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, Vector3, string, int>((object) this.m_Entity, "UIPriceComponentOnEnter", flag, vector3, str, num);
    return base.OnEnter();

    int GetChest()
    {
      FormulaUtilities.ChestCost chestCost = FormulaCalculate.chestCost;
      chestCost.MapCount = 1.0;
      chestCost.BasePrice = (double) this.m_Entity.EntitySht.BasePrice;
      return (int) chestCost.GetValue();
    }
  }

  public override void OnAwake(int uid)
  {
    this.bGameObject?.SafeSetReferenceID(uid);
    this.R_Price?.SafeSetReferenceID(uid);
    this.bHiddenUI?.SafeSetReferenceID(uid);
    this.pos?.SafeSetReferenceID(uid);
    this.DynamicPrice?.SafeSetReferenceID(uid);
    this.des?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    UIPriceComponent uiPriceComponent = ReferencePool.Acquire<UIPriceComponent>();
    uiPriceComponent.bGameObject = this.bGameObject?.Copy();
    uiPriceComponent.R_Price = this.R_Price?.Copy();
    uiPriceComponent.bHiddenUI = this.bHiddenUI?.Copy();
    uiPriceComponent.pos = this.pos?.Copy();
    uiPriceComponent.DynamicPrice = this.DynamicPrice?.Copy();
    uiPriceComponent.des = this.des?.Copy();
    return (IComponent) uiPriceComponent;
  }

  public override void Clear()
  {
    SharedPInt bGameObject = this.bGameObject;
    if (bGameObject != null)
      ((IReference) bGameObject).Release();
    SharedPInt rPrice = this.R_Price;
    if (rPrice != null)
      ((IReference) rPrice).Release();
    SharedPBool bHiddenUi = this.bHiddenUI;
    if (bHiddenUi != null)
      ((IReference) bHiddenUi).Release();
    SharedPVector3 pos = this.pos;
    if (pos != null)
      ((IReference) pos).Release();
    SharedPInt dynamicPrice = this.DynamicPrice;
    if (dynamicPrice != null)
      ((IReference) dynamicPrice).Release();
    SharedPString des = this.des;
    if (des == null)
      return;
    ((IReference) des).Release();
  }
}
