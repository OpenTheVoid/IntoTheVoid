// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.SpawnParticle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class SpawnParticle : CastAction, IMagicObjectAction
{
  [Tooltip("The particle prefab that should be spawned.")]
  [SerializeField]
  protected GameObject m_ParticlePrefab;
  [Tooltip("The positional offset that the particle should be spawned.")]
  [SerializeField]
  protected Vector3 m_PositionOffset;
  [Tooltip("The rotational offset that the particle should be spawned.")]
  [SerializeField]
  protected Vector3 m_RotationOffset;
  [Tooltip("Should the particle be parented to the origin?")]
  [SerializeField]
  protected bool m_ParentToOrigin;
  [Tooltip("Should the directional vector be projected onto the character's normal plane?")]
  [SerializeField]
  protected bool m_ProjectDirectionOnPlane;
  [Tooltip("Should the particle's parent be cleared when the cast stops?")]
  [SerializeField]
  protected bool m_ClearParentOnStop;
  [Tooltip("Should the particle's Length Scale be set?")]
  [SerializeField]
  protected bool m_SetRendererLengthScale;
  [Tooltip("Additional value to add to the particle's Length Scale.")]
  [SerializeField]
  protected float m_AdditionalLength = 0.1f;
  [Tooltip("The layer that the particle should occupy.")]
  [SerializeField]
  protected int m_ParticleLayer = LayerManager.IgnoreRaycast;
  [Tooltip("The duration of the alpha fade in.")]
  [SerializeField]
  protected float m_FadeInDuration;
  [Tooltip("The duration of the alpha fade out.")]
  [SerializeField]
  protected float m_FadeOutDuration;
  [Tooltip("The name of the material's color property.")]
  [SerializeField]
  protected string m_MaterialColorName = "_TintColor";
  [Tooltip("The delta step of the alpha fade.")]
  [SerializeField]
  protected float m_FadeStep = 0.05f;
  private Transform m_Transform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private Transform m_ParticleTransform;
  private ParticleSystem m_ParticleSystem;
  private ParticleSystemRenderer[] m_Renderers;
  private ScheduledEventBase m_FadeEvent;
  private int m_MaterialColorID;
  private bool m_Active;

  public GameObject ParticlePrefab
  {
    get => this.m_ParticlePrefab;
    set
    {
      if (!((UnityEngine.Object) this.m_ParticlePrefab != (UnityEngine.Object) value))
        return;
      this.m_ParticlePrefab = value;
      this.m_Renderers = (ParticleSystemRenderer[]) null;
    }
  }

  public Vector3 PositionOffset
  {
    get => this.m_PositionOffset;
    set => this.m_PositionOffset = value;
  }

  public Vector3 RotationOffset
  {
    get => this.m_RotationOffset;
    set => this.m_RotationOffset = value;
  }

  public bool ParentToOrigin
  {
    get => this.m_ParentToOrigin;
    set => this.m_ParentToOrigin = value;
  }

  public bool ProjectDirectionOnPlane
  {
    get => this.m_ProjectDirectionOnPlane;
    set => this.m_ProjectDirectionOnPlane = value;
  }

  public bool ClearParentOnStop
  {
    get => this.m_ClearParentOnStop;
    set => this.m_ClearParentOnStop = value;
  }

  public bool SetRendererLengthScale
  {
    get => this.m_SetRendererLengthScale;
    set => this.m_SetRendererLengthScale = value;
  }

  public float AdditionalLength
  {
    get => this.m_AdditionalLength;
    set => this.m_AdditionalLength = value;
  }

  public int ParticleLayer
  {
    get => this.m_ParticleLayer;
    set
    {
      this.m_ParticleLayer = value;
      if ((UnityEngine.Object) this.m_ParticleTransform == (UnityEngine.Object) null)
        return;
      this.m_ParticleTransform.SetLayerRecursively(this.m_ParticleLayer);
    }
  }

  public float FadeInDuration
  {
    get => this.m_FadeInDuration;
    set => this.m_FadeInDuration = value;
  }

  public float FadeOutDuration
  {
    get => this.m_FadeOutDuration;
    set => this.m_FadeOutDuration = value;
  }

  public float FadeStep
  {
    get => this.m_FadeStep;
    set => this.m_FadeStep = value;
  }

  public GameObject SpawnedGameObject
  {
    set
    {
      if (this.m_FadeEvent != null)
      {
        SchedulerBase.Cancel(this.m_FadeEvent);
        this.m_FadeEvent = (ScheduledEventBase) null;
        this.SetRendererAlpha(0.0f);
      }
      this.m_ParticleTransform = value.transform;
      this.m_ParticleSystem = GameObjectExtensions.GetCachedComponent<ParticleSystem>(value);
      this.m_Renderers = ((Component) this.m_ParticleSystem).GetComponentsInChildren<ParticleSystemRenderer>();
      this.StartMaterialFade(value);
      this.m_Active = true;
    }
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_Transform = character.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
    this.m_MaterialColorID = Shader.PropertyToID(this.m_MaterialColorName);
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    Vector3 vector3 = MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset);
    if (targetPosition != vector3)
      direction = (targetPosition - vector3).normalized;
    if (this.m_ProjectDirectionOnPlane)
      direction = Vector3.ProjectOnPlane(direction, this.m_CharacterLocomotion.Up);
    if ((double) direction.sqrMagnitude == 0.0)
      direction = this.m_CharacterLocomotion.transform.forward;
    Quaternion quaternion = Quaternion.LookRotation(direction, this.m_CharacterLocomotion.Up) * Quaternion.Euler(this.m_RotationOffset);
    if (this.m_Active)
    {
      if (this.m_SetRendererLengthScale)
        this.SetRendererLength(origin.position, targetPosition);
      if (!this.m_ParentToOrigin)
        this.m_ParticleTransform.position = vector3;
      this.m_ParticleTransform.rotation = quaternion;
    }
    else if ((UnityEngine.Object) this.m_ParticlePrefab == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: A Particle Prefab must be specified.", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      if (this.m_FadeEvent != null)
      {
        SchedulerBase.Cancel(this.m_FadeEvent);
        this.m_FadeEvent = (ScheduledEventBase) null;
        this.SetRendererAlpha(0.0f);
      }
      GameObject particle = ObjectPoolBase.Instantiate(this.m_ParticlePrefab, vector3, quaternion, this.m_ParentToOrigin ? origin : (Transform) null);
      this.m_ParticleTransform = particle.transform;
      this.m_ParticleTransform.SetLayerRecursively(this.m_ParticleLayer);
      this.m_ParticleSystem = GameObjectExtensions.GetCachedComponent<ParticleSystem>(particle);
      if ((UnityEngine.Object) this.m_ParticleSystem == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: A Particle System must be specified on the particle {this.m_ParticlePrefab}.", (UnityEngine.Object) this.m_MagicItem);
      }
      else
      {
        this.m_ParticleSystem.Clear(true);
        this.m_Renderers = (ParticleSystemRenderer[]) null;
        if (this.m_SetRendererLengthScale)
          this.SetRendererLength(origin.position, targetPosition);
        this.StartMaterialFade(particle);
        MagicParticle component = particle.GetComponent<MagicParticle>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
          component.Initialize(this.m_MagicItem, this.m_CastID);
        this.m_Active = true;
      }
    }
  }

  private void SetRendererLength(Vector3 position, Vector3 targetPosition)
  {
    if (this.m_Renderers == null)
      this.m_Renderers = ((Component) this.m_ParticleSystem).GetComponentsInChildren<ParticleSystemRenderer>();
    for (int index = 0; index < this.m_Renderers.Length; ++index)
      this.m_Renderers[index].lengthScale = (position - targetPosition).magnitude + this.m_AdditionalLength;
  }

  private void StartMaterialFade(GameObject particle)
  {
    if ((double) this.m_FadeInDuration <= 0.0)
      return;
    if (this.m_Renderers == null)
      this.m_Renderers = particle.GetComponentsInChildren<ParticleSystemRenderer>();
    this.SetRendererAlpha(0.0f);
    float num = this.m_FadeInDuration / (1f / this.m_FadeStep);
    this.m_FadeEvent = SchedulerBase.Schedule<float, float>(num, new Action<float, float>(this.FadeMaterials), num, 1f);
  }

  private void SetRendererAlpha(float alpha)
  {
    for (int index = 0; index < this.m_Renderers.Length; ++index)
    {
      if (((Renderer) this.m_Renderers[index]).material.HasProperty(this.m_MaterialColorID))
      {
        Color color = ((Renderer) this.m_Renderers[index]).material.GetColor(this.m_MaterialColorID) with
        {
          a = alpha
        };
        ((Renderer) this.m_Renderers[index]).material.SetColor(this.m_MaterialColorID, color);
      }
    }
  }

  private void FadeMaterials(float interval, float targetAlpha)
  {
    bool flag = true;
    for (int index = 0; index < this.m_Renderers.Length; ++index)
    {
      if (((Renderer) this.m_Renderers[index]).material.HasProperty(this.m_MaterialColorID))
      {
        Color color = ((Renderer) this.m_Renderers[index]).material.GetColor(this.m_MaterialColorID);
        color.a = Mathf.MoveTowards(color.a, targetAlpha, this.m_FadeStep);
        ((Renderer) this.m_Renderers[index]).material.SetColor(this.m_MaterialColorID, color);
        if ((double) color.a != (double) targetAlpha)
          flag = false;
      }
    }
    if (flag)
      return;
    this.m_FadeEvent = SchedulerBase.Schedule<float, float>(interval, new Action<float, float>(this.FadeMaterials), interval, targetAlpha);
  }

  public override void WillStop()
  {
    if (!this.m_ClearParentOnStop)
      return;
    ((Component) this.m_ParticleSystem).transform.parent = (Transform) null;
  }

  public override void Stop()
  {
    this.m_ParticleSystem.Stop(true, (ParticleSystemStopBehavior) 1);
    if ((double) this.m_FadeOutDuration > 0.0)
    {
      if (this.m_FadeEvent != null)
      {
        SchedulerBase.Cancel(this.m_FadeEvent);
        this.m_FadeEvent = (ScheduledEventBase) null;
      }
      if (this.m_Renderers == null)
        this.m_Renderers = ((Component) this.m_ParticleSystem).GetComponentsInChildren<ParticleSystemRenderer>();
      float num = this.m_FadeOutDuration / (1f / this.m_FadeStep);
      if ((double) this.m_FadeInDuration == 0.0)
        this.SetRendererAlpha(1f);
      this.m_FadeEvent = SchedulerBase.Schedule<float, float>(num, new Action<float, float>(this.FadeMaterials), num, 0.0f);
    }
    this.m_Active = false;
    base.Stop();
  }

  public override void OnChangePerspectives(Transform origin)
  {
    if (!this.m_Active || (UnityEngine.Object) ((Component) this.m_ParticleSystem).transform.parent == (UnityEngine.Object) origin)
      return;
    Transform transform = ((Component) this.m_ParticleSystem).transform;
    Quaternion localRotation = transform.localRotation;
    Vector3 localScale = transform.localScale;
    transform.parent = origin;
    transform.position = MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset);
    transform.localRotation = localRotation;
    transform.localScale = localScale;
  }
}
