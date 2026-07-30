// Decompiled with JetBrains decompiler
// Type: CinemachineTargetBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using GameFramework;
using TPS.RunTime;

#nullable disable
public abstract class CinemachineTargetBase : 
  ICinemachineTarget,
  IReference,
  IDynamicCopy<ICinemachineTarget>,
  IDynamicReference
{
  public SharedPFloat weight;
  public SharedPFloat radius;

  public virtual void Clear()
  {
    SharedPFloat weight = this.weight;
    if (weight != null)
      ((IReference) weight).Release();
    SharedPFloat radius = this.radius;
    if (radius == null)
      return;
    ((IReference) radius).Release();
  }

  public abstract ICinemachineTarget Copy();

  public virtual void SafeSetReferenceID(int uid)
  {
    this.weight?.SafeSetReferenceID(uid);
    this.radius?.SafeSetReferenceID(uid);
  }

  public virtual void Modifier(CinemachineTargetGroup cinemachineTargetGroup)
  {
  }
}
