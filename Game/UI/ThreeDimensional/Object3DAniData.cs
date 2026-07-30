// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.Object3DAniData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLua;

#nullable disable
namespace UI.ThreeDimensional;

[LuaCallCSharp(GenFlag.No)]
public struct Object3DAniData : IUIObject3DAnimInter, IEquatable<Object3DAniData>
{
  public AnimatorControllerParameterType aniType { get; }

  public AnimationMode AnimationMode { get; set; }

  public int ParamterHashID { get; set; }

  public int animResID { get; }

  public string ClipName { get; set; }

  public Object3DAniData(
    int animID,
    int paramID,
    AnimatorControllerParameterType parameterType,
    AnimationMode mode,
    string clipName)
  {
    this.animResID = animID;
    this.ParamterHashID = paramID;
    this.aniType = parameterType;
    this.AnimationMode = mode;
    this.ClipName = clipName;
  }

  public Object3DAniData(int animID, int paramID, AnimatorControllerParameterType parameterType)
  {
    this.animResID = animID;
    this.ParamterHashID = paramID;
    this.aniType = parameterType;
    this.AnimationMode = AnimationMode.AnimatorController;
    this.ClipName = "";
  }

  public Object3DAniData(
    int animID,
    int paramID,
    AnimatorControllerParameterType parameterType,
    AnimationMode mode)
  {
    this.animResID = animID;
    this.ParamterHashID = paramID;
    this.aniType = parameterType;
    this.AnimationMode = mode;
    this.ClipName = "";
  }

  public bool Equals(Object3DAniData other)
  {
    return this.animResID == other.animResID && this.ParamterHashID == other.ParamterHashID && this.aniType == other.aniType;
  }

  public override bool Equals(object obj) => obj is Object3DAniData other && this.Equals(other);

  public override int GetHashCode()
  {
    return HashCode.Combine<int, int, int>(this.animResID, this.ParamterHashID, (int) this.aniType);
  }

  public static bool operator ==(Object3DAniData left, Object3DAniData right) => left.Equals(right);

  public static bool operator !=(Object3DAniData left, Object3DAniData right)
  {
    return !left.Equals(right);
  }
}
