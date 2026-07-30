// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ICommonBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public interface ICommonBeUnitList : 
  IDynamicParams<ICommonBeUnitList>,
  IDynamicReference,
  IDynamicCopy<ICommonBeUnitList>,
  IReference,
  IDynamicEditorInit
{
  bool Invoke(ref List<BeUnit> list);
}
