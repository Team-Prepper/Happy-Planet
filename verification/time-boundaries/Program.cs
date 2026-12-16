using System;
using System.Reflection;
using UnityEngine;
public class Check {
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 public static void Set(object o,string n,object v)=>o.GetType().GetField(n,flags).SetValue(o,v);
 static object Get(object o,string n)=>o.GetType().GetField(n,flags).GetValue(o);
 public static void Setup(Unit u){Set(u,"_liveZone",new GameObject());Set(u,"_deathZone",new GameObject());Set(u,"_earnEffect",Array.Empty<EarnEffectBase>());Set(u,"_levelUpEvent",new UnityEngine.Events.UnityEvent());}
 static PlaygroundField f; static UnitData d; static MemoryDB<int,Log> db;
 static void Reset(){ f=new(); GameManager.Instance.Field=f; db=new(); f.SetDB("test","earth",new MemoryDB<string,FieldDataRecord>(),db); f.FieldData.Money=1000; d=new();Set(d,"_unitNameCode","fixture");Set(d,"_lifeSpan",3f);Set(d,"_earnTime",1f);Set(d,"_levelData",new[]{new UnitData.LevelData{EarnMoney=10,EarnEnergy=1},new UnitData.LevelData{EarnMoney=20,EarnEnergy=2}});Set(d,"_deathData",new UnitData.LevelData());UnitDataManager.Instance.Data=d; Move(0); }
 static Unit Create(){var u=new Unit();Setup(u);u.SetInfor(d,f.FieldData.SpendTime,0,0,true);f.LogAddUnit(u,100);return u;}
 static void Tick(){var list=(System.Collections.Generic.IList<IUnit>)Get(Get(f,"_unitList"),"_units");foreach(var u in list)if(u is Unit x)typeof(Unit).GetMethod("LateUpdate",flags).Invoke(x,null);}
 static void Move(float t){f.AddTime(t-f.FieldData.SpendTime);Tick();}
 static void Print(string label){var list=(System.Collections.Generic.IList<IUnit>)Get(Get(f,"_unitList"),"_units");Unit u=null;foreach(var x in list)if(x is Unit y)u=y; Console.WriteLine($"{label}: t={f.FieldData.SpendTime:F6} money={f.FieldData.Money} energy={f.FieldData.Energy} unit={(u==null?"absent":$"L{u.UnitState.Level},last={Get(u,"_lastEarnTime")},alive={((GameObject)Get(u,"_liveZone")).activeSelf}")}");}
 public static void Main(){
 Reset();Create();Move(3);Print("bulk 0->3");Move(0);Print("bulk 3->0");Move(2);Print("resume 0->2");
 Reset();Move(1);Create();Move(4);Print("birth1 expiry4 exact");Move(4+1f/144);Print("expiry+tick");Move(4-1f/144);Print("expiry-tick");Move(1);Print("birth exact");Move(1-1f/144);Print("before birth");Move(2);Print("redo creation and resume");
 Reset();var u=Create();Move(2);u.LevelUp(2);f.LogLevelUp(0,50);Move(3);Print("level baseline3");Move(0);Print("undo level to0");Move(3);Print("redo level to3");
 Reset();u=Create();Move(3);u.Remove(3);f.LogRemoveUnit(u,0,30);Print("removed3");Move(2);Print("undo removal3->2");Move(3);Print("redo removal2->3");
 Reset();u=Create();Move(3);u.Remove(3);f.LogRemoveUnit(u,0,30);Move(0);Print("BUG undo removal3->0");Move(3);Print("BUG replay removal0->3");
 Reset();u=Create();Move(2);u.LevelUp(2);f.LogLevelUp(0,50);Move(0);Create();Move(3);Print("branch new create discards level");Console.WriteLine("DB writes: "+string.Join(",",db.Writes));
 }
}
