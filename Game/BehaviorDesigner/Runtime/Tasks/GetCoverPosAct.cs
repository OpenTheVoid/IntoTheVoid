// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetCoverPosAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RorCustom/Cover/GetCoverPos")]
[TaskDescription("获取Cover点位置")]
public class GetCoverPosAct : Action
{
  [Tooltip("最终得到的带位置")]
  public SharedVector3 targetPos;
  [Tooltip("配置理想区间,长度为2,如果配置合法则不会去读表")]
  public int[] enmIdealRange;
  private EnemySeekPointGroup pointGroup;
  private EnemyUnit emyUnit;
  private float minSqrIdealDic;
  private float maxSqrIdealDic;

  public override void OnStart()
  {
    this.emyUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
    int[] enmIdealRange = this.enmIdealRange;
    if ((enmIdealRange != null ? (enmIdealRange.Length >= 2 ? 1 : 0) : 0) != 0)
    {
      this.minSqrIdealDic = (float) (this.enmIdealRange[0] * this.enmIdealRange[0]);
      this.maxSqrIdealDic = (float) (this.enmIdealRange[1] * this.enmIdealRange[1]);
    }
    else
    {
      int[] idealRange = this.emyUnit?.EnemyLevelSht?.IdealRange;
      if (idealRange.IntArrayIsEmpty() || idealRange != null && idealRange.Length < 2)
      {
        this.minSqrIdealDic = 0.0f;
        this.maxSqrIdealDic = 100f;
      }
      else
      {
        int num1 = idealRange[0];
        int num2 = idealRange[1];
        this.minSqrIdealDic = (float) (num1 * num1);
        this.maxSqrIdealDic = (float) (num2 * num2);
      }
    }
  }

  public override TaskStatus OnUpdate()
  {
    EnemyUnit emyUnit = this.emyUnit;
    if ((emyUnit != null ? (emyUnit.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if ((character != null ? (character.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    this.pointGroup = Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle ? UnityEngine.Object.FindObjectOfType<AreaCtrl>()?.pointGroup : Singleton<MapManager>.instance.activeRoom?.areaCtrl.pointGroup;
    if (!(bool) (UnityEngine.Object) this.pointGroup)
    {
      LogManager.LogError("没有在当前房间中发现EnemySeekPointGroup");
      return TaskStatus.Failure;
    }
    List<TetherPoint> enmIdealCover = this.GetEnmIdealCover((CharacterUnit) character);
    if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) enmIdealCover))
      return TaskStatus.Failure;
    List<TetherPoint> areaCover = this.GetAreaCover(enmIdealCover);
    if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) areaCover))
    {
      LogManager.LogError($"没有找到满足区间的Rate 区间值={this.emyUnit.EnemyLevelSht.MoveSection}");
      return TaskStatus.Failure;
    }
    float num = float.MaxValue;
    int index1 = 0;
    for (int index2 = 0; index2 < areaCover.Count; ++index2)
    {
      float sqrMagnitude = (this.emyUnit.beObject.transform.position - areaCover[index2].transform.position).sqrMagnitude;
      if ((double) sqrMagnitude < (double) num)
      {
        num = sqrMagnitude;
        index1 = index2;
      }
    }
    Vector3 vec;
    if (!areaCover[index1].GetRandomPointFromCache(out vec))
    {
      LogManager.LogError("没有获取到应有的cover点");
      return TaskStatus.Failure;
    }
    this.pointGroup.AddEmyToTP(this.emyUnit.UID, areaCover[index1].UID, this.emyUnit.EnemySht.Volume);
    this.targetPos.Value = vec.AstarPosFixed(this.emyUnit.HasFlag(AIFlag.CanFly));
    return TaskStatus.Success;
  }

  private List<TetherPoint> GetEnmIdealCover(CharacterUnit charaUnit)
  {
    List<TetherPoint> validRateTps = this.pointGroup.GetValidRateTPs(this.emyUnit.EnemySht.Volume, this.emyUnit.UID);
    if (LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) validRateTps))
      return (List<TetherPoint>) null;
    Vector3 position = charaUnit.beObject.transform.position;
    for (int index = validRateTps.Count - 1; index >= 0; --index)
    {
      float sqrMagnitude = (validRateTps[index].transform.position - position).sqrMagnitude;
      if (((double) sqrMagnitude < (double) this.minSqrIdealDic ? 0 : ((double) sqrMagnitude <= (double) this.maxSqrIdealDic ? 1 : 0)) == 0)
        validRateTps.RemoveAt(index);
    }
    return validRateTps;
  }

  private List<TetherPoint> GetAreaCover(List<TetherPoint> cover)
  {
    float curentArea = 1f;
    float num = Mathf.Min(this.emyUnit.EnemyLevelSht.MoveSection, 1f);
    List<TetherPoint> areaCover = (List<TetherPoint>) null;
    while ((double) curentArea > 0.0)
    {
      curentArea -= num;
      areaCover = cover.FindAll((Predicate<TetherPoint>) (x => (double) x.visibility >= (double) curentArea));
      if (!LinqExtensions.IsNullOrEmpty<TetherPoint>((IList<TetherPoint>) areaCover))
        break;
    }
    return areaCover;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.pointGroup = (EnemySeekPointGroup) null;
    this.emyUnit = (EnemyUnit) null;
    this.minSqrIdealDic = 0.0f;
    this.maxSqrIdealDic = 0.0f;
  }
}
