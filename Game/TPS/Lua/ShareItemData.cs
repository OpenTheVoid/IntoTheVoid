// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ShareItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[LuaCallCSharp(GenFlag.No)]
public class ShareItemData : ItemData
{
  public Dictionary<int, SimpleModData> PreLoadModInfoGroup;
  public List<RivenAttribute> PreCurrentAttributes;

  public override void CopyData(ItemData newData)
  {
    base.CopyData(newData);
    if (!(newData is ShareItemData shareItemData))
      return;
    shareItemData.PreLoadModInfoGroup = this.PreLoadModInfoGroup;
    shareItemData.PreCurrentAttributes = this.PreCurrentAttributes;
  }
}
