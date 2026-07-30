// Decompiled with JetBrains decompiler
// Type: RoomStateEventComponentEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class RoomStateEventComponentEx
{
  public static void SafeSetReferenceID(
    this RoomStateEventComponent.IRoomStateEvent[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (RoomStateEventComponent.IRoomStateEvent roomStateEvent in self)
      roomStateEvent?.SafeSetReferenceID(uid);
  }

  public static RoomStateEventComponent.IRoomStateEvent[] Copy(
    this RoomStateEventComponent.IRoomStateEvent[] self)
  {
    if (self == null)
      return (RoomStateEventComponent.IRoomStateEvent[]) null;
    RoomStateEventComponent.IRoomStateEvent[] roomStateEventArray = new RoomStateEventComponent.IRoomStateEvent[self.Length];
    for (int index = 0; index < self.Length; ++index)
      roomStateEventArray[index] = self[index]?.Copy();
    return roomStateEventArray;
  }

  public static void Release(
    this RoomStateEventComponent.IRoomStateEvent[] self)
  {
    if (self == null)
      return;
    foreach (RoomStateEventComponent.IRoomStateEvent reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
