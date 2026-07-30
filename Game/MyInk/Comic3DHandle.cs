// Decompiled with JetBrains decompiler
// Type: MyInk.Comic3DHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

internal class Comic3DHandle : IComic3DHandle, IReference
{
  private readonly int Main = Shader.PropertyToID("_Main");
  private CommonEntityData _Comic3DPrefab;
  public CutComic _Comic3DRoot;
  private Texture2D _ScreenShot;
  private Action StartCutSceneCallBack;
  private Action EndCutSceneCallBack;

  public void Load(FungusSht fungusSht, Action CallBack)
  {
    this.StartCutSceneCallBack = (Action) null;
    this.StartCutSceneCallBack += CallBack;
    this._Comic3DPrefab = EntityExtension.ShowCommonEntity("UI/Prefab/Dialogue/Comic3DRoot", (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.CachedTransform.localPosition = new Vector3(7777f, 7777f, 7777f);
      EntityExtension.SetEntityInstanceLocked(entity.Entity, true);
      this._Comic3DRoot = entity.GetComponent<CutComic>();
      Camera component = entity.transform.Find("ComicCamera").GetComponent<Camera>();
      component.gameObject.CustomActive(false);
      Camera comicCamera = Singleton<UICameraManager>.instance.comicCamera;
      comicCamera.transform.position = component.transform.position;
      comicCamera.transform.rotation = component.transform.rotation;
      comicCamera.gameObject.CustomActive(true);
      entity.gameObject.CustomActive(false);
      this.SetStartCutScene();
    }));
  }

  public void UnLoad(Action CallBack = null)
  {
    this.EndCutSceneCallBack = (Action) null;
    this.EndCutSceneCallBack += CallBack;
    Animator component = this._Comic3DPrefab?.BeObject?.transform.GetComponent<Animator>();
    if ((bool) (UnityEngine.Object) component)
    {
      component.Play("ExitAnim", -1, 0.0f);
      Timing.CallDelayed(0.67f, new Action(this.SetEndCutScene));
    }
    else
      this.SetEndCutScene();
  }

  public void Show()
  {
    CommonEntityData comic3Dprefab = this._Comic3DPrefab;
    if (comic3Dprefab == null)
      return;
    CommonEntityObject beObject = comic3Dprefab.BeObject;
    if (beObject == null)
      return;
    beObject.CustomActive(true);
  }

  public void SetComicCamera(bool enable)
  {
    Singleton<UICameraManager>.instance.comicCamera.enabled = enable;
  }

  private void SetStartCutScene()
  {
    Action cutSceneCallBack = this.StartCutSceneCallBack;
    if (cutSceneCallBack != null)
      cutSceneCallBack();
    this.StartCutSceneCallBack = (Action) null;
  }

  private void SetEndCutScene()
  {
    Action cutSceneCallBack = this.EndCutSceneCallBack;
    if (cutSceneCallBack != null)
      cutSceneCallBack();
    this.EndCutSceneCallBack = (Action) null;
  }

  public void Clear()
  {
    Singleton<UICameraManager>.instance.comicCamera.gameObject.CustomActive(false);
    EntityExtension.HideCommonEntity((BaseObject) this._Comic3DPrefab.BeObject);
    this._Comic3DPrefab.BeObject = (CommonEntityObject) null;
    this._Comic3DPrefab = (CommonEntityData) null;
  }
}
