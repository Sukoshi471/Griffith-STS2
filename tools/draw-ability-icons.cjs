// Original White Hawk ability row glyphs. Rebuild only when changing designs.
// Use Node + sharp from the project tooling. The game build only needs the PNGs.
const sharp=require("sharp"),fs=require("node:fs"),path=require("node:path");
const out=path.resolve(__dirname,"../art/powers");
const ink="#111827",light="#fffada",silver="#e7f7ff",blue="#58c8ef",navy="#436191",gold="#ffc354",amber="#b95520",red="#ff514a",ruby="#991d38";
const p=(d,f,s=ink,w=5)=>'<path d="'+d+'" fill="'+f+'" stroke="'+s+'" stroke-width="'+w+'"/>';
const fill=(d,c)=>p(d,c,"none",0),line=(d,c,w=4)=>p(d,"none",c,w);
const star=(x,y,r,c=light)=>'<g transform="translate('+x+' '+y+') scale('+r/12+')">'+p('M0 -14 L4 -4 13 0 4 4 0 14 -4 4 -13 0 -4 -4Z',c,ink,2)+'</g>';
const flip=s=>s+'<g transform="translate(128 0) scale(-1 1)">'+s+'</g>';
const turn=(s,a)=>'<g transform="rotate('+a+' 64 64)">'+s+'</g>';
const blade=()=>p("M60 81H68V113H60Z",gold)+p("M54 79L57 26L64 8L71 26L74 79Z",silver)+fill("M64 19L69 30L70 78H64Z",navy)+p("M43 75L64 80L85 75L81 86L65 88L47 86Z",gold,ink,4)+p("M56 111L64 107L72 111L64 120Z",light,ink,4);
const art={};
art[50]=p("M19 107L38 17L46 19L28 111Z",gold)+p("M42 23Q64 8 84 21T119 18L103 43L113 65Q95 75 78 63T32 71Z",red)+fill("M38 54Q56 35 78 50T107 58L104 63Q87 64 78 58T36 64Z",ruby)+fill("M45 26Q65 13 81 25T109 27Q91 36 76 29T44 33Z","#ffad55")+fill("M49 40L81 33L71 43L88 43L56 57L64 45Z",light)+p("M30 20L43 7L52 19L41 28Z",light,ink,4)+line("M45 80L80 70M42 97L60 91",ink,10)+line("M45 80L80 70M42 97L60 91",gold,5);
art[51]=p("M64 9L112 26L106 70Q96 100 64 117Q32 100 22 70L16 26Z",gold)+p("M64 21L99 33L94 67Q86 90 64 103Q42 90 34 67L29 33Z",navy,ink,4)+fill("M64 24L64 99Q39 82 36 63L32 35Z","#25639b")+fill("M37 43L64 28L91 43L90 56L64 42L38 56ZM40 63L64 50L88 63L84 75L64 64L44 75Z",silver)+fill("M64 74L74 80L64 92L54 80Z",gold)+line("M21 30L63 15L90 24",light,4);
art[52]=turn(p("M57 77H71V113H57Z",ruby)+p("M46 82V23L64 6L82 23V82Z",silver)+fill("M51 80V25L64 12V80Z","#a5c2d7")+fill("M56 80V27L64 17L72 27V80Z","#252637")+fill("M64 17L72 27V80H64Z","#484a60")+p("M43 78L85 78L85 89H43Z",gold,ink,4)+line("M60 98L68 94M60 107L68 103",light,3)+p("M55 111H73V119H55Z",silver,ink,4)+p("M55 93Q35 115 21 95Q33 100 38 92Q45 84 55 90Z",red,ink,3),42)+star(36,32,12);
art[53]=p("M64 43Q41 24 10 32V97Q42 92 64 109Q85 94 117 98V32Q89 24 64 43Z",amber)+flip(p("M64 38Q43 21 17 24V87Q47 86 64 101Z",light,ink,4)+line("M27 43Q40 42 53 50M27 58Q41 57 53 65M27 72L43 74","#bd7d47",4))+p("M76 76Q76 33 114 8Q123 32 111 47L102 48L107 55Q99 69 76 76Z",blue)+line("M69 92L102 34",ink,5)+line("M85 48L89 40L106 21",silver,4);
art[54]=p("M24 61A41 41 0 0 1 77 18L74 9L108 30L73 43L78 32Q42 23 38 57Z",blue)+p("M104 67A41 41 0 0 1 51 110L54 119L20 98L55 85L50 96Q86 105 90 71Z",blue)+p("M64 31L92 56L64 92L36 56Z",silver)+fill("M64 39L85 56L64 82Z",navy)+fill("M43 56L64 39L64 56Z",light)+line("M27 50Q35 24 57 22",silver,3);
art[55]=turn(blade(),-44)+turn(blade(),44)+star(64,26,17,gold)+star(16,59,8,light)+star(111,65,8,light);
art[56]=p("M12 47H68V40H117Q114 60 96 65L84 68Q77 90 103 95V109H28V96Q50 89 44 70Q20 66 12 47Z","#8da6b6")+fill("M18 50H71V44H112L103 54H23Z",silver)+fill("M49 68L81 64Q71 88 90 95H39Q58 88 49 68Z",navy)+fill("M54 69L74 67L58 81Z",silver)+p("M58 43L30 35L43 30L33 11L56 23L66 7L68 29L85 22L75 39Z",gold,ink,4)+fill("M51 31L60 35L63 24L67 39L57 40Z",light);
art[76]=p("M9 20L42 34L66 16L76 35L111 23L96 52L120 73L86 99L80 86L69 99L56 84L42 117L37 87L17 96L25 62Z","#313148")+fill("M14 27L44 42L64 23L64 43L46 59L29 64Z","#757592")+fill("M30 67L54 66L40 85L40 76L24 87Z",navy)+fill("M74 38L103 29L88 51L109 72L86 66Z","#5b597d")+p("M41 41L86 53L79 70L56 61Z",red,"#200f29",4)+fill("M53 49L80 55L73 60L62 57Z","#ffcb83")+fill("M55 70L84 76L110 71L88 91L81 79L70 91L67 80Z",silver)+line("M16 24L43 37L65 19","#d4d0e7",3);
art[77]=flip(p("M60 55Q38 51 7 21Q9 47 29 59L12 56Q24 80 46 80L32 84Q45 99 63 89Z",silver,ink,5)+fill("M16 38L56 62L54 70L33 58ZM25 67L52 75L48 78L34 74Z",blue))+p("M64 15L75 51L100 61L78 70L64 110L50 70L28 61L53 51Z",gold)+fill("M64 27L66 59L89 61L65 63L64 91L61 64L41 61L62 58Z",light);
const bone=p("M22 89L88 24C81 10 101 4 105 19C122 18 122 39 105 38L39 104C41 119 18 124 19 108C5 104 8 84 22 89Z",light)+line("M25 101L96 31","#c7a779",5);
art[78]=bone+p("M63 17C56 39 31 52 31 77A33 33 0 0 0 97 77C97 55 78 47 63 17Z",ruby)+fill("M61 34C55 48 36 61 36 77Q41 102 67 97Q91 90 80 65Z",red)+line("M57 54Q41 72 49 82","#ffe7bd",7);
const ring=turn(p("M38 39V26A26 18 0 0 1 90 26V52L73 61V30Q64 18 55 30V56H38V47L46 46Z",silver)+fill("M43 26Q51 7 73 14L54 22L51 42H43ZM78 33H86V49L78 54Z",navy),38);
art[79]=ring+turn(ring,180)+p("M21 23L54 45L49 22L72 53L106 49L80 67L108 99L74 83L78 104L55 76L20 79L45 60Z",gold,ink,4)+fill("M37 40L65 59L86 55L67 65L90 86L60 69L39 73L54 60Z",light);
art[80]=turn(blade(),175)+p("M9 106L30 74L53 84L76 68L95 83L107 78L119 108Z","#418d7f")+fill("M16 102L32 80L54 90L75 74L91 86L68 84L48 99L32 91Z","#a6f4bb")+line("M57 50L53 77",silver,4)+p("M57 27Q39 15 17 31L29 37L15 53Q25 52 33 45Q43 36 57 42Z",red,ink,4)+star(94,34,13);
art[81]=flip(p("M16 104L21 59H13L33 25L52 59H45L48 103Z",silver)+fill("M19 55L33 30L45 55Z",blue)+fill("M28 68H36V82H28Z",navy))+p("M40 106V50H34L64 7L94 50H87V106Z",light)+fill("M45 46L64 16L84 46Z",gold)+fill("M63 18L47 45L56 45Z",silver)+fill("M65 17L83 46H74Z",amber)+line("M41 51H86",ink,5)+fill("M52 107V82Q64 55 76 82V107Z",navy)+line("M14 106H113",ink,6);
art[86]=p("M15 106V54C15 -3 113 -3 113 54V106H92V55C92 22 36 22 36 55V106Z","#9b8396")+line("M23 57Q22 27 54 21M82 24Q99 31 104 56",silver,6)+line("M14 65H35M93 65H114M64 15V33M31 25L45 40M95 25L83 40",ink,4)+line("M49 45V91M64 37V86M79 45V95M33 54H93M33 73H93",ink,8)+line("M49 45V91M64 37V86M79 45V95M33 54H93M33 73H93","#e9a669",4)+p("M64 47L96 82L77 79V115H51V79L32 82Z",red,ink,5)+fill("M64 57L79 74H69L64 104L59 74H49Z",light);
// A matching pair of overlapping shields under one uninterrupted wing.
const buckler=(trim,field,shadow)=>p("M38 23L70 34V61Q68 86 38 104Q8 85 6 61V34Z",trim,ink,5)+p("M38 32L62 40V60Q61 77 38 93Q16 76 14 60V40Z",field,ink,3)+fill("M38 34L60 42V59Q59 75 38 90Z",shadow)+line("M13 37L37 29",light,3);
art.oath=turn(buckler(silver,"#417eba","#244267"),-9)+'<g transform="translate(42 8)">'+buckler(gold,"#ac3142","#77213b")+'</g>'+
 p("M12 12Q36 46 63 44Q94 38 118 10Q113 35 95 45L111 40Q102 57 79 60L91 64Q76 72 66 67L62 85L53 65Q35 65 28 57L42 56Q25 51 18 38L32 43Q16 32 12 12Z",silver,ink,4)+
 fill("M22 30L56 49L65 65L72 49L104 32L80 54L68 59L61 76L54 57Z","#86cfe5")+p("M50 43L64 34L78 43L64 60Z",gold,ink,3)+fill("M56 43L64 37L71 43L64 47Z",light);
async function bake(){
 fs.mkdirSync(out,{recursive:true});
 for(const [key,body] of Object.entries(art)){
  const svg='<svg xmlns="http://www.w3.org/2000/svg" width="512" height="512" viewBox="0 0 128 128"><g stroke-linecap="round" stroke-linejoin="round">'+body+'</g></svg>';
  await sharp(Buffer.from(svg)).resize(128,128).png().toFile(path.join(out,key+'.png'));
 }
}
bake().catch(e=>{console.error(e);process.exitCode=1});
