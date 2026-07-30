// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.MinMaxFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

[Serializable]
public struct MinMaxFloat(float minValue, float maxValue)
{
  [Tooltip("The minimum Vector3 value.")]
  [SerializeField]
  private float m_MinValue = minValue;
  [Tooltip("The maximum Vector3 value.")]
  [SerializeField]
  private float m_MaxValue = maxValue;

  public float MinValue
  {
    get => this.m_MinValue;
    set => this.m_MinValue = value;
  }

  public float MaxValue
  {
    get => this.m_MaxValue;
    set => this.m_MaxValue = value;
  }

  public float RandomValue => UnityEngine.Random.Range(this.m_MinValue, this.m_MaxValue);
}
