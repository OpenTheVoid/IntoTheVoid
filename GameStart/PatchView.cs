// Decompiled with JetBrains decompiler
// Type: PatchView
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using HoTView;
using LitJson;
using System;
using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

#nullable disable
public class PatchView : MonoBehaviour
{
  private Dictionary<string, string> csTipDic = new Dictionary<string, string>();
  private string tipCfgPath = "Res/Data/CsTipConfig";
  public GameObject open_Go;
  public CanvasGroup logo_Group;
  public CanvasGroup healt_Group;
  public Text health_Text;
  public GameObject loading_Go;
  public Text version_Text;
  public GameObject Progress_Go;
  public Text loading_Text;
  public Slider loading_Slider;
  public VideoPlayer videoPlayer;
  private string currentLoginVideo = "";
  private string[] LoginVideos = new string[5]
  {
    "Loading/LoginShowVideo3.mp4",
    "Loading/LoginShowVideo4.mp4",
    "Loading/LoginShowVideo5.mp4",
    "Loading/LoginShowVideo6.mp4",
    "Loading/LoginShowVideo7.mp4"
  };
  public GameObject dialog_Go;
  public Animator dialog_Animator;
  public Text dialog_Title;
  public Text dialogContent_Text;
  public Text dialogConfirm_Text;
  public Text dialogCancel_Text;
  public Button dialogConfirm_Button;
  public Button dialogCancel_Button;
  private string _currentDesc = "";
  private bool _showDots;
  private float _timer;
  private float _dotSpeed = 0.5f;
  private int _dotCount;

  private void Awake()
  {
    this.open_Go.SetActive(true);
    this.healt_Group.alpha = 0.0f;
    this.logo_Group.alpha = 1f;
  }

  private void Update()
  {
    if (!this.Progress_Go.activeSelf || !this._showDots)
      return;
    this._timer += Time.deltaTime;
    if ((double) this._timer < (double) this._dotSpeed)
      return;
    this._timer = 0.0f;
    ++this._dotCount;
    if (this._dotCount > 3)
      this._dotCount = 0;
    this.RefreshText();
  }

  private void RefreshText()
  {
    string str = "";
    if (this._showDots)
    {
      switch (this._dotCount)
      {
        case 0:
          str = "<color=#00000000>...</color>";
          break;
        case 1:
          str = ".<color=#00000000>..</color>";
          break;
        case 2:
          str = "..<color=#00000000>.</color>";
          break;
        case 3:
          str = "...";
          break;
        default:
          str = "<color=#00000000>...</color>";
          break;
      }
    }
    this.loading_Text.text = this._currentDesc + str;
  }

  public void Init()
  {
    this.gameObject.SetActive(true);
    this.InitTips();
  }

  public void InitTips()
  {
    TextAsset textAsset = UnityEngine.Resources.Load<TextAsset>(this.tipCfgPath);
    if ((UnityEngine.Object) textAsset == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "加载配置失败！！！");
    }
    else
    {
      string text = textAsset.text;
      if (string.IsNullOrEmpty(text))
      {
        Debug.LogError((object) ("读取配置文本失败！！！" + text));
      }
      else
      {
        JsonReader reader = new JsonReader(text);
        this.csTipDic = JsonMapper.ToObject<Dictionary<string, string>>(reader);
        reader.Close();
        Debug.Log((object) "加载本地语言配置成功！！！");
      }
    }
  }

  public string GetTipsText(string key)
  {
    return this.csTipDic != null && this.csTipDic.ContainsKey(key) ? this.csTipDic[key] : string.Empty;
  }

  public void InitLoginVideo()
  {
    this.videoPlayer.loopPointReached += new VideoPlayer.EventHandler(this.EndReached);
    this.ShowLoginVideo();
  }

  private void EndReached(VideoPlayer tempPlayer) => this.ShowLoginVideo();

  private void ShowLoginVideo()
  {
    this.videoPlayer.url = $"{Application.streamingAssetsPath}/Video/{this.GetRandomLoginVideo()}";
  }

  private string GetRandomLoginVideo()
  {
    string randomLoginVideo = this.currentLoginVideo;
    while (randomLoginVideo == this.currentLoginVideo)
      randomLoginVideo = this.LoginVideos[UnityEngine.Random.Range(0, this.LoginVideos.Length)];
    this.currentLoginVideo = randomLoginVideo;
    return randomLoginVideo;
  }

  public async void OpenWindow(Action action)
  {
    this.health_Text.text = this.GetTipsText("CsTip_GameOpen");
    CanvasGroup health_CG = this.health_Text.GetComponent<CanvasGroup>();
    await UniTask.Delay(1000);
    this.logo_Group.alpha = 0.0f;
    health_CG.alpha = 1f;
    await UniTask.Delay(1000);
    this.open_Go.SetActive(true);
    Action action1 = action;
    if (action1 == null)
    {
      health_CG = (CanvasGroup) null;
    }
    else
    {
      action1();
      health_CG = (CanvasGroup) null;
    }
  }

  public void OpeLoading()
  {
    this.open_Go.SetActive(false);
    this.loading_Go.SetActive(true);
    this.InitLoginVideo();
  }

  public void SetProgress(float progress, string desc, bool needDots = false)
  {
    this._dotCount = 0;
    this._timer = 0.0f;
    this._currentDesc = desc;
    this._showDots = needDots;
    this.Progress_Go.SetActive(true);
    this.loading_Text.text = desc;
    this.loading_Slider.value = progress;
  }

  public void HideProgress()
  {
    this._dotCount = 0;
    this._timer = 0.0f;
    this.Progress_Go.SetActive(false);
  }

  public void SetAppversion(string version, int channel, bool isReview)
  {
    string str1 = "1";
    string[] strArray = version.Split('.', StringSplitOptions.None);
    if (strArray.Length != 0)
      str1 = strArray[strArray.Length - 1];
    string str2 = isReview ? " 0" : "1";
    this.version_Text.text = $"Appv: {str1}.{channel}.{str2}";
  }

  public void ShowErrorDialog(bool bQuit, string content, Action cb = null, bool notClose = false)
  {
    UpdateDialogWindowData data = new UpdateDialogWindowData()
    {
      title = this.GetTipsText("CsTip_Error"),
      content = this.GetTipsText(content)
    };
    if (bQuit)
      data.confirmBtnData = new UpdateDialogBtnData()
      {
        text = this.GetTipsText("CsTip_Quit"),
        action = (Action) (() => Application.Quit())
      };
    else
      data.confirmBtnData = new UpdateDialogBtnData()
      {
        text = this.GetTipsText("CsTip_sure"),
        action = (Action) (() =>
        {
          Action action = cb;
          if (action == null)
            return;
          action();
        })
      };
    this.ShowDialog(data, notClose);
  }

  public void ShowDialog(UpdateDialogWindowData data, bool notClose = false)
  {
    this.dialog_Go.SetActive(true);
    this.dialog_Title.text = data.title;
    this.dialogContent_Text.text = data.content;
    bool flag1 = !string.IsNullOrEmpty(data.confirmBtnData.text);
    bool flag2 = !string.IsNullOrEmpty(data.cancelBtnData.text);
    this.dialogConfirm_Button.gameObject.SetActive(flag1);
    this.dialogCancel_Button.gameObject.SetActive(flag2);
    if (flag1)
    {
      this.dialogConfirm_Text.text = data.confirmBtnData.text;
      this.dialogConfirm_Button.onClick.RemoveAllListeners();
      this.dialogConfirm_Button.onClick.AddListener((UnityAction) (() =>
      {
        Action action = data.confirmBtnData.action;
        if (action != null)
          action();
        if (notClose)
          return;
        this.CloseDialog();
      }));
    }
    if (!flag2)
      return;
    this.dialogCancel_Text.text = data.cancelBtnData.text;
    this.dialogCancel_Button.onClick.RemoveAllListeners();
    this.dialogCancel_Button.onClick.AddListener((UnityAction) (() =>
    {
      Action action = data.cancelBtnData.action;
      if (action != null)
        action();
      if (notClose)
        return;
      this.CloseDialog();
    }));
  }

  public async void CloseDialog()
  {
    this.dialog_Animator?.Play("PopTipWindow_Close");
    await UniTask.Delay(400);
    this.dialog_Go.SetActive(false);
  }
}
