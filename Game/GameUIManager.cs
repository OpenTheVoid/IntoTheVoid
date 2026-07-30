// Decompiled with JetBrains decompiler
// Type: GameUIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
public class GameUIManager : MonoBehaviour
{
  public static GameUIManager Instance;
  public Canvas uiCanvas;
  public Canvas worrdCanvas;
  public Transform worldCameraTra;
  public Transform ctrlCameraTra;
  public Transform uiCameraTra;

  private void Awake()
  {
    if ((Object) GameUIManager.Instance == (Object) null)
      GameUIManager.Instance = this;
    this.InitUICameraProperty();
  }

  private void InitUICameraProperty()
  {
    if (!((Object) this.uiCameraTra != (Object) null))
      return;
    Camera component = this.uiCameraTra.transform.GetComponent<Camera>();
    if (!(bool) (Object) component)
      return;
    component.allowDynamicResolution = false;
    component.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
  }

  public Transform GetUICanvas() => this.uiCanvas.transform;

  public Transform GetWorldCanvas() => this.worrdCanvas.transform;

  public Transform GetworldCameraTra() => this.worldCameraTra;

  public Transform GetCtrlCamera() => this.ctrlCameraTra;

  public Transform GetUICamera() => this.uiCameraTra;
}
