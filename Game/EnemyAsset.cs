// Decompiled with JetBrains decompiler
// Type: EnemyAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
[Serializable]
public class EnemyAsset : SerializedScriptableObject
{
  public int id;
  [NonSerialized]
  public string res;
  public float scale = 1f;
  public EnemyAsset.DeadAnimationType deadAnimationType = EnemyAsset.DeadAnimationType.Fall;
  public EnemyAsset.DeadEffect normalDeadEffect;
  public EnemyAsset.DeadEffect FalterDeadEffect;
  public EnemyAsset.DeadEffect FlyDeadEffect;
  public EnemyAsset.DeadEffect NormalDestroyEffect;
  public EnemyAsset.DeadEffect FalterDestroyEffect;
  public EnemyAsset.DeadEffect FlyDestroyEffect;
  public RichAIData richAIData;
  public RVOCtrl RVOCtrlData;
  public bool UseRadius;
  public float Radius;
  public float BeginRootMotionRadius;
  public Dictionary<int, int> commonEntityDic;
  public Dictionary<int, int> entityDic;
  public Dictionary<int, int> resDic;
  public Dictionary<int, int> dbuffDic;
  public float effectScale;
  public float beHitEffectScale;
  public Dictionary<BuffFlag, int> buffFlagEfxDict;
  public int jumpEffectID;
  public int jumpEffectTimer;
  public TPSData.PointType jumpEffectPoint;
  public int fallEffectID;
  public int fallEffectTimer;
  public TPSData.PointType fallEffectPoint;
  public int bornEffect = 61231092;
  public int showEffect = 61231103;
  public int bornAudio;
  public int bornTime;
  public float bornScale = 1f;
  public float showScale = 1f;
  public int showTime = 2000;
  public int hpShowTime;
  public bool scaleWithEnemy;
  public float buffPointRotSpeed = 10f;
  public float buffPointOffset = 1f;
  public float entityPointRotSpeed = 10f;
  public float entityPointOffset = 1f;
  public int BeHitCd = 200;
  public bool lookAt = true;
  public AnimationCurve animationCurve;
  public float hitBackDistance = 0.3f;
  public float HitWeightRatio = 0.35f;
  public float CollapseTime = 1f;
  public float Reset = 0.5f;
  [Header("评估rate曲线")]
  public AnimationCurve rateCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 1f),
    new Keyframe(200f, 1f)
  });
  public Dictionary<TPSData.PointType, Vector3> PointerTypeEffectScale;

  public void BatchSetDeadEffect()
  {
  }

  public void BatchSetDeadEffectDuration()
  {
    if (this.normalDeadEffect != null)
      this.normalDeadEffect.boomEffectDuration = 2000f;
    if (this.FalterDeadEffect != null)
      this.FalterDeadEffect.boomEffectDuration = 2000f;
    if (this.FlyDeadEffect != null)
      this.FlyDeadEffect.boomEffectDuration = 2000f;
    if (this.NormalDestroyEffect != null)
      this.NormalDestroyEffect.boomEffectDuration = 2000f;
    if (this.FalterDestroyEffect != null)
      this.FalterDestroyEffect.boomEffectDuration = 2000f;
    if (this.FlyDestroyEffect == null)
      return;
    this.FlyDestroyEffect.boomEffectDuration = 2000f;
  }

  public enum DeadAnimationType : byte
  {
    Boom,
    Fall,
    Stay,
  }

  public interface IDeadChangeMat
  {
    void Invoke(EnemyObject beObject);
  }

  public class DeadChangeMatFloat : EnemyAsset.IDeadChangeMat
  {
    public string Name;
    public float Result;
    public float Duration;
    public Ease EaseType;
    public float Overshoot;
    public float Period;

    public void Invoke(EnemyObject beObject)
    {
      if ((double) this.Overshoot > 0.0)
        beObject.ChangeCharaAllMatProperty(this.Name, this.Result, this.Duration, this.EaseType, this.Overshoot, this.Period);
      else
        beObject.ChangeCharaAllMatProperty(this.Name, this.Result, this.Duration, this.EaseType);
    }
  }

  public class DeadChangeMatColor : EnemyAsset.IDeadChangeMat
  {
    public string Name;
    [ColorUsage(true, true)]
    public Color Result;
    public float Duration;
    public Ease EaseType;
    public float Overshoot;
    public float Period;

    public void Invoke(EnemyObject beObject)
    {
      if ((double) this.Overshoot > 0.0)
        beObject.ChangeCharaAllMatProperty(this.Name, this.Result, this.Duration, this.EaseType, this.Overshoot, this.Period);
      else
        beObject.ChangeCharaAllMatProperty(this.Name, this.Result, this.Duration, this.EaseType);
    }
  }

  public class DeadEffect
  {
    public int boomEffectID = 61231211;
    public bool forceFollow;
    public bool followPointRotation;
    public TPSData.PointType boomEffectPointType = TPSData.PointType.chest;
    public float boomEffectDelayTime;
    public float boomEffectDuration = 2000f;
    public float boomAudioDelayTime;
    public float deadEffectScale = 1f;
    public Vector3 offset = Vector3.zero;
    public MaterialValueType[] deadMaterialValueType;
    public int deadMaterialDelayTime;
    public DeadAudioEnum DeadAudioEnum = DeadAudioEnum.Default;
    public int DeadAudioEnumIndex = -1;
    public int destortTimer = 2000;
    public float Dead_HitBackDistance;
    public float Dead_HitFlyForce;
    public float Dead_RigiDrag = 1f;
    public EnemyAsset.IDeadChangeMat[] RimEffect;
  }
}
