// Decompiled with JetBrains decompiler
// Type: Protos.ServerTagListResponse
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

public sealed class ServerTagListResponse : 
  IMessage<ServerTagListResponse>,
  IMessage,
  IEquatable<ServerTagListResponse>,
  IDeepCloneable<ServerTagListResponse>
{
  private static readonly MessageParser<ServerTagListResponse> _parser = new MessageParser<ServerTagListResponse>((Func<ServerTagListResponse>) (() => new ServerTagListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ServerTagsFieldNumber = 1;
  private static readonly MapField<string, int>.Codec _map_serverTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<string, int> serverTags_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<ServerTagListResponse> Parser => ServerTagListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ServerTagListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ServerTagListResponse()
  {
  }

  [DebuggerNonUserCode]
  public ServerTagListResponse(ServerTagListResponse other)
    : this()
  {
    this.serverTags_ = other.serverTags_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ServerTagListResponse Clone() => new ServerTagListResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, int> ServerTags => this.serverTags_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ServerTagListResponse);

  [DebuggerNonUserCode]
  public bool Equals(ServerTagListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ServerTags.Equals(other.ServerTags) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.ServerTags.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.serverTags_.WriteTo(output, ServerTagListResponse._map_serverTags_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.serverTags_.CalculateSize(ServerTagListResponse._map_serverTags_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ServerTagListResponse other)
  {
    if (other == null)
      return;
    this.serverTags_.Add((IDictionary<string, int>) other.serverTags_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.serverTags_.AddEntriesFrom(input, ServerTagListResponse._map_serverTags_codec);
    }
  }
}
