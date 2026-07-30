// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FloatToIntNumber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class FloatToIntNumber : EntityArrangementGetCountFunc
{
  public SharedPFloat number;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.number?.SafeSetReferenceID(uid);
  }

  public override IEntityGetCount Copy()
  {
    FloatToIntNumber floatToIntNumber = ReferencePool.Acquire<FloatToIntNumber>();
    floatToIntNumber.number = this.number?.Copy();
    return (IEntityGetCount) floatToIntNumber;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat number = this.number;
    if (number == null)
      return;
    ((IReference) number).Release();
  }

  public override int GetCount()
  {
    if (this.number == null)
      return 1;
    double f = (double) this.number.GetValue();
    int num1 = (int) Mathf.Floor((float) f);
    float num2 = (float) f - (float) num1;
    return (double) num2 > 0.0 && (double) Random.Range(0.0f, 1f) >= (double) num2 ? num1 + 1 : num1;
  }
}
