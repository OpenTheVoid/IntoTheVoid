// Decompiled with JetBrains decompiler
// Type: CommonRandomComponentEXFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CommonRandomComponentEXFunc
{
  public static void SafeSetReferenceID(this SharedPBeUnit[] sourceParamsList, int uid)
  {
    if (sourceParamsList == null)
      return;
    foreach (SharedPBeUnit sourceParams in sourceParamsList)
      sourceParams?.SafeSetReferenceID(uid);
  }

  public static SharedPBeUnit[] Copy(this SharedPBeUnit[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return (SharedPBeUnit[]) null;
    SharedPBeUnit[] sharedPbeUnitArray = new SharedPBeUnit[sourceParamsList.Length];
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
        sharedPbeUnitArray[index] = sourceParamsList[index]?.Copy();
    }
    return sharedPbeUnitArray;
  }

  public static void Release(this SharedPBeUnit[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return;
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
      {
        SharedPBeUnit sourceParams = sourceParamsList[index];
        if (sourceParams != null)
          ((IReference) sourceParams).Release();
      }
    }
  }
}
