// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildRepairListResponse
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

public sealed class GetGuildRepairListResponse : 
  IMessage<GetGuildRepairListResponse>,
  IMessage,
  IEquatable<GetGuildRepairListResponse>,
  IDeepCloneable<GetGuildRepairListResponse>
{
  private static readonly MessageParser<GetGuildRepairListResponse> _parser = new MessageParser<GetGuildRepairListResponse>((Func<GetGuildRepairListResponse>) (() => new GetGuildRepairListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PowerFieldNumber = 1;
  private int power_;
  public const int RepairListFieldNumber = 2;
  private static readonly FieldCodec<GuildRepairInfo> _repeated_repairList_codec = FieldCodec.ForMessage<GuildRepairInfo>(18U, GuildRepairInfo.Parser);
  private readonly RepeatedField<GuildRepairInfo> repairList_ = new RepeatedField<GuildRepairInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildRepairListResponse> Parser
  {
    get => GetGuildRepairListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[34];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildRepairListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildRepairListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildRepairListResponse(GetGuildRepairListResponse other)
    : this()
  {
    this.power_ = other.power_;
    this.repairList_ = other.repairList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildRepairListResponse Clone() => new GetGuildRepairListResponse(this);

  [DebuggerNonUserCode]
  public int Power
  {
    get => this.power_;
    set => this.power_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildRepairInfo> RepairList => this.repairList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildRepairListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildRepairListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Power == other.Power && this.repairList_.Equals(other.repairList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Power != 0)
      num ^= this.Power.GetHashCode();
    int hashCode = num ^ this.repairList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Power != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Power);
    }
    this.repairList_.WriteTo(output, GetGuildRepairListResponse._repeated_repairList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Power != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Power);
    int size = num + this.repairList_.CalculateSize(GetGuildRepairListResponse._repeated_repairList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildRepairListResponse other)
  {
    if (other == null)
      return;
    if (other.Power != 0)
      this.Power = other.Power;
    this.repairList_.Add((IEnumerable<GuildRepairInfo>) other.repairList_);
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
          this.Power = input.ReadInt32();
          continue;
        case 18:
          this.repairList_.AddEntriesFrom(input, GetGuildRepairListResponse._repeated_repairList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
