// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchSplitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchSplitter : TouchControl
{
  public List<TouchControl> targetControlList;

  public TouchSplitter()
  {
    this.ignoreFingerRadius = true;
    this.targetControlList = new List<TouchControl>(4);
  }

  protected override void OnInitControl() => this.ResetControl();

  protected override void OnUpdateControl()
  {
  }

  protected override void OnDestroyControl()
  {
  }

  public override void ResetControl() => this.ReleaseAllTouches();

  public override void ReleaseAllTouches()
  {
    for (int index = 0; index < this.targetControlList.Count; ++index)
    {
      TouchControl targetControl = this.targetControlList[index];
      if ((Object) targetControl != (Object) null)
        targetControl.ReleaseAllTouches();
    }
  }

  public override bool OnTouchStart(
    TouchObject touch,
    TouchControl sender,
    TouchControl.TouchStartType touchStartType)
  {
    bool flag = false;
    for (int index = 0; index < this.targetControlList.Count; ++index)
    {
      TouchControl targetControl = this.targetControlList[index];
      if ((Object) targetControl != (Object) null && targetControl.OnTouchStart(touch, (TouchControl) this, TouchControl.TouchStartType.ProxyPress))
        flag = true;
    }
    return flag;
  }

  public override bool OnTouchEnd(TouchObject touch, TouchControl.TouchEndType touchEndType)
  {
    return false;
  }

  public override bool OnTouchMove(TouchObject touch) => false;

  public override bool OnTouchPressureChange(TouchObject touch) => false;

  public override bool CanBeTouchedDirectly(TouchObject touchObj)
  {
    if (!base.CanBeTouchedDirectly(touchObj))
      return false;
    for (int index = 0; index < this.targetControlList.Count; ++index)
    {
      TouchControl targetControl = this.targetControlList[index];
      if (!((Object) targetControl == (Object) null) && targetControl.CanBeActivatedByOtherControl((TouchControl) this, touchObj))
        return true;
    }
    return false;
  }

  public override bool CanSwipeOverOthers(TouchObject touchObj) => false;

  public override bool CanBeSwipedOverFromNothing(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromNothingDefault(touchObj);
  }

  public override bool CanBeSwipedOverFromRestrictedList(TouchObject touchObj)
  {
    return this.CanBeSwipedOverFromRestrictedListDefault(touchObj);
  }
}
