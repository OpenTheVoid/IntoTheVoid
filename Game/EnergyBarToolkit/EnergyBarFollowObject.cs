// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.EnergyBarFollowObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class EnergyBarFollowObject : MonoBehaviour
{
  public GameObject followObject;
  public Vector3 offset;
  [FormerlySerializedAs("barRotation")]
  public Vector3 rotation;
  public ObjectFinder worldCamera = new ObjectFinder(typeof (Camera), "/Main Camera", "MainCamera", ObjectFinder.Method.ByTag);
  public bool lookAtCamera = true;
  public bool updateLookupReference;
  [SerializeField]
  [HideInInspector]
  private Camera renderCamera;
  private Camera cameraReference;
  public Canvas canvas;
  private EnergyBarBase _energyBarBase;

  public void SetCamera(Camera camera) => this.cameraReference = camera;

  private void Awake() => this.updateLookupReference = true;

  public bool IsPossiblyVisible()
  {
    return (UnityEngine.Object) this.followObject != (UnityEngine.Object) null && (UnityEngine.Object) this.cameraReference != (UnityEngine.Object) null && Util.IsPossiblyVisible(this.cameraReference, this.followObject.transform.position);
  }

  private void OnEnable()
  {
  }

  public void InitCamera()
  {
    if (Application.isPlaying && !((UnityEngine.Object) this.cameraReference == (UnityEngine.Object) null) && !this.updateLookupReference)
      return;
    this.cameraReference = this.worldCamera.Lookup<Camera>((UnityEngine.Object) this);
  }

  private void LateUpdate()
  {
    if (!Application.isPlaying || (UnityEngine.Object) this.followObject == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.canvas == (UnityEngine.Object) null)
      this.canvas = this.GetComponentInParent<Canvas>();
    if ((UnityEngine.Object) this.canvas == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.cameraReference == (UnityEngine.Object) null || this.updateLookupReference)
      this.cameraReference = this.worldCamera.Lookup<Camera>((UnityEngine.Object) this);
    if (this.IsPossiblyVisible())
      this.UpdateFollowObject();
    if (!((UnityEngine.Object) this.cameraReference != (UnityEngine.Object) null) || !((UnityEngine.Object) this.canvas != (UnityEngine.Object) null))
      return;
    if (this.canvas.renderMode == UnityEngine.RenderMode.WorldSpace && this.lookAtCamera)
      this.transform.rotation = Quaternion.LookRotation(this.cameraReference.transform.forward, this.cameraReference.transform.up);
    else
      this.transform.rotation = Quaternion.Euler(this.rotation);
  }

  private void UpdateFollowObject()
  {
    if ((UnityEngine.Object) this.canvas == (UnityEngine.Object) null)
      return;
    switch (this.canvas.renderMode)
    {
      case UnityEngine.RenderMode.ScreenSpaceOverlay:
        this.UpdateFollowObjectScreenSpaceOverlay();
        break;
      case UnityEngine.RenderMode.ScreenSpaceCamera:
        this.UpdateFollowObjectScreenSpaceCamera();
        break;
      case UnityEngine.RenderMode.WorldSpace:
        this.UpdateFollowObjectWorldSpace();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void UpdateFollowObjectScreenSpaceOverlay() => this.UpdateScreenSpace();

  private void UpdateFollowObjectScreenSpaceCamera() => this.UpdateScreenSpace();

  private void UpdateScreenSpace()
  {
    if ((UnityEngine.Object) this.cameraReference == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Render Camera must be set for the follow script to work.", (UnityEngine.Object) this);
    }
    else
    {
      Rect pixelRect = this.canvas.pixelRect;
      float x = pixelRect.width / 2f;
      float y = pixelRect.height / 2f;
      Vector3 localPosition = this.cameraReference.WorldToScreenPoint(this.followObject.transform.position + this.offset) - new Vector3(x, y);
      localPosition = new Vector3(localPosition.x / this.canvas.scaleFactor, localPosition.y / this.canvas.scaleFactor);
      MadTransform.SetLocalPosition(this.transform, localPosition);
    }
  }

  private void UpdateFollowObjectWorldSpace()
  {
    MadTransform.SetPosition(this.transform, this.followObject.transform.position + this.offset);
  }
}
