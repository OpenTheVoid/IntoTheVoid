// Decompiled with JetBrains decompiler
// Type: Protos.AppleReceiptVerifyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AppleReceiptVerifyResponse : 
  IMessage<AppleReceiptVerifyResponse>,
  IMessage,
  IEquatable<AppleReceiptVerifyResponse>,
  IDeepCloneable<AppleReceiptVerifyResponse>
{
  private static readonly MessageParser<AppleReceiptVerifyResponse> _parser = new MessageParser<AppleReceiptVerifyResponse>((Func<AppleReceiptVerifyResponse>) (() => new AppleReceiptVerifyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OutOrderNoFieldNumber = 1;
  private string outOrderNo_ = "";
  public const int ShopItemIDFieldNumber = 2;
  private int shopItemID_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int RepeatedFieldNumber = 4;
  private bool repeated_;

  [DebuggerNonUserCode]
  public static MessageParser<AppleReceiptVerifyResponse> Parser
  {
    get => AppleReceiptVerifyResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AppleReceiptVerifyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyResponse()
  {
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyResponse(AppleReceiptVerifyResponse other)
    : this()
  {
    this.outOrderNo_ = other.outOrderNo_;
    this.shopItemID_ = other.shopItemID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.repeated_ = other.repeated_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyResponse Clone() => new AppleReceiptVerifyResponse(this);

  [DebuggerNonUserCode]
  public string OutOrderNo
  {
    get => this.outOrderNo_;
    set => this.outOrderNo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int ShopItemID
  {
    get => this.shopItemID_;
    set => this.shopItemID_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public bool Repeated
  {
    get => this.repeated_;
    set => this.repeated_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AppleReceiptVerifyResponse);

  [DebuggerNonUserCode]
  public bool Equals(AppleReceiptVerifyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.OutOrderNo != other.OutOrderNo) && this.ShopItemID == other.ShopItemID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.Repeated == other.Repeated && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OutOrderNo.Length != 0)
      hashCode ^= this.OutOrderNo.GetHashCode();
    if (this.ShopItemID != 0)
      hashCode ^= this.ShopItemID.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.Repeated)
      hashCode ^= this.Repeated.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.OutOrderNo.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.OutOrderNo);
    }
    if (this.ShopItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ShopItemID);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.Repeated)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.Repeated);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OutOrderNo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OutOrderNo);
    if (this.ShopItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopItemID);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.Repeated)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AppleReceiptVerifyResponse other)
  {
    if (other == null)
      return;
    if (other.OutOrderNo.Length != 0)
      this.OutOrderNo = other.OutOrderNo;
    if (other.ShopItemID != 0)
      this.ShopItemID = other.ShopItemID;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.Repeated)
      this.Repeated = other.Repeated;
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
          this.OutOrderNo = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.ShopItemID = input.ReadInt32();
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 32 /*0x20*/:
          this.Repeated = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
