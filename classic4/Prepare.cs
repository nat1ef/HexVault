using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Text;
class Prepare {
 static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
 static string Read(string file){return File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,file));}
 static int Main(string[] args){
 try{
 string src=args[0],stage=args[1];
 var json=new JavaScriptSerializer();
 var files=json.Deserialize<Dictionary<string,string>>(Read("runtime.json"));
 string archive=Directory.GetFiles(Path.Combine(src,"resources"),"app.asar*").First(f=>(Path.GetFileName(f)=="app.asar"||f.EndsWith(".backup"))&&Hash(File.ReadAllBytes(f))=="1a10da90d594dd6d806979afe86208b3d9e5eb54f0c42247846e9d88d93a72ea");
 byte[] input=File.ReadAllBytes(archive);
 using(var stream=new MemoryStream()){
 foreach(object item in json.DeserializeObject(Read("changes.json")) as object[]){
 var range=item as object[];
 if(range!=null)stream.Write(input,(int)range[0],(int)range[1]);
 else{
 byte[] chunk=item is string?Encoding.UTF8.GetBytes((string)item):Convert.FromBase64String((string)((Dictionary<string,object>)item)["bytes"]);
 stream.Write(chunk,0,chunk.Length);}
 }
 var output=stream.ToArray();
 if(Hash(output)!="fdb4917c41f93502695b09e3c76987d494a769aab8ab5d939ee0a1e4d17ae931")return 2;
 if(Directory.Exists(stage))return 3;
 Directory.CreateDirectory(Path.Combine(stage,"resources"));
 Directory.CreateDirectory(Path.Combine(stage,"locales"));
 File.WriteAllBytes(Path.Combine(stage,"resources","app.asar"),output);
 foreach(var kv in files){
 if(!System.Text.RegularExpressions.Regex.IsMatch(kv.Key,@"^(locales/)?[a-zA-Z0-9_-][a-zA-Z0-9._-]*$"))return 4;
 string target=Path.Combine(stage,kv.Key=="LoLHub.exe"?"RiftShelf.exe":kv.Key);
 File.Copy(Path.Combine(src,kv.Key),target);
 if(Hash(File.ReadAllBytes(target))!=kv.Value)return 5;
 }
 }
 return 0;
 }catch(Exception e){Console.Error.WriteLine(e.GetType().Name);return 1;}
 }
}
