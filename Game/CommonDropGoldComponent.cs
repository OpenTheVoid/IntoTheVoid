// Decompiled with JetBrains decompiler
// Type: CommonDropGoldComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class CommonDropGoldComponent : CommonComponentBase
{
  public SharedPFloat Gold;

  public override void OnAwake(int uid) => this.Gold?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonDropGoldComponent dropGoldComponent = ReferencePool.Acquire<CommonDropGoldComponent>();
    dropGoldComponent.Gold = this.Gold?.Copy();
    return (IComponent) dropGoldComponent;
  }

  public override void Clear()
  {
    SharedPFloat gold = this.Gold;
    if (gold == null)
      return;
    ((IReference) gold).Release();
  }

  public override bool OnEnter()
  {
    int num = Math.Max(1, (int) this.Gold.Value);
    int goldCount1 = num / 200;
    int goldCount2 = (num - goldCount1 * 200) / 50;
    int goldCount3 = (num - goldCount1 * 200 - goldCount2 * 50) / 5;
    int goldNum = (num - goldCount1 * 200 - goldCount2 * 50) % 5;
    this.DropGold(goldCount1, 200);
    this.DropGold(goldCount2, 50);
    this.DropGold(goldCount3, 5);
    if (goldNum > 0)
      this.DropGold(1, goldNum);
    return true;
  }

  public override bool OnExit() => true;

  private void DropGold(int goldCount, int goldNum)
  {
    if ((UnityEngine.Object) this.Owner.beObject.gameObject == (UnityEngine.Object) null)
      return;
    Vector3 pointPos = this.Owner.beObject.GetPointPos(TPSData.PointType.chest);
    for (int index = 0; index < goldCount; ++index)
      Singleton<EntityManager>.GetInstance().CreateEntity(22230039, pointPos, Quaternion.identity).SetAttrValue(EntityAttr.AttrType.Gold, (float) goldNum);
  }
}
