// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.Dir_CrossFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class Dir_CrossFire : 
  IBeUnitSpawnerRot,
  IDynamicParams<IBeUnitSpawnerRot>,
  IDynamicReference,
  IDynamicCopy<IBeUnitSpawnerRot>,
  IReference,
  IDynamicEditorInit
{
  public void SafeSetReferenceID(int uid)
  {
  }

  public IBeUnitSpawnerRot Copy() => (IBeUnitSpawnerRot) ReferencePool.Acquire<Dir_CrossFire>();

  public void Clear()
  {
  }

  public Quaternion GetRot() => Quaternion.LookRotation(Utility.CrossDirection());
  public void EditorInit()
  {
  }
}
