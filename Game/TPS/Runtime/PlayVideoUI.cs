// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayVideoUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;
using UnityEngine.Video;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (VideoPlayer))]
public class PlayVideoUI : MonoBehaviour
{
  private VideoPlayer _player;
  public Action LoadFinishCallBack;
  [SerializeField]
  private int resID;

  private VideoPlayer player
  {
    get
    {
      return !(bool) (UnityEngine.Object) this._player ? (this._player = this.transform.GetComponent<VideoPlayer>()) : this._player;
    }
  }

  public int ResID
  {
    get => this.resID;
    set
    {
      this.resID = value;
      this.ShowVideo(value);
    }
  }

  private void Awake()
  {
    if (this.ResID <= 0)
      return;
    this.ShowVideo(this.ResID);
  }

  private void ShowVideo(int resID)
  {
    if ((bool) (UnityEngine.Object) this.player)
      VideoManager.ReleaseTargetTexture(this.player);
    this.SetPlayerVideo(this.player, resID);
  }

  private void SetPlayerVideo(VideoPlayer player, int resID)
  {
    if (!(bool) (UnityEngine.Object) player || resID == 0)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    this.SetPlayerVideo(player, empty);
  }

  private void SetPlayerVideo(VideoPlayer player, string assetName)
  {
    if (!(bool) (UnityEngine.Object) player || string.IsNullOrEmpty(assetName))
      return;
    string fullPath;
    if (AssetPathUtility.TryGetVideoAssetPath(assetName, out fullPath))
      VideoManager.LoadVideoByPath(fullPath, (Action<VideoClip>) (clip =>
      {
        this.gameObject.CustomActive(true);
        player.clip = clip;
        Action loadFinishCallBack = this.LoadFinishCallBack;
        if (loadFinishCallBack == null)
          return;
        loadFinishCallBack();
      }));
    else
      LogManager.LogError("[PlayVideoUI]=>加载视频资源失败,assetName=" + assetName);
  }

  public void JumpFirstFrame()
  {
    this.player.frame = 0L;
    this.player.Pause();
  }

  public void Play() => this.player.Play();
}
