// Decompiled with JetBrains decompiler
// Type: Ink.CharacterRange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink;

public sealed class CharacterRange
{
  private char _start;
  private char _end;
  private ICollection<char> _excludes;
  private CharacterSet _correspondingCharSet = new CharacterSet();

  public static CharacterRange Define(char start, char end, IEnumerable<char> excludes = null)
  {
    return new CharacterRange(start, end, excludes);
  }

  public CharacterSet ToCharacterSet()
  {
    if (this._correspondingCharSet.Count == 0)
    {
      for (char start = this._start; (int) start <= (int) this._end; ++start)
      {
        if (!this._excludes.Contains(start))
          this._correspondingCharSet.Add(start);
      }
    }
    return this._correspondingCharSet;
  }

  public char start => this._start;

  public char end => this._end;

  private CharacterRange(char start, char end, IEnumerable<char> excludes)
  {
    this._start = start;
    this._end = end;
    this._excludes = excludes == null ? (ICollection<char>) new HashSet<char>() : (ICollection<char>) new HashSet<char>(excludes);
  }
}
