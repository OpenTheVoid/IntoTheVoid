// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassTagPushResponse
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

public sealed class BattlePassTagPushResponse : 
  IMessage<BattlePassTagPushResponse>,
  IMessage,
  IEquatable<BattlePassTagPushResponse>,
  IDeepCloneable<BattlePassTagPushResponse>
{
  private static readonly MessageParser<BattlePassTagPushResponse> _parser = new MessageParser<BattlePassTagPushResponse>((Func<BattlePassTagPushResponse>) (() => new BattlePassTagPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private BPTagType type_;
  public const int TagInfoFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassTagPushResponse> Parser
  {
    get => BattlePassTagPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassTagPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassTagPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassTagPushResponse(BattlePassTagPushResponse other)
    : this()
  {
    this.type_ = other.type_;
    this.tagInfo_ = other.tagInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassTagPushResponse Clone() => new BattlePassTagPushResponse(this);

  [DebuggerNonUserCode]
  public BPTagType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassTagPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassTagPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.TagInfo.Equals(other.TagInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Type != BPTagType.Bptag)
      num ^= this.Type.GetHashCode();
    int hashCode = num ^ this.TagInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != BPTagType.Bptag)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    this.tagInfo_.WriteTo(output, BattlePassTagPushResponse._map_tagInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Type != BPTagType.Bptag)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    int size = num + this.tagInfo_.CalculateSize(BattlePassTagPushResponse._map_tagInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassTagPushResponse other)
  {
    if (other == null)
      return;
    if (other.Type != BPTagType.Bptag)
      this.Type = other.Type;
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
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
        case 8:
          this.Type = (BPTagType) input.ReadEnum();
          continue;
        case 18:
          this.tagInfo_.AddEntriesFrom(input, BattlePassTagPushResponse._map_tagInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
