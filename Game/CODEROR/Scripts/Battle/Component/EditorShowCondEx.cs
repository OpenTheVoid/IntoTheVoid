// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorShowCondEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public static class EditorShowCondEx
{
  public static bool _invoke(this EditorShowCond[] beUnitPredicts)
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

  public static bool _invokeOR(this EditorShowCond[] beUnitPredicts)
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
}
