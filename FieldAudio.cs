using System.IO;
namespace WhiteHawk;

// Private, optional 32 kHz signed PCM bank next to the local mod.
internal static class FieldAudio {
 internal static readonly string Root=Path.Combine(Path.GetDirectoryName(System.Environment.ProcessPath)??"","mods","Griffith");
 static readonly byte[][] clips=ReadBank(Path.Combine(Root,"FieldAudio.bin"));
 static byte[][] ReadBank(string file){
  try{

   if(!File.Exists(file))return null;
   using var reader=new BinaryReader(File.OpenRead(file));
   var bank=new byte[45][];
   for(int i=0;i<bank.Length;i++){
    int n=reader.ReadInt32();
    if(n is <3000 or >48000 || n%2!=0)return null;
    bank[i]=reader.ReadBytes(n);
    if(bank[i].Length!=n)return null;
   }
   return reader.BaseStream.Position==reader.BaseStream.Length?bank:null;
  }catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}
 }
 internal static byte[] Get(int id)=>clips?[id];
 internal static byte[] Steel(int key,bool plate){
  if(clips==null)return null;
  return Timed(0,plate?12:key%3==0?25:key%3==1?26:29);
 }
 internal static byte[] Timed(int wind,int strike){
  if(clips==null)return null;
  var hit=clips[strike];
  // The steel scheduler seeks to 120 ms for immediate combat callbacks.
  var result=new byte[7680+hit.Length];
  System.Buffer.BlockCopy(clips[wind],0,result,0,7680);
  for(int i=0;i<160;i++){
   int pos=7678-2*i;
   var sample=(short)(System.BitConverter.ToInt16(result,pos)*i/160);
   result[pos]=(byte)sample;result[pos+1]=(byte)(sample>>8);
  }
  System.Buffer.BlockCopy(hit,0,result,7680,hit.Length);
  return result;
 }
 internal static byte[] Pair(int cue){
  var mono=Get(cue switch{0=>2,1=>6,2=>1,_=>16});
  if(mono==null)return null;
  var stereo=new byte[mono.Length*2];
  for(int i=0;i<mono.Length;i+=2){
   stereo[2*i]=stereo[2*i+2]=mono[i];
   stereo[2*i+1]=stereo[2*i+3]=mono[i+1];
  }
  return stereo;
 }
}

