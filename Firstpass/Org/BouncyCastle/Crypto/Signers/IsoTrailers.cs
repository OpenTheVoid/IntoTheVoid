// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Signers.IsoTrailers
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Signers;

public class IsoTrailers
{
  public const int TRAILER_IMPLICIT = 188;
  public const int TRAILER_RIPEMD160 = 12748;
  public const int TRAILER_RIPEMD128 = 13004;
  public const int TRAILER_SHA1 = 13260;
  public const int TRAILER_SHA256 = 13516;
  public const int TRAILER_SHA512 = 13772;
  public const int TRAILER_SHA384 = 14028;
  public const int TRAILER_WHIRLPOOL = 14284;
  public const int TRAILER_SHA224 = 14540;
  public const int TRAILER_SHA512_224 = 14796;
  public const int TRAILER_SHA512_256 = 16588;
  private static readonly IDictionary trailerMap = IsoTrailers.CreateTrailerMap();

  private static IDictionary CreateTrailerMap()
  {
    IDictionary hashtable = Platform.CreateHashtable();
    hashtable.Add((object) "RIPEMD128", (object) 13004);
    hashtable.Add((object) "RIPEMD160", (object) 12748);
    hashtable.Add((object) "SHA-1", (object) 13260);
    hashtable.Add((object) "SHA-224", (object) 14540);
    hashtable.Add((object) "SHA-256", (object) 13516);
    hashtable.Add((object) "SHA-384", (object) 14028);
    hashtable.Add((object) "SHA-512", (object) 13772);
    hashtable.Add((object) "SHA-512/224", (object) 14796);
    hashtable.Add((object) "SHA-512/256", (object) 16588);
    hashtable.Add((object) "Whirlpool", (object) 14284);
    return CollectionUtilities.ReadOnly(hashtable);
  }

  public static int GetTrailer(IDigest digest)
  {
    return (int) IsoTrailers.trailerMap[(object) digest.AlgorithmName];
  }

  public static bool NoTrailerAvailable(IDigest digest)
  {
    return !IsoTrailers.trailerMap.Contains((object) digest.AlgorithmName);
  }
}
