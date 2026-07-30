// Decompiled with JetBrains decompiler
// Type: AimIndicatorLineComponentEXFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class AimIndicatorLineComponentEXFunc
{
  public static void SafeSetReferenceID(
    this AimIndicatorLineComponent.IAimIndicatorBase[] sourceParamsList,
    int uid)
  {
    if (sourceParamsList == null)
      return;
    foreach (AimIndicatorLineComponent.IAimIndicatorBase sourceParams in sourceParamsList)
      sourceParams?.SafeSetReferenceID(uid);
  }

  public static AimIndicatorLineComponent.IAimIndicatorBase[] Copy(
    this AimIndicatorLineComponent.IAimIndicatorBase[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return (AimIndicatorLineComponent.IAimIndicatorBase[]) null;
    AimIndicatorLineComponent.IAimIndicatorBase[] aimIndicatorBaseArray = new AimIndicatorLineComponent.IAimIndicatorBase[sourceParamsList.Length];
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
        aimIndicatorBaseArray[index] = sourceParamsList[index]?.Copy();
    }
    return aimIndicatorBaseArray;
  }

  public static void Release(
    this AimIndicatorLineComponent.IAimIndicatorBase[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return;
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
      {
        AimIndicatorLineComponent.IAimIndicatorBase sourceParams = sourceParamsList[index];
        if (sourceParams != null)
          ((IReference) sourceParams).Release();
      }
    }
  }
}
