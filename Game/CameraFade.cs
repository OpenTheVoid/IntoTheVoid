// Decompiled with JetBrains decompiler
// Type: CameraFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CameraFade : MonoBehaviour
{
  private static Color textureColor = Color.black;
  private static CameraFade instance = (CameraFade) null;
  public static CallBack FadeCompleteCallBack;
  private static bool isFading = false;
  private List<CameraFade.CameraFadeData> currentFadeDatas = new List<CameraFade.CameraFadeData>();
  private float alpha;
  private Texture2D crossfadeTexture;
  private Color tempColor;
  private static List<CameraFade.CameraFadeData> cacheData = new List<CameraFade.CameraFadeData>();

  public static CameraFade Instance
  {
    get
    {
      if ((Object) CameraFade.instance == (Object) null)
      {
        CameraFade.instance = new GameObject("[CameraFade]").SafeAddComponent<CameraFade>();
        CameraFade.instance.Init();
      }
      return CameraFade.instance;
    }
  }

  public static bool IsFading => CameraFade.isFading;

  public static void SetColor(Color color) => CameraFade.textureColor = color;

  private void Init()
  {
    this.alpha = 0.0f;
    this.tempColor = GUI.color;
    if (!((Object) this.crossfadeTexture == (Object) null))
      return;
    this.crossfadeTexture = new Texture2D(1, 1, TextureFormat.RGB24, false);
    this.crossfadeTexture.SetPixel(0, 0, CameraFade.textureColor);
    this.crossfadeTexture.Apply();
  }

  public static void FadeIn(
    float fadeTime,
    CallBack completeCallBack = null,
    bool isForceAlpha = false,
    float delay = 0.0f)
  {
    CameraFade.Instance.StartFadeFunc(CameraFade.GetCameraFadeData(CameraFade.CameraFadeType.FadeIn, isForceAlpha, delay, fadeTime, completeCallBack));
  }

  public static void FadeOut(
    float fadeTime,
    CallBack completeCallBack = null,
    bool isForceAlpha = false,
    float delay = 0.0f)
  {
    CameraFade.Instance.StartFadeFunc(CameraFade.GetCameraFadeData(CameraFade.CameraFadeType.FadeOut, isForceAlpha, delay, fadeTime, completeCallBack));
  }

  public static void FadeInToOut(
    float _fadeInTime,
    float afterInDelayTime,
    float _fadeOutTime,
    CallBack afterFadeInCallback = null,
    CallBack afterFadeOutCallback = null,
    float delay = 0.0f,
    bool isForceAlpha = false)
  {
    CameraFade.Instance.StartFadeFunc(CameraFade.GetCameraFadeData(CameraFade.CameraFadeType.FadeIn, isForceAlpha, delay, _fadeInTime, afterFadeInCallback), CameraFade.GetCameraFadeData(CameraFade.CameraFadeType.FadeOut, isForceAlpha, afterInDelayTime, _fadeOutTime, afterFadeOutCallback));
  }

  public void Restet()
  {
    if (this.currentFadeDatas.Count > 0)
    {
      foreach (CameraFade.CameraFadeData currentFadeData in this.currentFadeDatas)
      {
        if (currentFadeData.completeCallBack != null)
          currentFadeData.completeCallBack();
      }
    }
    this.currentFadeDatas.Clear();
    CameraFade.cacheData.Clear();
    this.alpha = 0.0f;
    CameraFade.isFading = false;
  }

  private void StartFadeFunc(params CameraFade.CameraFadeData[] paras)
  {
    if (this.currentFadeDatas.Count > 0)
    {
      foreach (CameraFade.CameraFadeData currentFadeData in this.currentFadeDatas)
      {
        if (currentFadeData.completeCallBack != null)
          currentFadeData.completeCallBack();
        CameraFade.cacheData.Add(currentFadeData);
      }
      this.currentFadeDatas.Clear();
    }
    for (int index = 0; index < paras.Length; ++index)
      this.currentFadeDatas.Add(paras[index]);
    CameraFade.CameraFadeData para = paras[0];
    if (para.isForceAlpha)
      this.alpha = para.fadeType != CameraFade.CameraFadeType.FadeIn ? 1f : 0.0f;
    else if (CameraFade.isFading)
      para.delay = 0.0f;
    CameraFade.isFading = true;
    float num = para.fadeTime * this.alpha;
    para.tempFadeCaculateTime = num;
  }

  private void Update()
  {
    if (this.currentFadeDatas.Count == 0)
    {
      CameraFade.isFading = false;
    }
    else
    {
      CameraFade.CameraFadeData currentFadeData = this.currentFadeDatas[0];
      if ((double) currentFadeData.delay > 0.0)
      {
        currentFadeData.delay -= Time.unscaledDeltaTime;
      }
      else
      {
        if (currentFadeData.fadeType == CameraFade.CameraFadeType.FadeIn)
        {
          if ((double) currentFadeData.tempFadeCaculateTime >= (double) currentFadeData.fadeTime)
          {
            this.alpha = 1f;
            this.RunComplete(currentFadeData);
            return;
          }
          currentFadeData.tempFadeCaculateTime += Time.unscaledDeltaTime;
        }
        else
        {
          if ((double) currentFadeData.tempFadeCaculateTime <= 0.0)
          {
            this.alpha = 0.0f;
            this.RunComplete(currentFadeData);
            return;
          }
          currentFadeData.tempFadeCaculateTime -= Time.unscaledDeltaTime;
        }
        this.alpha = currentFadeData.tempFadeCaculateTime / currentFadeData.fadeTime;
      }
    }
  }

  private void RunComplete(CameraFade.CameraFadeData data)
  {
    if (this.currentFadeDatas.Contains(data))
    {
      this.currentFadeDatas.Remove(data);
      CameraFade.cacheData.Add(data);
    }
    if (data.completeCallBack != null)
      data.completeCallBack();
    if (CameraFade.FadeCompleteCallBack == null)
      return;
    CameraFade.FadeCompleteCallBack();
  }

  private void OnGUI()
  {
    this.tempColor.a = this.alpha;
    GUI.color = this.tempColor;
    if (!((Object) this.crossfadeTexture != (Object) null) || (double) this.alpha == 0.0)
      return;
    GUI.DrawTexture(new Rect(0.0f, 0.0f, (float) Screen.width, (float) Screen.height), (Texture) this.crossfadeTexture);
  }

  private static CameraFade.CameraFadeData GetCameraFadeData(
    CameraFade.CameraFadeType fadeType,
    bool isForceAlpha,
    float delay,
    float fadeTime,
    CallBack completeCallBack)
  {
    CameraFade.CameraFadeData cameraFadeData;
    if (CameraFade.cacheData.Count > 0)
    {
      cameraFadeData = CameraFade.cacheData[0];
      CameraFade.cacheData.RemoveAt(0);
    }
    else
      cameraFadeData = new CameraFade.CameraFadeData();
    cameraFadeData.SetCameraFadeData(fadeType, isForceAlpha, delay, fadeTime, completeCallBack);
    return cameraFadeData;
  }

  public class CameraFadeData
  {
    public CameraFade.CameraFadeType fadeType;
    public bool isForceAlpha;
    public float delay;
    public float fadeTime;
    public CallBack completeCallBack;
    public float tempFadeCaculateTime;

    public CameraFadeData()
    {
    }

    public CameraFadeData(
      CameraFade.CameraFadeType fadeType,
      bool isForceAlpha,
      float delay,
      float fadeTime,
      CallBack completeCallBack)
    {
      this.SetCameraFadeData(fadeType, isForceAlpha, delay, fadeTime, completeCallBack);
    }

    public void SetCameraFadeData(
      CameraFade.CameraFadeType fadeType,
      bool isForceAlpha,
      float delay,
      float fadeTime,
      CallBack completeCallBack)
    {
      this.fadeType = fadeType;
      this.isForceAlpha = isForceAlpha;
      this.delay = delay;
      this.fadeTime = fadeTime;
      this.completeCallBack = completeCallBack;
      this.tempFadeCaculateTime = fadeTime;
    }
  }

  public enum CameraFadeType
  {
    FadeIn,
    FadeOut,
  }
}
