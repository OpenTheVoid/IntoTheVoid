// Decompiled with JetBrains decompiler
// Type: ScreenAdapterTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ScreenAdapterTools : Singleton<ScreenAdapterTools>
{
  public override void Init()
  {
    if (this.m_Init)
      return;
    if (Application.platform == RuntimePlatform.Android)
    {
      int screenDisplayCutout = RoRSDKInterfaceBase.Instance.GetScreenDisplayCutout();
      Debug.Log((object) $"[ScreenAdapter]=>height={screenDisplayCutout}");
      if (screenDisplayCutout > 0)
        UGUITool.PixelZoom = (float) screenDisplayCutout * 1.5f;
      this.ScreenAdapter();
    }
    UGUITool.ScreenOriginType();
  }

  private void ScreenAdapter()
  {
    double num1 = (double) Screen.width * 1.0 / ((double) Screen.height * 1.0);
    double num2 = 1.7776999473571777;
    float num3 = (float) Screen.width * 1f / (float) Screen.height;
    int num4 = 1920;
    int num5 = 1080;
    bool fullscreen = false;
    if (num1 > num2)
    {
      Debug.Log((object) "[ScreenAdapter]=>以高度适配");
      fullscreen = true;
      num4 = Mathf.CeilToInt(1080f * num3);
      if ((double) UGUITool.PixelZoom != 0.0)
      {
        UGUITool.SpecialAdaptRadio = (float) (((double) num4 - (double) UGUITool.PixelZoom) * 1.0) / (float) num4;
        UGUITool.SpecialAdaptRadioLeft = UGUITool.SpecialAdaptRadio;
      }
    }
    else if (num1 < num2)
    {
      num5 = Mathf.CeilToInt(1920f / num3);
      if ((double) UGUITool.PixelZoom != 0.0)
      {
        UGUITool.SpecialAdaptRadio = (float) (((double) num4 - (double) UGUITool.PixelZoom) * 1.0) / (float) num4;
        UGUITool.SpecialAdaptRadioLeft = UGUITool.SpecialAdaptRadio;
      }
    }
    UGUITool.canvasHeight = num5;
    UGUITool.canvasWidth = num4;
    Debug.Log((object) $"[ScreenAdapter]=>newwidth+{num4},newheight={num5},fullScene={fullscreen}");
    Screen.SetResolution(num4, num5, fullscreen);
    CanvasScaler component = GameObject.Find("UIManager/DefaultUI").gameObject.GetComponent<CanvasScaler>();
    if ((Object) component == (Object) null)
      return;
    component.referenceResolution = new Vector2((float) num4, (float) num5);
    Debug.Log((object) $"[ScreenAdapter]=>ScreenDisplayCutout={UGUITool.PixelZoom}");
    UGUITool.SetScreen(0);
  }
}
