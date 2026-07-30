// Decompiled with JetBrains decompiler
// Type: EffectObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using FIMSpace;
using FIMSpace.FOptimizing;
using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

#nullable disable
public class EffectObject : BaseObject
{
  private ScaleConstraint _scaleConstraint;
  private ResAsset _assetConfig;
  private CoroutineHandle _activeTimer;
  private CoroutineHandle _destroyTimer;
  private List<Material> materials;
  private HashSet<Material> modelSlotMaterials;
  private Renderer[] modelSlotRenders;
  private Animator[] _animators;
  private TrailRenderer[] _trailRenderers;
  private PerformanceLevel[] _performanceLevel;
  private int _particleSystemsCount;
  private ParticleSystem[] _particleSystems;
  private Renderer[] _renders;
  private JZSDecal[] _jzsDecal;
  private List<EffectData> _elementEffect;
  private HashSet<ParticleSystem> _lightLayerPs;
  private bool _inDelayDestroy;
  private bool _isDestroyed;
  private List<float> _showedAnimStepList;
  private Animator _stepEffectAnimator;
  private EffectPlayableAnimatorBase _playable;
  private float _stepTime;
  private float[] _trailRenderersTimer;
  private float[] _particleSystemsSpeed;
  private Sequence _seq;
  private float lastSpeed = -1f;
  private EffectChange2MainTex _effectColorChanger;
  private Transform oldParent;
  public static readonly int Fog = Shader.PropertyToID("_Fog");
  public static readonly int FadeDistance = Shader.PropertyToID("_FadeDistance");
  private Image[] images;
  private bool _startDelay;
  private static BuffTag[] buffarray = new BuffTag[3]
  {
    BuffTag.EffectTex1,
    BuffTag.EffectTex2,
    BuffTag.EffectTex3
  };
  private List<Transform> s_CachedTransforms;

  public Vector3 posOffset { get; set; } = Vector3.zero;

  public bool delayDestroyIsFollow { get; set; }

  public EffectData effectData { get; private set; }

  public int ExcelID { get; set; }

  public GameObject parent { get; set; }

  public float durationTime { get; set; }

  public bool bfollowPos { get; set; }

  public bool bfollowRotation { get; set; }

  public bool NeedRotationOffset { get; set; }

  public bool bfollowScale { get; set; }

  public bool independent { get; set; }

  public bool bTrail { get; set; }

  public bool forceFollowTeam { get; set; }

  public bool forceFollow { get; set; }

  public BeUnit followUnit { get; set; }

  public GameObject forceFollowObject { get; set; }

  public BeUnit OriginalCreator { get; set; }

  public bool childFollow { get; set; }

  public bool FollowScale { get; set; }

  public float speed { get; set; }

  public bool ignoreGlobalTimeScale { get; set; }

  public bool DistanceCheck { get; set; }

  public float ScreenDistance { get; set; }

  public Follower follow { get; private set; }

  public GameObject FollowRchild { get; set; }

  public bool Invalid => this._isDestroyed || this._inDelayDestroy;

  private static string Path => "Data/Scriptables/CameraShake/";

  public void ExtendLifetime(float extendTime)
  {
    if (this._isDestroyed || this._inDelayDestroy)
      return;
    if ((double) this.durationTime > 0.0)
    {
      this.durationTime += extendTime;
      this._startDelay = true;
    }
    if (this._inDelayDestroy)
    {
      CoroutineHandle destroyTimer = this._destroyTimer;
      Timing.KillCoroutines(this._destroyTimer);
      if ((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null)
        this._destroyTimer = Timing.CallDelayed((float) this._assetConfig.delayDestoryTimer / 1000f + extendTime, new Action(this.InternalDestroy));
    }
    if (this._particleSystems != null && this._particleSystems.Length != 0)
    {
      foreach (ParticleSystem particleSystem in this._particleSystems)
      {
        if (!((UnityEngine.Object) particleSystem == (UnityEngine.Object) null))
        {
          ParticleSystem.MainModule main = particleSystem.main;
          if ((main).duration < 3.4028234663852886E+38)
          {
            ref ParticleSystem.MainModule local = ref main;
            (local).duration = (local).duration + extendTime;
          }
          ParticleSystem.EmissionModule emission = particleSystem.emission;
          if (!(emission).enabled && (UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null && this._assetConfig.disableEmission)
            (emission).enabled = true;
        }
      }
    }
    if (this._seq != null && TweenExtensions.IsActive((Tween) this._seq))
    {
      ResAsset assetConfig = this._assetConfig;
      if ((assetConfig != null ? (assetConfig.AnimationType == ResAsset.AnimationEnum.ParticleFadeOut ? 1 : 0) : 0) != 0)
      {
        TweenExtensions.Kill((Tween) this._seq);
        this._seq = (Sequence) null;
      }
    }
    if (this._trailRenderers == null)
      return;
    for (int index = 0; index < this._trailRenderers.Length; ++index)
    {
      TrailRenderer trailRenderer = this._trailRenderers[index];
      if (!((UnityEngine.Object) trailRenderer == (UnityEngine.Object) null) && !trailRenderer.enabled)
      {
        trailRenderer.enabled = true;
        trailRenderer.time = this._trailRenderersTimer[index];
      }
    }
  }

  private void Update()
  {
    if (this._isDestroyed)
    {
      if (!(bool) (UnityEngine.Object) this.Entity)
        return;
      this.effectData?.InternalRecycle();
    }
    else
    {
      float num1 = this.ignoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale;
      BeUnit originalCreator1 = this.OriginalCreator;
      float num2 = (originalCreator1 != null ? (originalCreator1.IgnoreGlobalTimeScale ? 1 : 0) : 0) != 0 ? 1f : num1;
      BeUnit originalCreator2 = this.OriginalCreator;
      float num3 = (originalCreator2 != null ? originalCreator2.LocalTimeScale : 1f) * num2;
      this.UpdateDelayDestroy(Time.deltaTime * num3);
      if (this._showedAnimStepList != null && ((bool) (UnityEngine.Object) this._stepEffectAnimator || this._playable is EffectTriggerPlayableAnimator))
      {
        if (this._inDelayDestroy)
        {
          int count = this._showedAnimStepList.Count;
          if (count <= 0 || (double) this._showedAnimStepList[count - 1] >= 0.0)
          {
            this._showedAnimStepList.Add(float.MinValue);
            this._stepTime = 0.0f;
          }
        }
        this._stepTime += Time.deltaTime * num3;
        foreach (KeyValuePair<float, string> keyValuePair in this._assetConfig.AnimationStepData)
        {
          if (!string.IsNullOrEmpty(keyValuePair.Value) && !this._showedAnimStepList.Contains(keyValuePair.Key) && (double) keyValuePair.Key >= 0.0 != this._inDelayDestroy && (double) this._stepTime >= (double) Math.Abs(keyValuePair.Key))
          {
            if ((bool) (UnityEngine.Object) this._stepEffectAnimator)
              this._stepEffectAnimator.SetTrigger(keyValuePair.Value);
            if (this._playable is EffectTriggerPlayableAnimator playable)
              playable.PlayByTriggerName(keyValuePair.Value);
            this._showedAnimStepList.Add(keyValuePair.Key);
          }
        }
      }
      if ((double) Math.Abs(this.lastSpeed - num3 * this.speed) < 0.0099999997764825821)
        return;
      this.lastSpeed = num3 * this.speed;
      if (this._particleSystems == null)
        return;
      for (int index = 0; index < this._particleSystemsCount; ++index)
        this._particleSystems[index].playbackSpeed = this._particleSystemsSpeed[index] * num3 * this.speed;
      if (this._animators == null)
        return;
      foreach (Animator animator in this._animators)
        animator.speed = num3 * this.speed;
    }
  }

  protected internal override void OnPreLoad(object userData)
  {
    base.OnPreLoad(userData);
    if (!(userData is EffectData reference))
      return;
    ((IReference) reference).Release();
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this._jzsDecal = this.gameObject.GetComponentsInChildren<JZSDecal>();
    this._playable = this.gameObject.GetComponent<EffectPlayableAnimatorBase>();
    this.FindComponent_ParticleSystem();
    this.FindComponent_Animator();
    this.FindComponent_TrailRenderers();
    this.FindComponent_Renders();
    this.FindComponent_ScaleConstraint();
    this.FindComponent_Follower();
    this.FindComponent_PerformanceLevel();
    this.FindComponent_ColorChanger();
  }

  private void FindComponent_Optimizer2()
  {
    Optimizer2 component = this.gameObject.GetComponent<Optimizer2>();
    if (!(bool) (UnityEngine.Object) component || !component.enabled || component.LODLevels < 3)
      return;
    component.EditorResetLODValues();
    if (component.LODPercent == null || component.LODPercent.Count <= 0)
      return;
    component.LODPercent[0] = 1f / 1000f / component.MaxDistance;
  }

  private void FindComponent_PerformanceLevel()
  {
    if (this._performanceLevel != null)
      return;
    this._performanceLevel = this.gameObject.GetComponentsInChildren<PerformanceLevel>();
    this.PerformanceLevelChange();
  }

  private void FindComponent_ColorChanger()
  {
    if (!((UnityEngine.Object) this._effectColorChanger == (UnityEngine.Object) null))
      return;
    this._effectColorChanger = this.gameObject.GetComponent<EffectChange2MainTex>();
  }

  private void PerformanceLevelChange()
  {
    if (this._performanceLevel == null)
      return;
    foreach (PerformanceLevel performanceLevel in this._performanceLevel)
      performanceLevel.SetActiveByLevel(QualityManager.SceneLevel);
  }

  private void FindComponent_Follower()
  {
    this.follow = this.gameObject.SafeAddComponent<Follower>();
    this.follow.enabled = false;
  }

  private void FindComponent_ScaleConstraint()
  {
    this._scaleConstraint = this.gameObject.SafeAddComponent<ScaleConstraint>();
    this._scaleConstraint.enabled = false;
    this._scaleConstraint.weight = 0.0f;
  }

  private void FindComponent_Renders()
  {
    if (this._renders != null)
      return;
    if (this.DistanceCheck)
      this.materials = new List<Material>(this._particleSystemsCount);
    this._renders = new Renderer[this._particleSystemsCount];
    for (int index = 0; index < this._particleSystemsCount; ++index)
    {
      this._renders[index] = ((Component) this._particleSystems[index]).GetComponent<Renderer>();
      if ((UnityEngine.Object) this._renders[index] == (UnityEngine.Object) null)
      {
        LogManager.LogError($"{this.gameObject.name}上{((UnityEngine.Object) this._particleSystems[index]).name}缺少Renderer组件");
      }
      else
      {
        if (this.DistanceCheck)
          this.materials.AddRange((IEnumerable<Material>) this._renders[index].materials);
        this._renders[index].enabled = true;
      }
    }
  }

  private void FindComponent_TrailRenderers()
  {
    if (this._trailRenderers != null)
      return;
    this._trailRenderers = this.gameObject.GetComponentsInChildren<TrailRenderer>();
    this._trailRenderersTimer = new float[this._trailRenderers.Length];
    for (int index = 0; index < this._trailRenderers.Length; ++index)
      this._trailRenderersTimer[index] = this._trailRenderers[index].time;
  }

  private void FindComponent_Animator()
  {
    if (this._animators != null)
      return;
    this._animators = this.transform.GetComponentsInChildren<Animator>(true);
  }

  private void FindComponent_ParticleSystem()
  {
    if (this._particleSystems != null)
      return;
    this._particleSystems = this.gameObject.GetComponentsInChildren<ParticleSystem>();
    this._particleSystemsCount = this._particleSystems.Length;
    this._particleSystemsSpeed = new float[this._particleSystemsCount];
    this._lightLayerPs = new HashSet<ParticleSystem>();
    for (int index = 0; index < this._particleSystemsCount; ++index)
    {
      ParticleSystem particleSystem = this._particleSystems[index];
      this._particleSystemsSpeed[index] = particleSystem.playbackSpeed;
      if (((Component) particleSystem).gameObject.layer == LayerManager.LightVisualEffect)
        this._lightLayerPs.Add(particleSystem);
      ParticleSystem.MainModule main = particleSystem.main;
      if ((main).playOnAwake)
      {
        particleSystem.Simulate(0.1f);
        particleSystem.Play();
      }
    }
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    if (this.SetData(userData))
      return;
    EffectData effectData1 = this.effectData;
    EffectCompose effectCompose;
    int num;
    if (effectData1 == null)
    {
      num = 0;
    }
    else
    {
      effectCompose = effectData1.EffectCompose;
      num = effectCompose.NotActive ? 1 : 0;
    }
    if (num != 0)
      this.Visible = false;
    this.LOG_EffectShow();
    this.RefreshEffectPropertity();
    this.effectData.BeObject = this;
    this.effectData.InvokeEffectCompose(this);
    this.effectData.InvokeCallback(this);
    EffectData effectData2 = this.effectData;
    if (effectData2 != null)
    {
      effectCompose = effectData2.EffectCompose;
      effectCompose.CreateAsyncEnd(this);
    }
    this.SetFollowParent();
    this.StartDelayDestroy();
    this.SetEffectColor();
    if (!(bool) (UnityEngine.Object) this._playable)
      return;
    this._playable.Init();
  }

  private void SetVisibleWithFollow()
  {
    if ((this.followUnit == null ? 1 : (this.followUnit.EffectVisible ? 1 : 0)) != 0)
    {
      if (this.Visible)
      {
        this.Visible = false;
        this.Visible = true;
      }
      else
        this.Visible = true;
    }
    else
      this.Visible = false;
  }

  private void RefreshEffectPropertity()
  {
    this._isDestroyed = false;
    this._inDelayDestroy = false;
    this._stepTime = 0.0f;
  }

  private bool SetData(object userData)
  {
    this.effectData = userData as EffectData;
    if (this.effectData != null)
      return false;
    LogManager.LogError("Entity data is invalid.");
    return true;
  }

  private void LOG_EffectShow()
  {
  }

  protected internal override void OnShowNextFrame(object userData)
  {
    if (this._isDestroyed)
      return;
    this.OnObjectCreate();
  }

  public override void OnObjectCreate()
  {
    this.InitResAsset();
    this.ShowJzsDecal();
    this.effectData?.InvokeNextFrameCallback(this);
    this.SetMaterialDistanceCheck();
    this.SetParent();
    this.InitTrails();
    this.ResetTrailRenderers();
    EffectData effectData = this.effectData;
    if ((effectData != null ? (effectData.EffectCompose.NotActive ? 1 : 0) : 0) != 0)
      return;
    this.ResetChildAnimator(false);
    this.ResetChildAnimator(true);
    this.SetVisibleWithFollow();
  }

  private void SetMaterialDistanceCheck()
  {
    if (!this.DistanceCheck || this.materials == null)
      return;
    foreach (Material material in this.materials)
    {
      if ((UnityEngine.Object) material != (UnityEngine.Object) null && material.HasProperty(EffectObject.Fog))
        material.SetFloat(EffectObject.Fog, this.DistanceCheck ? 1f : 0.0f);
      if ((UnityEngine.Object) material != (UnityEngine.Object) null && material.HasProperty(EffectObject.FadeDistance))
        material.SetFloat(EffectObject.FadeDistance, this.ScreenDistance);
    }
  }

  private void SetParent()
  {
    if (!((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null) || !this._assetConfig.isScreenEffect)
      return;
    Transform screenEffectCanvas = Singleton<SkillUIManager>.GetInstance().GetScreenEffectCanvas();
    if (!(bool) (UnityEngine.Object) screenEffectCanvas)
      return;
    this.oldParent = this.transform.parent;
    this.transform.SetParent(screenEffectCanvas);
    this.transform.localPosition = Vector3.zero;
    this.transform.localScale = Vector3.one;
    if (this.s_CachedTransforms == null)
    {
      this.s_CachedTransforms = new List<Transform>();
      this.gameObject.GetComponentsInChildren<Transform>(true, this.s_CachedTransforms);
    }
    for (int index = 0; index < this.s_CachedTransforms.Count; ++index)
      this.s_CachedTransforms[index].gameObject.layer = LayerManager.UI;
  }

  private void ShowJzsDecal()
  {
    if (this._jzsDecal == null)
      return;
    foreach (JZSDecal jzsDecal in this._jzsDecal)
    {
      if (!((UnityEngine.Object) jzsDecal == (UnityEngine.Object) null) && !((UnityEngine.Object) jzsDecal.gameObject == (UnityEngine.Object) null))
        jzsDecal.Reset();
    }
  }

  public void EntityDestroyEffect()
  {
    if ((bool) (UnityEngine.Object) this.follow && !this.delayDestroyIsFollow)
      this.follow.constraintActive = false;
    this.OnObjectRecycle();
  }

  public override void OnObjectRecycle()
  {
    if (this._isDestroyed || (UnityEngine.Object) this == (UnityEngine.Object) null || (UnityEngine.Object) this.gameObject == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null && this._assetConfig.delayDestory)
    {
      if (this._assetConfig.disableEmission)
      {
        foreach (ParticleSystem particleSystem in this._particleSystems)
        {
          if ((bool) (UnityEngine.Object) particleSystem)
          {
            ParticleSystem.EmissionModule emission = particleSystem.emission;
            (emission).enabled = false;
          }
        }
      }
      if (this._assetConfig.AnimationType == ResAsset.AnimationEnum.UIFadeOut)
      {
        if (this.images == null)
          this.images = this.GetComponentsInChildren<Image>();
        if (!LinqExtensions.IsNullOrEmpty<Image>((IList<Image>) this.images))
        {
          foreach (Image image1 in this.images)
          {
            Image image = image1;
            Color startColor = image.color;
            TweenSettingsExtensions.OnComplete<TweenerCore<Color, Color, ColorOptions>>(DOTweenModuleUI.DOFade(image, 0.0f, (float) this._assetConfig.delayDestoryTimer / 1000f), new TweenCallback(Complete));

            void Complete() => Timing.CallDelayed(0.1f, (Action) (() => image.color = startColor));
          }
        }
      }
      else if (this._assetConfig.AnimationType == ResAsset.AnimationEnum.ParticleFadeOut)
      {
        if (this._seq != null)
        {
          if (TweenExtensions.IsActive((Tween) this._seq))
            TweenExtensions.Restart((Tween) this._seq);
          else
            this.CreateParticleFadeOut();
        }
        else
          this.CreateParticleFadeOut();
      }
      if (this._assetConfig.disableTrail)
        this.ClearTrailRenderers();
      this.Visible = true;
      this._inDelayDestroy = true;
      if ((bool) (UnityEngine.Object) this.follow && !this.delayDestroyIsFollow)
        this.follow.Destroy();
      Timing.KillCoroutines(this._destroyTimer);
      this._destroyTimer = Timing.CallDelayed((float) this._assetConfig.delayDestoryTimer / 1000f, new Action(this.InternalDestroy));
    }
    else
      this.InternalDestroy();
  }

  private void CreateParticleFadeOut()
  {
    this.ResetSeq();
    this._seq = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    foreach (ParticleSystem particleSystem in this._particleSystems)
    {
      ParticleSystem particle = particleSystem;
      if ((bool) (UnityEngine.Object) particle)
      {
        ParticleSystem.MainModule main = particle.main;
        ParticleSystem.MinMaxGradient startColor1 = (main).startColor;
        float startColor = (startColor1).color.a;
        float duration = Math.Max(0.0f, (float) (((double) this._assetConfig.delayDestoryTimer - 200.0) / 1000.0));
        TweenSettingsExtensions.Insert(this._seq, 0.0f, (Tween) DOTween.To(new DOSetter<float>(UpdateColorA), startColor, 0.0f, duration));
        TweenSettingsExtensions.InsertCallback(this._seq, duration + 0.1f, new TweenCallback(Delay));

        void Delay()
        {
          if ((UnityEngine.Object) particle == (UnityEngine.Object) null || (UnityEngine.Object) ((Component) particle).gameObject == (UnityEngine.Object) null)
            return;
          ParticleSystem.MainModule main = particle.main;
          ref ParticleSystem.MainModule local = ref main;
          ParticleSystem.MinMaxGradient startColor1 = (main).startColor;
          double r = (double) (startColor1).color.r;
          ParticleSystem.MinMaxGradient startColor2 = (main).startColor;
          double g = (double) (startColor2).color.g;
          ParticleSystem.MinMaxGradient startColor3 = (main).startColor;
          double b = (double) (startColor3).color.b;
          double a = (double) startColor;
          ParticleSystem.MinMaxGradient minMaxGradient = new ParticleSystem.MinMaxGradient(new Color((float) r, (float) g, (float) b, (float) a));
          (local).startColor = minMaxGradient;
        }
      }

      void UpdateColorA(float colorA)
      {
        ParticleSystem.MainModule main = particle.main;
        ref ParticleSystem.MainModule local = ref main;
        ParticleSystem.MinMaxGradient startColor = (main).startColor;
        double r = (double) (startColor).color.r;
        startColor = (main).startColor;
        double g = (double) (startColor).color.g;
        startColor = (main).startColor;
        double b = (double) (startColor).color.b;
        double a = (double) colorA;
        ParticleSystem.MinMaxGradient minMaxGradient = (new Color((float) r, (float) g, (float) b, (float) a));
        (local).startColor = minMaxGradient;
      }
    }
    TweenExtensions.Play<Sequence>(this._seq);
  }

  private void StartDelayDestroy()
  {
    if ((double) this.durationTime <= 0.0)
      return;
    this._startDelay = true;
  }

  public void SetEffectColor()
  {
    if ((UnityEngine.Object) this._effectColorChanger == (UnityEngine.Object) null)
      return;
    BuffTag buffTag1 = BuffTag.Null;
    foreach (BuffTag buffTag2 in EffectObject.buffarray)
    {
      BeUnit originalCreator = this.OriginalCreator;
      if ((originalCreator != null ? (originalCreator.HasTag(buffTag2) ? 1 : 0) : 0) != 0)
      {
        buffTag1 = buffTag2;
        break;
      }
    }
    if (buffTag1 == BuffTag.Null)
      this._effectColorChanger.ResetToOriginalTextures();
    else
      this._effectColorChanger.ApplyColorChange(buffTag1);
  }

  public void ResetEffectColor()
  {
    if ((UnityEngine.Object) this._effectColorChanger == (UnityEngine.Object) null)
      return;
    this._effectColorChanger.ResetToOriginalTextures();
  }

  private void UpdateDelayDestroy(float timer)
  {
    if (!this._startDelay)
      return;
    if ((double) this.durationTime <= 0.0)
    {
      this._startDelay = false;
      this.OnObjectRecycle();
    }
    else
      this.durationTime -= timer;
  }

  public void ResetDelayTime(float durTime)
  {
    if (this._isDestroyed || (double) durTime < 0.0)
      return;
    this.durationTime = durTime;
    this.StartDelayDestroy();
  }

  private void InitTrails()
  {
    foreach (ParticleSystem particleSystem in this._particleSystems)
    {
      if (!((UnityEngine.Object) particleSystem == (UnityEngine.Object) null) && !((UnityEngine.Object) ((Component) particleSystem).gameObject == (UnityEngine.Object) null))
      {
        if ((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null && this._assetConfig.disableEmission)
        {
          ParticleSystem.EmissionModule emission = particleSystem.emission;
          (emission).enabled = true;
        }
        particleSystem.Stop();
        particleSystem.Clear();
        particleSystem.Play();
      }
    }
    if (this._renders != null)
    {
      foreach (Renderer render in this._renders)
      {
        if (!((UnityEngine.Object) render == (UnityEngine.Object) null) && !((UnityEngine.Object) render.gameObject == (UnityEngine.Object) null))
          render.enabled = true;
      }
    }
    this.ClearTrailRenderers();
  }

  private void ClearTrailRenderers()
  {
    if (this._trailRenderers == null)
      return;
    foreach (TrailRenderer trailRenderer in this._trailRenderers)
    {
      if (!((UnityEngine.Object) trailRenderer == (UnityEngine.Object) null) && !((UnityEngine.Object) trailRenderer.gameObject == (UnityEngine.Object) null))
      {
        trailRenderer.time = -1f;
        trailRenderer.Clear();
        trailRenderer.enabled = false;
      }
    }
  }

  private void ResetTrailRenderers()
  {
    if (this._trailRenderers == null)
      return;
    for (int index = 0; index < this._trailRenderers.Length; ++index)
    {
      TrailRenderer trailRenderer = this._trailRenderers[index];
      if (!((UnityEngine.Object) trailRenderer == (UnityEngine.Object) null) && !((UnityEngine.Object) trailRenderer.gameObject == (UnityEngine.Object) null))
      {
        trailRenderer.enabled = true;
        trailRenderer.time = this._trailRenderersTimer[index];
      }
    }
  }

  private void ResetChildAnimator(bool active)
  {
    Animator[] animators = this._animators;
    if ((animators != null ? (animators.Length != 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (Animator animator in this._animators)
    {
      if ((bool) (UnityEngine.Object) animator)
        animator.gameObject.CustomActive(active);
    }
  }

  private void InternalDestroy()
  {
    this._startDelay = false;
    this._inDelayDestroy = false;
    this._isDestroyed = true;
    this.ClearTrailRenderers();
    this.PlayEndConfigAnimation();
    this.DestroyPendant();
    this.DestroyElementEffect();
    this.StopParticleSystems();
    this.EnableRender(false);
    Timing.KillCoroutines(this._activeTimer);
    Timing.KillCoroutines(this._destroyTimer);
    this.ResetSeq();
    this.ResetFollow();
    this.ResetScaleConstraint();
    this.ResetAnimStep();
    this.ResetParent();
    if (!(bool) (UnityEngine.Object) this._playable)
      return;
    this._playable.StopAnimation();
  }

  private void ResetSeq()
  {
    if (this._seq != null && TweenExtensions.IsActive((Tween) this._seq))
      TweenExtensions.Kill((Tween) this._seq);
    this._seq = (Sequence) null;
  }

  private void ResetFollow()
  {
    if (!(bool) (UnityEngine.Object) this.follow)
      return;
    this.follow.Destroy();
  }

  private void ResetScaleConstraint()
  {
    if (!(bool) (UnityEngine.Object) this._scaleConstraint)
      return;
    this._scaleConstraint.weight = 0.0f;
    this._scaleConstraint.constraintActive = false;
  }

  private void ResetAnimStep() => this._showedAnimStepList?.Clear();

  private void ResetParent()
  {
    if (!((UnityEngine.Object) this.oldParent != (UnityEngine.Object) null))
      return;
    this.transform.SetParent(this.oldParent);
  }

  private void EnableRender(bool enabled)
  {
    if (this._renders == null)
      return;
    foreach (Renderer render in this._renders)
    {
      if (!((UnityEngine.Object) render == (UnityEngine.Object) null) && !((UnityEngine.Object) render.gameObject == (UnityEngine.Object) null))
        render.enabled = enabled;
    }
  }

  private void StopParticleSystems()
  {
    if (this._particleSystems == null)
      return;
    for (int index = 0; index < this._particleSystemsCount; ++index)
    {
      ParticleSystem particleSystem = this._particleSystems[index];
      if (!((UnityEngine.Object) particleSystem == (UnityEngine.Object) null) && !((UnityEngine.Object) ((Component) particleSystem).gameObject == (UnityEngine.Object) null) && particleSystem.isPlaying)
      {
        particleSystem.Stop(true, (ParticleSystemStopBehavior) 1);
        particleSystem.Clear();
      }
    }
  }

  private void DestroyElementEffect()
  {
    if (this._elementEffect == null)
      return;
    foreach (EffectData effectData in this._elementEffect)
      effectData?.BeObject.InternalDestroy();
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.modelSlotMaterials = (HashSet<Material>) null;
    this.modelSlotRenders = (Renderer[]) null;
    this.materials = (List<Material>) null;
    this._renders = (Renderer[]) null;
    if (this._particleSystems != null)
    {
      for (int index = 0; index < this._particleSystemsCount; ++index)
        this._particleSystems[index] = (ParticleSystem) null;
      this._particleSystems = (ParticleSystem[]) null;
    }
    this._particleSystemsSpeed = (float[]) null;
    this._lightLayerPs?.Clear();
    this._lightLayerPs = (HashSet<ParticleSystem>) null;
    if (this._animators != null)
    {
      for (int index = 0; index < this._animators.Length; ++index)
        this._animators[index] = (Animator) null;
      this._animators = (Animator[]) null;
    }
    this._stepEffectAnimator = (Animator) null;
    this._playable = (EffectPlayableAnimatorBase) null;
    if (this._trailRenderers != null)
    {
      for (int index = 0; index < this._trailRenderers.Length; ++index)
        this._trailRenderers[index] = (TrailRenderer) null;
      this._trailRenderers = (TrailRenderer[]) null;
    }
    this._trailRenderersTimer = (float[]) null;
    if (this._jzsDecal != null)
    {
      for (int index = 0; index < this._jzsDecal.Length; ++index)
        this._jzsDecal[index] = (JZSDecal) null;
      this._jzsDecal = (JZSDecal[]) null;
    }
    this._scaleConstraint = (ScaleConstraint) null;
    if (this._seq != null && TweenExtensions.IsActive((Tween) this._seq))
    {
      TweenExtensions.Kill((Tween) this._seq);
      this._seq = (Sequence) null;
    }
    Timing.KillCoroutines(this._activeTimer);
    Timing.KillCoroutines(this._destroyTimer);
    if ((UnityEngine.Object) this.follow != (UnityEngine.Object) null)
    {
      this.follow.Destroy();
      this.follow = (Follower) null;
    }
    if (this._elementEffect != null)
    {
      for (int index = 0; index < this._elementEffect.Count; ++index)
      {
        EffectData effectData = this._elementEffect[index];
        if (effectData != null && (UnityEngine.Object) effectData.BeObject != (UnityEngine.Object) null)
          effectData.BeObject = (EffectObject) null;
        this._elementEffect[index] = (EffectData) null;
      }
      this._elementEffect.Clear();
      this._elementEffect = (List<EffectData>) null;
    }
    this.effectData = (EffectData) null;
    this._assetConfig = (ResAsset) null;
    this._showedAnimStepList?.Clear();
    this._showedAnimStepList = (List<float>) null;
    if (this.s_CachedTransforms != null)
    {
      this.s_CachedTransforms.Clear();
      this.s_CachedTransforms = (List<Transform>) null;
    }
    if (this.images != null)
    {
      for (int index = 0; index < this.images.Length; ++index)
        this.images[index] = (Image) null;
      this.images = (Image[]) null;
    }
    this.oldParent = (Transform) null;
    this.parent = (GameObject) null;
    this.forceFollowObject = (GameObject) null;
    this.followUnit = (BeUnit) null;
    this.OriginalCreator = (BeUnit) null;
  }

  private void DestroyPendant()
  {
    if (!((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null) || this._assetConfig.onDestoryCreatPendant == null || !((UnityEngine.Object) this._assetConfig.onDestoryCreatPendant.pendant != (UnityEngine.Object) null))
      return;
    ChildEffect destoryCreatPendant = this._assetConfig.onDestoryCreatPendant;
    GameObject effectObj = UnityEngine.Object.Instantiate<GameObject>(destoryCreatPendant.pendant);
    effectObj.transform.localPosition = destoryCreatPendant.followPos ? this.gameObject.transform.position + destoryCreatPendant.posOffset : Vector3.zero + destoryCreatPendant.posOffset;
    effectObj.transform.rotation = destoryCreatPendant.followRot ? this.gameObject.transform.rotation : effectObj.transform.rotation;
    effectObj.transform.localScale = destoryCreatPendant.followScale ? this.gameObject.transform.localScale * destoryCreatPendant.scale : effectObj.transform.localScale * destoryCreatPendant.scale;
    Timing.CallDelayed((float) destoryCreatPendant.delayDestoryTimer / 1000f, (Action) (() => UnityEngine.Object.Destroy((UnityEngine.Object) effectObj)));
  }

  private void SetFollowParent()
  {
    if ((UnityEngine.Object) this.gameObject == (UnityEngine.Object) null)
      return;
    if (this.forceFollowTeam)
    {
      if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      {
        this.follow.SetFollowTeam(false);
      }
      else
      {
        this.follow.SetFollowTeam(true);
        this.forceFollowObject = Singleton<TeamManager>.instance.TeamUnit.beObject.gameObject;
      }
    }
    if (!this.forceFollow && this.independent)
    {
      this.transform.position += this.posOffset;
    }
    else
    {
      if ((UnityEngine.Object) this.follow == (UnityEngine.Object) null)
        return;
      GameObject gameObject = this.forceFollowObject;
      if (this.forceFollow)
        gameObject = this.forceFollowObject;
      else if (!this.independent)
        gameObject = this.parent;
      if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
        return;
      this.follow.enabled = true;
      this.follow.constraintActive = true;
      Quaternion rotation = Quaternion.Euler(this.transform.rotation.eulerAngles - gameObject.transform.rotation.eulerAngles);
      this.follow.SetFollow(gameObject.transform, this.childFollow, this.bTrail ? Follower.FollowType.Update : Follower.FollowType.LateUpdate, this.FollowRchild);
      this.follow.SetFollow(true, this.bfollowRotation);
      this.follow.SetTranslationOffset(this.posOffset);
      this.follow.SetRotationOffset(rotation, this.NeedRotationOffset);
      if (!((UnityEngine.Object) this._assetConfig != (UnityEngine.Object) null))
        return;
      this.follow.SetPositionSmoothing(this._assetConfig.PositionSmoothing);
      this.follow.SetRotationSmoothing(this._assetConfig.RotationSmoothing);
      this.follow.SetPosLock(this._assetConfig.LockPosX, this._assetConfig.LockPosY, this._assetConfig.LockPosZ);
      this.follow.SetRotLock(this._assetConfig.LockRotX, this._assetConfig.LockRotY, this._assetConfig.LockRotZ);
    }
  }

  private void FollowTargetVisibleChange(bool visible) => this.Visible = visible;

  public void ResetFollowRotOffset(Quaternion quaternion)
  {
    if ((UnityEngine.Object) this.follow == (UnityEngine.Object) null || !this.forceFollow && this.independent)
      return;
    GameObject gameObject = this.forceFollowObject;
    if (this.forceFollow)
      gameObject = this.forceFollowObject;
    else if (!this.independent)
      gameObject = this.parent;
    if (!(bool) (UnityEngine.Object) gameObject)
      return;
    Quaternion rotation1 = this.transform.rotation;
    Vector3 eulerAngles1 = rotation1.eulerAngles;
    rotation1 = gameObject.transform.rotation;
    Vector3 eulerAngles2 = rotation1.eulerAngles;
    Quaternion rotation2 = Quaternion.Euler(eulerAngles1 - eulerAngles2);
    this.transform.rotation = quaternion;
    this.follow.SetRotationOffset(rotation2);
  }

  public void ResetFollowPosOffset(Vector3 posOffset, bool childFollow)
  {
    if ((UnityEngine.Object) this.follow == (UnityEngine.Object) null || !this.forceFollow && this.independent)
      return;
    this.follow.SetTranslationOffset(posOffset);
  }

  private void SetFollowScale()
  {
    if (!((UnityEngine.Object) this != (UnityEngine.Object) null) || !((UnityEngine.Object) this.parent != (UnityEngine.Object) null) || !this.bfollowScale || !((UnityEngine.Object) this.gameObject != (UnityEngine.Object) null))
      return;
    Vector3 localScale1 = this.gameObject.transform.localScale;
    this._scaleConstraint = this.gameObject.SafeAddComponent<ScaleConstraint>();
    if (this.FollowScale)
      this._scaleConstraint.enabled = true;
    this._scaleConstraint.scaleOffset = localScale1;
    ConstraintSource source = new ConstraintSource()
    {
      sourceTransform = this.parent.transform,
      weight = 1f
    };
    for (int index = 0; index < this._scaleConstraint.sourceCount; ++index)
      this._scaleConstraint.RemoveSource(0);
    this._scaleConstraint.AddSource(source);
    this._scaleConstraint.weight = 1f;
    this._scaleConstraint.constraintActive = true;
    Vector3 vector3 = this.gameObject.transform.localScale;
    Vector3 localScale2 = this.parent.transform.localScale;
    vector3 = new Vector3(vector3.x * localScale2.x, vector3.y * localScale2.y, vector3.z * localScale2.z);
    this.gameObject.transform.localScale = vector3;
  }

  private void InitResAsset()
  {
    this._assetConfig = Singleton<EffectManager>.GetInstance().GetData(this.ExcelID);
    if ((UnityEngine.Object) this._assetConfig == (UnityEngine.Object) null)
      return;
    if (this._assetConfig.isScreenEffect && this.OriginalCreator.IsNetworkedPlayer())
      this._isDestroyed = true;
    if (this._isDestroyed)
      return;
    this.posOffset += this._assetConfig.posOffset;
    switch (this._assetConfig.rotaitionType)
    {
      case RotationType.Replace:
        this.gameObject.transform.localEulerAngles = this._assetConfig.rotationOffset;
        break;
      case RotationType.RandomAngle:
        Vector3 rotationOffset = this._assetConfig.rotationOffset;
        if (!rotationOffset.VIsZero())
        {
          this.gameObject.transform.localEulerAngles = this.gameObject.transform.localEulerAngles + new Vector3(UnityEngine.Random.Range(-rotationOffset.x, rotationOffset.x), UnityEngine.Random.Range(-rotationOffset.y, rotationOffset.y), UnityEngine.Random.Range(-rotationOffset.z, rotationOffset.z));
          break;
        }
        break;
    }
    if (this._assetConfig.PlayStepAni)
    {
      Dictionary<float, string> animationStepData = this._assetConfig.AnimationStepData;
      // ISSUE: explicit non-virtual call
      if ((animationStepData != null ? ((animationStepData.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        this._stepEffectAnimator = this.gameObject.GetComponent<Animator>();
        if ((bool) (UnityEngine.Object) this._stepEffectAnimator || (bool) (UnityEngine.Object) this._playable)
        {
          if ((bool) (UnityEngine.Object) this._stepEffectAnimator)
            this._stepEffectAnimator.enabled = true;
          if ((bool) (UnityEngine.Object) this._playable)
            this._playable.enabled = true;
          this._showedAnimStepList = new List<float>(this._assetConfig.AnimationStepData.Count);
        }
      }
    }
    switch (this._assetConfig.scaleType)
    {
      case ScaleType.None:
        if (this._assetConfig.delayCreate)
        {
          this.Visible = false;
          Timing.KillCoroutines(this._activeTimer);
          this._activeTimer = Timing.CallDelayed((float) this._assetConfig.delayCreateTimer / 1000f, (Action) (() =>
          {
            if (this._isDestroyed)
              return;
            this.Visible = true;
            this.PlayStartConfigAnimation();
          }));
        }
        else
          this.PlayStartConfigAnimation();
        this.bTrail = this._assetConfig.bTrail;
        break;
      case ScaleType.Add:
        this.gameObject.transform.localScale += this._assetConfig.scale;
        goto case ScaleType.None;
      case ScaleType.Mult:
        Vector3 one = Vector3.one;
        Vector3 localScale = this.gameObject.transform.localScale;
        one.x = localScale.x * this._assetConfig.scale.x;
        one.y = localScale.y * this._assetConfig.scale.y;
        one.z = localScale.z * this._assetConfig.scale.z;
        this.gameObject.transform.localScale = one;
        goto case ScaleType.None;
      case ScaleType.Replace:
        this.gameObject.transform.localScale = this._assetConfig.scale;
        goto case ScaleType.None;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public void Replay()
  {
    if (this._isDestroyed)
      return;
    if (this._particleSystems != null)
    {
      foreach (ParticleSystem particleSystem in this._particleSystems)
      {
        if ((UnityEngine.Object) particleSystem != (UnityEngine.Object) null && (UnityEngine.Object) ((Component) particleSystem).gameObject != (UnityEngine.Object) null)
        {
          particleSystem.Stop(true, (ParticleSystemStopBehavior) 0);
          particleSystem.Play();
        }
      }
    }
    if (this._animators != null)
    {
      foreach (Animator animator in this._animators)
      {
        if ((UnityEngine.Object) animator != (UnityEngine.Object) null && (UnityEngine.Object) animator.gameObject != (UnityEngine.Object) null)
        {
          animator.Rebind();
          animator.Update(0.0f);
        }
      }
    }
    if (this._trailRenderers != null)
    {
      foreach (TrailRenderer trailRenderer in this._trailRenderers)
      {
        if ((UnityEngine.Object) trailRenderer != (UnityEngine.Object) null && (UnityEngine.Object) trailRenderer.gameObject != (UnityEngine.Object) null)
          trailRenderer.Clear();
      }
    }
    this.PlayStartConfigAnimation();
    if (this._showedAnimStepList != null)
    {
      this._showedAnimStepList.Clear();
      this._stepTime = 0.0f;
    }
    this.ResetSeq();
    this._startDelay = false;
    this._inDelayDestroy = false;
    if ((double) this.durationTime <= 0.0)
      return;
    this.StartDelayDestroy();
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    this._isDestroyed = true;
    if ((UnityEngine.Object) this._effectColorChanger != (UnityEngine.Object) null)
      this._effectColorChanger.OnHide();
    base.OnHide(isShutdown, userData);
  }

  private void PlayStartConfigAnimation()
  {
    if (!(bool) (UnityEngine.Object) this._assetConfig || this._assetConfig.startAnimatin == null)
    {
      this.SetFollowScale();
    }
    else
    {
      if ((UnityEngine.Object) this._scaleConstraint == (UnityEngine.Object) null)
        this._scaleConstraint = this.GetComponent<ScaleConstraint>();
      if ((bool) (UnityEngine.Object) this._scaleConstraint)
      {
        this._scaleConstraint.enabled = true;
        this._scaleConstraint.constraintActive = false;
      }
      this._assetConfig.startAnimatin?.PlayAnimation(this, EffectAniType.Start, false, new Action(this.SetFollowScale));
    }
  }

  private void PlayEndConfigAnimation()
  {
    if (!(bool) (UnityEngine.Object) this._assetConfig)
      return;
    if (this._assetConfig.startAnimatin != null)
      EffectResAnimationManager.StopEffectAnimation(this.Entity.Id, EffectAniType.Start);
    this._assetConfig.endAnimatin?.PlayAnimation(this, EffectAniType.End, false, (Action) null);
  }

  public void ShakeCamera(int ShakeCameraID)
  {
    if (ShakeCameraID == 0)
      return;
    CameraManager.CameraShake(AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string, int>("{0}CameraShake{1}", EffectObject.Path, ShakeCameraID)));
  }

  public void SetMatColorWithModelSlotRenders(string proName, Color color)
  {
    if (!LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.materials))
    {
      foreach (Material material in this.materials)
      {
        int id = Shader.PropertyToID(proName);
        if (material.HasProperty(id))
          material.SetColor(id, color);
      }
    }
    this.InitializeModelSlotMaterialsIfNeeded();
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) this.modelSlotRenders))
      return;
    foreach (Material modelSlotMaterial in this.modelSlotMaterials)
    {
      int id = Shader.PropertyToID(proName);
      if (modelSlotMaterial.HasProperty(id))
        modelSlotMaterial.SetColor(id, color);
    }
  }

  public void ForeachAllMats(Action<Material> act)
  {
    if (act == null)
      return;
    if (!LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.materials))
    {
      foreach (Material material in this.materials)
      {
        if ((UnityEngine.Object) material != (UnityEngine.Object) null)
          act(material);
      }
    }
    this.InitializeModelSlotMaterialsIfNeeded();
    HashSet<Material> modelSlotMaterials = this.modelSlotMaterials;
    // ISSUE: explicit non-virtual call
    if ((modelSlotMaterials != null ? ((modelSlotMaterials.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (Material modelSlotMaterial in this.modelSlotMaterials)
    {
      if ((UnityEngine.Object) modelSlotMaterial != (UnityEngine.Object) null)
        act(modelSlotMaterial);
    }
  }

  private void InitializeModelSlotMaterialsIfNeeded()
  {
    if (this.modelSlotRenders != null)
      return;
    Transform modelSlot = this.FindModelSlot();
    if ((UnityEngine.Object) modelSlot != (UnityEngine.Object) null)
    {
      this.modelSlotRenders = modelSlot.GetComponentsInChildren<Renderer>();
      if (!LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) this.modelSlotRenders))
      {
        this.modelSlotMaterials = new HashSet<Material>();
        foreach (Renderer modelSlotRender in this.modelSlotRenders)
        {
          if ((UnityEngine.Object) modelSlotRender != (UnityEngine.Object) null && modelSlotRender.materials != null)
          {
            foreach (Material material in modelSlotRender.materials)
            {
              if ((UnityEngine.Object) material != (UnityEngine.Object) null)
                this.modelSlotMaterials.Add(material);
            }
          }
        }
      }
    }
    if (this.modelSlotRenders == null)
      this.modelSlotRenders = Array.Empty<Renderer>();
    if (this.modelSlotMaterials != null)
      return;
    this.modelSlotMaterials = new HashSet<Material>();
  }

  private Transform FindModelSlot()
  {
    Transform modelSlot1 = this.transform.Find("ModelSlot");
    if ((UnityEngine.Object) modelSlot1 != (UnityEngine.Object) null)
      return modelSlot1;
    int childCount = this.transform.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform modelSlot2 = this.transform.GetChild(index).Find("ModelSlot");
      if ((UnityEngine.Object) modelSlot2 != (UnityEngine.Object) null)
        return modelSlot2;
    }
    return (Transform) null;
  }
}
