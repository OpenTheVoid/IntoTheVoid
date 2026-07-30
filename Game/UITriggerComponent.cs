// Decompiled with JetBrains decompiler
// Type: UITriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (BoxCollider2D), typeof (Rigidbody2D))]
public class UITriggerComponent : MonoBehaviour
{
  private Rigidbody2D rigidbody;
  private BoxCollider2D collider;
  private RectTransform rt;
  private List<Collider2D> triggerObjs;
  private Action<bool> cbFun;

  public int triggersNum
  {
    get
    {
      List<Collider2D> triggerObjs = this.triggerObjs;
      return triggerObjs == null ? 0 : (triggerObjs.Count);
    }
  }

  public void Init(Action<bool> triggerEvent, bool resetSize)
  {
    this.triggerObjs = new List<Collider2D>();
    this.rt = this.gameObject.GetComponent<RectTransform>();
    this.rigidbody = this.gameObject.GetComponent<Rigidbody2D>();
    this.rigidbody.bodyType = RigidbodyType2D.Kinematic;
    this.collider = this.gameObject.GetComponent<BoxCollider2D>();
    this.collider.isTrigger = true;
    if (resetSize)
      this.collider.size = new Vector2(this.rt.rect.width, this.rt.rect.height);
    this.cbFun = triggerEvent;
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (this.triggerObjs.Contains(col))
      return;
    this.triggerObjs.Add(col);
    Action<bool> cbFun = this.cbFun;
    if (cbFun == null)
      return;
    cbFun(true);
  }

  private void OnTriggerExit2D(Collider2D col)
  {
    if (!this.triggerObjs.Contains(col))
      return;
    this.triggerObjs.Remove(col);
    Action<bool> cbFun = this.cbFun;
    if (cbFun == null)
      return;
    cbFun(false);
  }

  public void Dispose()
  {
    this.cbFun = (Action<bool>) null;
    this.triggerObjs?.Clear();
  }
}
