// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Date.DateTimeUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Utilities.Date;

public class DateTimeUtilities
{
  public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1);

  private DateTimeUtilities()
  {
  }

  public static long DateTimeToUnixMs(DateTime dateTime)
  {
    if (dateTime.CompareTo(DateTimeUtilities.UnixEpoch) < 0)
      throw new ArgumentException("DateTime value may not be before the epoch", nameof (dateTime));
    return (dateTime.Ticks - DateTimeUtilities.UnixEpoch.Ticks) / 10000L;
  }

  public static DateTime UnixMsToDateTime(long unixMs)
  {
    return new DateTime(unixMs * 10000L + DateTimeUtilities.UnixEpoch.Ticks);
  }

  public static long CurrentUnixMs() => DateTimeUtilities.DateTimeToUnixMs(DateTime.UtcNow);
}
