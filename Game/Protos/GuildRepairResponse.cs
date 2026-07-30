// Decompiled with JetBrains decompiler
// Type: Protos.GuildRepairResponse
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

public sealed class GuildRepairResponse : 
  IMessage<GuildRepairResponse>,
  IMessage,
  IEquatable<GuildRepairResponse>,
  IDeepCloneable<GuildRepairResponse>
{
  private static readonly MessageParser<GuildRepairResponse> _parser = new MessageParser<GuildRepairResponse>((Func<GuildRepairResponse>) (() => new GuildRepairResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private GuildRepairType type_;
  public const int PowerFieldNumber = 2;
  private int power_;
  public const int RepairInfoFieldNumber = 3;
  private GuildRepairInfo repairInfo_;
  public const int GuildItemListFieldNumber = 4;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(34U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();
  public const int UpdateInfoFieldNumber = 5;
  private UpdateInfo updateInfo_;
  public const int GuildScaleFieldNumber = 6;
  private int guildScale_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildRepairResponse> Parser => GuildRepairResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[36];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildRepairResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildRepairResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildRepairResponse(GuildRepairResponse other)
    : this()
  {
    this.type_ = other.type_;
    this.power_ = other.power_;
    this.repairInfo_ = other.repairInfo_ != null ? other.repairInfo_.Clone() : (GuildRepairInfo) null;
    this.guildItemList_ = other.guildItemList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.guildScale_ = other.guildScale_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildRepairResponse Clone() => new GuildRepairResponse(this);

  [DebuggerNonUserCode]
  public GuildRepairType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public int Power
  {
    get => this.power_;
    set => this.power_ = value;
  }

  [DebuggerNonUserCode]
  public GuildRepairInfo RepairInfo
  {
    get => this.repairInfo_;
    set => this.repairInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int GuildScale
  {
    get => this.guildScale_;
    set => this.guildScale_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildRepairResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildRepairResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.Power == other.Power && object.Equals((object) this.RepairInfo, (object) other.RepairInfo) && this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.GuildScale == other.GuildScale && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.Type != GuildRepairType.RepairCommit)
      num1 ^= this.Type.GetHashCode();
    int num2;
    if (this.Power != 0)
    {
      int num3 = num1;
      num2 = this.Power;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.repairInfo_ != null)
      num1 ^= this.RepairInfo.GetHashCode();
    int hashCode1 = num1 ^ this.guildItemList_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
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
    if (this.Type != GuildRepairType.RepairCommit)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.Power != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Power);
    }
    if (this.repairInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.RepairInfo);
    }
    this.guildItemList_.WriteTo(output, GuildRepairResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.GuildScale != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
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
    if (this.Type != GuildRepairType.RepairCommit)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Power != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Power);
    if (this.repairInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RepairInfo);
    int size = num + this.guildItemList_.CalculateSize(GuildRepairResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.GuildScale != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildScale);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildRepairResponse other)
  {
    if (other == null)
      return;
    if (other.Type != GuildRepairType.RepairCommit)
      this.Type = other.Type;
    if (other.Power != 0)
      this.Power = other.Power;
    if (other.repairInfo_ != null)
    {
      if (this.repairInfo_ == null)
        this.RepairInfo = new GuildRepairInfo();
      this.RepairInfo.MergeFrom(other.RepairInfo);
    }
    this.guildItemList_.Add((IEnumerable<GuildItem>) other.guildItemList_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.Type = (GuildRepairType) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.Power = input.ReadInt32();
          continue;
        case 26:
          if (this.repairInfo_ == null)
            this.RepairInfo = new GuildRepairInfo();
          input.ReadMessage((IMessage) this.RepairInfo);
          continue;
        case 34:
          this.guildItemList_.AddEntriesFrom(input, GuildRepairResponse._repeated_guildItemList_codec);
          continue;
        case 42:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 48 /*0x30*/:
          this.GuildScale = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
