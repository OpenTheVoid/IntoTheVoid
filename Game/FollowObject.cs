// Decompiled with JetBrains decompiler
// Type: FollowObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EnergyBarToolkit;
using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
[ExecuteInEditMode]
public class FollowObject : MonoBehaviour
{
  public GameObject followObject;
  public Vector3 offset;
  [FormerlySerializedAs("barRotation")]
  public Vector3 rotation;
  public ObjectFinder worldCamera = new ObjectFinder(typeof (Camera), "/Main Camera", "MainCamera", ObjectFinder.Method.ByTag);
  public bool updateLookupReference;
  public Animator[] Animators;
  public bool CullAnimator;
  [SerializeField]
  [HideInInspector]
  private Camera renderCamera;
  private Camera cameraReference;
  private Canvas canvas;

  public void SetCamera(Camera camera) => this.cameraReference = camera;

  private void Awake()
  {
    this.updateLookupReference = true;
    int num = this.CullAnimator ? 1 : 0;
  }

  public bool IsPossiblyVisible()
  {
    return (UnityEngine.Object) this.followObject != (UnityEngine.Object) null && (UnityEngine.Object) this.cameraReference != (UnityEngine.Object) null && Util.IsPossiblyVisible(this.cameraReference, this.followObject.transform.position + this.offset, 1.2f);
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
    if (this.canvas == null)
      this.canvas = this.GetComponentInParent<Canvas>();
    if ((UnityEngine.Object) this.canvas == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.cameraReference == (UnityEngine.Object) null || this.updateLookupReference)
      this.cameraReference = this.worldCamera.Lookup<Camera>((UnityEngine.Object) this);
    if (this.IsPossiblyVisible())
    {
      this.UpdateFollowObject();
      this.gameObject.UICustomActive(true);
      int num = this.CullAnimator ? 1 : 0;
    }
    else
    {
      this.gameObject.UICustomActive(false);
      int num = this.CullAnimator ? 1 : 0;
    }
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
      if (Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid())
        return;
      float num = Mathf.Lerp(1f, 0.4f, Mathf.Clamp01(Vector3.Distance(Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position, this.followObject.transform.position) / 10f));
      this.transform.localScale = new Vector3(num, num, num);
    }
  }

  private void UpdateFollowObjectWorldSpace()
  {
    MadTransform.SetPosition(this.transform, this.followObject.transform.position + this.offset);
  }

  public void SetUIActive(bool active)
  {
    this.gameObject.UICustomActive(active);
    int num = this.CullAnimator ? 1 : 0;
  }
}
