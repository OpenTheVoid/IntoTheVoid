// Decompiled with JetBrains decompiler
// Type: Protos.TownAllInteractivePush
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

public sealed class TownAllInteractivePush : 
  IMessage<TownAllInteractivePush>,
  IMessage,
  IEquatable<TownAllInteractivePush>,
  IDeepCloneable<TownAllInteractivePush>
{
  private static readonly MessageParser<TownAllInteractivePush> _parser = new MessageParser<TownAllInteractivePush>((Func<TownAllInteractivePush>) (() => new TownAllInteractivePush()));
  private UnknownFieldSet _unknownFields;
  public const int TownInteractiveListFieldNumber = 1;
  private static readonly FieldCodec<TownInteractiveInfo> _repeated_townInteractiveList_codec = FieldCodec.ForMessage<TownInteractiveInfo>(10U, TownInteractiveInfo.Parser);
  private readonly RepeatedField<TownInteractiveInfo> townInteractiveList_ = new RepeatedField<TownInteractiveInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<TownAllInteractivePush> Parser => TownAllInteractivePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[118];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TownAllInteractivePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TownAllInteractivePush()
  {
  }

  [DebuggerNonUserCode]
  public TownAllInteractivePush(TownAllInteractivePush other)
    : this()
  {
    this.townInteractiveList_ = other.townInteractiveList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TownAllInteractivePush Clone() => new TownAllInteractivePush(this);

  [DebuggerNonUserCode]
  public RepeatedField<TownInteractiveInfo> TownInteractiveList => this.townInteractiveList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TownAllInteractivePush);

  [DebuggerNonUserCode]
  public bool Equals(TownAllInteractivePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.townInteractiveList_.Equals(other.townInteractiveList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.townInteractiveList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.townInteractiveList_.WriteTo(output, TownAllInteractivePush._repeated_townInteractiveList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.townInteractiveList_.CalculateSize(TownAllInteractivePush._repeated_townInteractiveList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TownAllInteractivePush other)
  {
    if (other == null)
      return;
    this.townInteractiveList_.Add((IEnumerable<TownInteractiveInfo>) other.townInteractiveList_);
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
        this.townInteractiveList_.AddEntriesFrom(input, TownAllInteractivePush._repeated_townInteractiveList_codec);
    }
  }
}
