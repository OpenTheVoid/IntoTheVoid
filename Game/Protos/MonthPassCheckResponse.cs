// Decompiled with JetBrains decompiler
// Type: Protos.MonthPassCheckResponse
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

public sealed class MonthPassCheckResponse : 
  IMessage<MonthPassCheckResponse>,
  IMessage,
  IEquatable<MonthPassCheckResponse>,
  IDeepCloneable<MonthPassCheckResponse>
{
  private static readonly MessageParser<MonthPassCheckResponse> _parser = new MessageParser<MonthPassCheckResponse>((Func<MonthPassCheckResponse>) (() => new MonthPassCheckResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MonthPassInfosFieldNumber = 1;
  private static readonly FieldCodec<MonthPassInfo> _repeated_monthPassInfos_codec = FieldCodec.ForMessage<MonthPassInfo>(10U, MonthPassInfo.Parser);
  private readonly RepeatedField<MonthPassInfo> monthPassInfos_ = new RepeatedField<MonthPassInfo>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int TodayFirstCheckFieldNumber = 3;
  private bool todayFirstCheck_;

  [DebuggerNonUserCode]
  public static MessageParser<MonthPassCheckResponse> Parser => MonthPassCheckResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MonthPassCheckResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MonthPassCheckResponse()
  {
  }

  [DebuggerNonUserCode]
  public MonthPassCheckResponse(MonthPassCheckResponse other)
    : this()
  {
    this.monthPassInfos_ = other.monthPassInfos_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.todayFirstCheck_ = other.todayFirstCheck_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MonthPassCheckResponse Clone() => new MonthPassCheckResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MonthPassInfo> MonthPassInfos => this.monthPassInfos_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public bool TodayFirstCheck
  {
    get => this.todayFirstCheck_;
    set => this.todayFirstCheck_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MonthPassCheckResponse);

  [DebuggerNonUserCode]
  public bool Equals(MonthPassCheckResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.monthPassInfos_.Equals(other.monthPassInfos_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.TodayFirstCheck == other.TodayFirstCheck && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.monthPassInfos_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.TodayFirstCheck)
      hashCode ^= this.TodayFirstCheck.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.monthPassInfos_.WriteTo(output, MonthPassCheckResponse._repeated_monthPassInfos_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.TodayFirstCheck)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.TodayFirstCheck);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.monthPassInfos_.CalculateSize(MonthPassCheckResponse._repeated_monthPassInfos_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.TodayFirstCheck)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MonthPassCheckResponse other)
  {
    if (other == null)
      return;
    this.monthPassInfos_.Add((IEnumerable<MonthPassInfo>) other.monthPassInfos_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
        case 10:
          this.monthPassInfos_.AddEntriesFrom(input, MonthPassCheckResponse._repeated_monthPassInfos_codec);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 24:
          this.TodayFirstCheck = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
