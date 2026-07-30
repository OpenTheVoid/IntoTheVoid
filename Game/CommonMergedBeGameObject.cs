// Decompiled with JetBrains decompiler
// Type: CommonMergedBeGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonMergedBeGameObject : CommonComponentBase
{
  public CommonMergedBeGameObject.IBeGameObjectGroup[] FromArray;
  public SharedPGameObjectList ToList;

  public override void OnAwake(int uid)
  {
    CommonMergedBeGameObject.IBeGameObjectGroup[] fromArray = this.FromArray;
    if (fromArray != null)
      fromArray.SafeSetReferenceID(uid);
    this.ToList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonMergedBeGameObject mergedBeGameObject = ReferencePool.Acquire<CommonMergedBeGameObject>();
    CommonMergedBeGameObject.IBeGameObjectGroup[] fromArray = this.FromArray;
    mergedBeGameObject.FromArray = fromArray != null ? fromArray.Copy() : (CommonMergedBeGameObject.IBeGameObjectGroup[]) null;
    mergedBeGameObject.ToList = this.ToList?.Copy();
    return (IComponent) mergedBeGameObject;
  }

  public override void Clear()
  {
    CommonMergedBeGameObject.IBeGameObjectGroup[] fromArray = this.FromArray;
    if (fromArray != null)
      fromArray.Release();
    SharedPGameObjectList toList = this.ToList;
    if (toList == null)
      return;
    ((IReference) toList).Release();
  }

  public override bool OnEnter()
  {
    if (this.FromArray == null)
    {
      LogManager.LogError("FromArray == null");
      return false;
    }
    if (this.ToList == null)
    {
      LogManager.LogError("ToList == null");
      return false;
    }
    this.ToList?.SetValue(this.FromArray.ToList());
    return true;
  }

  public override bool OnExit() => true;

  public interface IBeGameObjectGroup : 
    IDynamicParams<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IReference,
    IDynamicEditorInit
  {
    List<GameObject> GetBeGameObject();
  }

  public class SingleBeGameObject : 
    CommonMergedBeGameObject.IBeGameObjectGroup,
    IDynamicParams<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPGameObject BeGameObject;

    public void SafeSetReferenceID(int uid) => this.BeGameObject?.SafeSetReferenceID(uid);

    public CommonMergedBeGameObject.IBeGameObjectGroup Copy()
    {
      CommonMergedBeGameObject.SingleBeGameObject singleBeGameObject = ReferencePool.Acquire<CommonMergedBeGameObject.SingleBeGameObject>();
      singleBeGameObject.BeGameObject = this.BeGameObject?.Copy();
      return (CommonMergedBeGameObject.IBeGameObjectGroup) singleBeGameObject;
    }

    public void Clear()
    {
      SharedPGameObject beGameObject = this.BeGameObject;
      if (beGameObject == null)
        return;
      ((IReference) beGameObject).Release();
    }

    public List<GameObject> GetBeGameObject()
    {
      return new List<GameObject>()
      {
        this.BeGameObject.Value
      };
    }

    public void EditorInit()
    {
    }
  }

  public class BeGameObjectList : 
    CommonMergedBeGameObject.IBeGameObjectGroup,
    IDynamicParams<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeGameObject.IBeGameObjectGroup>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPGameObjectList BeGameObjects;

    public void SafeSetReferenceID(int uid) => this.BeGameObjects?.SafeSetReferenceID(uid);

    public CommonMergedBeGameObject.IBeGameObjectGroup Copy()
    {
      CommonMergedBeGameObject.BeGameObjectList beGameObjectList = ReferencePool.Acquire<CommonMergedBeGameObject.BeGameObjectList>();
      beGameObjectList.BeGameObjects = this.BeGameObjects?.Copy();
      return (CommonMergedBeGameObject.IBeGameObjectGroup) beGameObjectList;
    }

    public void Clear()
    {
      SharedPGameObjectList beGameObjects = this.BeGameObjects;
      if (beGameObjects == null)
        return;
      ((IReference) beGameObjects).Release();
    }

    public List<GameObject> GetBeGameObject() => this.BeGameObjects.Value;
    public void EditorInit()
    {
    }
  }
}
