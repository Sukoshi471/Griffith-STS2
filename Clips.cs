namespace WhiteHawk;
// Frames are indices into the generated atlas table. -1 denotes the current idle pose.
public record Clip(string SourceName,int[] Keys,float Seconds,int Fx,string Ink,float Height=310){
 public string Name=>HawkText.T(SourceName);
 public int At(float u)=>Keys[Math.Clamp((int)(u*Keys.Length),0,Keys.Length-1)];
}
public static class Clips {
 public const int Cut=0,Ward=1,Signal=2,Void=3,Thrust=4,Roar=5,Strike=6;
 public static readonly Clip[] Heroes=[
  new("白鹰 · 鹰击",[0,0,1,1,2,5],.36f,Thrust,"b8eaff"),
  new("白鹰 · 列阵",[5,3,4,4,3,5],.38f,Ward,"9edaff"),
  new("白鹰 · 号令",[6,7,7,6],.37f,Signal,"ffdf9b"),
  new("费蒙特 · 裂隙",[11,9,10,10,10,9],.4f,Void,"ef669f"),
  new("费蒙特 · 扭曲",[9,11,11,10,9],.38f,Ward,"c197ff"),
  new("费蒙特 · 支配",[9,10,10,11,9],.42f,Void,"b57afb"),
  new("光之鹰 · 裁决",[12,12,13,13,14,15],.37f,Cut,"ffe6ab"),
  new("光之鹰 · 庇护",[15,16,17,17,15],.42f,Ward,"fff1c3"),
  new("光之鹰 · 启示",[15,16,16,17,15],.43f,Signal,"ffd268")
 ];
 public static readonly Clip[] Allies=[
  new("格斯 · 追击",[18,19,20,21,22,23,24,25,26],.48f,Cut,"ffc384",339),
  new("卡思嘉 · 格挡",[27,28,28,29,28],.58f,Ward,"98dcff",278),
  new("捷度 · 飞刀",[30,31,31,32,32],.52f,Thrust,"b8f8cf",275),
  new("比宾 · 驻守",[162,162,163,163,164,164,165,165,166,166,166,166,165,167,167,167],.64f,Ward,"dcc59c",362),
  new("柯尔卡斯 · 拔剑",[36,37,38,38],.4f,Signal,"eec587",314),
  new("里基特 · 锻打",[39,40,40,41,41],.52f,Strike,"ffab4d",232),
  new("加斯顿 · 集结",[42,43,44,44],.46f,Signal,"bcd7fc",295),
  new("佐德 · 狂袭",[60,61,45,46,47,62],.45f,Cut,"ff865c",407),
  new("古伦贝尔德 · 盾墙",[48,49,50,50],.5f,Ward,"ff824c",433),
  new("洛克斯 · 挺枪",[51,52,53,53,51],.48f,Thrust,"bde0ff",369),
  new("欧文 · 离弦",[54,55,55,56,56],.48f,Thrust,"d5e6ac",332),
  new("罗刹 · 潜袭",[57,58,59,59,58],.46f,Void,"bfa3f7",423),
  new("格斯 · 狂战士铠甲",[108,109,110,111,112,113,114,115,116],.46f,Cut,"ff483b",Motion.FieldHeight(12))
 ];
 public static readonly Clip[][] Bosses=[
  [new("佐德 · 试探",[66,63,64,65,66],.53f,Cut,"f59674",380),
   new("佐德 · 兽化",[66,67,67,68,63,66],.63f,Roar,"ff6356",380),
   new("佐德 · 不死者的咆哮",[67,63,68,68,64,65,66],.72f,Roar,"ffbd81",380)],
  [new("骷髅骑士 · 蔷薇之盾",[145,147,154,148,148,154,149,144],.59f,Ward,"dae8ff",380),
   new("骷髅骑士 · 因果反击",[153,154,150,150,151,151,152,149,145],.67f,Cut,"b0dbff",380),
   new("骷髅骑士 · 幽骑",[156,156,157,157,157,157,157,158,158,149,144],.84f,Thrust,"86f5d9",380),
   new("骷髅骑士 · 断界",[146,159,159,159,160,160,161,161,161,149,144],.86f,Void,"d9a6ff",380)],
  [new("尤比克 · 幻视",[72,73,74,73,72],.61f,Void,"cf7bff",124),
   new("康拉德 · 瘟疫",[75,76,77,77,76,75],.64f,Roar,"b9ea92",168),
   new("斯兰 · 幽界",[78,79,80,80,79,78],.62f,Signal,"ff98dc",255),
   new("波特 · 因果律",[81,82,83,84,85,85,86,82],.82f,Void,"ed6368",386)]
 ];
 public static readonly Clip[] Ascended=[
  new("佐德 · 不死者",[66,67,68,63,64,65,66],.54f,Cut,"ff805e",518),
  new("古伦贝尔德 · 炎龙",[126,127,128,128,127],.62f,Roar,"ff9377",415),
  new("洛克斯 · 月光骑士",[129,129,130,131,131],.5f,Thrust,"cdeaff",382),
  new("欧文 · 魔弓",[132,133,133,134,134],.55f,Thrust,"c1fb8e",454),
  new("罗刹 · 夜幕",[135,136,137,138,139,140,141,142,143],.62f,Void,"c998fa",393)];
 public static readonly int[][] Idle=[[90,91,92,91],[93,94,95,94],[96,97,98,97],[66,66,67,66],[144,145,146,145],[72,75,78,81]];
 public static int Chase(int id,int hits,float u){
  if(u<.17f)return id==7?(u<.09f?60:61):(id==12?108:18)+(u<.09f?0:1);
  if(u>=.89f)return id==7?62:id==12?116:26;
  float beat=(u-.17f)*hits/.72f;
  int step=Math.Min((int)beat,hits-1);
  int phase=(int)((beat-step)*4);
  if(id==7)return (step%2,phase) switch{(0,0)=>45,(0,1)=>46,(0,_)=>47,(_,0)=>60,(_,1)=>61,_=>62};
  return (id==12?108:18)+(step%2==0?Math.Min(5,2+phase):Math.Min(8,5+phase));
 }
}

