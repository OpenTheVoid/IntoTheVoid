// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ExtraShakeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class ExtraShakeBase
{
  [SerializeField]
  protected bool _lockDir;
  [SerializeField]
  protected Vector3 _positional;
  [SerializeField]
  protected Vector3 _rotational;
  [SerializeField]
  protected float _magnitude;
  [SerializeField]
  protected float _roughness;
  [SerializeField]
  protected float _fadeIn;
  [SerializeField]
  protected float _sustain;
  [SerializeField]
  protected float _fadeOut;

  public abstract bool Condition(GameObject gameObject);

  public abstract void Invoke();
}
