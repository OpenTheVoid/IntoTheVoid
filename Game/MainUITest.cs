// Decompiled with JetBrains decompiler
// Type: MainUITest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
public class MainUITest : MonoBehaviour
{
  public Transform target;
  public float speed = 1f;
  public Transform camera;
  public Transform oriCam;
  public Transform targetCam;
  public GameObject uiObjLeft;
  public GameObject uiObjRight;
  public GameObject model1;
  public GameObject model2;
  public Transform camera2;
  public GameObject uiObjLeft2;
  public GameObject uiObjRight2;

  private void Start()
  {
  }

  private void Update()
  {
    if (!Input.GetKeyDown(KeyCode.P))
      return;
    this.model1.gameObject.CustomActive(true);
    this.model2.gameObject.CustomActive(false);
    this.uiObjLeft.CustomActive(false);
    this.uiObjLeft.transform.localScale = new Vector3(0.0f, 1f, 1f);
    this.uiObjRight.CustomActive(false);
    this.uiObjRight.transform.localScale = new Vector3(0.0f, 1f, 1f);
    TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(DOTween.To((DOGetter<Vector3>) (() => this.oriCam.position), (DOSetter<Vector3>) (pos => this.camera.transform.position = pos), this.targetCam.position, 0.7f), Ease.Linear), true);
    TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(DOTween.To((DOGetter<Vector3>) (() => this.oriCam.transform.eulerAngles), (DOSetter<Vector3>) (rot => this.camera.transform.eulerAngles = rot), this.targetCam.transform.eulerAngles, 0.3f), Ease.Linear), true);
    DOVirtual.DelayedCall(0.4f, (TweenCallback) (() =>
    {
      TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(this.uiObjLeft.transform, 1f, 0.1f), Ease.InQuad);
      this.uiObjLeft.CustomActive(true);
      TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(this.uiObjRight.transform, 1f, 0.1f), Ease.InQuad);
      this.uiObjRight.CustomActive(true);
    }));
  }
}
