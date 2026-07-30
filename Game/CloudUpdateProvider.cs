// Decompiled with JetBrains decompiler
// Type: CloudUpdateProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Threading.Tasks;
using UnityEngine;
using Vuplex.WebView;

#nullable disable
public class CloudUpdateProvider : SDKBaseProvider
{
  public override void Init() => this.IntWebview();

  private async Task IntWebview()
  {
    WebViewPrefab prefab = WebViewPrefab.Instantiate(1f, 1f);
    prefab.transform.position = new Vector3(0.0f, -1000f, 0.0f);
    Object.DontDestroyOnLoad((Object) prefab.gameObject);
    await prefab.WaitUntilInitialized();
    prefab.WebView.LoadUrl("about:blank");
    prefab = (WebViewPrefab) null;
  }

  public override void Login()
  {
    GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 14, (object) "", (object) "");
    GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }
}
