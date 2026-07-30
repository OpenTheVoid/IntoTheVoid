// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.TeeInputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public class TeeInputStream : BaseInputStream
{
  private readonly Stream input;
  private readonly Stream tee;

  public TeeInputStream(Stream input, Stream tee)
  {
    this.input = input;
    this.tee = tee;
  }

  public override void Close()
  {
    Platform.Dispose(this.input);
    Platform.Dispose(this.tee);
    base.Close();
  }

  public override int Read(byte[] buf, int off, int len)
  {
    int count = this.input.Read(buf, off, len);
    if (count > 0)
      this.tee.Write(buf, off, count);
    return count;
  }

  public override int ReadByte()
  {
    int num = this.input.ReadByte();
    if (num >= 0)
      this.tee.WriteByte((byte) num);
    return num;
  }
}
