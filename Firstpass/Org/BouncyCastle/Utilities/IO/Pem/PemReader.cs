// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.Pem.PemReader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections;
using System.IO;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemReader
{
  private const string BeginString = "-----BEGIN ";
  private const string EndString = "-----END ";
  private readonly TextReader reader;

  public PemReader(TextReader reader)
  {
    this.reader = reader != null ? reader : throw new ArgumentNullException(nameof (reader));
  }

  public TextReader Reader => this.reader;

  public PemObject ReadPemObject()
  {
    string source = this.reader.ReadLine();
    if (source != null && Platform.StartsWith(source, "-----BEGIN "))
    {
      string str = source.Substring("-----BEGIN ".Length);
      int length = str.IndexOf('-');
      string type = str.Substring(0, length);
      if (length > 0)
        return this.LoadObject(type);
    }
    return (PemObject) null;
  }

  private PemObject LoadObject(string type)
  {
    string str1 = "-----END " + type;
    IList arrayList = Platform.CreateArrayList();
    StringBuilder stringBuilder = new StringBuilder();
    string source;
    while ((source = this.reader.ReadLine()) != null && Platform.IndexOf(source, str1) == -1)
    {
      int length = source.IndexOf(':');
      if (length == -1)
      {
        stringBuilder.Append(source.Trim());
      }
      else
      {
        string str2 = source.Substring(0, length).Trim();
        if (Platform.StartsWith(str2, "X-"))
          str2 = str2.Substring(2);
        string val = source.Substring(length + 1).Trim();
        arrayList.Add((object) new PemHeader(str2, val));
      }
    }
    if (source == null)
      throw new IOException(str1 + " not found");
    if (stringBuilder.Length % 4 != 0)
      throw new IOException("base64 data appears to be truncated");
    return new PemObject(type, arrayList, Base64.Decode(stringBuilder.ToString()));
  }
}
