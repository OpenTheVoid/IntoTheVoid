// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IngamePuzzleManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public class IngamePuzzleManager : Singleton<IngamePuzzleManager>
{
  private static Dictionary<int, ResourceSht> cache;

  public void GetOneTouchDrawAsset(int id, Action<OneTouchDrawAsset> cb)
  {
    ResourceManager.LoadAsset<OneTouchDrawAsset>(AssetPathUtility.GetOneTouchDrawAssetPath(id), (CallBack<OneTouchDrawAsset>) (res =>
    {
      Action<OneTouchDrawAsset> action = cb;
      if (action == null)
        return;
      action(res);
    }));
  }

  public void GetLockPickingAsset(int id, Action<LockPickingAsset> cb)
  {
    ResourceManager.LoadAsset<LockPickingAsset>(AssetPathUtility.GetLockPickingAssetPath(id), (CallBack<LockPickingAsset>) (res =>
    {
      Action<LockPickingAsset> action = cb;
      if (action == null)
        return;
      action(res);
    }));
  }
}
