// Decompiled with JetBrains decompiler
// Type: CommonDropExpComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class CommonDropExpComponent : CommonComponentBase
{
  public SharedPVector3 Position;
  public SharedPFloat ExpValue;

  public override void OnAwake(int uid)
  {
    this.ExpValue?.SafeSetReferenceID(uid);
    this.Position?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDropExpComponent dropExpComponent = ReferencePool.Acquire<CommonDropExpComponent>();
    dropExpComponent.ExpValue = this.ExpValue?.Copy();
    dropExpComponent.Position = this.Position?.Copy();
    return (IComponent) dropExpComponent;
  }

  public override void Clear()
  {
    SharedPFloat expValue = this.ExpValue;
    if (expValue != null)
      ((IReference) expValue).Release();
    SharedPVector3 position = this.Position;
    if (position == null)
      return;
    ((IReference) position).Release();
  }

  public override bool OnEnter()
  {
    int num = Math.Max(1, (int) this.ExpValue.Value);
    SharedPVector3 position = this.Position;
    Vector3 pos = position != null ? position.Value : this.Owner.beObject.GetPointPos(TPSData.PointType.chest);
    Singleton<EntityManager>.GetInstance().CreateEntity(22230039, pos, Quaternion.identity).SetAttrValue(EntityAttr.AttrType.EXP, (float) num);
    return true;
  }

  public override bool OnExit() => true;
}
