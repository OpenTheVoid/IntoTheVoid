// Decompiled with JetBrains decompiler
// Type: Protos.LoadGuildInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LoadGuildInfoResponse : 
  IMessage<LoadGuildInfoResponse>,
  IMessage,
  IEquatable<LoadGuildInfoResponse>,
  IDeepCloneable<LoadGuildInfoResponse>
{
  private static readonly MessageParser<LoadGuildInfoResponse> _parser = new MessageParser<LoadGuildInfoResponse>((Func<LoadGuildInfoResponse>) (() => new LoadGuildInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private GuildInfo info_;
  public const int SelfMemberFieldNumber = 2;
  private GuildMember selfMember_;

  [DebuggerNonUserCode]
  public static MessageParser<LoadGuildInfoResponse> Parser => LoadGuildInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoadGuildInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoadGuildInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public LoadGuildInfoResponse(LoadGuildInfoResponse other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (GuildInfo) null;
    this.selfMember_ = other.selfMember_ != null ? other.selfMember_.Clone() : (GuildMember) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoadGuildInfoResponse Clone() => new LoadGuildInfoResponse(this);

  [DebuggerNonUserCode]
  public GuildInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public GuildMember SelfMember
  {
    get => this.selfMember_;
    set => this.selfMember_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoadGuildInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(LoadGuildInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this.SelfMember, (object) other.SelfMember) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.info_ != null)
      hashCode ^= this.Info.GetHashCode();
    if (this.selfMember_ != null)
      hashCode ^= this.SelfMember.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Info);
    }
    if (this.selfMember_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.SelfMember);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.info_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    if (this.selfMember_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SelfMember);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoadGuildInfoResponse other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new GuildInfo();
      this.Info.MergeFrom(other.Info);
    }
    if (other.selfMember_ != null)
    {
      if (this.selfMember_ == null)
        this.SelfMember = new GuildMember();
      this.SelfMember.MergeFrom(other.SelfMember);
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
        case 10:
          if (this.info_ == null)
            this.Info = new GuildInfo();
          input.ReadMessage((IMessage) this.Info);
          continue;
        case 18:
          if (this.selfMember_ == null)
            this.SelfMember = new GuildMember();
          input.ReadMessage((IMessage) this.SelfMember);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
