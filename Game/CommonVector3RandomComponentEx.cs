// Decompiled with JetBrains decompiler
// Type: CommonVector3RandomComponentEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CommonVector3RandomComponentEx
{
  public static void SafeSetReferenceID(this SharedPVector3[] Input, int uid)
  {
    if (Input == null)
      return;
    foreach (SharedPVector3 sharedPvector3 in Input)
      sharedPvector3?.SafeSetReferenceID(uid);
  }

  public static SharedPVector3[] Copy(this SharedPVector3[] input)
  {
    if (input == null)
      return (SharedPVector3[]) null;
    SharedPVector3[] sharedPvector3Array = new SharedPVector3[input.Length];
    for (int index = 0; index < input.Length; ++index)
      sharedPvector3Array[index] = input[index]?.Copy();
    return sharedPvector3Array;
  }

  public static void Release(this SharedPVector3[] input)
  {
    if (input == null)
      return;
    foreach (SharedPVector3 reference in input)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
