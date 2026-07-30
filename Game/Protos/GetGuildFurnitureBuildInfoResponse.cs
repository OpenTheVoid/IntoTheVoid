// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildFurnitureBuildInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildFurnitureBuildInfoResponse : 
  IMessage<GetGuildFurnitureBuildInfoResponse>,
  IMessage,
  IEquatable<GetGuildFurnitureBuildInfoResponse>,
  IDeepCloneable<GetGuildFurnitureBuildInfoResponse>
{
  private static readonly MessageParser<GetGuildFurnitureBuildInfoResponse> _parser = new MessageParser<GetGuildFurnitureBuildInfoResponse>((Func<GetGuildFurnitureBuildInfoResponse>) (() => new GetGuildFurnitureBuildInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private GuildFurnitureBuildInfo info_;

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildFurnitureBuildInfoResponse> Parser
  {
    get => GetGuildFurnitureBuildInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[61];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildFurnitureBuildInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoResponse(GetGuildFurnitureBuildInfoResponse other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (GuildFurnitureBuildInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoResponse Clone() => new GetGuildFurnitureBuildInfoResponse(this);

  [DebuggerNonUserCode]
  public GuildFurnitureBuildInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetGuildFurnitureBuildInfoResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetGuildFurnitureBuildInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.info_ != null)
      hashCode ^= this.Info.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildFurnitureBuildInfoResponse other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new GuildFurnitureBuildInfo();
      this.Info.MergeFrom(other.Info);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.info_ == null)
          this.Info = new GuildFurnitureBuildInfo();
        input.ReadMessage((IMessage) this.Info);
      }
    }
  }
}
