// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.Pem.PemWriter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemWriter
{
  private const int LineLength = 64 /*0x40*/;
  private readonly TextWriter writer;
  private readonly int nlLength;
  private char[] buf = new char[64 /*0x40*/];

  public PemWriter(TextWriter writer)
  {
    this.writer = writer != null ? writer : throw new ArgumentNullException(nameof (writer));
    this.nlLength = Platform.NewLine.Length;
  }

  public TextWriter Writer => this.writer;

  public int GetOutputSize(PemObject obj)
  {
    int num1 = 2 * (obj.Type.Length + 10 + this.nlLength) + 6 + 4;
    if (obj.Headers.Count > 0)
    {
      foreach (PemHeader header in (IEnumerable) obj.Headers)
        num1 += header.Name.Length + ": ".Length + header.Value.Length + this.nlLength;
      num1 += this.nlLength;
    }
    int num2 = (obj.Content.Length + 2) / 3 * 4;
    return num1 + (num2 + (num2 + 64 /*0x40*/ - 1) / 64 /*0x40*/ * this.nlLength);
  }

  public void WriteObject(PemObjectGenerator objGen)
  {
    PemObject pemObject = objGen.Generate();
    this.WritePreEncapsulationBoundary(pemObject.Type);
    if (pemObject.Headers.Count > 0)
    {
      foreach (PemHeader header in (IEnumerable) pemObject.Headers)
      {
        this.writer.Write(header.Name);
        this.writer.Write(": ");
        this.writer.WriteLine(header.Value);
      }
      this.writer.WriteLine();
    }
    this.WriteEncoded(pemObject.Content);
    this.WritePostEncapsulationBoundary(pemObject.Type);
  }

  private void WriteEncoded(byte[] bytes)
  {
    bytes = Base64.Encode(bytes);
    for (int index = 0; index < bytes.Length; index += this.buf.Length)
    {
      int count;
      for (count = 0; count != this.buf.Length && index + count < bytes.Length; ++count)
        this.buf[count] = (char) bytes[index + count];
      this.writer.WriteLine(this.buf, 0, count);
    }
  }

  private void WritePreEncapsulationBoundary(string type)
  {
    this.writer.WriteLine($"-----BEGIN {type}-----");
  }

  private void WritePostEncapsulationBoundary(string type)
  {
    this.writer.WriteLine($"-----END {type}-----");
  }
}
