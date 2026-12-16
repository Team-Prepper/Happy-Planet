using System;
using System.Collections.Generic;
namespace UnityEngine {
 public class SerializeField:Attribute {}
 public class CreateAssetMenuAttribute:Attribute { public string fileName,menuName; public int order; }
 public class Object { public static void Destroy(object o) {} public static GameObject Instantiate(GameObject o)=>new(); public static GameObject Instantiate(GameObject o,Transform t)=>new(); }
 public class MonoBehaviour:Object { public GameObject gameObject=new(); public Transform transform=>gameObject.transform; }
 public class ScriptableObject:Object {} public class Sprite {}
 public class GameObject:Object { public Transform transform=new(); public bool activeSelf=true; public void SetActive(bool b)=>activeSelf=b; }
 public class Transform { public Vector3 position,up,localPosition; public int childCount=>0; public GameObject gameObject=>new(); public Transform GetChild(int i)=>new(); }
 public struct Vector3 { public float x,y,z; public Vector3(float a,float b,float c){x=a;y=b;z=c;} public static Vector3 zero=>new(); }
 public static class Mathf { public static float Max(float a,float b)=>Math.Max(a,b); public static int Max(int a,int b)=>Math.Max(a,b); public static float Floor(float a)=>(float)Math.Floor(a); public static int FloorToInt(float a)=>(int)Math.Floor(a); public static float Round(float a)=>(float)Math.Round(a); public static float Abs(float a)=>Math.Abs(a); }
}
namespace UnityEngine.Events { public class UnityEvent { public void Invoke(){} } }
public class EarnEffectBase { public void EarnEffectOn(int m,int e){} }
public class UnitEventEffectBase { public void EffectPlay(){} }
public class PlanetData { public UnityEngine.GameObject GetPrefab()=>new(); }
public class PlanetDataManager { public static PlanetDataManager Instance=new(); public PlanetData GetPlanetData(string s)=>new(); }
public class UnitDataManager { public static UnitDataManager Instance=new(); public UnitData Data; public UnitData GetUnitData(string s)=>Data; }
public class FieldManager { public static FieldManager Instance=new(); public void AddFieldSet(string s,IField f){} }
public class GameManager { public static GameManager Instance=new(); public IField Field; public void RemoveRoutineMethod(int i){} public int AddRoutineMethod(Action a,float f)=>0; }
namespace EasyH.Unity { public class ResourceManager { public static ResourceManager Instance=new(); public ResourceManager ResourceConnector=>this; public T ImportComponent<T>(string s) where T:new() { var t=new T(); if(t is Unit u) Check.Setup(u); return t; } } }
public class MemoryDB<K,T>:EasyH.Tool.DBKit.IDatabaseConnector<K,T> where T:EasyH.Tool.DBKit.IDictionaryable<T> {
 public Dictionary<K,T> Rows=new(); public List<string> Writes=new();
 public void Connect(string[] a){} public void Connect(string a,string b){} public bool IsDatabaseExist()=>true; public void AddRecord(T r){}
 public void GetAllRecord(Action<IDictionary<K,T>> a,Action<string>b)=>a(Rows); public void GetRecordAt(K k,Action<T>a,Action<string>b){if(Rows.TryGetValue(k,out var r))a(r);else b("missing");}
 public void UpdateRecordAt(K k,T r){Writes.Add($"{k}:{(r is null?"null":"record")}");if(r is null)Rows.Remove(k);else Rows[k]=r;}
 public void UpdateRecord(EasyH.Tool.DBKit.IDatabaseConnector<K,T>.UpdateLog[] a){foreach(var x in a)UpdateRecordAt(x.Idx,x.Record);}
 public void DeleteRecordAt(K k)=>Rows.Remove(k);
}
