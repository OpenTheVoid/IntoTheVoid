// Decompiled with JetBrains decompiler
// Type: XLua.HotfixDelegateBridge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace XLua;

public static class HotfixDelegateBridge
{
  public static bool xlua_get_hotfix_flag(int idx)
  {
    return idx < DelegateBridge.DelegateBridgeList.Length && DelegateBridge.DelegateBridgeList[idx] != null;
  }

  public static DelegateBridge Get(int idx) => DelegateBridge.DelegateBridgeList[idx];

  public static void Set(int idx, DelegateBridge val)
  {
    if (idx >= DelegateBridge.DelegateBridgeList.Length)
    {
      DelegateBridge[] delegateBridgeArray = new DelegateBridge[idx + 1];
      for (int index = 0; index < DelegateBridge.DelegateBridgeList.Length; ++index)
        delegateBridgeArray[index] = DelegateBridge.DelegateBridgeList[index];
      DelegateBridge.DelegateBridgeList = delegateBridgeArray;
    }
    DelegateBridge.DelegateBridgeList[idx] = val;
  }
}
