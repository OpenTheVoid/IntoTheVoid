// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlChildEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public static class ControlChildEx
{
  public static void SafeSetReferenceID(this IControlChildBase[] controlChild, int uid)
  {
    if (controlChild == null)
      return;
    foreach (IControlChildBase controlChildBase in controlChild)
      controlChildBase?.SafeSetReferenceID(uid);
  }

  public static IControlChildBase[] Copy(this IControlChildBase[] controlChild)
  {
    if (controlChild == null)
      return (IControlChildBase[]) null;
    IControlChildBase[] controlChildBaseArray = new IControlChildBase[controlChild.Length];
    for (int index = 0; index < controlChild.Length; ++index)
    {
      if (controlChild[index] != null)
        controlChildBaseArray[index] = controlChild[index]?.Copy();
    }
    return controlChildBaseArray;
  }

  public static void Release(this IControlChildBase[] controlChild)
  {
    if (controlChild == null)
      return;
    for (int index = 0; index < controlChild.Length; ++index)
    {
      if (controlChild[index] != null)
      {
        IControlChildBase reference = controlChild[index];
        if (reference != null)
          ((IReference) reference).Release();
      }
    }
  }
}
