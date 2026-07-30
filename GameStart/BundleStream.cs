// Decompiled with JetBrains decompiler
// Type: BundleStream
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using System.IO;

#nullable disable
public class BundleStream : FileStream
{
  public const byte KEY = 64 /*0x40*/;

  public BundleStream(string path, FileMode mode, FileAccess access, FileShare share)
    : base(path, mode, access, share)
  {
  }

  public BundleStream(string path, FileMode mode)
    : base(path, mode)
  {
  }

  public override int Read(byte[] array, int offset, int count)
  {
    int num = base.Read(array, offset, count);
    for (int index = 0; index < array.Length; ++index)
      array[index] ^= (byte) 64 /*0x40*/;
    return num;
  }
}
