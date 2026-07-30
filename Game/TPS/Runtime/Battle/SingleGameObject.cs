// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.SingleGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class SingleGameObject : 
  ICommonGameObjectList,
  IDynamicParams<ICommonGameObjectList>,
  IDynamicReference,
  IDynamicCopy<ICommonGameObjectList>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObject singleGameObject;

  public void SafeSetReferenceID(int uid) => this.singleGameObject?.SafeSetReferenceID(uid);

  public ICommonGameObjectList Copy()
  {
    SingleGameObject singleGameObject = ReferencePool.Acquire<SingleGameObject>();
    singleGameObject.singleGameObject = this.singleGameObject?.Copy();
    return (ICommonGameObjectList) singleGameObject;
  }

  public void Clear()
  {
    SharedPGameObject singleGameObject = this.singleGameObject;
    if (singleGameObject == null)
      return;
    ((IReference) singleGameObject).Release();
  }

  public bool Invoke(ref List<GameObject> list)
  {
    if (list == null)
      return false;
    list.Add(this.singleGameObject.Value);
    return true;
  }

  public void EditorInit()
  {
  }
}
