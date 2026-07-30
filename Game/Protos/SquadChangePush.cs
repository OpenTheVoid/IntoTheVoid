// Decompiled with JetBrains decompiler
// Type: Protos.SquadChangePush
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

public sealed class SquadChangePush : 
  IMessage<SquadChangePush>,
  IMessage,
  IEquatable<SquadChangePush>,
  IDeepCloneable<SquadChangePush>
{
  private static readonly MessageParser<SquadChangePush> _parser = new MessageParser<SquadChangePush>((Func<SquadChangePush>) (() => new SquadChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int SquadInfoFieldNumber = 1;
  private static readonly FieldCodec<CharacterSquadFormat> _repeated_squadInfo_codec = FieldCodec.ForMessage<CharacterSquadFormat>(10U, CharacterSquadFormat.Parser);
  private readonly RepeatedField<CharacterSquadFormat> squadInfo_ = new RepeatedField<CharacterSquadFormat>();

  [DebuggerNonUserCode]
  public static MessageParser<SquadChangePush> Parser => SquadChangePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SquadChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SquadChangePush()
  {
  }

  [DebuggerNonUserCode]
  public SquadChangePush(SquadChangePush other)
    : this()
  {
    this.squadInfo_ = other.squadInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SquadChangePush Clone() => new SquadChangePush(this);

  [DebuggerNonUserCode]
  public RepeatedField<CharacterSquadFormat> SquadInfo => this.squadInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SquadChangePush);

  [DebuggerNonUserCode]
  public bool Equals(SquadChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.squadInfo_.Equals(other.squadInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.squadInfo_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.squadInfo_.WriteTo(output, SquadChangePush._repeated_squadInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.squadInfo_.CalculateSize(SquadChangePush._repeated_squadInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SquadChangePush other)
  {
    if (other == null)
      return;
    this.squadInfo_.Add((IEnumerable<CharacterSquadFormat>) other.squadInfo_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.squadInfo_.AddEntriesFrom(input, SquadChangePush._repeated_squadInfo_codec);
    }
  }
}
