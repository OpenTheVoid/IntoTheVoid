// Decompiled with JetBrains decompiler
// Type: Protos.ReputationTagPushResponse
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

public sealed class ReputationTagPushResponse : 
  IMessage<ReputationTagPushResponse>,
  IMessage,
  IEquatable<ReputationTagPushResponse>,
  IDeepCloneable<ReputationTagPushResponse>
{
  private static readonly MessageParser<ReputationTagPushResponse> _parser = new MessageParser<ReputationTagPushResponse>((Func<ReputationTagPushResponse>) (() => new ReputationTagPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TagInfoFieldNumber = 1;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<ReputationTagPushResponse> Parser
  {
    get => ReputationTagPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationTagPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationTagPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReputationTagPushResponse(ReputationTagPushResponse other)
    : this()
  {
    this.tagInfo_ = other.tagInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationTagPushResponse Clone() => new ReputationTagPushResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationTagPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReputationTagPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TagInfo.Equals(other.TagInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.TagInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.tagInfo_.WriteTo(output, ReputationTagPushResponse._map_tagInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.tagInfo_.CalculateSize(ReputationTagPushResponse._map_tagInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationTagPushResponse other)
  {
    if (other == null)
      return;
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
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
        this.tagInfo_.AddEntriesFrom(input, ReputationTagPushResponse._map_tagInfo_codec);
    }
  }
}
