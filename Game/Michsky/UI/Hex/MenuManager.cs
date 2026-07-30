// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.MenuManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
public class MenuManager : MonoBehaviour
{
  public Animator splashScreen;
  [SerializeField]
  private GameObject mainContent;
  [SerializeField]
  private ImageFading initPanel;
  private float splashInTime;
  private float splashOutTime;

  public UIManager UIManagerAsset => MonoSingleton<HexUIManager>.Instance.customUIManager;

  private void Awake()
  {
    Time.timeScale = 1f;
    if ((Object) this.initPanel != (Object) null)
      this.initPanel.gameObject.SetActive(true);
    if (!((Object) this.splashScreen != (Object) null))
      return;
    this.splashScreen.gameObject.SetActive(false);
  }

  private void Start() => this.StartCoroutine("StartInitialize");

  public void DisableSplashScreen()
  {
    this.StopCoroutine("DisableSplashScreenAnimator");
    this.StartCoroutine("FinalizeSplashScreen");
    this.splashScreen.enabled = true;
    this.splashScreen.Play("Out");
  }

  private void Initialize()
  {
    if ((Object) this.UIManagerAsset == (Object) null || (Object) this.mainContent == (Object) null)
    {
      Debug.LogError((object) "<b>[Hex UI]</b> Cannot initialize the resources due to missing resources.", (Object) this);
    }
    else
    {
      this.mainContent.gameObject.CustomActive(false);
      bool flag = false;
      if (this.UIManagerAsset.enableSplashScreen && this.UIManagerAsset.showSplashScreenOnce && (Object) GameObject.Find("[Hex UI - Splash Screen Helper]") != (Object) null)
      {
        this.UIManagerAsset.enableSplashScreen = false;
        flag = true;
      }
      if (this.UIManagerAsset.enableSplashScreen)
      {
        if ((Object) this.splashScreen == (Object) null)
        {
          Debug.LogError((object) "<b>[Hex UI]</b> Splash Screen is enabled but its resource is missing. Please assign the correct variable for 'Splash Screen'.", (Object) this);
          return;
        }
        AnimationClip[] animationClips = this.splashScreen.runtimeAnimatorController.animationClips;
        this.splashInTime = animationClips[0].length;
        this.splashOutTime = animationClips[1].length;
        this.splashScreen.enabled = true;
        this.splashScreen.gameObject.SetActive(true);
        this.StartCoroutine("DisableSplashScreenAnimator");
        if (this.UIManagerAsset.showSplashScreenOnce)
        {
          GameObject target = new GameObject();
          target.name = "[Hex UI - Splash Screen Helper]";
          Object.DontDestroyOnLoad((Object) target);
        }
      }
      else
      {
        if ((Object) this.mainContent == (Object) null)
        {
          Debug.LogError((object) "<b>[Hex UI]</b> 'Main Panels' is missing. Please assign the correct variable for 'Main Panels'.", (Object) this);
          return;
        }
        if ((Object) this.splashScreen != (Object) null)
          this.splashScreen.gameObject.SetActive(false);
        this.mainContent.gameObject.CustomActive(false);
        this.StartCoroutine("FinalizeSplashScreen");
      }
      if (!flag || !this.UIManagerAsset.showSplashScreenOnce)
        return;
      this.UIManagerAsset.enableSplashScreen = true;
    }
  }

  private IEnumerator StartInitialize()
  {
    yield return (object) new WaitForSeconds(0.5f);
    if ((Object) this.initPanel != (Object) null)
      this.initPanel.FadeOut();
    this.Initialize();
  }

  private IEnumerator DisableSplashScreenAnimator()
  {
    yield return (object) new WaitForSeconds(this.splashInTime + 0.1f);
    this.splashScreen.enabled = false;
  }

  private IEnumerator FinalizeSplashScreen()
  {
    yield return (object) new WaitForSeconds(this.splashOutTime + 0.1f);
    if ((Object) this.UIManagerAsset != (Object) null && this.UIManagerAsset.enableSplashScreen)
      this.splashScreen.gameObject.SetActive(false);
    this.mainContent.gameObject.CustomActive(true);
    if ((Object) ControllerManager.instance != (Object) null && ControllerManager.instance.gamepadEnabled && (Object) ControllerManager.instance.firstSelected != (Object) null && ControllerManager.instance.firstSelected.activeInHierarchy)
      EventSystem.current.SetSelectedGameObject(ControllerManager.instance.firstSelected);
  }
}
