// Decompiled with JetBrains decompiler
// Type: Protos.PersonalizationInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PersonalizationInfo : 
  IMessage<PersonalizationInfo>,
  IMessage,
  IEquatable<PersonalizationInfo>,
  IDeepCloneable<PersonalizationInfo>
{
  private static readonly MessageParser<PersonalizationInfo> _parser = new MessageParser<PersonalizationInfo>((Func<PersonalizationInfo>) (() => new PersonalizationInfo()));
  private UnknownFieldSet _unknownFields;
  public const int IconsFieldNumber = 1;
  private static readonly FieldCodec<string> _repeated_icons_codec = FieldCodec.ForString(10U);
  private readonly RepeatedField<string> icons_ = new RepeatedField<string>();
  public const int IconFramesFieldNumber = 2;
  private static readonly FieldCodec<string> _repeated_iconFrames_codec = FieldCodec.ForString(18U);
  private readonly RepeatedField<string> iconFrames_ = new RepeatedField<string>();
  public const int ThemesFieldNumber = 3;
  private static readonly FieldCodec<string> _repeated_themes_codec = FieldCodec.ForString(26U);
  private readonly RepeatedField<string> themes_ = new RepeatedField<string>();
  public const int TitlesFieldNumber = 4;
  private static readonly FieldCodec<string> _repeated_titles_codec = FieldCodec.ForString(34U);
  private readonly RepeatedField<string> titles_ = new RepeatedField<string>();

  [DebuggerNonUserCode]
  public static MessageParser<PersonalizationInfo> Parser => PersonalizationInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[214];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PersonalizationInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public PersonalizationInfo()
  {
  }

  [DebuggerNonUserCode]
  public PersonalizationInfo(PersonalizationInfo other)
    : this()
  {
    this.icons_ = other.icons_.Clone();
    this.iconFrames_ = other.iconFrames_.Clone();
    this.themes_ = other.themes_.Clone();
    this.titles_ = other.titles_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PersonalizationInfo Clone() => new PersonalizationInfo(this);

  [DebuggerNonUserCode]
  public RepeatedField<string> Icons => this.icons_;

  [DebuggerNonUserCode]
  public RepeatedField<string> IconFrames => this.iconFrames_;

  [DebuggerNonUserCode]
  public RepeatedField<string> Themes => this.themes_;

  [DebuggerNonUserCode]
  public RepeatedField<string> Titles => this.titles_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PersonalizationInfo);

  [DebuggerNonUserCode]
  public bool Equals(PersonalizationInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.icons_.Equals(other.icons_) && this.iconFrames_.Equals(other.iconFrames_) && this.themes_.Equals(other.themes_) && this.titles_.Equals(other.titles_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.icons_.GetHashCode() ^ this.iconFrames_.GetHashCode() ^ this.themes_.GetHashCode() ^ this.titles_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.icons_.WriteTo(output, PersonalizationInfo._repeated_icons_codec);
    this.iconFrames_.WriteTo(output, PersonalizationInfo._repeated_iconFrames_codec);
    this.themes_.WriteTo(output, PersonalizationInfo._repeated_themes_codec);
    this.titles_.WriteTo(output, PersonalizationInfo._repeated_titles_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.icons_.CalculateSize(PersonalizationInfo._repeated_icons_codec) + this.iconFrames_.CalculateSize(PersonalizationInfo._repeated_iconFrames_codec) + this.themes_.CalculateSize(PersonalizationInfo._repeated_themes_codec) + this.titles_.CalculateSize(PersonalizationInfo._repeated_titles_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PersonalizationInfo other)
  {
    if (other == null)
      return;
    this.icons_.Add((IEnumerable<string>) other.icons_);
    this.iconFrames_.Add((IEnumerable<string>) other.iconFrames_);
    this.themes_.Add((IEnumerable<string>) other.themes_);
    this.titles_.Add((IEnumerable<string>) other.titles_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.icons_.AddEntriesFrom(input, PersonalizationInfo._repeated_icons_codec);
          continue;
        case 18:
          this.iconFrames_.AddEntriesFrom(input, PersonalizationInfo._repeated_iconFrames_codec);
          continue;
        case 26:
          this.themes_.AddEntriesFrom(input, PersonalizationInfo._repeated_themes_codec);
          continue;
        case 34:
          this.titles_.AddEntriesFrom(input, PersonalizationInfo._repeated_titles_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
