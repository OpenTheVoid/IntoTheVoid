// Decompiled with JetBrains decompiler
// Type: CommonNewEntityGroupComponentEXFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
public static class CommonNewEntityGroupComponentEXFunc
{
  public static void SafeSetReferenceID(this SharedParams[] sourceParamsList, int uid)
  {
    if (sourceParamsList == null)
      return;
    foreach (SharedParams sourceParams in sourceParamsList)
      sourceParams?.SafeSetReferenceID(uid);
  }

  public static SharedParams[] Copy(this SharedParams[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return (SharedParams[]) null;
    SharedParams[] sharedParamsArray = GameFramework.Pool.ArrayPool<SharedParams>.Shared.Rent(sourceParamsList.Length);
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
      {
        SharedParams sharedParams = sourceParamsList[index].Copy();
        sharedParamsArray[index] = sharedParams;
      }
    }
    return sharedParamsArray;
  }

  public static void Release(this SharedParams[] sourceParamsList)
  {
    if (sourceParamsList == null)
      return;
    for (int index = 0; index < sourceParamsList.Length; ++index)
    {
      if (sourceParamsList[index] != null)
      {
        SharedParams sourceParams = sourceParamsList[index];
        if (sourceParams != null)
          ((IReference) sourceParams).Release();
      }
    }
    GameFramework.Pool.ArrayPool<SharedParams>.Shared.Return(sourceParamsList, true);
  }
}
