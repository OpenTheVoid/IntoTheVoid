// Decompiled with JetBrains decompiler
// Type: TPS.Lua.UIEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
public enum UIEvent
{
  OnOpen,
  OnOpened,
  OnRecycle,
  OnRecycled,
  OnClose,
  OnClosed,
  OnHide,
  OnShow,
  OnInit,
  OnDestroy,
  OnRefresh,
  OnStartEnterAnim,
  OnCompleteEnterAnim,
  OnStartExitAnim,
  OnCompleteExitAnim,
}
