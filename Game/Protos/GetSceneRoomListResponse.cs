// Decompiled with JetBrains decompiler
// Type: Protos.GetSceneRoomListResponse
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

public sealed class GetSceneRoomListResponse : 
  IMessage<GetSceneRoomListResponse>,
  IMessage,
  IEquatable<GetSceneRoomListResponse>,
  IDeepCloneable<GetSceneRoomListResponse>
{
  private static readonly MessageParser<GetSceneRoomListResponse> _parser = new MessageParser<GetSceneRoomListResponse>((Func<GetSceneRoomListResponse>) (() => new GetSceneRoomListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private SceneRoomType type_;
  public const int SceneRoomListFieldNumber = 2;
  private static readonly FieldCodec<SceneRoomInfo> _repeated_sceneRoomList_codec = FieldCodec.ForMessage<SceneRoomInfo>(18U, SceneRoomInfo.Parser);
  private readonly RepeatedField<SceneRoomInfo> sceneRoomList_ = new RepeatedField<SceneRoomInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetSceneRoomListResponse> Parser => GetSceneRoomListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[110];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetSceneRoomListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListResponse(GetSceneRoomListResponse other)
    : this()
  {
    this.type_ = other.type_;
    this.sceneRoomList_ = other.sceneRoomList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetSceneRoomListResponse Clone() => new GetSceneRoomListResponse(this);

  [DebuggerNonUserCode]
  public SceneRoomType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SceneRoomInfo> SceneRoomList => this.sceneRoomList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetSceneRoomListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetSceneRoomListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.sceneRoomList_.Equals(other.sceneRoomList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Type != SceneRoomType.SceneRoomGuild)
      num ^= this.Type.GetHashCode();
    int hashCode = num ^ this.sceneRoomList_.GetHashCode();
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
    this.sceneRoomList_.WriteTo(output, GetSceneRoomListResponse._repeated_sceneRoomList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Type != SceneRoomType.SceneRoomGuild)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    int size = num + this.sceneRoomList_.CalculateSize(GetSceneRoomListResponse._repeated_sceneRoomList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetSceneRoomListResponse other)
  {
    if (other == null)
      return;
    if (other.Type != SceneRoomType.SceneRoomGuild)
      this.Type = other.Type;
    this.sceneRoomList_.Add((IEnumerable<SceneRoomInfo>) other.sceneRoomList_);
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
          this.sceneRoomList_.AddEntriesFrom(input, GetSceneRoomListResponse._repeated_sceneRoomList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
