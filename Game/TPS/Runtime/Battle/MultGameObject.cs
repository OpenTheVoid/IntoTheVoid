// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.MultGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class MultGameObject : 
  ICommonGameObjectList,
  IDynamicParams<ICommonGameObjectList>,
  IDynamicReference,
  IDynamicCopy<ICommonGameObjectList>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObjectList singleGameObjectList;

  public void SafeSetReferenceID(int uid) => this.singleGameObjectList?.SafeSetReferenceID(uid);

  public ICommonGameObjectList Copy()
  {
    MultGameObject multGameObject = ReferencePool.Acquire<MultGameObject>();
    multGameObject.singleGameObjectList = this.singleGameObjectList?.Copy();
    return (ICommonGameObjectList) multGameObject;
  }

  public void Clear()
  {
    SharedPGameObjectList singleGameObjectList = this.singleGameObjectList;
    if (singleGameObjectList == null)
      return;
    ((IReference) singleGameObjectList).Release();
  }

  public bool Invoke(ref List<GameObject> list)
  {
    if (this.singleGameObjectList == null || list == null || this.singleGameObjectList.Value == null)
      return false;
    list.AddRange((IEnumerable<GameObject>) this.singleGameObjectList.Value);
    return true;
  }

  public void EditorInit()
  {
  }
}
