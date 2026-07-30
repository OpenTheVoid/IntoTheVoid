// Decompiled with JetBrains decompiler
// Type: TPS.SDK.RoRAndroidSDKCallback
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.SDK;

public class RoRAndroidSDKCallback : MonoBehaviour
{
  public void Awake() => Object.DontDestroyOnLoad((Object) this.gameObject);

  public void ScreenChange(string direction)
  {
    Debug.Log((object) ("RoRAndroidSDKCallback directiton=" + direction));
    int result;
    if (!int.TryParse(direction, out result))
      return;
    UGUITool.SetScreen(result);
  }
}
