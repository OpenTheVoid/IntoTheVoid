// Decompiled with JetBrains decompiler
// Type: BestHTTP.Statistics.GeneralStatistics
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.Statistics;

public struct GeneralStatistics
{
  public StatisticsQueryFlags QueryFlags;
  public int Connections;
  public int ActiveConnections;
  public int FreeConnections;
  public int RecycledConnections;
  public int RequestsInQueue;
  public int CacheEntityCount;
  public ulong CacheSize;
  public int CookieCount;
  public uint CookieJarSize;
}
