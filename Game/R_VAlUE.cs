// Decompiled with JetBrains decompiler
// Type: R_VAlUE
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
[Obsolete("组件已废弃，不存在卡组")]
public class R_VAlUE : IReference
{
  public SharedPFloat R_finalVAl;
  public List<VALUE> _values;
  public SpecifyCalType calType;

  public void CalValue() => LogManager.LogError("卡牌组件已废弃");

  public void SafeSetReferenceID(int uid)
  {
    this.R_finalVAl?.SafeSetReferenceID(uid);
    List<VALUE> values = this._values;
    if (values == null)
      return;
    values.SafeSetReferenceID(uid);
  }

  public R_VAlUE Copy()
  {
    R_VAlUE rValUe = ReferencePool.Acquire<R_VAlUE>();
    List<VALUE> values = this._values;
    rValUe._values = values != null ? values.Copy() : (List<VALUE>) null;
    rValUe.calType = this.calType;
    rValUe.R_finalVAl = this.R_finalVAl?.Copy();
    return rValUe;
  }

  public void Clear()
  {
    SharedPFloat rFinalVal = this.R_finalVAl;
    if (rFinalVal != null)
      ((IReference) rFinalVal).Release();
    List<VALUE> values = this._values;
    if (values == null)
      return;
    values.Release();
  }
}
