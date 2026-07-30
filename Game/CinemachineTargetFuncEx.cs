// Decompiled with JetBrains decompiler
// Type: CinemachineTargetFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CinemachineTargetFuncEx
{
  public static void SafeSetReferenceID(this ICinemachineTarget[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static ICinemachineTarget[] Copy(this ICinemachineTarget[] list)
  {
    if (list == null)
      return (ICinemachineTarget[]) null;
    ICinemachineTarget[] cinemachineTargetArray = new ICinemachineTarget[list.Length];
    for (int index = 0; index < list.Length; ++index)
      cinemachineTargetArray[index] = list[index]?.Copy();
    return cinemachineTargetArray;
  }

  public static void Release(this ICinemachineTarget[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      ICinemachineTarget reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
