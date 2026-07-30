// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.IUIObject3DAnimInter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
namespace UI.ThreeDimensional;

[LuaCallCSharp(GenFlag.No)]
public interface IUIObject3DAnimInter
{
  int animResID { get; }

  int ParamterHashID { get; set; }

  AnimatorControllerParameterType aniType { get; }

  AnimationMode AnimationMode { get; set; }
}
