// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IGiveDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public interface IGiveDamage : 
  IDynamicParams<IGiveDamage>,
  IDynamicReference,
  IDynamicCopy<IGiveDamage>,
  IReference,
  IDynamicEditorInit
{
  void GiveDamage(EntityUnit entityUnit, BeUnit target, HurtBox hurtBox = null);
}
