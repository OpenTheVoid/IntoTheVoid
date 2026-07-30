// Decompiled with JetBrains decompiler
// Type: Protos.ReputationRankUpResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReputationRankUpResponse : 
  IMessage<ReputationRankUpResponse>,
  IMessage,
  IEquatable<ReputationRankUpResponse>,
  IDeepCloneable<ReputationRankUpResponse>
{
  private static readonly MessageParser<ReputationRankUpResponse> _parser = new MessageParser<ReputationRankUpResponse>((Func<ReputationRankUpResponse>) (() => new ReputationRankUpResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ReputationTypeFieldNumber = 1;
  private int reputationType_;
  public const int ReputationLvFieldNumber = 2;
  private int reputationLv_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ReputationRankUpResponse> Parser => ReputationRankUpResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationRankUpResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationRankUpResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReputationRankUpResponse(ReputationRankUpResponse other)
    : this()
  {
    this.reputationType_ = other.reputationType_;
    this.reputationLv_ = other.reputationLv_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationRankUpResponse Clone() => new ReputationRankUpResponse(this);

  [DebuggerNonUserCode]
  public int ReputationType
  {
    get => this.reputationType_;
    set => this.reputationType_ = value;
  }

  [DebuggerNonUserCode]
  public int ReputationLv
  {
    get => this.reputationLv_;
    set => this.reputationLv_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationRankUpResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReputationRankUpResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReputationType == other.ReputationType && this.ReputationLv == other.ReputationLv && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ReputationType != 0)
    {
      int num2 = hashCode1;
      num1 = this.ReputationType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ReputationLv != 0)
    {
      int num3 = hashCode1;
      num1 = this.ReputationLv;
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
    if (this.ReputationType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ReputationType);
    }
    if (this.ReputationLv != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ReputationLv);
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
    if (this.ReputationType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReputationType);
    if (this.ReputationLv != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReputationLv);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationRankUpResponse other)
  {
    if (other == null)
      return;
    if (other.ReputationType != 0)
      this.ReputationType = other.ReputationType;
    if (other.ReputationLv != 0)
      this.ReputationLv = other.ReputationLv;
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
          this.ReputationType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ReputationLv = input.ReadInt32();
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
