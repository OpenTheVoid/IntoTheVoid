// Decompiled with JetBrains decompiler
// Type: LineRenderLaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class LineRenderLaserComponent : LaserCompentBase_Ze
{
  public SharedPVector3 m_Scale;
  public LineRenderLaserComponent.ILineEffect m_LineEffect;
  private CommonEntityData lineEntity;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_LineEffect?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    LineRenderLaserComponent com = ReferencePool.Acquire<LineRenderLaserComponent>();
    com.m_Scale = this.m_Scale?.Copy();
    com.m_LineEffect = this.m_LineEffect?.Copy();
    this.CopyComp((LaserCompentBase_Ze) com);
    return (IComponent) com;
  }

  public override void Clear()
  {
    SharedPVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    LineRenderLaserComponent.ILineEffect lineEffect = this.m_LineEffect;
    if (lineEffect != null)
      ((IReference) lineEffect).Release();
    base.Clear();
  }

  public override bool OnEnter()
  {
    this.CreateEffect();
    return true;
  }

  public override bool OnExit()
  {
    this.OnDispose();
    return true;
  }

  private void CreateEffect()
  {
    if (this.m_LineEffectID == null)
      LogManager.LogError("@策划 [LineRenderLaserComponent]=特效ID缺少配置");
    else
      this.lineEntity = EntityExtension.ShowCommonEntity(this.m_LineEffectID.Value, (TPSFramework.CreateBeObjectSuccessCallback) (lineEffect =>
      {
        if (!(bool) (UnityEngine.Object) lineEffect)
        {
          LogManager.LogError($"@策划 加载特效={this.m_LineEffectID.Value}失败");
        }
        else
        {
          LineRendererGroup componentInChildren = lineEffect.GetComponentInChildren<LineRendererGroup>();
          if (!(bool) (UnityEngine.Object) componentInChildren)
          {
            EntityExtension.HideCommonEntity((BaseObject) lineEffect);
            LogManager.LogError($"@策划 特效={this.m_LineEffectID.Value}没有挂载 LineRendererGroup");
          }
          else if (this.m_LineEffect == null)
          {
            EntityExtension.HideCommonEntity((BaseObject) lineEffect);
            LogManager.LogError($"@策划 实体{this.m_Entity.ExcelID}没有配置 线条效果");
          }
          else
          {
            this.m_LineEffect.Init(componentInChildren);
            componentInChildren.CustomActive(true);
            this.LaserLaunch();
          }
        }
      }));
  }

  private void LaserLaunch()
  {
    float num = this.m_LifeTime.Value / 1000f;
    this.raycastHandle = Timing.CallPeriodicallyAwake((double) num < 0.0 ? float.MaxValue : num, 0.0f, new Action(this.Update), new Action(this.OnDispose), MEC.Segment.LateUpdate);
  }

  private void Update()
  {
    Vector3 vec1;
    int num = this.GetStartPos(out vec1) ? 1 : 0;
    Vector3 vec2;
    bool endPos = this.GetEndPos(out vec2);
    if (num == 0 || !endPos)
      this.OnDispose();
    else
      this.m_LineEffect.Update(Time.deltaTime, vec1, vec2);
  }

  private void OnDispose()
  {
    this.m_LineEffect?.UnInit();
    Timing.KillCoroutines(this.raycastHandle);
    if (this.lineEntity != null)
      EntityExtension.HideEntityWithLoading(this.lineEntity.Id);
    this.lineEntity = (CommonEntityData) null;
  }

  public interface ILineEffect : 
    IDynamicReference,
    IDynamicCopy<LineRenderLaserComponent.ILineEffect>,
    IReference
  {
    void Init(LineRendererGroup lineRendererGroup);

    void Update(float deltaTime, Vector3 start, Vector3 end);

    void UnInit();
  }

  public abstract class LineEffectBase : 
    LineRenderLaserComponent.ILineEffect,
    IDynamicReference,
    IDynamicCopy<LineRenderLaserComponent.ILineEffect>,
    IReference
  {
    protected LineRendererGroup m_LineRendererGroup;

    public abstract void SafeSetReferenceID(int uid);

    public abstract LineRenderLaserComponent.ILineEffect Copy();

    public abstract void Clear();

    public virtual void Init(LineRendererGroup lineRendererGroup)
    {
      this.m_LineRendererGroup = lineRendererGroup;
    }

    public virtual void UnInit()
    {
      if (!((UnityEngine.Object) this.m_LineRendererGroup != (UnityEngine.Object) null))
        return;
      this.m_LineRendererGroup.Dispose();
    }

    public abstract void Update(float deltaTime, Vector3 start, Vector3 end);
  }

  public class StraightLine : LineRenderLaserComponent.LineEffectBase
  {
    public override void SafeSetReferenceID(int uid)
    {
    }

    public override LineRenderLaserComponent.ILineEffect Copy()
    {
      return (LineRenderLaserComponent.ILineEffect) ReferencePool.Acquire<LineRenderLaserComponent.StraightLine>();
    }

    public override void Clear()
    {
    }

    public override void Init(LineRendererGroup lineRendererGroup)
    {
      base.Init(lineRendererGroup);
      this.m_LineRendererGroup.SetPosCount(2);
    }

    public override void Update(float deltaTime, Vector3 start, Vector3 end)
    {
      if ((UnityEngine.Object) this.m_LineRendererGroup == (UnityEngine.Object) null)
        return;
      this.m_LineRendererGroup.SetPositions(new Vector3[2]
      {
        start,
        end
      });
    }
  }

  public class SpringLine : LineRenderLaserComponent.LineEffectBase
  {
    public SharedPInt m_Quality;
    public SharedPFloat m_Damping;
    public SharedPFloat m_Stiffness;
    public SharedPInt m_WaveCount;
    public SharedPFloat m_Amplitude;
    public SharedPFloat m_Velocity;
    public SharedPFloat m_Roll;
    public AnimationCurve m_EffectCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 0.0f);
    private int quality;
    private Vector3 curGrapplePositon;
    private bool first;
    private float value;
    private float target;
    private float velocity;

    public override void SafeSetReferenceID(int uid)
    {
      this.m_Quality?.SafeSetReferenceID(uid);
      this.m_Damping?.SafeSetReferenceID(uid);
      this.m_Stiffness?.SafeSetReferenceID(uid);
      this.m_WaveCount?.SafeSetReferenceID(uid);
      this.m_Amplitude?.SafeSetReferenceID(uid);
      this.m_Velocity?.SafeSetReferenceID(uid);
      this.m_Roll?.SafeSetReferenceID(uid);
    }

    public override LineRenderLaserComponent.ILineEffect Copy()
    {
      LineRenderLaserComponent.SpringLine springLine = ReferencePool.Acquire<LineRenderLaserComponent.SpringLine>();
      springLine.m_Quality = this.m_Quality?.Copy();
      springLine.m_Damping = this.m_Damping?.Copy();
      springLine.m_Stiffness = this.m_Stiffness?.Copy();
      springLine.m_WaveCount = this.m_WaveCount?.Copy();
      springLine.m_Amplitude = this.m_Amplitude?.Copy();
      springLine.m_Velocity = this.m_Velocity?.Copy();
      springLine.m_Roll = this.m_Roll?.Copy();
      springLine.m_EffectCurve = this.m_EffectCurve;
      return (LineRenderLaserComponent.ILineEffect) springLine;
    }

    public override void Clear()
    {
      SharedPInt quality = this.m_Quality;
      if (quality != null)
        ((IReference) quality).Release();
      SharedPFloat damping = this.m_Damping;
      if (damping != null)
        ((IReference) damping).Release();
      SharedPFloat stiffness = this.m_Stiffness;
      if (stiffness != null)
        ((IReference) stiffness).Release();
      SharedPInt waveCount = this.m_WaveCount;
      if (waveCount != null)
        ((IReference) waveCount).Release();
      SharedPFloat amplitude = this.m_Amplitude;
      if (amplitude != null)
        ((IReference) amplitude).Release();
      SharedPFloat velocity = this.m_Velocity;
      if (velocity != null)
        ((IReference) velocity).Release();
      SharedPFloat roll = this.m_Roll;
      if (roll == null)
        return;
      ((IReference) roll).Release();
    }

    public override void Init(LineRendererGroup lineRendererGroup)
    {
      base.Init(lineRendererGroup);
      SharedPInt quality = this.m_Quality;
      this.quality = quality != null ? quality.GetValue() : 0;
      SharedPFloat velocity = this.m_Velocity;
      this.velocity = velocity != null ? velocity.GetValue() : 0.0f;
      this.value = 0.0f;
      this.target = 0.0f;
      this.first = true;
      this.m_LineRendererGroup.SetPosCount(this.quality + 1);
    }

    public override void Update(float deltaTime, Vector3 start, Vector3 end)
    {
      if ((UnityEngine.Object) this.m_LineRendererGroup == (UnityEngine.Object) null)
        return;
      this.SpringUpdate(deltaTime);
      SharedPFloat roll = this.m_Roll;
      float angle = roll != null ? roll.GetValue() : 0.0f;
      Vector3 vector3_1 = Quaternion.LookRotation(end - start).normalized * (Quaternion.AngleAxis(angle, Vector3.forward) * Vector3.up);
      if (this.first)
      {
        this.curGrapplePositon = start;
        this.first = false;
      }
      this.curGrapplePositon = Vector3.Lerp(this.curGrapplePositon, end, deltaTime * 12f);
      SharedPFloat amplitude = this.m_Amplitude;
      float num1 = amplitude != null ? amplitude.GetValue() : 0.0f;
      SharedPInt waveCount = this.m_WaveCount;
      int num2 = waveCount != null ? waveCount.GetValue() : 0;
      Vector3[] pos = new Vector3[this.quality + 1];
      for (int index = 0; index < this.quality + 1; ++index)
      {
        float num3 = (float) index / (float) this.quality;
        Vector3 vector3_2 = vector3_1 * num1 * Mathf.Sin((float) ((double) num3 * (double) num2 * 3.1415927410125732)) * this.value * this.m_EffectCurve.Evaluate(num3);
        pos[index] = Vector3.Lerp(start, this.curGrapplePositon, num3) + vector3_2;
      }
      this.m_LineRendererGroup.SetPositions(pos);
    }

    private void SpringUpdate(float deltaTime)
    {
      SharedPFloat stiffness = this.m_Stiffness;
      float num1 = stiffness != null ? stiffness.GetValue() : 0.0f;
      SharedPFloat damping = this.m_Damping;
      float num2 = damping != null ? damping.GetValue() : 0.0f;
      float num3 = (double) this.target - (double) this.value >= 0.0 ? 1f : -1f;
      this.velocity += (float) ((double) (Mathf.Abs(this.target - this.value) * num1) * (double) num3 - (double) this.velocity * (double) num2) * deltaTime;
      this.value += this.velocity * deltaTime;
    }
  }
}
