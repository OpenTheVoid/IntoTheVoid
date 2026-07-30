// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Effects.Shake
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Motion;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Effects;

public class Shake : Effect
{
  [Tooltip("Specifies which objects to apply the shaking force to.")]
  [HideInInspector]
  [SerializeField]
  protected Shake.ShakeTarget m_Target = Shake.ShakeTarget.Camera | Shake.ShakeTarget.Item | Shake.ShakeTarget.Character;
  [Tooltip("The amount of force to apply to the shake.")]
  [SerializeField]
  protected Vector2 m_Force = new Vector2(0.4f, 0.4f);
  [Tooltip("Should a smooth horizontal force be added? If false a random force between 0 and Force.x will be used.")]
  [SerializeField]
  protected bool m_SmoothHorizontalForce = true;
  [Tooltip("Specifies the probability that a vertical force will be applied.")]
  [SerializeField]
  protected float m_VerticalForceProbability = 0.3f;
  [Tooltip("The amount of time that it takes for the effect to fade out.")]
  [SerializeField]
  protected float m_FadeOutDuration = 4f;
  [Tooltip("Exaggerates or reduces the positional force imposed.")]
  [SerializeField]
  protected float m_PositionalFactor = 1f;
  [Tooltip("Exaggerates or reduces the rotational force imposed.")]
  [SerializeField]
  protected float m_RotationalFactor = 3f;
  [Tooltip("The number of seconds that the effect will last.")]
  [SerializeField]
  protected float m_Duration = 7f;
  private float m_StartTime;
  private Vector3 m_TotalForce;

  public Shake.ShakeTarget Target
  {
    get => this.m_Target;
    set => this.m_Target = value;
  }

  public Vector2 Force
  {
    get => this.m_Force;
    set => this.m_Force = value;
  }

  public bool SmoothHorizontalForce
  {
    get => this.m_SmoothHorizontalForce;
    set => this.m_SmoothHorizontalForce = value;
  }

  public float VerticalForceProbability
  {
    get => this.m_VerticalForceProbability;
    set => this.m_VerticalForceProbability = value;
  }

  public float FadeOutDuration
  {
    get => this.m_FadeOutDuration;
    set => this.m_FadeOutDuration = value;
  }

  public float PositionalFactor
  {
    get => this.m_PositionalFactor;
    set => this.m_PositionalFactor = value;
  }

  public float RotationalFactor
  {
    get => this.m_RotationalFactor;
    set => this.m_RotationalFactor = value;
  }

  public float Duration
  {
    get => this.m_Duration;
    set => this.m_Duration = value;
  }

  public override bool CanStartEffect()
  {
    return this.m_Target != (Shake.ShakeTarget) 0 && base.CanStartEffect();
  }

  protected override void EffectStarted()
  {
    base.EffectStarted();
    this.m_StartTime = Time.unscaledTime;
    this.m_TotalForce = Vector3.zero;
  }

  public override void Update()
  {
    float num = this.m_StartTime + this.m_Duration;
    if ((double) num < (double) Time.unscaledTime)
    {
      this.StopEffect();
    }
    else
    {
      Vector3 zero = Vector3.zero;
      if (this.m_SmoothHorizontalForce)
      {
        zero.x = SmoothRandom.GetVector3Centered(1f).x * this.m_Force.x * Mathf.Min(num - Time.unscaledTime, this.m_FadeOutDuration) * Time.timeScale * this.m_CharacterLocomotion.TimeScale;
      }
      else
      {
        zero.x = Random.Range(-this.m_Force.x, this.m_Force.x) * Mathf.Min(num - Time.unscaledTime, this.m_FadeOutDuration);
        if ((double) Mathf.Sign(this.m_TotalForce.x) == (double) Mathf.Sign(zero.x))
          zero.x = -zero.x;
      }
      if ((double) Random.value <= (double) this.m_VerticalForceProbability)
      {
        zero.y = Random.Range(0.0f, this.m_Force.y) * Mathf.Min(num - Time.unscaledTime, this.m_FadeOutDuration);
        if ((double) Mathf.Sign(this.m_TotalForce.y) == (double) Mathf.Sign(zero.y))
          zero.y = -zero.y;
      }
      this.m_TotalForce += zero;
      if ((this.m_Target & Shake.ShakeTarget.Camera) != (Shake.ShakeTarget) 0 && (Object) this.m_CameraController != (Object) null)
      {
        this.m_CameraController.AddPositionalForce(zero * this.m_PositionalFactor);
        this.m_CameraController.AddRotationalForce(-zero * 2f * this.m_RotationalFactor);
      }
      if ((this.m_Target & Shake.ShakeTarget.Item) != (Shake.ShakeTarget) 0)
      {
        Vector3 vector3_1 = Vector3.forward * zero.x * 0.015f;
        Vector3 vector3_2 = vector3_1;
        vector3_2.Set(zero.y * 2f, -zero.x, zero.x * 2f);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, Vector3, Vector3, bool>((object) this.m_GameObject, "OnAddSecondaryForce", -1, vector3_1, vector3_2, true);
      }
      if ((this.m_Target & Shake.ShakeTarget.Character) == (Shake.ShakeTarget) 0)
        return;
      zero.y = 0.0f;
      this.m_CharacterLocomotion.AddForce(zero * this.m_PositionalFactor);
    }
  }

  public enum ShakeTarget
  {
    Camera = 1,
    Item = 2,
    Character = 4,
  }
}
