// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.IBeUnitSpawnerPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public interface IBeUnitSpawnerPos : 
  IDynamicParams<IBeUnitSpawnerPos>,
  IDynamicReference,
  IDynamicCopy<IBeUnitSpawnerPos>,
  IReference,
  IDynamicEditorInit
{
  Vector3 GetPos();
}
