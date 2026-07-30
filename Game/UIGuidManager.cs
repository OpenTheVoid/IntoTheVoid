// Decompiled with JetBrains decompiler
// Type: UIGuidManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPS.RunTime.Skill;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class UIGuidManager : Singleton<UIGuidManager>
{
  private List<UIArrowGuid> allArrow = new List<UIArrowGuid>();
  private Camera m_Cam;
  private Transform _ParentTransform;
  public NonOverlappingObjects nonOverlappingObjects = new NonOverlappingObjects();

  public void FindCanvas()
  {
    this._ParentTransform = Singleton<SkillUIManager>.GetInstance().GetPlayerCanvasForMapGuide();
  }

  public Transform Parent
  {
    get
    {
      if ((UnityEngine.Object) this._ParentTransform == (UnityEngine.Object) null)
        this.FindCanvas();
      return this._ParentTransform;
    }
  }

  public void SetActive(bool active)
  {
    this.RunUntilExistParent((Action) (() => this.Parent.gameObject.UICustomActive(active)));
  }

  private async void RunUntilExistParent(Action foo)
  {
    UIGuidManager uiGuidManager = this;
    if ((UnityEngine.Object) uiGuidManager._ParentTransform != (UnityEngine.Object) null)
    {
      foo();
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      await UniTask.WaitUntil(new Func<bool>(uiGuidManager.\u003CRunUntilExistParent\u003Eb__8_0));
      foo();
    }
  }

  [CompilerGenerated]
  private bool \u003CRunUntilExistParent\u003Eb__8_0()
  {
    return ((UnityEngine.Object) this._ParentTransform != (UnityEngine.Object) null);
  }

  public override void UnInit()
  {
    base.UnInit();
    this.nonOverlappingObjects?.Stop();
  }

  public UIArrowGuid AddGuid(
    Transform target,
    string path,
    Vector3 offset,
    List<IUIArrowGuidExt> arrowDisplayExts)
  {
    UIArrowGuid arrowGuid = new UIArrowGuid();
    this.RunUntilExistParent((Action) (() => arrowGuid.Init(this.Parent, path, target, offset, arrowDisplayExts)));
    this.allArrow.Add(arrowGuid);
    return arrowGuid;
  }

  public void RemoveGuid(UIArrowGuid arrowGuid)
  {
    arrowGuid.Exit();
    this.allArrow.Remove(arrowGuid);
  }

  public void HideAllGuidExcept(UIArrowGuid arrow, HideArrowReason reason = null)
  {
    this.HideArrowByCond(reason, (Func<UIArrowGuid, bool>) (a => a != arrow));
  }

  public void HideArrowByCond(HideArrowReason reason, Func<UIArrowGuid, bool> cond)
  {
    foreach (UIArrowGuid uiArrowGuid in this.allArrow)
    {
      if (cond(uiArrowGuid))
        uiArrowGuid.ShowOrHideWithAnim(false, reason);
    }
  }

  public void ShowArrowByCond(Func<UIArrowGuid, bool> cond)
  {
    foreach (UIArrowGuid uiArrowGuid in this.allArrow)
    {
      if (cond(uiArrowGuid))
        uiArrowGuid.ShowOrHideWithAnim(true);
    }
  }

  public void Exit()
  {
    foreach (UIArrowGuid uiArrowGuid in this.allArrow)
      uiArrowGuid.Exit();
    this.allArrow.Clear();
  }
}
