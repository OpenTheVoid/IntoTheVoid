// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.TetherPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace UltimateSpawner.Spawning;

[RequireComponent(typeof (SpawnTetherPoint))]
public class TetherPoint : MonoBehaviour
{
  private SpawnTetherPoint m_tetherPoint;
  [FormerlySerializedAs("rider")]
  [SerializeField]
  [Tooltip("半径必须大于0")]
  public float radius = 5f;
  [FormerlySerializedAs("pointNum")]
  [SerializeField]
  [Tooltip("点数必须大于0")]
  public int subPointNum = 20;
  [SerializeField]
  public bool isAboveGround;
  [FormerlySerializedAs("checkPoints")]
  [SerializeField]
  public List<SubPoint> subPoints;
  [SerializeField]
  public LayerMask checkLayers = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Wall);
  public int maxVolume;
  public int curVolume;
  private static readonly object LockObj = new object();
  private TetherCtrl _Root;
  private List<TetherCtrl.TetherRaycastData> _tetherRaycastData;

  public SpawnTetherPoint tetherPoint
  {
    get
    {
      this.m_tetherPoint = (bool) (Object) this.m_tetherPoint ? this.m_tetherPoint : this.GetComponent<SpawnTetherPoint>();
      return this.m_tetherPoint;
    }
  }

  public int UID { get; private set; }

  public void Init(int uid)
  {
    this.UID = uid;
    this.maxVolume = FormulaCalculate.GetTetherPointVolume(this.radius);
    this.curVolume = this.maxVolume;
  }

  public void SetDirty(bool enable)
  {
    if (enable == this.gameObject.activeSelf)
      return;
    this._Root?.SetDirty();
    this.gameObject.SetActive(enable);
  }

  public List<SubPoint> cachePassPoint { get; private set; }

  public float visibility { get; set; }

  public List<TetherCtrl.TetherRaycastData> TetherRaycastData => this._tetherRaycastData;

  public void SetTetherRaycastData(TetherCtrl root)
  {
    this._Root = root;
    this._tetherRaycastData = new List<TetherCtrl.TetherRaycastData>();
    for (int index = 0; index < this.subPoints.Count; ++index)
    {
      if (this.subPoints[index].isValid)
        this._tetherRaycastData.Add(new TetherCtrl.TetherRaycastData()
        {
          tetherUID = this.UID,
          selfUID = index,
          startPos = this.subPoints[index].targetTransform.position,
          layerMask = this.checkLayers
        });
    }
    this.cachePassPoint?.Clear();
  }

  public void ClearCachePassPoint() => this.cachePassPoint?.Clear();

  public void ChangeVolume(int num)
  {
    this.curVolume += num;
    this.curVolume = Mathf.Clamp(this.curVolume, 0, this.maxVolume);
  }

  public bool VomumeIsEnough(int volume) => this.curVolume >= volume;

  public bool GetRandomPointFromCache(out Vector3 vec)
  {
    lock (TetherPoint.LockObj)
    {
      vec = this.transform.position;
      if (LinqExtensions.IsNullOrEmpty<SubPoint>((IList<SubPoint>) this.cachePassPoint))
        return false;
      int randomArrayIndex = TPS.RunTime.Util.GetRandomArrayIndex(this.cachePassPoint.Count);
      vec = this.cachePassPoint[randomArrayIndex].targetTransform.position;
      return true;
    }
  }

  public void ResetCachePassPoint() => this.cachePassPoint?.Clear();

  public void SetSubPointState(int index, bool visible)
  {
    if (index < 0 || index >= this.subPoints.Count)
    {
      LogManager.LogError($"[Tether] index={index} Length={this.subPoints.Count}");
    }
    else
    {
      SubPoint subPoint = this.subPoints[index];
      subPoint.isVisible = visible;
      if (!visible)
        return;
      this.cachePassPoint = this.cachePassPoint ?? new List<SubPoint>();
      this.cachePassPoint.Add(subPoint);
    }
  }
}
