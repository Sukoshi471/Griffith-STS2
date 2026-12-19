namespace WhiteHawk;

public sealed partial class Motion {
 // Parallel work owns only the bytes and a detached CPU image. A texture
 // is uploaded only in the main loop of the same, still-live encounter.
 sealed class PlateLoad {
  readonly Task<Godot.Image> job;
  public PlateLoad(string file){
   job=Task.Run(()=>{
    using var stream=typeof(Motion).Assembly.GetManifestResourceStream(file);
    if(stream==null)return null;
    byte[] bytes=new byte[checked((int)stream.Length)];
    stream.ReadExactly(bytes);
    var image=new Godot.Image();
    try{
     if(image.LoadPngFromBuffer(bytes)==Error.Ok)return image;
    }catch{image.Dispose();throw;}
    image.Dispose();return null;
   });
  }
  public static bool Commit(ref PlateLoad slot,ref Texture2D target){
   if(slot==null||!slot.job.IsCompleted)return false;
   var job=slot.job;slot=null;
   try{
    using var image=job.GetAwaiter().GetResult();
    if(image!=null)target=ImageTexture.CreateFromImage(image);
   }catch(Exception e){Warn(e);}
   return true;
  }
  public static void Discard(ref PlateLoad slot){
   if(slot==null)return;
   _=slot.job.ContinueWith(t=>{
    if(t.IsCompletedSuccessfully)t.Result?.Dispose();
    else _=t.Exception;
   },TaskScheduler.Default);
   slot=null;
  }
 }
 PlateLoad hillImage,gripImage,judgementImage,sunImage;
 Texture2D clearRoad;
 void PrimeHill(){
  if(!CourtProof)hillImage=new("sword-ridge.png");
  gripImage=new("grips.png");witnessRequest=new("witness.png");OpenDecree();
  tollRequest=new("toll.png");
  hiltRequest=new("three-hilts.png");verminRequest=new("burrow.png");
 }
 void StepPlates(){
  // No stalls on Rise or the first confirmed lethal. Upload at most one
  // painting a frame, far ahead of the first attack and transition.
  if(PlateLoad.Commit(ref hillImage,ref backdrop))return;
  if(PlateLoad.Commit(ref hiltRequest,ref hiltSheet))return;
  if(PlateLoad.Commit(ref gripImage,ref gripSheet))return;
  if(PlateLoad.Commit(ref decreeRequest,ref decreeSheet))return;
  if(PlateLoad.Commit(ref witnessRequest,ref witnessSheet))return;
  if(PlateLoad.Commit(ref verminRequest,ref verminSheet))return;
  if(PlateLoad.Commit(ref judgementImage,ref judgement))return;
  if(PlateLoad.Commit(ref tollRequest,ref tollSheet))return;
  PlateLoad.Commit(ref sunImage,ref clearRoad);
 }
 void DropPlates(){
  PlateLoad.Discard(ref hillImage);PlateLoad.Discard(ref gripImage);
  PlateLoad.Discard(ref judgementImage);PlateLoad.Discard(ref sunImage);
  PlateLoad.Discard(ref hiltRequest);hiltSheet=null;
  PlateLoad.Discard(ref verminRequest);verminSheet=null;
  PlateLoad.Discard(ref witnessRequest);witnessSheet=null;
  PlateLoad.Discard(ref tollRequest);tollSheet=null;
  DropDecree();clearRoad=null;
 }
}
