using System.IO;
namespace WhiteHawk;

// The resource travels with the assembly, including Steam Workshop installations.
// Mono, 16-bit little endian PCM at 32 kHz. IDs 0..44 retain their original roles.
internal static class FieldAudio {
 const int Count=64;
 static readonly byte[][] clips=ReadBank();
 // Keep a corrupt install from crashing gameplay or triggering the old synthesizers.
 static readonly byte[] silent=new byte[7680];
 static FieldAudio(){
  if(clips==null)Console.Error.WriteLine("[Griffith] CombatFoley.bin missing or damaged. Please reinstall the mod.");
 }
 static byte[][] ReadBank(){
  try{
   using var data=typeof(FieldAudio).Assembly.GetManifestResourceStream("CombatFoley.bin");
   if(data==null)return null;
   using var reader=new BinaryReader(data);
   var bank=new byte[Count][];
   for(int i=0;i<bank.Length;i++){
    int n=reader.ReadInt32();
    if(n is <3000 or >48000 || n%2!=0 || (i<=2&&n<7680))return null;
    bank[i]=reader.ReadBytes(n);
    if(bank[i].Length!=n)return null;
   }
   return data.Position==data.Length?bank:null;
  }catch(IOException){return null;}
 }
 internal static byte[] Get(int id)=>clips?[id]??silent;
 internal static byte[] Steel(int key,bool plate){
  int n=key%3;
  return Timed(0,plate?(n==2?29:25+n):42+n);
 }
 internal static byte[] Timed(int wind,int strike){
  var hit=Get(strike);
  // The steel scheduler seeks to 120 ms for immediate combat callbacks.
  var result=new byte[7680+hit.Length];
  System.Buffer.BlockCopy(Get(wind),0,result,0,7680);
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
  var stereo=new byte[mono.Length*2];
  for(int i=0;i<mono.Length;i+=2){
   stereo[2*i]=stereo[2*i+2]=mono[i];
   stereo[2*i+1]=stereo[2*i+3]=mono[i+1];
  }
  return stereo;
 }
}
