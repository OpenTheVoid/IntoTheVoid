// Decompiled with JetBrains decompiler
// Type: ILaserTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface ILaserTrigger : IDynamicReference, IDynamicCopy<ILaserTrigger>, IReference
{
  void UpdateLaserTrigger(
    Vector3 startPos,
    Vector3 dir,
    Vector3 scale,
    Transform parent,
    BeObject caster);

  void Dispose();

  void Init();
}
