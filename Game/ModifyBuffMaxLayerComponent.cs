// Decompiled with JetBrains decompiler
// Type: ModifyBuffMaxLayerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class ModifyBuffMaxLayerComponent : BuffComponentBase
{
  public SharedPInt buffID;
  public SharedPInt addLayer;
  private bool isAddEvent;
  private int addNum;

  public override void EditorInit()
  {
    this.buffID = SharedPInt.Acquire();
    this.addLayer = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.buffID?.SafeSetReferenceID(uid);
    this.addLayer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyBuffMaxLayerComponent maxLayerComponent = ReferencePool.Acquire<ModifyBuffMaxLayerComponent>();
    maxLayerComponent.buffID = this.buffID?.Copy();
    maxLayerComponent.addLayer = this.addLayer?.Copy();
    return (IComponent) maxLayerComponent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.buffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPInt addLayer = this.addLayer;
    if (addLayer == null)
      return;
    ((IReference) addLayer).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Buff == null || this.buffID == null || this.addLayer == null || this.buffID.Value <= 0 || this.addLayer.Value == 0)
      return false;
    if (!this.isAddEvent)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("AfterAddNewBuff", new Action<BuffUnit>(this.AddBuffEvent));
      this.isAddEvent = true;
    }
    this.addNum = this.addLayer.Value;
    this.AddBuffLayer(this.addLayer.Value);
    return true;
  }

  private void AddBuffLayer(int layer)
  {
    List<BuffUnit> buffUnitByBuffId = Singleton<BuffManager>.instance.GetAllBuffUnitByBuffID(this.buffID.Value);
    // ISSUE: explicit non-virtual call
    if (buffUnitByBuffId == null || (buffUnitByBuffId.Count) <= 0)
      return;
    foreach (BuffUnit buffUnit in buffUnitByBuffId)
    {
      if (buffUnit != null)
        buffUnit.MaxStack += layer;
    }
  }

  private void AddBuffEvent(BuffUnit buff)
  {
    if (buff == null || buff.ExcelID != this.buffID.Value)
      return;
    BuffUnit buffUnit = buff;
    int maxStack = buffUnit.MaxStack;
    SharedPInt addLayer = this.addLayer;
    int num = addLayer != null ? addLayer.Value : 0;
    buffUnit.MaxStack = maxStack + num;
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("AfterAddNewBuff", new Action<BuffUnit>(this.AddBuffEvent));
    if (this.addNum != 0)
      this.AddBuffLayer(-this.addNum);
    this.isAddEvent = false;
    this.addNum = 0;
    return true;
  }
}
