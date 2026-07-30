// Decompiled with JetBrains decompiler
// Type: BuffUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
public static class BuffUtilities
{
  public static IEnumerable<ValueDropdownItem<BuffFlag>> GetBuffFlagOptions()
  {
    return Enum.GetValues(typeof (BuffFlag)).Cast<BuffFlag>().Select<BuffFlag, ValueDropdownItem<BuffFlag>>((Func<BuffFlag, ValueDropdownItem<BuffFlag>>) (x => new ValueDropdownItem<BuffFlag>(x.ToString(), x)));
  }

  public static float MultBuffStack(AllValueSht sht, int index, int buffLayer)
  {
    FormulaUtilities.BuffVal cal = FormulaCalculate.cal;
    cal.BuffStack = (double) buffLayer;
    switch (index)
    {
      case 1:
        cal.BuffValue = (double) sht.Val_1;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_1) ? 0.0 : (double) sht.StackMult_1[0];
        break;
      case 2:
        cal.BuffValue = (double) sht.Val_2;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_2) ? 0.0 : (double) sht.StackMult_2[0];
        break;
      case 3:
        cal.BuffValue = (double) sht.Val_3;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_3) ? 0.0 : (double) sht.StackMult_3[0];
        break;
      case 4:
        cal.BuffValue = (double) sht.Val_4;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_4) ? 0.0 : (double) sht.StackMult_4[0];
        break;
      case 5:
        cal.BuffValue = (double) sht.Val_5;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_5) ? 0.0 : (double) sht.StackMult_5[0];
        break;
      case 6:
        cal.BuffValue = (double) sht.Val_6;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_6) ? 0.0 : (double) sht.StackMult_6[0];
        break;
      case 7:
        cal.BuffValue = (double) sht.Val_7;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_7) ? 0.0 : (double) sht.StackMult_7[0];
        break;
      case 8:
        cal.BuffValue = (double) sht.Val_8;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_8) ? 0.0 : (double) sht.StackMult_8[0];
        break;
      case 9:
        cal.BuffValue = (double) sht.Val_9;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_9) ? 0.0 : (double) sht.StackMult_9[0];
        break;
      case 10:
        cal.BuffValue = (double) sht.Val_10;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_10) ? 0.0 : (double) sht.StackMult_10[0];
        break;
    }
    return (float) cal.GetValue();
  }
}
