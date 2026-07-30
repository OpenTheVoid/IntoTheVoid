// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerObjectIdentifier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;
using System;
using System.IO;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerObjectIdentifier : Asn1Object
{
  private readonly string identifier;
  private byte[] body;
  private const long LONG_LIMIT = 72057594037927808;
  private static readonly DerObjectIdentifier[] cache = new DerObjectIdentifier[1024 /*0x0400*/];

  public static DerObjectIdentifier GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerObjectIdentifier _:
        return (DerObjectIdentifier) obj;
      case byte[] _:
        return DerObjectIdentifier.FromOctetString((byte[]) obj);
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  public static DerObjectIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return DerObjectIdentifier.GetInstance((object) obj.GetObject());
  }

  public DerObjectIdentifier(string identifier)
  {
    if (identifier == null)
      throw new ArgumentNullException(nameof (identifier));
    this.identifier = DerObjectIdentifier.IsValidIdentifier(identifier) ? identifier : throw new FormatException($"string {identifier} not an OID");
  }

  internal DerObjectIdentifier(DerObjectIdentifier oid, string branchID)
  {
    if (!DerObjectIdentifier.IsValidBranchID(branchID, 0))
      throw new ArgumentException($"string {branchID} not a valid OID branch", nameof (branchID));
    this.identifier = $"{oid.Id}.{branchID}";
  }

  public string Id => this.identifier;

  public virtual DerObjectIdentifier Branch(string branchID)
  {
    return new DerObjectIdentifier(this, branchID);
  }

  public virtual bool On(DerObjectIdentifier stem)
  {
    string id1 = this.Id;
    string id2 = stem.Id;
    return id1.Length > id2.Length && id1[id2.Length] == '.' && Platform.StartsWith(id1, id2);
  }

  internal DerObjectIdentifier(byte[] bytes)
  {
    this.identifier = DerObjectIdentifier.MakeOidStringFromBytes(bytes);
    this.body = Arrays.Clone(bytes);
  }

  private void WriteField(Stream outputStream, long fieldValue)
  {
    byte[] buffer = new byte[9];
    int offset = 8;
    buffer[offset] = (byte) ((ulong) fieldValue & (ulong) sbyte.MaxValue);
    while (fieldValue >= 128L /*0x80*/)
    {
      fieldValue >>= 7;
      buffer[--offset] = (byte) ((ulong) (fieldValue & (long) sbyte.MaxValue) | 128UL /*0x80*/);
    }
    outputStream.Write(buffer, offset, 9 - offset);
  }

  private void WriteField(Stream outputStream, BigInteger fieldValue)
  {
    int length = (fieldValue.BitLength + 6) / 7;
    if (length == 0)
    {
      outputStream.WriteByte((byte) 0);
    }
    else
    {
      BigInteger bigInteger = fieldValue;
      byte[] buffer = new byte[length];
      for (int index = length - 1; index >= 0; --index)
      {
        buffer[index] = (byte) (bigInteger.IntValue & (int) sbyte.MaxValue | 128 /*0x80*/);
        bigInteger = bigInteger.ShiftRight(7);
      }
      buffer[length - 1] &= (byte) 127 /*0x7F*/;
      outputStream.Write(buffer, 0, buffer.Length);
    }
  }

  private void DoOutput(MemoryStream bOut)
  {
    OidTokenizer oidTokenizer = new OidTokenizer(this.identifier);
    int num = int.Parse(oidTokenizer.NextToken()) * 40;
    string s1 = oidTokenizer.NextToken();
    if (s1.Length <= 18)
      this.WriteField((Stream) bOut, (long) num + long.Parse(s1));
    else
      this.WriteField((Stream) bOut, new BigInteger(s1).Add(BigInteger.ValueOf((long) num)));
    while (oidTokenizer.HasMoreTokens)
    {
      string s2 = oidTokenizer.NextToken();
      if (s2.Length <= 18)
        this.WriteField((Stream) bOut, long.Parse(s2));
      else
        this.WriteField((Stream) bOut, new BigInteger(s2));
    }
  }

  internal byte[] GetBody()
  {
    lock (this)
    {
      if (this.body == null)
      {
        MemoryStream bOut = new MemoryStream();
        this.DoOutput(bOut);
        this.body = bOut.ToArray();
      }
    }
    return this.body;
  }

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(6, this.GetBody());

  protected override int Asn1GetHashCode() => this.identifier.GetHashCode();

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerObjectIdentifier objectIdentifier && this.identifier.Equals(objectIdentifier.identifier);
  }

  public override string ToString() => this.identifier;

  private static bool IsValidBranchID(string branchID, int start)
  {
    bool flag = false;
    int length = branchID.Length;
    while (--length >= start)
    {
      char ch = branchID[length];
      if ('0' <= ch && ch <= '9')
      {
        flag = true;
      }
      else
      {
        if (ch != '.' || !flag)
          return false;
        flag = false;
      }
    }
    return flag;
  }

  private static bool IsValidIdentifier(string identifier)
  {
    if (identifier.Length < 3 || identifier[1] != '.')
      return false;
    char ch = identifier[0];
    return ch >= '0' && ch <= '2' && DerObjectIdentifier.IsValidBranchID(identifier, 2);
  }

  private static string MakeOidStringFromBytes(byte[] bytes)
  {
    StringBuilder stringBuilder = new StringBuilder();
    long num1 = 0;
    BigInteger bigInteger1 = (BigInteger) null;
    bool flag = true;
    for (int index = 0; index != bytes.Length; ++index)
    {
      int num2 = (int) bytes[index];
      if (num1 <= 72057594037927808L)
      {
        long num3 = num1 + (long) (num2 & (int) sbyte.MaxValue);
        if ((num2 & 128 /*0x80*/) == 0)
        {
          if (flag)
          {
            if (num3 < 40L)
              stringBuilder.Append('0');
            else if (num3 < 80L /*0x50*/)
            {
              stringBuilder.Append('1');
              num3 -= 40L;
            }
            else
            {
              stringBuilder.Append('2');
              num3 -= 80L /*0x50*/;
            }
            flag = false;
          }
          stringBuilder.Append('.');
          stringBuilder.Append(num3);
          num1 = 0L;
        }
        else
          num1 = num3 << 7;
      }
      else
      {
        if (bigInteger1 == null)
          bigInteger1 = BigInteger.ValueOf(num1);
        BigInteger bigInteger2 = bigInteger1.Or(BigInteger.ValueOf((long) (num2 & (int) sbyte.MaxValue)));
        if ((num2 & 128 /*0x80*/) == 0)
        {
          if (flag)
          {
            stringBuilder.Append('2');
            bigInteger2 = bigInteger2.Subtract(BigInteger.ValueOf(80L /*0x50*/));
            flag = false;
          }
          stringBuilder.Append('.');
          stringBuilder.Append((object) bigInteger2);
          bigInteger1 = (BigInteger) null;
          num1 = 0L;
        }
        else
          bigInteger1 = bigInteger2.ShiftLeft(7);
      }
    }
    return stringBuilder.ToString();
  }

  internal static DerObjectIdentifier FromOctetString(byte[] enc)
  {
    int index = Arrays.GetHashCode(enc) & 1023 /*0x03FF*/;
    lock (DerObjectIdentifier.cache)
    {
      DerObjectIdentifier objectIdentifier = DerObjectIdentifier.cache[index];
      return objectIdentifier != null && Arrays.AreEqual(enc, objectIdentifier.GetBody()) ? objectIdentifier : (DerObjectIdentifier.cache[index] = new DerObjectIdentifier(enc));
    }
  }
}
