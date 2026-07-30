// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Collections.CollectionUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Utilities.Collections;

public abstract class CollectionUtilities
{
  public static void AddRange(IList to, IEnumerable range)
  {
    foreach (object obj in range)
      to.Add(obj);
  }

  public static bool CheckElementsAreOfType(IEnumerable e, Type t)
  {
    foreach (object o in e)
    {
      if (!t.IsInstanceOfType(o))
        return false;
    }
    return true;
  }

  public static IDictionary ReadOnly(IDictionary d) => d;

  public static IList ReadOnly(IList l) => l;

  public static ISet ReadOnly(ISet s) => s;

  public static string ToString(IEnumerable c)
  {
    StringBuilder stringBuilder = new StringBuilder("[");
    IEnumerator enumerator = c.GetEnumerator();
    if (enumerator.MoveNext())
    {
      stringBuilder.Append(enumerator.Current.ToString());
      while (enumerator.MoveNext())
      {
        stringBuilder.Append(", ");
        stringBuilder.Append(enumerator.Current.ToString());
      }
    }
    stringBuilder.Append(']');
    return stringBuilder.ToString();
  }
}
