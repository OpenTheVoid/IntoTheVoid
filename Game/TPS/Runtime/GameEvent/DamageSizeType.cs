// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.DamageSizeType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;
using XLua;

#nullable disable
namespace TPS.RunTime.GameEvent;

[LuaCallCSharp(GenFlag.No)]
public enum DamageSizeType
{
  [UILabelText("关闭")] Close,
  [UILabelText("小-0.4")] Small,
  [UILabelText("中-0.6")] Middle,
  [UILabelText("大-0.8")] Big,
  [UILabelText("极大-1")] Max,
}
