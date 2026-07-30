// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GlobalSensitiveType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;
using XLua;

#nullable disable
namespace TPS.RunTime.GameEvent;

[LuaCallCSharp(GenFlag.No)]
public enum GlobalSensitiveType
{
  [UILabelText("低")] Low,
  [UILabelText("中")] Middle,
  [UILabelText("高")] High,
  [UILabelText("自定义")] Custom,
}
