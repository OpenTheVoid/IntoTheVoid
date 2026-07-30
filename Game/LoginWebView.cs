// Decompiled with JetBrains decompiler
// Type: LoginWebView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;
using Vuplex.WebView;

#nullable disable
public class LoginWebView : MonoBehaviour
{
  private CanvasWebViewPrefab webViewPrefab;
  private IWebView webView;
  private string callbackStr = "/login/feihuo_callback";
  private string loginStr = "https://oauth2.feihuo.com/qrxk_authorize.php?slug=qrxk&client_id=2015100097&response_type=code&redirect_uri=";
  private string callbackUrl;
  private string loginUrl;
  private Action loginSuccess;

  public void SetLoginSuccess(Action _loginSuccess)
  {
    LuaCSharpBridgeUtil.GetHttpIP();
    this.callbackUrl = (APPCofing.instance.netType != APPCofing.NetType.公测正式服 ? "https://tap.jinzhangshu.com:8183" : "https://cweb.jinzhangshu.com") + this.callbackStr;
    this.loginUrl = $"{this.loginStr}{this.callbackUrl}&{Singleton<ChannelManager>.instance.GetLauncherStr()}";
    Debug.Log((object) ("【登录】回调地址：" + this.loginUrl));
    this.loginSuccess = _loginSuccess;
  }

  private async void Awake()
  {
    LoginWebView loginWebView = this;
    loginWebView.webViewPrefab = loginWebView.GetComponentInChildren<CanvasWebViewPrefab>();
    loginWebView.webViewPrefab.DragMode = DragMode.DragWithinPage;
    loginWebView.webViewPrefab.Initialized += new EventHandler(loginWebView.OnInitialized);
    await loginWebView.webViewPrefab.WaitUntilInitialized();
    loginWebView.webView = loginWebView.webViewPrefab.WebView;
    string str = "var styleElement = document.createElement('style');styleElement.innerText = 'body::-webkit-scrollbar { display: none; } ';document.head.appendChild(styleElement);";
    loginWebView.webView.PageLoadScripts.Add(str);
    loginWebView.webView.UrlChanged += new EventHandler<UrlChangedEventArgs>(loginWebView.OnUrlChanged);
  }

  private void OnInitialized(object sender, EventArgs e)
  {
    if (this.webView != null)
      return;
    this.webView = this.webViewPrefab.WebView;
    if (this.webView == null || !this.gameObject.activeSelf)
      return;
    this.webView.LoadUrl(this.loginUrl);
  }

  private void OnEnable()
  {
    if (this.webView == null)
      return;
    this.webView.LoadUrl(this.loginUrl);
  }

  private void OnUrlChanged(object sender, UrlChangedEventArgs e)
  {
    string url = e.Url;
    if (url.StartsWith(this.callbackUrl))
    {
      Debug.Log((object) "捕获到回调！");
      string urlParameter = this.GetUrlParameter(url, "code");
      if (!string.IsNullOrEmpty(urlParameter))
      {
        Debug.Log((object) ("【登录成功】拿到 Code: " + urlParameter));
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 14, (object) urlParameter, (object) urlParameter);
        Action loginSuccess = this.loginSuccess;
        if (loginSuccess != null)
          loginSuccess();
      }
    }
    if (!url.StartsWith("https://www.feihuo.com/service/resetPwd") && !url.StartsWith("http://www.feihuo.com/service/resetPwd"))
      return;
    LuaCSharpBridgeUtil.LuaCallOpenURL(url);
    this.webView.GoBack();
  }

  private string GetUrlParameter(string url, string key)
  {
    if (!url.Contains(key + "="))
      return (string) null;
    string[] strArray = url.Split(new string[1]{ key + "=" }, StringSplitOptions.None);
    if (strArray.Length <= 1)
      return (string) null;
    string urlParameter = strArray[1];
    if (urlParameter.Contains("&"))
      urlParameter = urlParameter.Split('&', StringSplitOptions.None)[0];
    return urlParameter;
  }
}
