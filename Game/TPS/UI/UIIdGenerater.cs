// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIIdGenerater
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIIdGenerater
{
  private const int Mask30bit = 1073741823 /*0x3FFFFFFF*/;
  private const int Mask24bit = 16777215 /*0xFFFFFF*/;
  private const int Mask10bit = 1023 /*0x03FF*/;
  private static uint scriptVal;
  private static uint serialVal;
  private static uint uiCompVal;
  public static readonly uint MinSerialID = 5000;

  private static long GetValue()
  {
    if (++UIIdGenerater.scriptVal > 16777214U)
      UIIdGenerater.scriptVal = 0U;
    return (long) UIIdGenerater.scriptVal;
  }

  public static uint GetSerialID()
  {
    if (++UIIdGenerater.serialVal > 1073741822U)
      UIIdGenerater.serialVal = UIIdGenerater.MinSerialID;
    if (UIIdGenerater.serialVal < UIIdGenerater.MinSerialID)
      UIIdGenerater.serialVal = UIIdGenerater.MinSerialID;
    return UIIdGenerater.serialVal;
  }

  private static uint GetUIVal()
  {
    if (++UIIdGenerater.uiCompVal > 16777214U)
      UIIdGenerater.uiCompVal = 0U;
    return UIIdGenerater.uiCompVal;
  }

  public static long GetItemScriptID(uint winID, uint serID)
  {
    long num = UIIdGenerater.GetValue();
    return ((0L | (long) winID) << 30 | (long) serID) << 24 | (long) (uint) num;
  }

  public static long GetUIComponentID(long scriptID)
  {
    return scriptID & -16777216L | (long) UIIdGenerater.GetUIVal();
  }

  public static void AnalysisID(long id, out uint winID, out uint serID, out uint valID)
  {
    ulong num1 = (ulong) id;
    valID = (uint) (num1 & 16777215UL /*0xFFFFFF*/);
    ulong num2 = num1 >> 24;
    serID = (uint) num2 & 16777215U /*0xFFFFFF*/;
    ulong num3 = num2 >> 30;
    winID = (uint) (num3 & 1023UL /*0x03FF*/);
  }

  public static void ToString(long id)
  {
  }
}
