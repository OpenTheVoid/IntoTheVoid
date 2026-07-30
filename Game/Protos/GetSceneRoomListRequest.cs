// Decompiled with JetBrains decompiler
// Type: Protos.GetSceneRoomListRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetSceneRoomListRequest : 
  IMessage<GetSceneRoomListRequest>,
  IMessage,
  IEquatable<GetSceneRoomListRequest>,
  IDeepCloneable<GetSceneRoomListRequest>
{
  private static readonly MessageParser<GetSceneRoomListRequest> _parser = new MessageParser<GetSceneRoomListRequest>((Func<GetSceneRoomListRequest>) (() => new GetSceneRoomListRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private SceneRoomType type_;
  public const int IdFieldNumber = 2;
  private string id_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetSceneRoomListRequest> Parser => GetSceneRoomListRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[109];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetSceneRoomListRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListRequest(GetSceneRoomListRequest other)
    : this()
  {
    this.type_ = other.type_;
    this.id_ = other.id_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListRequest Clone() => new GetSceneRoomListRequest(this);

  [DebuggerNonUserCode]
  public SceneRoomType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string Id
  {
    get => this.id_;
    set => this.id_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetSceneRoomListRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetSceneRoomListRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && !(this.Id != other.Id) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != SceneRoomType.SceneRoomGuild)
      hashCode ^= this.Type.GetHashCode();
    if (this.Id.Length != 0)
      hashCode ^= this.Id.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != SceneRoomType.SceneRoomGuild)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.Id.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Id);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != SceneRoomType.SceneRoomGuild)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Id.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Id);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetSceneRoomListRequest other)
  {
    if (other == null)
      return;
    if (other.Type != SceneRoomType.SceneRoomGuild)
      this.Type = other.Type;
    if (other.Id.Length != 0)
      this.Id = other.Id;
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
          this.Type = (SceneRoomType) input.ReadEnum();
          continue;
        case 18:
          this.Id = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
