// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ObjectLayerCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ObjectLayerCond : IGameObjectPredict
{
  public LayerMask layers;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    ObjectLayerCond objectLayerCond = ReferencePool.Acquire<ObjectLayerCond>();
    objectLayerCond.m_Reverse = this.m_Reverse;
    objectLayerCond.layers = this.layers;
    return (IGameObjectPredict) objectLayerCond;
  }

  protected override bool _invoke(GameObject obj)
  {
    return !((Object) obj == (Object) null) && ((int) this.layers & 1 << obj.layer) > 0;
  }

  public override void Clear()
  {
  }
}
