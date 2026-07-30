// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.FindOptimalTP
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("刷新TetherPoint")]
[TaskCategory("RORCustom/FindOptimalTP")]
public class FindOptimalTP : Action
{
  [Tooltip("base 可视度curve")]
  public AnimationCurve base_VisibilityCurve;
  [Tooltip("mult 可视度curve")]
  public AnimationCurve mult_VisibilityCurve;
  [Tooltip("base 角色距离curve")]
  public AnimationCurve base_CharaPointCurve;
  [Tooltip("mult 角色距离curve")]
  public AnimationCurve mult_CharaPointCurve;
  [Tooltip("base 怪物距离curve")]
  public AnimationCurve base_EmyPointCurve;
  [Tooltip("mult 怪物距离curve")]
  public AnimationCurve mult_EmyPointCurve;
  [Header("Tether最小距离限制(会覆盖AIConfig数据)")]
  public SharedFloat idealRangeMin = -1f;
  [Header("Tether最大距离限制(会覆盖AIConfig数据)")]
  public SharedFloat idealRangeMax = -1f;
  private EnemySeekPointGroup pointGroup;
  private EnemyUnit emyUnit;
  private AIConfigData aiConfigData;
  private List<float> tetherWeights;
  private float originIdealRangeMax;
  private float originIdealRangeMin;
  private bool changeConfig;

  public override void OnStart()
  {
    base.OnStart();
    this.emyUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
    this.aiConfigData = this.emyUnit?.aiData?.aiConfig;
    if (this.aiConfigData == null)
      return;
    this.originIdealRangeMax = this.aiConfigData.idealRangeMax;
    this.originIdealRangeMin = this.aiConfigData.idealRangeMin;
    if ((double) this.idealRangeMax.Value < 0.0 || (double) this.idealRangeMax.Value <= 0.0)
      return;
    this.changeConfig = true;
    this.aiConfigData.idealRangeMax = this.idealRangeMax.Value;
    this.aiConfigData.idealRangeMin = this.idealRangeMin.Value;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.aiConfigData == null)
      return TaskStatus.Failure;
    EnemyUnit emyUnit = this.emyUnit;
    if ((emyUnit != null ? (emyUnit.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    BeUnit attackTarget = this.emyUnit.beObject.GetAttackTarget();
    if ((attackTarget != null ? (attackTarget.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    Vector3 position1 = attackTarget.beObject.transform.position;
    AreaCtrl areaCtrl = Singleton<MapManager>.instance.activeRoom?.areaCtrl;
    if (!(bool) (Object) areaCtrl)
      areaCtrl = Singleton<GameGlobalManager>.instance.areaCtrl;
    if (!(bool) (Object) areaCtrl)
    {
      LogManager.LogError("没有在当前房间中发现areaCtrl");
      return TaskStatus.Failure;
    }
    this.pointGroup = areaCtrl.pointGroup;
    if (!(bool) (Object) this.pointGroup)
    {
      LogManager.LogError("没有在当前房间中发现EnemySeekPointGroup");
      return TaskStatus.Failure;
    }
    float minDisSqr = 0.0f;
    float maxDisSqr = 0.0f;
    List<TetherPoint> enmIdealCover = this.GetEnmIdealCover(position1, this.pointGroup, this.emyUnit, ref minDisSqr, ref maxDisSqr);
    if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) enmIdealCover))
      return TaskStatus.Failure;
    List<TetherPoint> filterCover = IPool<TetherPoint>.Get();
    if (!this.GetAreaCover(enmIdealCover, ref filterCover))
    {
      LogManager.LogError($"没有找到满足区间的Rate 区间值={this.emyUnit.EnemyLevelSht.MoveSection}");
      return TaskStatus.Failure;
    }
    float num1 = float.MinValue;
    TetherPoint tetherPoint1 = (TetherPoint) null;
    foreach (TetherPoint tetherPoint2 in filterCover)
    {
      Vector3 position2 = tetherPoint2.transform.position;
      Vector3 vector3 = this.emyUnit.beObject.transform.position - position2;
      float magnitude1 = vector3.magnitude;
      vector3 = position1 - position2;
      float magnitude2 = vector3.magnitude;
      double num2 = (double) this.base_VisibilityCurve.Evaluate(tetherPoint2.visibility);
      float num3 = this.mult_VisibilityCurve.Evaluate(tetherPoint2.visibility);
      float num4 = this.base_EmyPointCurve.Evaluate(magnitude1);
      float num5 = this.mult_EmyPointCurve.Evaluate(magnitude1);
      float num6 = this.base_CharaPointCurve.Evaluate(magnitude2);
      float num7 = this.mult_CharaPointCurve.Evaluate(magnitude2);
      double num8 = (double) num4;
      float num9 = (float) ((num2 + num8 + (double) num6) * ((double) num3 * (double) num5 * (double) num7));
      if ((double) num9 > (double) num1)
      {
        tetherPoint1 = tetherPoint2;
        num1 = num9;
      }
    }
    IPool<TetherPoint>.Release(filterCover);
    if ((bool) (Object) tetherPoint1)
      this.aiConfigData.targetTether = tetherPoint1;
    return TaskStatus.Success;
  }

  private List<TetherPoint> GetEnmIdealCover(
    Vector3 targetPos,
    EnemySeekPointGroup pointGroup,
    EnemyUnit emyUnit,
    ref float minDisSqr,
    ref float maxDisSqr)
  {
    double idealRangeMin = (double) this.aiConfigData.idealRangeMin;
    float idealRangeMax = this.aiConfigData.idealRangeMax;
    float num1 = (float) (idealRangeMin * idealRangeMin);
    float num2 = idealRangeMax * idealRangeMax;
    minDisSqr = num1;
    maxDisSqr = num2;
    List<TetherPoint> validRateTps = pointGroup.GetValidRateTPs(emyUnit.EnemySht.Volume, emyUnit.UID);
    if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) validRateTps))
      return (List<TetherPoint>) null;
    for (int index = validRateTps.Count - 1; index >= 0; --index)
    {
      float sqrMagnitude = (validRateTps[index].transform.position - targetPos).sqrMagnitude;
      if (((double) sqrMagnitude < (double) num1 ? 0 : ((double) sqrMagnitude <= (double) num2 ? 1 : 0)) == 0)
        validRateTps.RemoveAt(index);
    }
    return validRateTps;
  }

  private bool GetAreaCover(List<TetherPoint> cover, ref List<TetherPoint> filterCover)
  {
    float num1 = 1f;
    float num2 = Mathf.Min(this.emyUnit.EnemyLevelSht.MoveSection, 1f);
    while ((double) num1 > 0.0)
    {
      num1 -= num2;
      foreach (TetherPoint tetherPoint in cover)
      {
        if ((double) tetherPoint.visibility >= (double) num1)
          filterCover.Add(tetherPoint);
      }
      if (!LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) filterCover))
        return true;
    }
    return false;
  }

  public override void OnEnd()
  {
    if (!this.changeConfig)
      return;
    if (this.aiConfigData != null)
    {
      this.aiConfigData.idealRangeMax = this.originIdealRangeMax;
      this.aiConfigData.idealRangeMin = this.originIdealRangeMin;
    }
    this.changeConfig = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.pointGroup = (EnemySeekPointGroup) null;
    this.emyUnit = (EnemyUnit) null;
    this.aiConfigData = (AIConfigData) null;
    this.tetherWeights = (List<float>) null;
    this.originIdealRangeMax = 0.0f;
    this.originIdealRangeMin = 0.0f;
    this.changeConfig = false;
  }
}
