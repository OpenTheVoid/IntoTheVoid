// Decompiled with JetBrains decompiler
// Type: CommonInterface.IOffsetVec3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class IOffsetVec3 : IOffset, IDynamicReference, IDynamicCopy<IOffset>, IReference
{
  public SharedPVector3 offset;

  public void SafeSetReferenceID(int uid) => this.offset?.SafeSetReferenceID(uid);

  public IOffset Copy()
  {
    IOffsetVec3 ioffsetVec3 = ReferencePool.Acquire<IOffsetVec3>();
    ioffsetVec3.offset = this.offset?.Copy();
    return (IOffset) ioffsetVec3;
  }

  public void Clear()
  {
    SharedPVector3 offset = this.offset;
    if (offset == null)
      return;
    ((IReference) offset).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase
  {
    SharedPVector3 offset = this.offset;
    return offset == null ? Vector3.zero : offset.GetValue();
  }
}
