// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.MinMaxVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

[Serializable]
public struct MinMaxVector3
{
  [Tooltip("The minimum Vector3 value.")]
  [SerializeField]
  private Vector3 m_MinValue;
  [Tooltip("The maximum Vector3 value.")]
  [SerializeField]
  private Vector3 m_MaxValue;
  [Tooltip("The minimum magnitude value when determining a random value.")]
  [SerializeField]
  private Vector3 m_MinMagnitude;

  public Vector3 MinValue
  {
    get => this.m_MinValue;
    set => this.m_MinValue = value;
  }

  public Vector3 MaxValue
  {
    get => this.m_MaxValue;
    set => this.m_MaxValue = value;
  }

  public Vector3 MinMagnitude
  {
    get => this.m_MinMagnitude;
    set => this.m_MinMagnitude = value;
  }

  public Vector3 RandomValue
  {
    get
    {
      return Vector3.zero with
      {
        x = this.GetRandomFloat(this.m_MinValue.x, this.m_MaxValue.x, this.m_MinMagnitude.x),
        y = this.GetRandomFloat(this.m_MinValue.y, this.m_MaxValue.y, this.m_MinMagnitude.y),
        z = this.GetRandomFloat(this.m_MinValue.z, this.m_MaxValue.z, this.m_MinMagnitude.z)
      };
    }
  }

  public MinMaxVector3(Vector3 minValue, Vector3 maxValue)
  {
    this.m_MinValue = minValue;
    this.m_MaxValue = maxValue;
    this.m_MinMagnitude = Vector3.zero;
  }

  public MinMaxVector3(Vector3 minValue, Vector3 maxValue, Vector3 minMagnitude)
  {
    this.m_MinValue = minValue;
    this.m_MaxValue = maxValue;
    this.m_MinMagnitude = minMagnitude;
  }

  private float GetRandomFloat(float minValue, float maxValue, float minMagnitude)
  {
    if ((double) minMagnitude == 0.0 || (double) Mathf.Sign(this.m_MinValue.x) == (double) Mathf.Sign(this.m_MaxValue.x))
      return UnityEngine.Random.Range(minValue, maxValue);
    return (double) Mathf.Sign(UnityEngine.Random.Range(this.m_MinValue.x, this.m_MaxValue.x)) > 0.0 ? UnityEngine.Random.Range(minMagnitude, Mathf.Max(minMagnitude, maxValue)) : UnityEngine.Random.Range(-minMagnitude, Mathf.Min(-minMagnitude, minValue));
  }
}
