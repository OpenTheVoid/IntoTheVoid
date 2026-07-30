// Decompiled with JetBrains decompiler
// Type: PredictPlayerPositionByTimeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class PredictPlayerPositionByTimeComponent : SkillComponentBase
{
  public SharedPVector3 enemyPos;
  public SharedPFloat time;
  public SharedPBool useControlCurve;
  public AnimationCurve controlCurve;
  public AnimationCurve distanceCurve;
  public SharedPFloat offset;
  public PredictPlayerPositionByTimeComponent.IYAxis yAxis;
  public SharedPVector3 predictedPos;

  public override void EditorInit()
  {
    this.controlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.distanceCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.enemyPos = SharedPVector3.Acquire();
    this.time = SharedPFloat.Acquire();
    this.useControlCurve = SharedPBool.Acquire();
    this.offset = SharedPFloat.Acquire();
    this.predictedPos = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.enemyPos?.SafeSetReferenceID(uid);
    this.time?.SafeSetReferenceID(uid);
    this.useControlCurve?.SafeSetReferenceID(uid);
    this.offset?.SafeSetReferenceID(uid);
    this.yAxis?.SafeSetReferenceID(uid);
    this.predictedPos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    PredictPlayerPositionByTimeComponent positionByTimeComponent = ReferencePool.Acquire<PredictPlayerPositionByTimeComponent>();
    positionByTimeComponent.enemyPos = this.enemyPos?.Copy();
    positionByTimeComponent.time = this.time?.Copy();
    positionByTimeComponent.useControlCurve = this.useControlCurve?.Copy();
    positionByTimeComponent.distanceCurve = this.controlCurve;
    positionByTimeComponent.distanceCurve = this.distanceCurve;
    positionByTimeComponent.offset = this.offset?.Copy();
    positionByTimeComponent.yAxis = this.yAxis?.Copy();
    positionByTimeComponent.predictedPos = this.predictedPos?.Copy();
    return (IComponent) positionByTimeComponent;
  }

  public override void Clear()
  {
    SharedPVector3 enemyPos = this.enemyPos;
    if (enemyPos != null)
      ((IReference) enemyPos).Release();
    SharedPFloat time = this.time;
    if (time != null)
      ((IReference) time).Release();
    SharedPBool useControlCurve = this.useControlCurve;
    if (useControlCurve != null)
      ((IReference) useControlCurve).Release();
    SharedPFloat offset = this.offset;
    if (offset != null)
      ((IReference) offset).Release();
    PredictPlayerPositionByTimeComponent.IYAxis yAxis = this.yAxis;
    if (yAxis != null)
      ((IReference) yAxis).Release();
    SharedPVector3 predictedPos = this.predictedPos;
    if (predictedPos == null)
      return;
    ((IReference) predictedPos).Release();
  }

  public override bool OnEnter()
  {
    if (this.enemyPos == null || this.time == null)
      return false;
    Vector3 a = this.enemyPos.GetValue();
    Vector3 position = Singleton<CharacterManager>.instance.Character.beObject.transform.position;
    float num1 = this.time.GetValue() / 1000f;
    Vector3 vector3_1 = Singleton<CharacterManager>.instance.Character.beObject.CharacterLocomotion.Velocity.WithY(0.0f);
    Vector3 b = position;
    float time1 = Vector3.Distance(a, b);
    Dictionary<int, int> probabilities = new Dictionary<int, int>();
    float time2 = 0.05f;
    float num2 = 0.1f;
    for (int index = 0; index < 10; ++index)
    {
      int key = (int) ((double) time2 * 100.0);
      int num3 = (int) ((double) this.controlCurve.Evaluate(time2) * 100.0);
      probabilities.Add(key, num3);
      time2 += num2;
    }
    SharedPBool useControlCurve = this.useControlCurve;
    float num4 = ((useControlCurve != null ? (useControlCurve.Value ? 1 : 0) : 0) != 0 ? (float) WeightedRandomFast.GetInt(probabilities) : 0.0f) / 100f + this.distanceCurve.Evaluate(time1);
    if (this.offset != null)
      num4 += this.offset.GetValue();
    Vector3 vector3_2 = Quaternion.AngleAxis((float) Random.Range(0, 361), Vector3.up) * new Vector3(1f, 0.0f, 0.0f);
    Vector3 pos = position + vector3_1 * num1 + vector3_2 * num4;
    PredictPlayerPositionByTimeComponent.IYAxis yAxis = this.yAxis;
    this.predictedPos?.SetValue(yAxis != null ? yAxis.SetY(pos, this) : pos);
    return true;
  }

  public override bool OnExit() => true;

  public interface IYAxis : 
    IDynamicParams<PredictPlayerPositionByTimeComponent.IYAxis>,
    IDynamicReference,
    IDynamicCopy<PredictPlayerPositionByTimeComponent.IYAxis>,
    IReference,
    IDynamicEditorInit
  {
    Vector3 SetY(Vector3 pos, PredictPlayerPositionByTimeComponent component);
  }

  public class ToGround : 
    PredictPlayerPositionByTimeComponent.IYAxis,
    IDynamicParams<PredictPlayerPositionByTimeComponent.IYAxis>,
    IDynamicReference,
    IDynamicCopy<PredictPlayerPositionByTimeComponent.IYAxis>,
    IReference,
    IDynamicEditorInit
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public PredictPlayerPositionByTimeComponent.IYAxis Copy()
    {
      return (PredictPlayerPositionByTimeComponent.IYAxis) ReferencePool.Acquire<PredictPlayerPositionByTimeComponent.ToGround>();
    }

    public void Clear()
    {
    }

    public Vector3 SetY(Vector3 pos, PredictPlayerPositionByTimeComponent component)
    {
      if (pos.IsNaN())
        LogManager.LogError("获取目标位置为空");
      else if (!Utility.ProjectionOnGround(ref pos))
        Debug.LogWarning((object) $"检测不到地面, pos: {pos}");
      return pos;
    }

    public void EditorInit()
    {
    }
  }

  public class ToEnemy : 
    PredictPlayerPositionByTimeComponent.IYAxis,
    IDynamicParams<PredictPlayerPositionByTimeComponent.IYAxis>,
    IDynamicReference,
    IDynamicCopy<PredictPlayerPositionByTimeComponent.IYAxis>,
    IReference,
    IDynamicEditorInit
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public PredictPlayerPositionByTimeComponent.IYAxis Copy()
    {
      return (PredictPlayerPositionByTimeComponent.IYAxis) ReferencePool.Acquire<PredictPlayerPositionByTimeComponent.ToEnemy>();
    }

    public void Clear()
    {
    }

    public Vector3 SetY(Vector3 pos, PredictPlayerPositionByTimeComponent component)
    {
      pos.y = (float) (component?.enemyPos?.Value.y ?? (double) pos.y);
      return pos;
    }

    public void EditorInit()
    {
    }
  }
}
