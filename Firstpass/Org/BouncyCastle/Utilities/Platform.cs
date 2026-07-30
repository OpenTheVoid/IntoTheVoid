// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Platform
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;

#nullable disable
namespace Org.BouncyCastle.Utilities;

internal abstract class Platform
{
  private static readonly CompareInfo InvariantCompareInfo = CultureInfo.InvariantCulture.CompareInfo;
  internal static readonly string NewLine = Platform.GetNewLine();

  private static string GetNewLine() => Environment.NewLine;

  internal static bool EqualsIgnoreCase(string a, string b)
  {
    return string.Compare(a, b, StringComparison.OrdinalIgnoreCase) == 0;
  }

  internal static string GetEnvironmentVariable(string variable)
  {
    try
    {
      return Environment.GetEnvironmentVariable(variable);
    }
    catch (SecurityException ex)
    {
      return (string) null;
    }
  }

  internal static Exception CreateNotImplementedException(string message)
  {
    return (Exception) new NotImplementedException(message);
  }

  internal static IList CreateArrayList() => (IList) new ArrayList();

  internal static IList CreateArrayList(int capacity) => (IList) new ArrayList(capacity);

  internal static IList CreateArrayList(ICollection collection)
  {
    return (IList) new ArrayList(collection);
  }

  internal static IList CreateArrayList(IEnumerable collection)
  {
    ArrayList arrayList = new ArrayList();
    foreach (object obj in collection)
      arrayList.Add(obj);
    return (IList) arrayList;
  }

  internal static IDictionary CreateHashtable() => (IDictionary) new Hashtable();

  internal static IDictionary CreateHashtable(int capacity)
  {
    return (IDictionary) new Hashtable(capacity);
  }

  internal static IDictionary CreateHashtable(IDictionary dictionary)
  {
    return (IDictionary) new Hashtable(dictionary);
  }

  internal static string ToLowerInvariant(string s) => s.ToLower(CultureInfo.InvariantCulture);

  internal static string ToUpperInvariant(string s) => s.ToUpper(CultureInfo.InvariantCulture);

  internal static void Dispose(Stream s) => s.Close();

  internal static void Dispose(TextWriter t) => t.Close();

  internal static int IndexOf(string source, string value)
  {
    return Platform.InvariantCompareInfo.IndexOf(source, value, CompareOptions.Ordinal);
  }

  internal static int LastIndexOf(string source, string value)
  {
    return Platform.InvariantCompareInfo.LastIndexOf(source, value, CompareOptions.Ordinal);
  }

  internal static bool StartsWith(string source, string prefix)
  {
    return Platform.InvariantCompareInfo.IsPrefix(source, prefix, CompareOptions.Ordinal);
  }

  internal static bool EndsWith(string source, string suffix)
  {
    return Platform.InvariantCompareInfo.IsSuffix(source, suffix, CompareOptions.Ordinal);
  }

  internal static string GetTypeName(object obj) => obj.GetType().FullName;
}
