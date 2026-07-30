// Decompiled with JetBrains decompiler
// Type: IEnemyAdsorbedWithPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public struct IEnemyAdsorbedWithPos : IEnemyAdsorbed, IDynamicReference, IDynamicCopy<IEnemyAdsorbed>
{
  public SharedPVector3 targetPos;

  public void SafeSetReferenceID(int id) => this.targetPos?.SafeSetReferenceID(id);

  public Vector3 GetEndPos(Vector3 originPos)
  {
    SharedPVector3 targetPos = this.targetPos;
    return targetPos == null ? originPos : targetPos.Value;
  }

  public void Release()
  {
    SharedPVector3 targetPos = this.targetPos;
    if (targetPos == null)
      return;
    ((IReference) targetPos).Release();
  }

  IEnemyAdsorbed IDynamicCopy<IEnemyAdsorbed>.Copy()
  {
    return (IEnemyAdsorbed) new IEnemyAdsorbedWithPos()
    {
      targetPos = this.targetPos?.Copy()
    };
  }
}
