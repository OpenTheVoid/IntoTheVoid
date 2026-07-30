// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynSharedPVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class DynSharedPVector3 : 
  IDynamicReference,
  IDynamicCopy<DynSharedPVector3>,
  IReference,
  IDynamicEditorInit
{
  [HideInInspector]
  public virtual Vector3 Value { get; set; }

  public abstract void SafeSetReferenceID(int id);

  public abstract DynSharedPVector3 Copy();

  public abstract void Clear();

  public abstract void EditorInit();
}
