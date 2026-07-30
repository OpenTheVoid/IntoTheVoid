// Decompiled with JetBrains decompiler
// Type: IColliderCheckOverlapCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface IColliderCheckOverlapCast : 
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  void Check(ref Collider[] m_ColliderHit, ref int hit);

  void Draw();

  Vector3 GetStartPos();
}
