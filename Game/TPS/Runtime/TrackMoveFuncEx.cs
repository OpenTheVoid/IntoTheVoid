// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackMoveFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public static class TrackMoveFuncEx
{
  public static void SafeSetReferenceID(this ITrackMoveInterface[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static ITrackMoveInterface[] Copy(this ITrackMoveInterface[] list)
  {
    if (list == null)
      return (ITrackMoveInterface[]) null;
    ITrackMoveInterface[] trackMoveInterfaceArray = new ITrackMoveInterface[list.Length];
    for (int index = 0; index < list.Length; ++index)
      trackMoveInterfaceArray[index] = list[index]?.Copy();
    return trackMoveInterfaceArray;
  }

  public static void Release(this ITrackMoveInterface[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      ITrackMoveInterface reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
