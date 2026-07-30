// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DDataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public abstract class UIObject3DDataBase : CommonEntityData, IObject3DLoad
{
  public int ResID { get; set; }

  public int GetUid => this.id;

  public CommonEntityObject GetBeObject => this.BeObject;

  public bool IsLoadingComplete { get; set; }

  public UIObject3DBase object3DScript { get; set; }

  public IUIObject3DAnimInter aniData { get; set; }

  public Vector3? rot { get; set; }

  public Action<GameObject> cbFun { get; set; }

  public string ResPath { get; set; }

  public abstract void StartLoad();

  public abstract void Recycle();

  protected abstract void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo);

  protected abstract void ClearSpecificData();

  public virtual void SetLoadData(
    int resID,
    string resPath,
    Vector3? angle,
    UIObject3DBase d3Script,
    IUIObject3DAnimInter animData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack)
  {
    if (this.id == 0)
      this.id = EntityExtension.GenerateSerialId();
    this.ResPath = resPath;
    this.ResID = resID;
    this.object3DScript = d3Script;
    this.aniData = animData;
    this.cbFun = callBack;
    this.rot = angle;
    this.SetSpecificLoadData(otherLoadInfo);
  }

  public virtual void UpdateAnimatorParam()
  {
  }

  public void Release()
  {
    this.object3DScript = (UIObject3DBase) null;
    this.ResID = 0;
    this.ResPath = "";
    this.aniData = (IUIObject3DAnimInter) null;
    this.cbFun = (Action<GameObject>) null;
    this.ClearSpecificData();
  }
}
