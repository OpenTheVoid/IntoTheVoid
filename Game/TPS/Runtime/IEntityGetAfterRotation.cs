// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IEntityGetAfterRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public interface IEntityGetAfterRotation : 
  IDynamicParams<IEntityGetAfterRotation>,
  IDynamicReference,
  IDynamicCopy<IEntityGetAfterRotation>,
  IReference,
  IDynamicEditorInit
{
  void ChangeRotation(ref Quaternion rotation);
}
