// Decompiled with JetBrains decompiler
// Type: EasyGameStudio.Jeremy.Mesh_explosion
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EasyGameStudio.Jeremy;

public class Mesh_explosion : MonoBehaviour
{
  [Header("The number of fragments indicates how many fragments are generated, 1 means all fragments, 2 means one-half generation, 3 means one-third, and so on 碎片的数目，表示生成多少碎片，1表示全部的碎片, 2表示生成二分之一，3表示三分之一，依次类推")]
  public int piece_multiple;
  [Header("The size of the fragment, 1 represents the original size, 2 represents 2 times the size, and 3 represents 3 times the size 碎片的大小，1代表原始大小，2代表2倍大小，3代表3倍大小")]
  public int piece_size_scale;
  [Header("Whether the fragments need to be destroyed 是否需要碎片被销毁")]
  public bool is_need_piece_destory;
  [Header("Debris destruction time 碎片销毁的时间")]
  public float[] piece_destory_time = new float[2];
  [Header("Let the fragments rotate or crack apart by force 让碎片旋转还是受力裂开")]
  public bool use_rotation_or_Force;
  [Header("Direction of rotation 旋转的方向")]
  public Vector3 rotate_direction;
  [Header("Speed of rotation 旋转的速度")]
  public float rotate_speed;
  [Header("Use explosive force or directional force, true is explosive force, false is directional force 使用爆炸力还是方向力,ture为爆炸力，false为方向力")]
  public bool use_explosion_Force_or_direction;
  [Header("The magnitude and radius of the explosive force 爆炸力的大小和半径")]
  public float explosion_force_strengh;
  public float explosion_force_radius;
  [Header("Directional force vector 方向力向量")]
  public Vector3 v3_direction_force;
  [Header("Audio Source  Audio Clip")]
  public AudioSource audio_source;
  public AudioClip audio_clip_explosion;
  private List<GameObject> list_piece = new List<GameObject>();

  public IEnumerator split_mesh(bool destroy)
  {
    Mesh_explosion meshExplosion = this;
    if ((Object) meshExplosion.GetComponent<MeshFilter>() == (Object) null || (Object) meshExplosion.GetComponent<SkinnedMeshRenderer>() == (Object) null)
      yield return (object) null;
    if ((bool) (Object) meshExplosion.GetComponent<Collider>())
      meshExplosion.GetComponent<Collider>().enabled = false;
    Mesh mesh1 = new Mesh();
    if ((bool) (Object) meshExplosion.GetComponent<MeshFilter>())
      mesh1 = meshExplosion.GetComponent<MeshFilter>().mesh;
    else if ((bool) (Object) meshExplosion.GetComponent<SkinnedMeshRenderer>())
      mesh1 = meshExplosion.GetComponent<SkinnedMeshRenderer>().sharedMesh;
    Material[] materialArray = new Material[0];
    if ((bool) (Object) meshExplosion.GetComponent<MeshRenderer>())
      materialArray = meshExplosion.GetComponent<MeshRenderer>().materials;
    else if ((bool) (Object) meshExplosion.GetComponent<SkinnedMeshRenderer>())
      materialArray = meshExplosion.GetComponent<SkinnedMeshRenderer>().materials;
    Vector3[] vertices = mesh1.vertices;
    Vector3[] normals = mesh1.normals;
    Vector2[] uv = mesh1.uv;
    for (int submesh = 0; submesh < mesh1.subMeshCount; ++submesh)
    {
      int[] triangles = mesh1.GetTriangles(submesh);
      for (int index1 = 0; index1 < triangles.Length; index1 += 3 * meshExplosion.piece_multiple)
      {
        Vector3[] vector3Array1 = new Vector3[3];
        Vector3[] vector3Array2 = new Vector3[3];
        Vector2[] vector2Array = new Vector2[3];
        for (int index2 = 0; index2 < 3; ++index2)
        {
          int index3 = triangles[index1 + index2];
          vector3Array1[index2] = vertices[index3];
          vector3Array2[index2] = normals[index3];
          if (uv.Length >= index3 + 1)
            vector2Array[index2] = uv[index3];
        }
        Mesh mesh2 = new Mesh();
        mesh2.vertices = vector3Array1;
        mesh2.normals = vector3Array2;
        mesh2.uv = vector2Array;
        mesh2.triangles = new int[6]{ 0, 1, 2, 2, 1, 0 };
        GameObject gameObject = new GameObject("piece" + (index1 / 3).ToString());
        gameObject.transform.rotation = meshExplosion.transform.rotation;
        gameObject.AddComponent<MeshRenderer>().material = materialArray[submesh];
        gameObject.AddComponent<MeshFilter>().mesh = mesh2;
        gameObject.transform.localScale = meshExplosion.transform.localScale * (float) meshExplosion.piece_size_scale;
        gameObject.transform.position = meshExplosion.transform.position;
        Vector3 vector3 = (gameObject.GetComponent<MeshRenderer>().bounds.center - meshExplosion.transform.position) / (float) meshExplosion.piece_size_scale * (float) (meshExplosion.piece_size_scale - 1);
        gameObject.transform.position = meshExplosion.transform.position - vector3;
        if (meshExplosion.use_rotation_or_Force)
        {
          Vector3 center = gameObject.GetComponent<MeshRenderer>().bounds.center;
          gameObject.AddComponent<Rotate_self>().set_direction_and_speed(meshExplosion.rotate_direction, meshExplosion.rotate_speed);
        }
        else
        {
          gameObject.AddComponent<BoxCollider>();
          if (meshExplosion.use_explosion_Force_or_direction)
            gameObject.AddComponent<Rigidbody>().AddExplosionForce(meshExplosion.explosion_force_strengh, meshExplosion.transform.position, meshExplosion.explosion_force_radius);
          else
            gameObject.AddComponent<Rigidbody>().AddForce(meshExplosion.v3_direction_force, ForceMode.Force);
          if ((Object) meshExplosion.audio_source != (Object) null && (Object) meshExplosion.audio_clip_explosion != (Object) null)
            meshExplosion.audio_source.PlayOneShot(meshExplosion.audio_clip_explosion);
        }
        if (meshExplosion.is_need_piece_destory)
          Object.Destroy((Object) gameObject, Random.Range(meshExplosion.piece_destory_time[0], meshExplosion.piece_destory_time[1]));
        meshExplosion.list_piece.Add(gameObject);
      }
    }
    meshExplosion.GetComponent<Renderer>().enabled = false;
    yield return (object) new WaitForSeconds(1f);
    if (destroy)
      Object.Destroy((Object) meshExplosion.gameObject);
  }

  public void destory_all_pieces()
  {
    for (int index = 0; index < this.list_piece.Count; ++index)
      Object.Destroy((Object) this.list_piece[index]);
  }
}
