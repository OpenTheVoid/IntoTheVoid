// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ITrackSearchCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public interface ITrackSearchCondition : 
  IDynamicParams<ITrackSearchCondition>,
  IDynamicReference,
  IDynamicCopy<ITrackSearchCondition>,
  IReference,
  IDynamicEditorInit
{
  bool CanSearch(Transform entity, Vector3 targetPos);
}
