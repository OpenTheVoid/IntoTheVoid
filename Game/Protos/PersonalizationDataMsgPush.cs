// Decompiled with JetBrains decompiler
// Type: Protos.PersonalizationDataMsgPush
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

public sealed class PersonalizationDataMsgPush : 
  IMessage<PersonalizationDataMsgPush>,
  IMessage,
  IEquatable<PersonalizationDataMsgPush>,
  IDeepCloneable<PersonalizationDataMsgPush>
{
  private static readonly MessageParser<PersonalizationDataMsgPush> _parser = new MessageParser<PersonalizationDataMsgPush>((Func<PersonalizationDataMsgPush>) (() => new PersonalizationDataMsgPush()));
  private UnknownFieldSet _unknownFields;
  public const int UnlockDataFieldNumber = 1;
  private static readonly FieldCodec<PersonalizationData> _repeated_unlockData_codec = FieldCodec.ForMessage<PersonalizationData>(10U, PersonalizationData.Parser);
  private readonly RepeatedField<PersonalizationData> unlockData_ = new RepeatedField<PersonalizationData>();

  [DebuggerNonUserCode]
  public static MessageParser<PersonalizationDataMsgPush> Parser
  {
    get => PersonalizationDataMsgPush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[218];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PersonalizationDataMsgPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public PersonalizationDataMsgPush()
  {
  }

  [DebuggerNonUserCode]
  public PersonalizationDataMsgPush(PersonalizationDataMsgPush other)
    : this()
  {
    this.unlockData_ = other.unlockData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PersonalizationDataMsgPush Clone() => new PersonalizationDataMsgPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<PersonalizationData> UnlockData => this.unlockData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PersonalizationDataMsgPush);

  [DebuggerNonUserCode]
  public bool Equals(PersonalizationDataMsgPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.unlockData_.Equals(other.unlockData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.unlockData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.unlockData_.WriteTo(output, PersonalizationDataMsgPush._repeated_unlockData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.unlockData_.CalculateSize(PersonalizationDataMsgPush._repeated_unlockData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PersonalizationDataMsgPush other)
  {
    if (other == null)
      return;
    this.unlockData_.Add((IEnumerable<PersonalizationData>) other.unlockData_);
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
        this.unlockData_.AddEntriesFrom(input, PersonalizationDataMsgPush._repeated_unlockData_codec);
    }
  }
}
