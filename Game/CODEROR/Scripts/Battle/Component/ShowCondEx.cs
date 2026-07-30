// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ShowCondEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public static class ShowCondEx
{
  public static void SafeSetReferenceID(this ShowCond[] beUnitPredicts, int uid)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      beUnitPredicts[index]?.SafeSetReferenceID(uid);
  }

  public static void Release(this ShowCond[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      ShowCond beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }

  public static ShowCond[] Copy(this ShowCond[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return (ShowCond[]) null;
    ShowCond[] showCondArray = new ShowCond[beUnitPredicts.Length];
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      showCondArray[index] = beUnitPredicts[index]?.Copy();
    return showCondArray;
  }

  public static bool _invoke(this ShowCond[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return true;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      if (!beUnitPredicts[index].Invoke())
        return false;
    }
    return true;
  }

  public static bool _invokeOR(this ShowCond[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return true;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      if (beUnitPredicts[index].Invoke())
        return true;
    }
    return false;
  }

  public static void Clear(this ShowCond[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      ShowCond beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }
}
