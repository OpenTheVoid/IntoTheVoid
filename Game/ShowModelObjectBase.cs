// Decompiled with JetBrains decompiler
// Type: ShowModelObjectBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public abstract class ShowModelObjectBase : CommonEntityObject
{
  private ShowModelDelayActiveComp[] m_DelayActiveComps;
  private List<FixedUpdateFollow> effectFollowObjs;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.SetDelayActiveComp();
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    this.LaunchDelayActiveComp();
  }

  protected override void OnHideSetParent()
  {
    base.OnHideSetParent();
    this.CloseFXFollow();
  }

  private void SetDelayActiveComp()
  {
    this.m_DelayActiveComps = this.gameObject.GetComponentsInChildren<ShowModelDelayActiveComp>(true);
  }

  private void LaunchDelayActiveComp()
  {
    if (this.m_DelayActiveComps == null)
      return;
    foreach (ShowModelDelayActiveComp delayActiveComp in this.m_DelayActiveComps)
      delayActiveComp.Launch();
  }

  private void StopDelayActiveComp()
  {
    if (this.m_DelayActiveComps == null)
      return;
    foreach (ShowModelDelayActiveComp delayActiveComp in this.m_DelayActiveComps)
      delayActiveComp.Stop();
  }

  public void SetFXToTargetChild(Transform root, bool includeSelf)
  {
    if (!(bool) (Object) this.CachedTransform)
      return;
    LinqExtensions.IsNullOrEmpty<FixedUpdateFollow>((IList<FixedUpdateFollow>) this.effectFollowObjs);
    if (this.effectFollowObjs == null)
      this.effectFollowObjs = new List<FixedUpdateFollow>();
    this.effectFollowObjs.Clear();
    List<FixedUpdateFollow> fixedUpdateFollowList = IPool<FixedUpdateFollow>.Get();
    this.CachedTransform.FindComponentsInChildren<FixedUpdateFollow>(fixedUpdateFollowList, includeSelf);
    foreach (FixedUpdateFollow fixedUpdateFollow in fixedUpdateFollowList)
    {
      if ((Object) fixedUpdateFollow != (Object) null)
      {
        fixedUpdateFollow.SetFollowData(root.gameObject, FixedUpdateFollow.UpdateType.ByParent);
        this.effectFollowObjs.Add(fixedUpdateFollow);
      }
    }
    IPool<FixedUpdateFollow>.Release(fixedUpdateFollowList);
  }

  public void CloseFXFollow()
  {
    if (!LinqExtensions.IsNullOrEmpty<FixedUpdateFollow>((IList<FixedUpdateFollow>) this.effectFollowObjs))
    {
      foreach (FixedUpdateFollow effectFollowObj in this.effectFollowObjs)
      {
        if ((bool) (Object) effectFollowObj && (bool) (Object) effectFollowObj.originParent && (Object) effectFollowObj.originParent == (Object) this.transform)
        {
          effectFollowObj.Clear();
          effectFollowObj.transform.SetParent(this.transform);
        }
      }
    }
    this.effectFollowObjs?.Clear();
  }

  public override void OnObjectRecycle()
  {
    this.StopDelayActiveComp();
    this.CloseFXFollow();
    base.OnObjectRecycle();
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.m_DelayActiveComps = (ShowModelDelayActiveComp[]) null;
  }
}
