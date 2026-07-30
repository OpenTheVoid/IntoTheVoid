// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassTaskInfoResponse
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

public sealed class BattlePassTaskInfoResponse : 
  IMessage<BattlePassTaskInfoResponse>,
  IMessage,
  IEquatable<BattlePassTaskInfoResponse>,
  IDeepCloneable<BattlePassTaskInfoResponse>
{
  private static readonly MessageParser<BattlePassTaskInfoResponse> _parser = new MessageParser<BattlePassTaskInfoResponse>((Func<BattlePassTaskInfoResponse>) (() => new BattlePassTaskInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TagInfoFieldNumber = 1;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();
  public const int WeeklyTagInfoFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_weeklyTagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> weeklyTagInfo_ = new MapField<string, int>();
  public const int TaskIDsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassTaskInfoResponse> Parser
  {
    get => BattlePassTaskInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[16 /*0x10*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassTaskInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassTaskInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassTaskInfoResponse(BattlePassTaskInfoResponse other)
    : this()
  {
    this.tagInfo_ = other.tagInfo_.Clone();
    this.weeklyTagInfo_ = other.weeklyTagInfo_.Clone();
    this.taskIDs_ = other.taskIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassTaskInfoResponse Clone() => new BattlePassTaskInfoResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public MapField<string, int> WeeklyTagInfo => this.weeklyTagInfo_;

  [DebuggerNonUserCode]
  public RepeatedField<int> TaskIDs => this.taskIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassTaskInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassTaskInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TagInfo.Equals(other.TagInfo) && this.WeeklyTagInfo.Equals(other.WeeklyTagInfo) && this.taskIDs_.Equals(other.taskIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.TagInfo.GetHashCode() ^ this.WeeklyTagInfo.GetHashCode() ^ this.taskIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.tagInfo_.WriteTo(output, BattlePassTaskInfoResponse._map_tagInfo_codec);
    this.weeklyTagInfo_.WriteTo(output, BattlePassTaskInfoResponse._map_weeklyTagInfo_codec);
    this.taskIDs_.WriteTo(output, BattlePassTaskInfoResponse._repeated_taskIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.tagInfo_.CalculateSize(BattlePassTaskInfoResponse._map_tagInfo_codec) + this.weeklyTagInfo_.CalculateSize(BattlePassTaskInfoResponse._map_weeklyTagInfo_codec) + this.taskIDs_.CalculateSize(BattlePassTaskInfoResponse._repeated_taskIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassTaskInfoResponse other)
  {
    if (other == null)
      return;
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
    this.weeklyTagInfo_.Add((IDictionary<string, int>) other.weeklyTagInfo_);
    this.taskIDs_.Add((IEnumerable<int>) other.taskIDs_);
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
          this.tagInfo_.AddEntriesFrom(input, BattlePassTaskInfoResponse._map_tagInfo_codec);
          continue;
        case 18:
          this.weeklyTagInfo_.AddEntriesFrom(input, BattlePassTaskInfoResponse._map_weeklyTagInfo_codec);
          continue;
        case 24:
        case 26:
          this.taskIDs_.AddEntriesFrom(input, BattlePassTaskInfoResponse._repeated_taskIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
