// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Zlib.JZlib
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Utilities.Zlib;

public sealed class JZlib
{
  private const string _version = "1.0.7";
  public const int Z_NO_COMPRESSION = 0;
  public const int Z_BEST_SPEED = 1;
  public const int Z_BEST_COMPRESSION = 9;
  public const int Z_DEFAULT_COMPRESSION = -1;
  public const int Z_FILTERED = 1;
  public const int Z_HUFFMAN_ONLY = 2;
  public const int Z_DEFAULT_STRATEGY = 0;
  public const int Z_NO_FLUSH = 0;
  public const int Z_PARTIAL_FLUSH = 1;
  public const int Z_SYNC_FLUSH = 2;
  public const int Z_FULL_FLUSH = 3;
  public const int Z_FINISH = 4;
  public const int Z_OK = 0;
  public const int Z_STREAM_END = 1;
  public const int Z_NEED_DICT = 2;
  public const int Z_ERRNO = -1;
  public const int Z_STREAM_ERROR = -2;
  public const int Z_DATA_ERROR = -3;
  public const int Z_MEM_ERROR = -4;
  public const int Z_BUF_ERROR = -5;
  public const int Z_VERSION_ERROR = -6;

  public static string version() => "1.0.7";
}
