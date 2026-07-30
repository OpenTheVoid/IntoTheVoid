// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TagData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using XLua;

#nullable disable
namespace TPS.RunTime.Quest;

[LuaCallCSharp(GenFlag.No)]
public struct TagData(string tag, ActionTag _type, int initialValue = 0)
{
  public int value = initialValue;
  public ActionTag type = _type;
  public string tag = tag;
}
