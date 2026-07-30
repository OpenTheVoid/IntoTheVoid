// Decompiled with JetBrains decompiler
// Type: Frame.Render.RenderStateType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace Frame.Render;

[LuaCallCSharp(GenFlag.No)]
public enum RenderStateType
{
  MainState = 0,
  WindowState = 1,
  TeamChooseState = 2,
  MapState = 3,
  FightingState = 4,
  FightEndState = 5,
  JustPanelState = 6,
  MainMenuState = 7,
  SkyCameraDisplayState = 8,
  CraftState = 9,
  WeaponRackState = 10, // 0x0000000A
  WindAnimatorTranslate = 11, // 0x0000000B
  FullDialogue = 12, // 0x0000000C
  Count = 13, // 0x0000000D
  TimelineDialogue = 13, // 0x0000000D
  ShopDisplayState = 14, // 0x0000000E
}
