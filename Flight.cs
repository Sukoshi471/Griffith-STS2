namespace WhiteHawk;
public sealed class Flight{
 public int Form,Bond,Damage,Block,Draw,Energy;
 public static Flight Resolve(int id,int u,int form,int b){
  var r=new Flight{Form=form,Bond=b};
  switch(id){
   case 0:r.Damage=6+3*u;break;
   case 1:r.Block=5+3*u;break;
   case 2:r.Bond+=2+u;r.Draw=1;break;
   case 3:r.Form=1;r.Damage=8+4*u;break;
   case 4:r.Form=2;r.Block=6+3*u;break;
   case 5:r.Form=0;r.Bond+=u;r.Draw=1;break;
   case 6:r.Damage=7+3*u;r.Bond++;break;
   case 7:r.Block=7+3*u;r.Draw=1;break;
   case 8:r.Damage=11+b+4*u;break;
   case 9:r.Bond+=3+u;r.Energy=1;break;
   case 10:r.Block=5+b+3*u;break;
   case 11:r.Damage=4+2*u+(form==1?4:0);break;
   case 12:r.Damage=9+3*u;r.Draw=form==0?2:1;break;
   case 13:r.Block=12+4*u;r.Bond+=2;break;
   case 14:r.Damage=16+6*u+(form==2?8:0);break;
   case 15:r.Block=3+2*u;r.Bond++;break;
   case 16:r.Draw=3+u;r.Energy=1;r.Bond+=2;break;
   case 17:r.Damage=12+3*b+6*u;r.Bond=0;break;
   case 18:r.Block=14+2*b+5*u;r.Form=2;break;
   case 19:r.Damage=15+5*u;r.Form=1;r.Bond+=3;break;
   default:throw new System.ArgumentOutOfRangeException(nameof(id));
  }
  if(r.Form==0)r.Bond++;
  if(r.Form==1&&r.Damage>0&&r.Bond>0){r.Damage+=5;r.Bond--;}
  r.Bond=System.Math.Clamp(r.Bond,0,9);
  if(r.Form==2)r.Block+=(r.Bond+1)/2;
  return r;
 }
}
