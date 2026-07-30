// Decompiled with JetBrains decompiler
// Type: Protos.BackInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BackInfoResponse : 
  IMessage<BackInfoResponse>,
  IMessage,
  IEquatable<BackInfoResponse>,
  IDeepCloneable<BackInfoResponse>
{
  private static readonly MessageParser<BackInfoResponse> _parser = new MessageParser<BackInfoResponse>((Func<BackInfoResponse>) (() => new BackInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BackIDFieldNumber = 1;
  private int backID_;
  public const int BackSignInfoFieldNumber = 2;
  private BackSignInfo backSignInfo_;
  public const int BackMissionInfoFieldNumber = 3;
  private BackMissionInfo backMissionInfo_;
  public const int ShopOpenFlagFieldNumber = 4;
  private int shopOpenFlag_;
  public const int BackRechargeInfoFieldNumber = 5;
  private BackRechargeInfo backRechargeInfo_;
  public const int BackLengthFieldNumber = 6;
  private long backLength_;

  [DebuggerNonUserCode]
  public static MessageParser<BackInfoResponse> Parser => BackInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public BackInfoResponse(BackInfoResponse other)
    : this()
  {
    this.backID_ = other.backID_;
    this.backSignInfo_ = other.backSignInfo_ != null ? other.backSignInfo_.Clone() : (BackSignInfo) null;
    this.backMissionInfo_ = other.backMissionInfo_ != null ? other.backMissionInfo_.Clone() : (BackMissionInfo) null;
    this.shopOpenFlag_ = other.shopOpenFlag_;
    this.backRechargeInfo_ = other.backRechargeInfo_ != null ? other.backRechargeInfo_.Clone() : (BackRechargeInfo) null;
    this.backLength_ = other.backLength_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackInfoResponse Clone() => new BackInfoResponse(this);

  [DebuggerNonUserCode]
  public int BackID
  {
    get => this.backID_;
    set => this.backID_ = value;
  }

  [DebuggerNonUserCode]
  public BackSignInfo BackSignInfo
  {
    get => this.backSignInfo_;
    set => this.backSignInfo_ = value;
  }

  [DebuggerNonUserCode]
  public BackMissionInfo BackMissionInfo
  {
    get => this.backMissionInfo_;
    set => this.backMissionInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int ShopOpenFlag
  {
    get => this.shopOpenFlag_;
    set => this.shopOpenFlag_ = value;
  }

  [DebuggerNonUserCode]
  public BackRechargeInfo BackRechargeInfo
  {
    get => this.backRechargeInfo_;
    set => this.backRechargeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public long BackLength
  {
    get => this.backLength_;
    set => this.backLength_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(BackInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.BackID == other.BackID && object.Equals((object) this.BackSignInfo, (object) other.BackSignInfo) && object.Equals((object) this.BackMissionInfo, (object) other.BackMissionInfo) && this.ShopOpenFlag == other.ShopOpenFlag && object.Equals((object) this.BackRechargeInfo, (object) other.BackRechargeInfo) && this.BackLength == other.BackLength && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.BackID != 0)
    {
      int num2 = hashCode1;
      num1 = this.BackID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.backSignInfo_ != null)
      hashCode1 ^= this.BackSignInfo.GetHashCode();
    if (this.backMissionInfo_ != null)
      hashCode1 ^= this.BackMissionInfo.GetHashCode();
    if (this.ShopOpenFlag != 0)
    {
      int num3 = hashCode1;
      num1 = this.ShopOpenFlag;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.backRechargeInfo_ != null)
      hashCode1 ^= this.BackRechargeInfo.GetHashCode();
    if (this.BackLength != 0L)
      hashCode1 ^= this.BackLength.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.BackID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.BackID);
    }
    if (this.backSignInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.BackSignInfo);
    }
    if (this.backMissionInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.BackMissionInfo);
    }
    if (this.ShopOpenFlag != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ShopOpenFlag);
    }
    if (this.backRechargeInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.BackRechargeInfo);
    }
    if (this.BackLength != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.BackLength);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.BackID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BackID);
    if (this.backSignInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BackSignInfo);
    if (this.backMissionInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BackMissionInfo);
    if (this.ShopOpenFlag != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopOpenFlag);
    if (this.backRechargeInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BackRechargeInfo);
    if (this.BackLength != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.BackLength);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackInfoResponse other)
  {
    if (other == null)
      return;
    if (other.BackID != 0)
      this.BackID = other.BackID;
    if (other.backSignInfo_ != null)
    {
      if (this.backSignInfo_ == null)
        this.BackSignInfo = new BackSignInfo();
      this.BackSignInfo.MergeFrom(other.BackSignInfo);
    }
    if (other.backMissionInfo_ != null)
    {
      if (this.backMissionInfo_ == null)
        this.BackMissionInfo = new BackMissionInfo();
      this.BackMissionInfo.MergeFrom(other.BackMissionInfo);
    }
    if (other.ShopOpenFlag != 0)
      this.ShopOpenFlag = other.ShopOpenFlag;
    if (other.backRechargeInfo_ != null)
    {
      if (this.backRechargeInfo_ == null)
        this.BackRechargeInfo = new BackRechargeInfo();
      this.BackRechargeInfo.MergeFrom(other.BackRechargeInfo);
    }
    if (other.BackLength != 0L)
      this.BackLength = other.BackLength;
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
          this.BackID = input.ReadInt32();
          continue;
        case 18:
          if (this.backSignInfo_ == null)
            this.BackSignInfo = new BackSignInfo();
          input.ReadMessage((IMessage) this.BackSignInfo);
          continue;
        case 26:
          if (this.backMissionInfo_ == null)
            this.BackMissionInfo = new BackMissionInfo();
          input.ReadMessage((IMessage) this.BackMissionInfo);
          continue;
        case 32 /*0x20*/:
          this.ShopOpenFlag = input.ReadInt32();
          continue;
        case 42:
          if (this.backRechargeInfo_ == null)
            this.BackRechargeInfo = new BackRechargeInfo();
          input.ReadMessage((IMessage) this.BackRechargeInfo);
          continue;
        case 48 /*0x30*/:
          this.BackLength = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
