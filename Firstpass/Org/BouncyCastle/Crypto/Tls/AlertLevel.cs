// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AlertLevel
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AlertLevel
{
  public const byte warning = 1;
  public const byte fatal = 2;

  public static string GetName(byte alertDescription)
  {
    if (alertDescription == (byte) 1)
      return "warning";
    return alertDescription == (byte) 2 ? "fatal" : "UNKNOWN";
  }

  public static string GetText(byte alertDescription)
  {
    return $"{AlertLevel.GetName(alertDescription)}({alertDescription.ToString()})";
  }
}
