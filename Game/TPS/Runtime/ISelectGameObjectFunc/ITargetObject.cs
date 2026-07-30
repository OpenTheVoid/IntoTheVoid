// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.ITargetObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public interface ITargetObject : 
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos);
}
