// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeObjectPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeObjectPoint
{
  private BeObject _beObject;
  private Transform[] _allChildTransforms;
  private TPSData.PointType _normalPoint;
  protected Dictionary<TPSData.PointType, GameObject> PointGameObject;

  public virtual Dictionary<string, TPSData.PointType> PointMappingDic
  {
    get => ModelConfig.MONSTER_MODEL_MAPPING;
  }

  public virtual HashSet<string> PointMappingHash => ModelConfig.ModelNameHashSet;

  protected GameObject gameObject => this._beObject.gameObject;

  protected Transform transform => this._beObject.transform;

  public BeObjectPoint(BeObject beObject) => this._beObject = beObject;

  public void SetNormalPoint(TPSData.PointType normalPoint) => this._normalPoint = normalPoint;

  public virtual void FindPoint()
  {
    this.PointGameObject?.Clear();
    this.PointGameObject = new Dictionary<TPSData.PointType, GameObject>();
    Transform transform = this.transform.Find("FixedChest");
    if ((Object) transform != (Object) null)
      this.PointGameObject[TPSData.PointType.fixedChest] = transform.gameObject;
    foreach (Transform componentsInChild in this.gameObject.transform.GetComponentsInChildren<Transform>())
    {
      string name = componentsInChild.gameObject.name;
      TPSData.PointType key;
      if (this.PointMappingHash.Contains(name) && this.PointMappingDic.TryGetValue(name, out key))
        this.PointGameObject[key] = componentsInChild.gameObject;
    }
    GameObject gameObject1;
    if (!((Object) transform == (Object) null) || !this.PointGameObject.TryGetValue(TPSData.PointType.chest, out gameObject1))
      return;
    GameObject gameObject2 = new GameObject();
    gameObject2.name = "FixedChest";
    gameObject2.transform.SetParent(this.transform);
    gameObject2.transform.position = gameObject1.transform.position;
    gameObject2.transform.rotation = new Quaternion(0.0f, 0.0f, 0.0f, 1f);
    this.PointGameObject[TPSData.PointType.fixedChest] = gameObject2;
  }

  public virtual GameObject GetPointGameObject(TPSData.PointType pointType)
  {
    switch (pointType)
    {
      case TPSData.PointType.Null:
      case TPSData.PointType.origin:
      case TPSData.PointType.posOnGround:
      case TPSData.PointType.MaxCount:
        return this.gameObject;
      case TPSData.PointType.hitPoint:
        return this.gameObject;
      case TPSData.PointType.NormalWeaponAttack:
      case TPSData.PointType.WeaponAttack1:
      case TPSData.PointType.WeaponAttack2:
        return this.GetWeaponGameObject(pointType);
      default:
        GameObject gameObject;
        return this.PointGameObject == null || !this.PointGameObject.TryGetValue(pointType, out gameObject) ? this.gameObject : gameObject;
    }
  }

  public virtual Vector3 GetPosOnGround()
  {
    Vector3 position = this.gameObject.transform.position;
    RaycastHit hitInfo;
    return !Physics.Raycast(position + Vector3.up * 0.1f, Vector3.down, out hitInfo, 200f, 1 << LayerManager.MovingPlatform) ? position : hitInfo.point;
  }

  protected virtual GameObject GetWeaponGameObject(TPSData.PointType pointType)
  {
    return this.GetNormalPointGameObject();
  }

  public Vector3 GetNormalPointPos()
  {
    GameObject normalPointGameObject = this.GetNormalPointGameObject();
    return !((Object) normalPointGameObject == (Object) null) ? normalPointGameObject.transform.position : Vector3.zero;
  }

  public GameObject GetNormalPointGameObject()
  {
    if (this.PointGameObject == null)
      return this._beObject.gameObject;
    GameObject gameObject;
    if (!this.PointGameObject.TryGetValue(this._normalPoint, out gameObject))
      gameObject = this.gameObject;
    return gameObject;
  }

  public GameObject GetPointObj(TPSData.PointType pointType)
  {
    Dictionary<TPSData.PointType, GameObject> pointGameObject = this.PointGameObject;
    return pointGameObject == null ? (GameObject) null : CollectionExtensions.GetValueOrDefault<TPSData.PointType, GameObject>((IReadOnlyDictionary<TPSData.PointType, GameObject>) pointGameObject, pointType);
  }

  public void SetPointObj(TPSData.PointType pointType, GameObject obj)
  {
    this.PointGameObject[pointType] = obj;
  }

  public virtual void OnDestroy()
  {
    this.PointGameObject?.Clear();
    this.PointGameObject = (Dictionary<TPSData.PointType, GameObject>) null;
    this._beObject = (BeObject) null;
  }
}
