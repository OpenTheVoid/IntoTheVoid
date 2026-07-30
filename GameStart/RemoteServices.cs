// Decompiled with JetBrains decompiler
// Type: RemoteServices
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using YooAsset;

#nullable disable
internal class RemoteServices : IRemoteServices
{
  private readonly string _defaultHostServer;
  private readonly string _fallbackHostServer;

  public RemoteServices(string defaultHostServer, string fallbackHostServer)
  {
    this._defaultHostServer = defaultHostServer;
    this._fallbackHostServer = fallbackHostServer;
  }

  string IRemoteServices.GetRemoteMainURL(string fileName)
  {
    return $"{this._defaultHostServer}/{fileName}";
  }

  string IRemoteServices.GetRemoteFallbackURL(string fileName)
  {
    return $"{this._fallbackHostServer}/{fileName}";
  }
}
