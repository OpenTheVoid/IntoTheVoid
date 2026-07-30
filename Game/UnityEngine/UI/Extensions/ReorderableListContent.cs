// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ReorderableListContent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[DisallowMultipleComponent]
public class ReorderableListContent : MonoBehaviour
{
  private List<Transform> _cachedChildren;
  private List<ReorderableListElement> _cachedListElement;
  private ReorderableListElement _ele;
  private ReorderableList _extList;
  private RectTransform _rect;
  private bool _started;

  private void OnEnable()
  {
    if (!(bool) (Object) this._rect)
      return;
    this.StartCoroutine(this.RefreshChildren());
  }

  public void OnTransformChildrenChanged()
  {
    if (!this.isActiveAndEnabled)
      return;
    this.StartCoroutine(this.RefreshChildren());
  }

  public void Init(ReorderableList extList)
  {
    if (this._started)
      this.StopCoroutine(this.RefreshChildren());
    this._extList = extList;
    this._rect = this.GetComponent<RectTransform>();
    this._cachedChildren = new List<Transform>();
    this._cachedListElement = new List<ReorderableListElement>();
    this.StartCoroutine(this.RefreshChildren());
    this._started = true;
  }

  private IEnumerator RefreshChildren()
  {
    for (int index = 0; index < this._rect.childCount; ++index)
    {
      if (!this._cachedChildren.Contains(this._rect.GetChild(index)))
      {
        this._ele = this._rect.GetChild(index).gameObject.GetComponent<ReorderableListElement>() ?? this._rect.GetChild(index).gameObject.AddComponent<ReorderableListElement>();
        this._ele.Init(this._extList);
        this._cachedChildren.Add(this._rect.GetChild(index));
        this._cachedListElement.Add(this._ele);
      }
    }
    yield return (object) 0;
    for (int index = this._cachedChildren.Count - 1; index >= 0; --index)
    {
      if ((Object) this._cachedChildren[index] == (Object) null)
      {
        this._cachedChildren.RemoveAt(index);
        this._cachedListElement.RemoveAt(index);
      }
    }
  }
}
