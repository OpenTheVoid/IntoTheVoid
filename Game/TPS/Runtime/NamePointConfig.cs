// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NamePointConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class NamePointConfig : MonoBehaviour
{
  public List<Transform> namePoints;
  private Dictionary<string, Renderer> SkinRenders;
  private Dictionary<string, Transform> namePointDict;
  private Transform _modelSlotTransform;
  private Transform _collidersTransform;
  private Transform _aimBoxTransform;

  private void Awake()
  {
    this._modelSlotTransform = this.transform.Find("ModelSlot");
    this._collidersTransform = this.transform.Find("Colliders");
    this._aimBoxTransform = this.transform.Find("AimBox");
  }

  private void InitNamePointDict()
  {
    if (this.namePointDict != null)
      return;
    List<Transform> namePoints = this.namePoints;
    // ISSUE: explicit non-virtual call
    this.namePointDict = new Dictionary<string, Transform>(namePoints != null ? (namePoints.Count) : 8);
    if (this.namePoints == null)
      return;
    foreach (Transform namePoint in this.namePoints)
    {
      if ((bool) (UnityEngine.Object) namePoint)
        this.namePointDict[namePoint.name] = namePoint;
    }
  }

  private Transform GetModelSlotTransform()
  {
    if ((UnityEngine.Object) this._modelSlotTransform == (UnityEngine.Object) null)
      this._modelSlotTransform = this.transform.Find("ModelSlot");
    return this._modelSlotTransform;
  }

  private Transform GetCollidersTransform()
  {
    if ((UnityEngine.Object) this._collidersTransform == (UnityEngine.Object) null)
      this._collidersTransform = this.transform.Find("Colliders");
    return this._collidersTransform;
  }

  private Transform GetAimBoxTransform()
  {
    if ((UnityEngine.Object) this._aimBoxTransform == (UnityEngine.Object) null)
      this._aimBoxTransform = this.transform.Find("AimBox");
    return this._aimBoxTransform;
  }

  private bool TryGetObjByName(string pointName, out Transform trans)
  {
    trans = (Transform) null;
    this.InitNamePointDict();
    Dictionary<string, Transform> namePointDict = this.namePointDict;
    // ISSUE: explicit non-virtual call
    return namePointDict != null && (namePointDict.TryGetValue(pointName, out trans));
  }

  public bool TryGetSkin(string pointName, out Renderer renderer)
  {
    if (string.IsNullOrEmpty(pointName))
    {
      renderer = (Renderer) null;
      return false;
    }
    if (this.SkinRenders == null)
      this.SkinRenders = new Dictionary<string, Renderer>();
    if (this.SkinRenders.TryGetValue(pointName, out renderer))
      return true;
    Transform trans;
    if (this.TryGetOrAddPointObj(pointName, out trans))
    {
      renderer = trans.GetComponent<Renderer>();
      if ((UnityEngine.Object) renderer == (UnityEngine.Object) null)
        return false;
      this.SkinRenders[pointName] = renderer;
      return true;
    }
    renderer = (Renderer) null;
    return false;
  }

  public bool TryGetOrAddPointObj(string pointName, out Transform trans)
  {
    if (string.IsNullOrEmpty(pointName))
    {
      trans = (Transform) null;
      return false;
    }
    if (this.namePoints == null)
      this.namePoints = new List<Transform>();
    if (this.TryGetObjByName(pointName, out trans))
      return (UnityEngine.Object) trans != (UnityEngine.Object) null;
    return this.FindPointByParent(this.transform, pointName, out trans) || this.FindPointByParent(this.GetModelSlotTransform(), pointName, out trans) || this.FindPointByParent(this.GetCollidersTransform(), pointName, out trans) || this.FindPointByParent(this.GetAimBoxTransform(), pointName, out trans);
  }

  public bool TryGetOrAddPointObjForJob(string pointName, out Transform trans)
  {
    if (string.IsNullOrEmpty(pointName))
    {
      trans = (Transform) null;
      return false;
    }
    if (this.namePoints == null)
      this.namePoints = new List<Transform>();
    if (this.TryGetObjByName(pointName, out trans))
      return (UnityEngine.Object) trans != (UnityEngine.Object) null;
    return this.FindPointByParent(this.GetCollidersTransform(), pointName, out trans) || this.FindPointByParent(this.GetAimBoxTransform(), pointName, out trans);
  }

  public void SavePoint(string pointName, bool allowNull)
  {
    if (string.IsNullOrEmpty(pointName))
      return;
    this.InitNamePointDict();
    if (allowNull)
      this.namePointDict[pointName] = (Transform) null;
    else
      this.namePointDict[pointName] = this.transform;
  }

  public void ResetPointObj(string pointName, Transform obj)
  {
    if (string.IsNullOrEmpty(pointName) || !(bool) (UnityEngine.Object) obj)
      return;
    this.InitNamePointDict();
    Transform trans;
    if (this.TryGetObjByName(pointName, out trans) && (bool) (UnityEngine.Object) trans)
    {
      int num = (UnityEngine.Object) obj != (UnityEngine.Object) trans ? 1 : 0;
    }
    this.namePointDict[pointName] = obj;
    if (!((UnityEngine.Object) obj != (UnityEngine.Object) null) || this.namePoints.Contains(obj))
      return;
    this.namePoints.Add(obj);
  }

  private bool FindPointByParent(Transform parent, string pointName, out Transform rTrans)
  {
    rTrans = (Transform) null;
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return false;
    for (int index = 0; index < parent.childCount; ++index)
    {
      Transform child = parent.GetChild(index);
      if (child.name.Equals(pointName, StringComparison.Ordinal))
      {
        rTrans = child;
        this.InitNamePointDict();
        this.namePoints.Add(child);
        this.namePointDict[pointName] = child;
        return true;
      }
    }
    this.InitNamePointDict();
    this.namePointDict[pointName] = (Transform) null;
    return false;
  }

  public bool DeepFindPointObj(string pointName, out Transform transform)
  {
    if (string.IsNullOrEmpty(pointName))
    {
      transform = (Transform) null;
      return false;
    }
    if (this.namePoints == null)
      this.namePoints = new List<Transform>();
    if (this.TryGetObjByName(pointName, out transform))
      return true;
    transform = this.transform.FindChildByName(pointName);
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return false;
    this.InitNamePointDict();
    this.namePoints.Add(transform);
    this.namePointDict[transform.name] = transform;
    return true;
  }

  private void OnDestroy()
  {
    this.ClearCache();
    this.namePointDict = (Dictionary<string, Transform>) null;
  }

  public void ClearCache()
  {
    if (this.namePoints != null)
      this.namePoints.Clear();
    if (this.namePointDict != null)
      this.namePointDict.Clear();
    this._modelSlotTransform = (Transform) null;
    this._collidersTransform = (Transform) null;
    this._aimBoxTransform = (Transform) null;
  }
}
