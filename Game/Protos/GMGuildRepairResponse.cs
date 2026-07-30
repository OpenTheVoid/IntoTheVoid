// Decompiled with JetBrains decompiler
// Type: Protos.GMGuildRepairResponse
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

public sealed class GMGuildRepairResponse : 
  IMessage<GMGuildRepairResponse>,
  IMessage,
  IEquatable<GMGuildRepairResponse>,
  IDeepCloneable<GMGuildRepairResponse>
{
  private static readonly MessageParser<GMGuildRepairResponse> _parser = new MessageParser<GMGuildRepairResponse>((Func<GMGuildRepairResponse>) (() => new GMGuildRepairResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PowerFieldNumber = 1;
  private int power_;
  public const int RepairListFieldNumber = 2;
  private static readonly FieldCodec<GuildRepairInfo> _repeated_repairList_codec = FieldCodec.ForMessage<GuildRepairInfo>(18U, GuildRepairInfo.Parser);
  private readonly RepeatedField<GuildRepairInfo> repairList_ = new RepeatedField<GuildRepairInfo>();
  public const int GuildScaleFieldNumber = 3;
  private int guildScale_;

  [DebuggerNonUserCode]
  public static MessageParser<GMGuildRepairResponse> Parser => GMGuildRepairResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[67];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GMGuildRepairResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GMGuildRepairResponse()
  {
  }

  [DebuggerNonUserCode]
  public GMGuildRepairResponse(GMGuildRepairResponse other)
    : this()
  {
    this.power_ = other.power_;
    this.repairList_ = other.repairList_.Clone();
    this.guildScale_ = other.guildScale_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GMGuildRepairResponse Clone() => new GMGuildRepairResponse(this);

  [DebuggerNonUserCode]
  public int Power
  {
    get => this.power_;
    set => this.power_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildRepairInfo> RepairList => this.repairList_;

  [DebuggerNonUserCode]
  public int GuildScale
  {
    get => this.guildScale_;
    set => this.guildScale_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GMGuildRepairResponse);

  [DebuggerNonUserCode]
  public bool Equals(GMGuildRepairResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Power == other.Power && this.repairList_.Equals(other.repairList_) && this.GuildScale == other.GuildScale && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Power != 0)
    {
      int num3 = num1;
      num2 = this.Power;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.repairList_.GetHashCode();
    if (this.GuildScale != 0)
    {
      int num4 = hashCode1;
      num2 = this.GuildScale;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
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
    this.repairList_.WriteTo(output, GMGuildRepairResponse._repeated_repairList_codec);
    if (this.GuildScale != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GuildScale);
    }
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
    int size = num + this.repairList_.CalculateSize(GMGuildRepairResponse._repeated_repairList_codec);
    if (this.GuildScale != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildScale);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GMGuildRepairResponse other)
  {
    if (other == null)
      return;
    if (other.Power != 0)
      this.Power = other.Power;
    this.repairList_.Add((IEnumerable<GuildRepairInfo>) other.repairList_);
    if (other.GuildScale != 0)
      this.GuildScale = other.GuildScale;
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
          this.repairList_.AddEntriesFrom(input, GMGuildRepairResponse._repeated_repairList_codec);
          continue;
        case 24:
          this.GuildScale = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
