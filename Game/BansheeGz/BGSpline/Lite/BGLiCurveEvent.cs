// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public abstract class BGLiCurveEvent
{
  private int transactionLevel;

  public event EventHandler ChangedParams;

  protected bool ParamChanged<T>(ref T oldValue, T newValue)
  {
    bool flag1 = (object) oldValue == null;
    bool flag2 = (object) newValue == null;
    if (flag1 & flag2 || flag1 == flag2 && oldValue.Equals((object) newValue))
      return false;
    oldValue = newValue;
    this.FireChangedParams();
    return true;
  }

  public void FireChangedParams()
  {
    if (this.ChangedParams == null || this.transactionLevel != 0)
      return;
    this.ChangedParams((object) this, (EventArgs) null);
  }
}
