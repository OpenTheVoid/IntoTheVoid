// Decompiled with JetBrains decompiler
// Type: CinemaCameraManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CinemaCameraManager : Singleton<CinemaCameraManager>
{
  private readonly Dictionary<CinemaPlayType, IPlayCinema> Cinemas = new Dictionary<CinemaPlayType, IPlayCinema>()
  {
    {
      CinemaPlayType.WorldPoint,
      (IPlayCinema) new WorldPoint()
    }
  };
  private IPlayCinema _playCinema;

  public void Play(BeObject targetObject, string assetName)
  {
    this._playCinema = this.Cinemas[CinemaPlayType.WorldPoint];
    this._playCinema.Play(targetObject, assetName);
  }

  public void Exit() => this._playCinema?.Exit();
}
