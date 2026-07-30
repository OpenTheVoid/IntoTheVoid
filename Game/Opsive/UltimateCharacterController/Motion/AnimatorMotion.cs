// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Motion.AnimatorMotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Motion;

public class AnimatorMotion : ScriptableObject
{
  [Tooltip("An AnimationCurve representing the animations x position.")]
  [SerializeField]
  protected AnimationCurve m_XPosition = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);
  [Tooltip("An AnimationCurve representing the animations y position.")]
  [SerializeField]
  protected AnimationCurve m_YPosition = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);
  [Tooltip("An AnimationCurve representing the animations z position.")]
  [SerializeField]
  protected AnimationCurve m_ZPosition = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);
  [Tooltip("An AnimationCurve representing the animations x euler rotation.")]
  [SerializeField]
  protected AnimationCurve m_XRotation = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);
  [Tooltip("An AnimationCurve representing the animations y euler rotation.")]
  [SerializeField]
  protected AnimationCurve m_YRotation = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);
  [Tooltip("An AnimationCurve representing the animations z euler rotation.")]
  [SerializeField]
  protected AnimationCurve m_ZRotation = AnimationCurve.EaseInOut(0.0f, 0.0f, 5f, 0.0f);

  public AnimationCurve XPosition
  {
    get => this.m_XPosition;
    set => this.m_XPosition = value;
  }

  public AnimationCurve YPosition
  {
    get => this.m_YPosition;
    set => this.m_YPosition = value;
  }

  public AnimationCurve ZPosition
  {
    get => this.m_ZPosition;
    set => this.m_ZPosition = value;
  }

  public AnimationCurve XRotation
  {
    get => this.m_XRotation;
    set => this.m_XRotation = value;
  }

  public AnimationCurve YRotation
  {
    get => this.m_YRotation;
    set => this.m_YRotation = value;
  }

  public AnimationCurve ZRotation
  {
    get => this.m_ZRotation;
    set => this.m_ZRotation = value;
  }

  public void EvaluatePosition(float time, ref Vector3 position)
  {
    position.Set(this.m_XPosition.Evaluate(time), this.m_YPosition.Evaluate(time), this.m_ZPosition.Evaluate(time));
  }

  public void EvaluateRotation(float time, ref Quaternion rotation)
  {
    rotation = Quaternion.Euler(this.m_XRotation.Evaluate(time), this.m_YRotation.Evaluate(time), this.m_ZRotation.Evaluate(time));
  }
}
