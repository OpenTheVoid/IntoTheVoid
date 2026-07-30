// Decompiled with JetBrains decompiler
// Type: Protos.OperateGuildResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class OperateGuildResponse : 
  IMessage<OperateGuildResponse>,
  IMessage,
  IEquatable<OperateGuildResponse>,
  IDeepCloneable<OperateGuildResponse>
{
  private static readonly MessageParser<OperateGuildResponse> _parser = new MessageParser<OperateGuildResponse>((Func<OperateGuildResponse>) (() => new OperateGuildResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OpTypeFieldNumber = 1;
  private GuildOperateType opType_;
  public const int GuildInfoFieldNumber = 2;
  private GuildInfo guildInfo_;
  public const int TargetMemberFieldNumber = 3;
  private GuildMember targetMember_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<OperateGuildResponse> Parser => OperateGuildResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => OperateGuildResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public OperateGuildResponse()
  {
  }

  [DebuggerNonUserCode]
  public OperateGuildResponse(OperateGuildResponse other)
    : this()
  {
    this.opType_ = other.opType_;
    this.guildInfo_ = other.guildInfo_ != null ? other.guildInfo_.Clone() : (GuildInfo) null;
    this.targetMember_ = other.targetMember_ != null ? other.targetMember_.Clone() : (GuildMember) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public OperateGuildResponse Clone() => new OperateGuildResponse(this);

  [DebuggerNonUserCode]
  public GuildOperateType OpType
  {
    get => this.opType_;
    set => this.opType_ = value;
  }

  [DebuggerNonUserCode]
  public GuildInfo GuildInfo
  {
    get => this.guildInfo_;
    set => this.guildInfo_ = value;
  }

  [DebuggerNonUserCode]
  public GuildMember TargetMember
  {
    get => this.targetMember_;
    set => this.targetMember_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as OperateGuildResponse);

  [DebuggerNonUserCode]
  public bool Equals(OperateGuildResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OpType == other.OpType && object.Equals((object) this.GuildInfo, (object) other.GuildInfo) && object.Equals((object) this.TargetMember, (object) other.TargetMember) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OpType != GuildOperateType.InvalidOp)
      hashCode ^= this.OpType.GetHashCode();
    if (this.guildInfo_ != null)
      hashCode ^= this.GuildInfo.GetHashCode();
    if (this.targetMember_ != null)
      hashCode ^= this.TargetMember.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.OpType != GuildOperateType.InvalidOp)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.OpType);
    }
    if (this.guildInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.GuildInfo);
    }
    if (this.targetMember_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.TargetMember);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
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
    if (this.OpType != GuildOperateType.InvalidOp)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.OpType);
    if (this.guildInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.GuildInfo);
    if (this.targetMember_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.TargetMember);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(OperateGuildResponse other)
  {
    if (other == null)
      return;
    if (other.OpType != GuildOperateType.InvalidOp)
      this.OpType = other.OpType;
    if (other.guildInfo_ != null)
    {
      if (this.guildInfo_ == null)
        this.GuildInfo = new GuildInfo();
      this.GuildInfo.MergeFrom(other.GuildInfo);
    }
    if (other.targetMember_ != null)
    {
      if (this.targetMember_ == null)
        this.TargetMember = new GuildMember();
      this.TargetMember.MergeFrom(other.TargetMember);
    }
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
          this.OpType = (GuildOperateType) input.ReadEnum();
          continue;
        case 18:
          if (this.guildInfo_ == null)
            this.GuildInfo = new GuildInfo();
          input.ReadMessage((IMessage) this.GuildInfo);
          continue;
        case 26:
          if (this.targetMember_ == null)
            this.TargetMember = new GuildMember();
          input.ReadMessage((IMessage) this.TargetMember);
          continue;
        case 34:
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
