// Decompiled with JetBrains decompiler
// Type: Protos.PlayerCheckResponse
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

public sealed class PlayerCheckResponse : 
  IMessage<PlayerCheckResponse>,
  IMessage,
  IEquatable<PlayerCheckResponse>,
  IDeepCloneable<PlayerCheckResponse>
{
  private static readonly MessageParser<PlayerCheckResponse> _parser = new MessageParser<PlayerCheckResponse>((Func<PlayerCheckResponse>) (() => new PlayerCheckResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CheckDayAmountFieldNumber = 1;
  private int checkDayAmount_;
  public const int LastCheckStampFieldNumber = 2;
  private long lastCheckStamp_;
  public const int GainItemMapFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_gainItemMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> gainItemMap_ = new MapField<int, int>();
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int OptionalBoxPoolIDFieldNumber = 5;
  private int optionalBoxPoolID_;
  public const int TodayFirstCheckFieldNumber = 6;
  private bool todayFirstCheck_;

  [DebuggerNonUserCode]
  public static MessageParser<PlayerCheckResponse> Parser => PlayerCheckResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[122];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerCheckResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerCheckResponse()
  {
  }

  [DebuggerNonUserCode]
  public PlayerCheckResponse(PlayerCheckResponse other)
    : this()
  {
    this.checkDayAmount_ = other.checkDayAmount_;
    this.lastCheckStamp_ = other.lastCheckStamp_;
    this.gainItemMap_ = other.gainItemMap_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.optionalBoxPoolID_ = other.optionalBoxPoolID_;
    this.todayFirstCheck_ = other.todayFirstCheck_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerCheckResponse Clone() => new PlayerCheckResponse(this);

  [DebuggerNonUserCode]
  public int CheckDayAmount
  {
    get => this.checkDayAmount_;
    set => this.checkDayAmount_ = value;
  }

  [DebuggerNonUserCode]
  public long LastCheckStamp
  {
    get => this.lastCheckStamp_;
    set => this.lastCheckStamp_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> GainItemMap => this.gainItemMap_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int OptionalBoxPoolID
  {
    get => this.optionalBoxPoolID_;
    set => this.optionalBoxPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public bool TodayFirstCheck
  {
    get => this.todayFirstCheck_;
    set => this.todayFirstCheck_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerCheckResponse);

  [DebuggerNonUserCode]
  public bool Equals(PlayerCheckResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CheckDayAmount == other.CheckDayAmount && this.LastCheckStamp == other.LastCheckStamp && this.GainItemMap.Equals(other.GainItemMap) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.OptionalBoxPoolID == other.OptionalBoxPoolID && this.TodayFirstCheck == other.TodayFirstCheck && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CheckDayAmount != 0)
    {
      int num3 = num1;
      num2 = this.CheckDayAmount;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.LastCheckStamp != 0L)
      num1 ^= this.LastCheckStamp.GetHashCode();
    int hashCode1 = num1 ^ this.GainItemMap.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.OptionalBoxPoolID != 0)
    {
      int num4 = hashCode1;
      num2 = this.OptionalBoxPoolID;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.TodayFirstCheck)
      hashCode1 ^= this.TodayFirstCheck.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CheckDayAmount != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CheckDayAmount);
    }
    if (this.LastCheckStamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.LastCheckStamp);
    }
    this.gainItemMap_.WriteTo(output, PlayerCheckResponse._map_gainItemMap_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.OptionalBoxPoolID != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.OptionalBoxPoolID);
    }
    if (this.TodayFirstCheck)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.TodayFirstCheck);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CheckDayAmount != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CheckDayAmount);
    if (this.LastCheckStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.LastCheckStamp);
    int size = num + this.gainItemMap_.CalculateSize(PlayerCheckResponse._map_gainItemMap_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.OptionalBoxPoolID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OptionalBoxPoolID);
    if (this.TodayFirstCheck)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerCheckResponse other)
  {
    if (other == null)
      return;
    if (other.CheckDayAmount != 0)
      this.CheckDayAmount = other.CheckDayAmount;
    if (other.LastCheckStamp != 0L)
      this.LastCheckStamp = other.LastCheckStamp;
    this.gainItemMap_.Add((IDictionary<int, int>) other.gainItemMap_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.OptionalBoxPoolID != 0)
      this.OptionalBoxPoolID = other.OptionalBoxPoolID;
    if (other.TodayFirstCheck)
      this.TodayFirstCheck = other.TodayFirstCheck;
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
          this.CheckDayAmount = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.LastCheckStamp = input.ReadInt64();
          continue;
        case 26:
          this.gainItemMap_.AddEntriesFrom(input, PlayerCheckResponse._map_gainItemMap_codec);
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 40:
          this.OptionalBoxPoolID = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.TodayFirstCheck = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
