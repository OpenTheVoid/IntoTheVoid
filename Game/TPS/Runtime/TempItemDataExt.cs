// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TempItemDataExt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class TempItemDataExt
{
  public const int TestMultiplayerItemData = 16100039;
  public const string TestMultiplayerName = "hhhhhhhhhh";

  public static bool IsTestMultiplayerItemData(this ItemData itemData)
  {
    return itemData.IsNetworkedPlayer;
  }

  public static bool IsNetworkedPlayer(this GameObject obj)
  {
    BeUnit beUnit = obj.TryGetBeUnit();
    return beUnit != null && beUnit.IsNetworkedPlayer();
  }

  public static bool IsNetworkedPlayer(this BeUnit unit) => unit is PlayerUnit;

  public static bool IsLocalPlayer(this BeUnit unit) => unit is SelfUnit;

  public static Vector3 CameraPosition(this PlayerUnit p)
  {
    if ((Object) p.beObject == (Object) null)
      return Vector3.one;
    Vector3 position = p.beObject.transform.position;
    if ((Object) p.beObject == (Object) null)
      return Vector3.one;
    Vector3 pos;
    p.input.GetCamPosition(out pos, out Vector3 _);
    return position + pos;
  }

  public static Vector3 CameraPosition(this BeUnit unit)
  {
    return unit is PlayerUnit p ? TempItemDataExt.CameraPosition(p) : Utility.CameraPosition();
  }

  public static Vector3 CrossDirection(this BeUnit unit)
  {
    if (!(unit is PlayerUnit playerUnit))
      return Utility.CrossDirection();
    Vector3 dir;
    playerUnit.input.GetCrossHairDir(out dir);
    return dir;
  }
}
