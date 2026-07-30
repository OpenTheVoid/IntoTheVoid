// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraShakeAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraShakeAsset : SerializedScriptableObject
{
  [HideInInspector]
  public int ID;
  public string ShowName;
  public Vector3 _positional;
  public Vector3 _rotational;
  public float _magnitude;
  public float _roughness;
  public float _fadeIn;
  public float _fadeOut;
  public float sustainTime;
}
