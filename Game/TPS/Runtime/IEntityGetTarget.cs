// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IEntityGetTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public interface IEntityGetTarget : 
  IDynamicParams<IEntityGetTarget>,
  IDynamicReference,
  IDynamicCopy<IEntityGetTarget>,
  IReference,
  IDynamicEditorInit
{
  void Init(int excelID, BeUnit owner, BeUnit caster);

  BeUnit[] GetTarget(List<BeUnit> inputTarget, int count);
}
