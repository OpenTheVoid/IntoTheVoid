// Decompiled with JetBrains decompiler
// Type: PixelCrushers.EncodingTypeTools
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Text;

#nullable disable
namespace PixelCrushers;

public static class EncodingTypeTools
{
  public static Encoding GetEncoding(EncodingType encodingType)
  {
    switch (encodingType)
    {
      case EncodingType.ASCII:
        return Encoding.UTF8;
      case EncodingType.Unicode:
        return Encoding.Unicode;
      case EncodingType.UTF7:
        return Encoding.Unicode;
      case EncodingType.UTF8:
        return Encoding.UTF8;
      case EncodingType.UTF32:
        return Encoding.Unicode;
      case EncodingType.ISO_8859_1:
        return Encoding.GetEncoding("iso-8859-1");
      default:
        return Encoding.UTF8;
    }
  }
}
