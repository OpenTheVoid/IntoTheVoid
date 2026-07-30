// Decompiled with JetBrains decompiler
// Type: Protos.GetPhoneNumberBindRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetPhoneNumberBindRewardResponse : 
  IMessage<GetPhoneNumberBindRewardResponse>,
  IMessage,
  IEquatable<GetPhoneNumberBindRewardResponse>,
  IDeepCloneable<GetPhoneNumberBindRewardResponse>
{
  private static readonly MessageParser<GetPhoneNumberBindRewardResponse> _parser = new MessageParser<GetPhoneNumberBindRewardResponse>((Func<GetPhoneNumberBindRewardResponse>) (() => new GetPhoneNumberBindRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GetFirstRewardTimeFieldNumber = 1;
  private long getFirstRewardTime_;
  public const int GetMonthlyRewardTimeFieldNumber = 2;
  private long getMonthlyRewardTime_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<GetPhoneNumberBindRewardResponse> Parser
  {
    get => GetPhoneNumberBindRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[98];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetPhoneNumberBindRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardResponse(GetPhoneNumberBindRewardResponse other)
    : this()
  {
    this.getFirstRewardTime_ = other.getFirstRewardTime_;
    this.getMonthlyRewardTime_ = other.getMonthlyRewardTime_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardResponse Clone() => new GetPhoneNumberBindRewardResponse(this);

  [DebuggerNonUserCode]
  public long GetFirstRewardTime
  {
    get => this.getFirstRewardTime_;
    set => this.getFirstRewardTime_ = value;
  }

  [DebuggerNonUserCode]
  public long GetMonthlyRewardTime
  {
    get => this.getMonthlyRewardTime_;
    set => this.getMonthlyRewardTime_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetPhoneNumberBindRewardResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetPhoneNumberBindRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.GetFirstRewardTime == other.GetFirstRewardTime && this.GetMonthlyRewardTime == other.GetMonthlyRewardTime && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.GetFirstRewardTime != 0L)
    {
      int num2 = hashCode1;
      num1 = this.GetFirstRewardTime;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.GetMonthlyRewardTime != 0L)
    {
      int num3 = hashCode1;
      num1 = this.GetMonthlyRewardTime;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.GetFirstRewardTime != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.GetFirstRewardTime);
    }
    if (this.GetMonthlyRewardTime != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.GetMonthlyRewardTime);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.GetFirstRewardTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.GetFirstRewardTime);
    if (this.GetMonthlyRewardTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.GetMonthlyRewardTime);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetPhoneNumberBindRewardResponse other)
  {
    if (other == null)
      return;
    if (other.GetFirstRewardTime != 0L)
      this.GetFirstRewardTime = other.GetFirstRewardTime;
    if (other.GetMonthlyRewardTime != 0L)
      this.GetMonthlyRewardTime = other.GetMonthlyRewardTime;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.GetFirstRewardTime = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.GetMonthlyRewardTime = input.ReadInt64();
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
