// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsPoint : IGameObjectPredict
{
  public PointType PointType;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    objIsPoint objIsPoint = ReferencePool.Acquire<objIsPoint>();
    objIsPoint.m_Reverse = this.m_Reverse;
    objIsPoint.PointType = this.PointType;
    return (IGameObjectPredict) objIsPoint;
  }

  protected override bool _invoke(GameObject obj)
  {
    HurtBox component = obj.GetComponent<HurtBox>();
    return (bool) (Object) component && component.AttachPointUnit != null && component.name == this.PointType.ToString();
  }

  public override void Clear()
  {
  }
}
