// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.X509Name
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections;
using System.IO;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class X509Name : Asn1Encodable
{
  public static readonly DerObjectIdentifier C = new DerObjectIdentifier("2.5.4.6");
  public static readonly DerObjectIdentifier O = new DerObjectIdentifier("2.5.4.10");
  public static readonly DerObjectIdentifier OU = new DerObjectIdentifier("2.5.4.11");
  public static readonly DerObjectIdentifier T = new DerObjectIdentifier("2.5.4.12");
  public static readonly DerObjectIdentifier CN = new DerObjectIdentifier("2.5.4.3");
  public static readonly DerObjectIdentifier Street = new DerObjectIdentifier("2.5.4.9");
  public static readonly DerObjectIdentifier SerialNumber = new DerObjectIdentifier("2.5.4.5");
  public static readonly DerObjectIdentifier L = new DerObjectIdentifier("2.5.4.7");
  public static readonly DerObjectIdentifier ST = new DerObjectIdentifier("2.5.4.8");
  public static readonly DerObjectIdentifier Surname = new DerObjectIdentifier("2.5.4.4");
  public static readonly DerObjectIdentifier GivenName = new DerObjectIdentifier("2.5.4.42");
  public static readonly DerObjectIdentifier Initials = new DerObjectIdentifier("2.5.4.43");
  public static readonly DerObjectIdentifier Generation = new DerObjectIdentifier("2.5.4.44");
  public static readonly DerObjectIdentifier UniqueIdentifier = new DerObjectIdentifier("2.5.4.45");
  public static readonly DerObjectIdentifier BusinessCategory = new DerObjectIdentifier("2.5.4.15");
  public static readonly DerObjectIdentifier PostalCode = new DerObjectIdentifier("2.5.4.17");
  public static readonly DerObjectIdentifier DnQualifier = new DerObjectIdentifier("2.5.4.46");
  public static readonly DerObjectIdentifier Pseudonym = new DerObjectIdentifier("2.5.4.65");
  public static readonly DerObjectIdentifier DateOfBirth = new DerObjectIdentifier("1.3.6.1.5.5.7.9.1");
  public static readonly DerObjectIdentifier PlaceOfBirth = new DerObjectIdentifier("1.3.6.1.5.5.7.9.2");
  public static readonly DerObjectIdentifier Gender = new DerObjectIdentifier("1.3.6.1.5.5.7.9.3");
  public static readonly DerObjectIdentifier CountryOfCitizenship = new DerObjectIdentifier("1.3.6.1.5.5.7.9.4");
  public static readonly DerObjectIdentifier CountryOfResidence = new DerObjectIdentifier("1.3.6.1.5.5.7.9.5");
  public static readonly DerObjectIdentifier NameAtBirth = new DerObjectIdentifier("1.3.36.8.3.14");
  public static readonly DerObjectIdentifier PostalAddress = new DerObjectIdentifier("2.5.4.16");
  public static readonly DerObjectIdentifier DmdName = new DerObjectIdentifier("2.5.4.54");
  public static readonly DerObjectIdentifier TelephoneNumber = X509ObjectIdentifiers.id_at_telephoneNumber;
  public static readonly DerObjectIdentifier Name = X509ObjectIdentifiers.id_at_name;
  public static readonly DerObjectIdentifier EmailAddress = PkcsObjectIdentifiers.Pkcs9AtEmailAddress;
  public static readonly DerObjectIdentifier UnstructuredName = PkcsObjectIdentifiers.Pkcs9AtUnstructuredName;
  public static readonly DerObjectIdentifier UnstructuredAddress = PkcsObjectIdentifiers.Pkcs9AtUnstructuredAddress;
  public static readonly DerObjectIdentifier E = X509Name.EmailAddress;
  public static readonly DerObjectIdentifier DC = new DerObjectIdentifier("0.9.2342.19200300.100.1.25");
  public static readonly DerObjectIdentifier UID = new DerObjectIdentifier("0.9.2342.19200300.100.1.1");
  private static readonly bool[] defaultReverse = new bool[1];
  public static readonly Hashtable DefaultSymbols = new Hashtable();
  public static readonly Hashtable RFC2253Symbols = new Hashtable();
  public static readonly Hashtable RFC1779Symbols = new Hashtable();
  public static readonly Hashtable DefaultLookup = new Hashtable();
  private readonly IList ordering = Platform.CreateArrayList();
  private readonly X509NameEntryConverter converter;
  private IList values = Platform.CreateArrayList();
  private IList added = Platform.CreateArrayList();
  private Asn1Sequence seq;

  public static bool DefaultReverse
  {
    get => X509Name.defaultReverse[0];
    set => X509Name.defaultReverse[0] = value;
  }

  static X509Name()
  {
    X509Name.DefaultSymbols.Add((object) X509Name.C, (object) nameof (C));
    X509Name.DefaultSymbols.Add((object) X509Name.O, (object) nameof (O));
    X509Name.DefaultSymbols.Add((object) X509Name.T, (object) nameof (T));
    X509Name.DefaultSymbols.Add((object) X509Name.OU, (object) nameof (OU));
    X509Name.DefaultSymbols.Add((object) X509Name.CN, (object) nameof (CN));
    X509Name.DefaultSymbols.Add((object) X509Name.L, (object) nameof (L));
    X509Name.DefaultSymbols.Add((object) X509Name.ST, (object) nameof (ST));
    X509Name.DefaultSymbols.Add((object) X509Name.SerialNumber, (object) "SERIALNUMBER");
    X509Name.DefaultSymbols.Add((object) X509Name.EmailAddress, (object) nameof (E));
    X509Name.DefaultSymbols.Add((object) X509Name.DC, (object) nameof (DC));
    X509Name.DefaultSymbols.Add((object) X509Name.UID, (object) nameof (UID));
    X509Name.DefaultSymbols.Add((object) X509Name.Street, (object) "STREET");
    X509Name.DefaultSymbols.Add((object) X509Name.Surname, (object) "SURNAME");
    X509Name.DefaultSymbols.Add((object) X509Name.GivenName, (object) "GIVENNAME");
    X509Name.DefaultSymbols.Add((object) X509Name.Initials, (object) "INITIALS");
    X509Name.DefaultSymbols.Add((object) X509Name.Generation, (object) "GENERATION");
    X509Name.DefaultSymbols.Add((object) X509Name.UnstructuredAddress, (object) "unstructuredAddress");
    X509Name.DefaultSymbols.Add((object) X509Name.UnstructuredName, (object) "unstructuredName");
    X509Name.DefaultSymbols.Add((object) X509Name.UniqueIdentifier, (object) nameof (UniqueIdentifier));
    X509Name.DefaultSymbols.Add((object) X509Name.DnQualifier, (object) "DN");
    X509Name.DefaultSymbols.Add((object) X509Name.Pseudonym, (object) nameof (Pseudonym));
    X509Name.DefaultSymbols.Add((object) X509Name.PostalAddress, (object) nameof (PostalAddress));
    X509Name.DefaultSymbols.Add((object) X509Name.NameAtBirth, (object) nameof (NameAtBirth));
    X509Name.DefaultSymbols.Add((object) X509Name.CountryOfCitizenship, (object) nameof (CountryOfCitizenship));
    X509Name.DefaultSymbols.Add((object) X509Name.CountryOfResidence, (object) nameof (CountryOfResidence));
    X509Name.DefaultSymbols.Add((object) X509Name.Gender, (object) nameof (Gender));
    X509Name.DefaultSymbols.Add((object) X509Name.PlaceOfBirth, (object) nameof (PlaceOfBirth));
    X509Name.DefaultSymbols.Add((object) X509Name.DateOfBirth, (object) nameof (DateOfBirth));
    X509Name.DefaultSymbols.Add((object) X509Name.PostalCode, (object) nameof (PostalCode));
    X509Name.DefaultSymbols.Add((object) X509Name.BusinessCategory, (object) nameof (BusinessCategory));
    X509Name.DefaultSymbols.Add((object) X509Name.TelephoneNumber, (object) nameof (TelephoneNumber));
    X509Name.RFC2253Symbols.Add((object) X509Name.C, (object) nameof (C));
    X509Name.RFC2253Symbols.Add((object) X509Name.O, (object) nameof (O));
    X509Name.RFC2253Symbols.Add((object) X509Name.OU, (object) nameof (OU));
    X509Name.RFC2253Symbols.Add((object) X509Name.CN, (object) nameof (CN));
    X509Name.RFC2253Symbols.Add((object) X509Name.L, (object) nameof (L));
    X509Name.RFC2253Symbols.Add((object) X509Name.ST, (object) nameof (ST));
    X509Name.RFC2253Symbols.Add((object) X509Name.Street, (object) "STREET");
    X509Name.RFC2253Symbols.Add((object) X509Name.DC, (object) nameof (DC));
    X509Name.RFC2253Symbols.Add((object) X509Name.UID, (object) nameof (UID));
    X509Name.RFC1779Symbols.Add((object) X509Name.C, (object) nameof (C));
    X509Name.RFC1779Symbols.Add((object) X509Name.O, (object) nameof (O));
    X509Name.RFC1779Symbols.Add((object) X509Name.OU, (object) nameof (OU));
    X509Name.RFC1779Symbols.Add((object) X509Name.CN, (object) nameof (CN));
    X509Name.RFC1779Symbols.Add((object) X509Name.L, (object) nameof (L));
    X509Name.RFC1779Symbols.Add((object) X509Name.ST, (object) nameof (ST));
    X509Name.RFC1779Symbols.Add((object) X509Name.Street, (object) "STREET");
    X509Name.DefaultLookup.Add((object) "c", (object) X509Name.C);
    X509Name.DefaultLookup.Add((object) "o", (object) X509Name.O);
    X509Name.DefaultLookup.Add((object) "t", (object) X509Name.T);
    X509Name.DefaultLookup.Add((object) "ou", (object) X509Name.OU);
    X509Name.DefaultLookup.Add((object) "cn", (object) X509Name.CN);
    X509Name.DefaultLookup.Add((object) "l", (object) X509Name.L);
    X509Name.DefaultLookup.Add((object) "st", (object) X509Name.ST);
    X509Name.DefaultLookup.Add((object) "serialnumber", (object) X509Name.SerialNumber);
    X509Name.DefaultLookup.Add((object) "street", (object) X509Name.Street);
    X509Name.DefaultLookup.Add((object) "emailaddress", (object) X509Name.E);
    X509Name.DefaultLookup.Add((object) "dc", (object) X509Name.DC);
    X509Name.DefaultLookup.Add((object) "e", (object) X509Name.E);
    X509Name.DefaultLookup.Add((object) "uid", (object) X509Name.UID);
    X509Name.DefaultLookup.Add((object) "surname", (object) X509Name.Surname);
    X509Name.DefaultLookup.Add((object) "givenname", (object) X509Name.GivenName);
    X509Name.DefaultLookup.Add((object) "initials", (object) X509Name.Initials);
    X509Name.DefaultLookup.Add((object) "generation", (object) X509Name.Generation);
    X509Name.DefaultLookup.Add((object) "unstructuredaddress", (object) X509Name.UnstructuredAddress);
    X509Name.DefaultLookup.Add((object) "unstructuredname", (object) X509Name.UnstructuredName);
    X509Name.DefaultLookup.Add((object) "uniqueidentifier", (object) X509Name.UniqueIdentifier);
    X509Name.DefaultLookup.Add((object) "dn", (object) X509Name.DnQualifier);
    X509Name.DefaultLookup.Add((object) "pseudonym", (object) X509Name.Pseudonym);
    X509Name.DefaultLookup.Add((object) "postaladdress", (object) X509Name.PostalAddress);
    X509Name.DefaultLookup.Add((object) "nameofbirth", (object) X509Name.NameAtBirth);
    X509Name.DefaultLookup.Add((object) "countryofcitizenship", (object) X509Name.CountryOfCitizenship);
    X509Name.DefaultLookup.Add((object) "countryofresidence", (object) X509Name.CountryOfResidence);
    X509Name.DefaultLookup.Add((object) "gender", (object) X509Name.Gender);
    X509Name.DefaultLookup.Add((object) "placeofbirth", (object) X509Name.PlaceOfBirth);
    X509Name.DefaultLookup.Add((object) "dateofbirth", (object) X509Name.DateOfBirth);
    X509Name.DefaultLookup.Add((object) "postalcode", (object) X509Name.PostalCode);
    X509Name.DefaultLookup.Add((object) "businesscategory", (object) X509Name.BusinessCategory);
    X509Name.DefaultLookup.Add((object) "telephonenumber", (object) X509Name.TelephoneNumber);
  }

  public static X509Name GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return X509Name.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static X509Name GetInstance(object obj)
  {
    switch (obj)
    {
      //case null:
      case X509Name x:
        return x;
      case null:
        throw new ArgumentException("null object in factory", nameof (obj));
      default:
        return new X509Name(Asn1Sequence.GetInstance(obj));
    }
  }

  protected X509Name()
  {
  }

  protected X509Name(Asn1Sequence seq)
  {
    this.seq = seq;
    foreach (Asn1Encodable asn1Encodable in seq)
    {
      Asn1Set instance1 = Asn1Set.GetInstance((object) asn1Encodable.ToAsn1Object());
      for (int index = 0; index < instance1.Count; ++index)
      {
        Asn1Sequence instance2 = Asn1Sequence.GetInstance((object) instance1[index].ToAsn1Object());
        if (instance2.Count != 2)
          throw new ArgumentException("badly sized pair");
        this.ordering.Add((object) DerObjectIdentifier.GetInstance((object) instance2[0].ToAsn1Object()));
        Asn1Object asn1Object = instance2[1].ToAsn1Object();
        if (asn1Object is IAsn1String && !(asn1Object is DerUniversalString))
        {
          string source = ((IAsn1String) asn1Object).GetString();
          if (Platform.StartsWith(source, "#"))
            source = "\\" + source;
          this.values.Add((object) source);
        }
        else
          this.values.Add((object) ("#" + Hex.ToHexString(asn1Object.GetEncoded())));
        this.added.Add((object) (index != 0));
      }
    }
  }

  public X509Name(IList ordering, IDictionary attributes)
    : this(ordering, attributes, (X509NameEntryConverter) new X509DefaultEntryConverter())
  {
  }

  public X509Name(IList ordering, IDictionary attributes, X509NameEntryConverter converter)
  {
    this.converter = converter;
    foreach (DerObjectIdentifier key in (IEnumerable) ordering)
    {
      object attribute = attributes[(object) key];
      if (attribute == null)
        throw new ArgumentException($"No attribute for object id - {key?.ToString()} - passed to distinguished name");
      this.ordering.Add((object) key);
      this.added.Add((object) false);
      this.values.Add(attribute);
    }
  }

  public X509Name(IList oids, IList values)
    : this(oids, values, (X509NameEntryConverter) new X509DefaultEntryConverter())
  {
  }

  public X509Name(IList oids, IList values, X509NameEntryConverter converter)
  {
    this.converter = converter;
    if (oids.Count != values.Count)
      throw new ArgumentException("'oids' must be same length as 'values'.");
    for (int index = 0; index < oids.Count; ++index)
    {
      this.ordering.Add(oids[index]);
      this.values.Add(values[index]);
      this.added.Add((object) false);
    }
  }

  public X509Name(string dirName)
    : this(X509Name.DefaultReverse, (IDictionary) X509Name.DefaultLookup, dirName)
  {
  }

  public X509Name(string dirName, X509NameEntryConverter converter)
    : this(X509Name.DefaultReverse, (IDictionary) X509Name.DefaultLookup, dirName, converter)
  {
  }

  public X509Name(bool reverse, string dirName)
    : this(reverse, (IDictionary) X509Name.DefaultLookup, dirName)
  {
  }

  public X509Name(bool reverse, string dirName, X509NameEntryConverter converter)
    : this(reverse, (IDictionary) X509Name.DefaultLookup, dirName, converter)
  {
  }

  public X509Name(bool reverse, IDictionary lookUp, string dirName)
    : this(reverse, lookUp, dirName, (X509NameEntryConverter) new X509DefaultEntryConverter())
  {
  }

  private DerObjectIdentifier DecodeOid(string name, IDictionary lookUp)
  {
    if (Platform.StartsWith(Platform.ToUpperInvariant(name), "OID."))
      return new DerObjectIdentifier(name.Substring(4));
    if (name[0] >= '0' && name[0] <= '9')
      return new DerObjectIdentifier(name);
    return (DerObjectIdentifier) lookUp[(object) Platform.ToLowerInvariant(name)] ?? throw new ArgumentException($"Unknown object id - {name} - passed to distinguished name");
  }

  public X509Name(
    bool reverse,
    IDictionary lookUp,
    string dirName,
    X509NameEntryConverter converter)
  {
    this.converter = converter;
    X509NameTokenizer x509NameTokenizer1 = new X509NameTokenizer(dirName);
    while (x509NameTokenizer1.HasMoreTokens())
    {
      string str1 = x509NameTokenizer1.NextToken();
      int length1 = str1.IndexOf('=');
      string name1 = length1 != -1 ? str1.Substring(0, length1) : throw new ArgumentException("badly formated directory string");
      string oid = str1.Substring(length1 + 1);
      DerObjectIdentifier objectIdentifier = this.DecodeOid(name1, lookUp);
      if (oid.IndexOf('+') > 0)
      {
        X509NameTokenizer x509NameTokenizer2 = new X509NameTokenizer(oid, '+');
        string str2 = x509NameTokenizer2.NextToken();
        this.ordering.Add((object) objectIdentifier);
        this.values.Add((object) str2);
        this.added.Add((object) false);
        while (x509NameTokenizer2.HasMoreTokens())
        {
          string str3 = x509NameTokenizer2.NextToken();
          int length2 = str3.IndexOf('=');
          string name2 = str3.Substring(0, length2);
          string str4 = str3.Substring(length2 + 1);
          this.ordering.Add((object) this.DecodeOid(name2, lookUp));
          this.values.Add((object) str4);
          this.added.Add((object) true);
        }
      }
      else
      {
        this.ordering.Add((object) objectIdentifier);
        this.values.Add((object) oid);
        this.added.Add((object) false);
      }
    }
    if (!reverse)
      return;
    IList arrayList1 = Platform.CreateArrayList();
    IList arrayList2 = Platform.CreateArrayList();
    IList arrayList3 = Platform.CreateArrayList();
    int num = 1;
    for (int index1 = 0; index1 < this.ordering.Count; ++index1)
    {
      if (!(bool) this.added[index1])
        num = 0;
      int index2 = num++;
      arrayList1.Insert(index2, this.ordering[index1]);
      arrayList2.Insert(index2, this.values[index1]);
      arrayList3.Insert(index2, this.added[index1]);
    }
    this.ordering = arrayList1;
    this.values = arrayList2;
    this.added = arrayList3;
  }

  public IList GetOidList() => Platform.CreateArrayList((ICollection) this.ordering);

  public IList GetValueList() => this.GetValueList((DerObjectIdentifier) null);

  public IList GetValueList(DerObjectIdentifier oid)
  {
    IList arrayList = Platform.CreateArrayList();
    for (int index = 0; index != this.values.Count; ++index)
    {
      if (oid == null || oid.Equals(this.ordering[index]))
      {
        string source = (string) this.values[index];
        if (Platform.StartsWith(source, "\\#"))
          source = source.Substring(1);
        arrayList.Add((object) source);
      }
    }
    return arrayList;
  }

  public override Asn1Object ToAsn1Object()
  {
    if (this.seq == null)
    {
      Asn1EncodableVector v1 = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
      Asn1EncodableVector v2 = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
      DerObjectIdentifier objectIdentifier = (DerObjectIdentifier) null;
      for (int index = 0; index != this.ordering.Count; ++index)
      {
        DerObjectIdentifier oid = (DerObjectIdentifier) this.ordering[index];
        string str = (string) this.values[index];
        if (objectIdentifier != null && !(bool) this.added[index])
        {
          v1.Add((Asn1Encodable) new DerSet(v2));
          v2 = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
        }
        v2.Add((Asn1Encodable) new DerSequence(new Asn1Encodable[2]
        {
          (Asn1Encodable) oid,
          (Asn1Encodable) this.converter.GetConvertedValue(oid, str)
        }));
        objectIdentifier = oid;
      }
      v1.Add((Asn1Encodable) new DerSet(v2));
      this.seq = (Asn1Sequence) new DerSequence(v1);
    }
    return (Asn1Object) this.seq;
  }

  public bool Equivalent(X509Name other, bool inOrder)
  {
    if (!inOrder)
      return this.Equivalent(other);
    if (other == null)
      return false;
    if (other == this)
      return true;
    int count = this.ordering.Count;
    if (count != other.ordering.Count)
      return false;
    for (int index = 0; index < count; ++index)
    {
      if (!((DerObjectIdentifier) this.ordering[index]).Equals((object) (DerObjectIdentifier) other.ordering[index]) || !X509Name.equivalentStrings((string) this.values[index], (string) other.values[index]))
        return false;
    }
    return true;
  }

  public bool Equivalent(X509Name other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    int count = this.ordering.Count;
    if (count != other.ordering.Count)
      return false;
    bool[] flagArray = new bool[count];
    int num1;
    int num2;
    int num3;
    if (this.ordering[0].Equals(other.ordering[0]))
    {
      num1 = 0;
      num2 = count;
      num3 = 1;
    }
    else
    {
      num1 = count - 1;
      num2 = -1;
      num3 = -1;
    }
    for (int index1 = num1; index1 != num2; index1 += num3)
    {
      bool flag = false;
      DerObjectIdentifier objectIdentifier1 = (DerObjectIdentifier) this.ordering[index1];
      string s1 = (string) this.values[index1];
      for (int index2 = 0; index2 < count; ++index2)
      {
        if (!flagArray[index2])
        {
          DerObjectIdentifier objectIdentifier2 = (DerObjectIdentifier) other.ordering[index2];
          if (objectIdentifier1.Equals((object) objectIdentifier2))
          {
            string s2 = (string) other.values[index2];
            if (X509Name.equivalentStrings(s1, s2))
            {
              flagArray[index2] = true;
              flag = true;
              break;
            }
          }
        }
      }
      if (!flag)
        return false;
    }
    return true;
  }

  private static bool equivalentStrings(string s1, string s2)
  {
    string str1 = X509Name.canonicalize(s1);
    string str2 = X509Name.canonicalize(s2);
    return str1.Equals(str2) || X509Name.stripInternalSpaces(str1).Equals(X509Name.stripInternalSpaces(str2));
  }

  private static string canonicalize(string s)
  {
    string str = Platform.ToLowerInvariant(s).Trim();
    if (Platform.StartsWith(str, "#"))
    {
      Asn1Object asn1Object = X509Name.decodeObject(str);
      if (asn1Object is IAsn1String)
        str = Platform.ToLowerInvariant(((IAsn1String) asn1Object).GetString()).Trim();
    }
    return str;
  }

  private static Asn1Object decodeObject(string v)
  {
    try
    {
      return Asn1Object.FromByteArray(Hex.Decode(v.Substring(1)));
    }
    catch (IOException ex)
    {
      throw new InvalidOperationException("unknown encoding in name: " + ex.Message, (Exception) ex);
    }
  }

  private static string stripInternalSpaces(string str)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (str.Length != 0)
    {
      char ch1 = str[0];
      stringBuilder.Append(ch1);
      for (int index = 1; index < str.Length; ++index)
      {
        char ch2 = str[index];
        if (ch1 != ' ' || ch2 != ' ')
          stringBuilder.Append(ch2);
        ch1 = ch2;
      }
    }
    return stringBuilder.ToString();
  }

  private void AppendValue(
    StringBuilder buf,
    IDictionary oidSymbols,
    DerObjectIdentifier oid,
    string val)
  {
    string oidSymbol = (string) oidSymbols[(object) oid];
    if (oidSymbol != null)
      buf.Append(oidSymbol);
    else
      buf.Append(oid.Id);
    buf.Append('=');
    int length1 = buf.Length;
    buf.Append(val);
    int length2 = buf.Length;
    if (Platform.StartsWith(val, "\\#"))
      length1 += 2;
    for (; length1 != length2; ++length1)
    {
      if (buf[length1] == ',' || buf[length1] == '"' || buf[length1] == '\\' || buf[length1] == '+' || buf[length1] == '=' || buf[length1] == '<' || buf[length1] == '>' || buf[length1] == ';')
      {
        buf.Insert(length1++, "\\");
        ++length2;
      }
    }
  }

  public string ToString(bool reverse, IDictionary oidSymbols)
  {
    ArrayList arrayList = new ArrayList();
    StringBuilder buf = (StringBuilder) null;
    for (int index = 0; index < this.ordering.Count; ++index)
    {
      if ((bool) this.added[index])
      {
        buf.Append('+');
        this.AppendValue(buf, oidSymbols, (DerObjectIdentifier) this.ordering[index], (string) this.values[index]);
      }
      else
      {
        buf = new StringBuilder();
        this.AppendValue(buf, oidSymbols, (DerObjectIdentifier) this.ordering[index], (string) this.values[index]);
        arrayList.Add((object) buf);
      }
    }
    if (reverse)
      arrayList.Reverse();
    StringBuilder stringBuilder = new StringBuilder();
    if (arrayList.Count > 0)
    {
      stringBuilder.Append(arrayList[0].ToString());
      for (int index = 1; index < arrayList.Count; ++index)
      {
        stringBuilder.Append(',');
        stringBuilder.Append(arrayList[index].ToString());
      }
    }
    return stringBuilder.ToString();
  }

  public override string ToString()
  {
    return this.ToString(X509Name.DefaultReverse, (IDictionary) X509Name.DefaultSymbols);
  }
}
