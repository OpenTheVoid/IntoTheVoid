// Decompiled with JetBrains decompiler
// Type: GameEventAttachPointGroupBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public abstract class GameEventAttachPointGroupBase : IGameEvent
{
  private BeAttachPointUnit[] hurtBoxes;
  private BeAttachPointUnit hitAttachPointUnit;
  private Dictionary<string, BeAttachPointUnit> hurtBoxNameDic;

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.InitAllCollider();
    this.InitAllHurtBoxes();
  }

  public override void UnInit()
  {
    if (this.hurtBoxes != null)
    {
      for (int index = 0; index < this.hurtBoxes.Length; ++index)
      {
        if (this.hurtBoxes[index] != null)
        {
          this.hurtBoxes[index].UnInit();
          this.hurtBoxes[index] = (BeAttachPointUnit) null;
        }
      }
      this.hurtBoxes = (BeAttachPointUnit[]) null;
    }
    this.hitAttachPointUnit = (BeAttachPointUnit) null;
    this.hurtBoxNameDic?.Clear();
    this.hurtBoxNameDic = (Dictionary<string, BeAttachPointUnit>) null;
  }

  public BeAttachPointUnit[] GetHurtBoxes() => this.hurtBoxes;

  protected abstract BeUnit GetUnit();

  public BeAttachPointUnit GetHurtBox(TPSData.PointType pointType)
  {
    if ((UnityEngine.Object) this.GetUnit()?.beObject == (UnityEngine.Object) null)
      return (BeAttachPointUnit) null;
    string key = ModelConfig.MONSTER_HURTBOX_MAPPING[pointType];
    BeAttachPointUnit beAttachPointUnit;
    return this.hurtBoxNameDic == null || !this.hurtBoxNameDic.TryGetValue(key, out beAttachPointUnit) ? (BeAttachPointUnit) null : beAttachPointUnit;
  }

  public void SetTargetPoint(BeAttachPointUnit attachPointUnit)
  {
    this.hitAttachPointUnit = attachPointUnit;
  }

  public BeAttachPointUnit GetTargetPoint() => this.hitAttachPointUnit;

  protected abstract int[] GetAttachPoints();

  private void InitAllHurtBoxes()
  {
    BeUnit unit = this.GetUnit();
    if (unit == null)
      return;
    this.hurtBoxNameDic = new Dictionary<string, BeAttachPointUnit>();
    int[] attachPoints = this.GetAttachPoints();
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) attachPoints) && attachPoints[0] != 0)
    {
      this.hurtBoxes = new BeAttachPointUnit[attachPoints.Length];
      for (int index = 0; index < attachPoints.Length; ++index)
      {
        BeAttachPointUnit beAttachPointUnit = new BeAttachPointUnit();
        beAttachPointUnit.Init(unit, attachPoints[index]);
        this.hurtBoxes[index] = beAttachPointUnit;
        if (!((UnityEngine.Object) beAttachPointUnit.BeHitBox == (UnityEngine.Object) null))
          this.hurtBoxNameDic[beAttachPointUnit.BeHitBox.gameObject.name] = beAttachPointUnit;
      }
    }
    else
      this.hurtBoxes = Array.Empty<BeAttachPointUnit>();
  }

  private void InitAllCollider()
  {
    BeUnit unit = this.GetUnit();
    if (unit == null)
      return;
    Transform transform = unit.beObject.transform.Find("Colliders");
    for (int index = 0; index < transform.transform.childCount; ++index)
      transform.transform.GetChild(index).gameObject.SetActive(false);
  }
}
