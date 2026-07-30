// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.IObject3DLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public interface IObject3DLoad
{
  int ResID { get; set; }

  int GetUid { get; }

  CommonEntityObject GetBeObject { get; }

  Action<GameObject> cbFun { get; set; }

  Vector3? rot { get; set; }

  bool IsLoadingComplete { get; set; }

  void SetLoadData(
    int ver,
    string resPath,
    Vector3? angle,
    UIObject3DBase d3Script,
    IUIObject3DAnimInter animData,
    I3DOtherLoadInfo otherLoadInfo = null,
    Action<GameObject> callBack = null);

  void StartLoad();

  void Recycle();

  void UpdateAnimatorParam();

  void Release();
}
