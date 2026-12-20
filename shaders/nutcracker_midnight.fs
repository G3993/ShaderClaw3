/*{
  "ISFVSN": "2",
  "DESCRIPTION": "Nutcracker at Midnight. A ceiling music box with six lacquered guards, a winter palace and an ice chandelier. Set Music box to zero to still the procession. Framing leaves room for projector overscan.",
  "CREDIT": "Sorrel",
  "CATEGORIES": ["Generator", "Holiday"],
  "INPUTS": [
    {"NAME":"procession","LABEL":"Music box","TYPE":"float","MIN":0.0,"MAX":1.0,"DEFAULT":0.24},
    {"NAME":"flurry","LABEL":"Snowfall","TYPE":"float","MIN":0.0,"MAX":1.5,"DEFAULT":0.80},
    {"NAME":"candlelight","LABEL":"Candlelight","TYPE":"float","MIN":0.0,"MAX":1.5,"DEFAULT":1.0},
    {"NAME":"framing","LABEL":"Framing","TYPE":"float","MIN":0.65,"MAX":1.10,"DEFAULT":0.98}
  ]
}*/

// Use the short axis as the inscribed circle. Nothing has a fixed "up".
// All paint is display-referred. No textures, history buffers or audio needed.
const float PI = 3.14159265;
const float TAU = 6.28318531;
const vec3 ink = vec3(.035,.026,.096);
const vec3 ice = vec3(.65,.94,1.);
const vec3 gilt = vec3(1.,.64,.23);
const vec3 flame = vec3(1.,.81,.46);
const vec3 milk = vec3(1.,.946,.815);
const vec3 red = vec3(.91,.055,.131);
float aa;

float sat(float x) {return clamp(x,0.,1.);}
float sq(float x) {return x*x;}
float glow(float x) {return exp2(-x*x);}
float fill(float d) {return 1.-smoothstep(-aa,aa,d);}
float disc(vec2 p,float r) {return length(p)-r;}
float box(vec2 p, vec2 b, float bevel) {
    vec2 v=abs(p)-b+bevel;
    return min(max(v.x,v.y),0.)+length(max(v,0.))-bevel;
}
float bar(vec2 p,vec2 a,vec2 b) {
    vec2 v=b-a;
    return length(p-a-v*sat(dot(p-a,v)/dot(v,v)));
}
// Fold into an angular sector; x points across the sector, y out.
vec2 fold(float a,float r,float count) {
    float w=TAU/count, u=mod(a+.5*w,w)-.5*w;
    return r*vec2(sin(u),cos(u));
}
float hash(vec2 p) {
    vec3 h=fract(p.xyx*vec3(.1031,.1030,.0973));
    h+=dot(h,h.yzx+33.33);
    return fract((h.x+h.y)*h.z);
}
float mist(vec2 p) {
    vec2 i=floor(p), f=fract(p);
    f=f*f*(3.-2.*f);
    return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),
               mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
void put(inout vec3 c, float d, vec3 dye) {c=mix(c,dye,fill(d));}
void line(inout vec3 c, float d, float w, vec3 dye) {put(c,abs(d)-w,dye);}
vec3 brass(float x) {
    float s=.5+.5*sin(x);
    return mix(vec3(.56,.205,.049),vec3(1.,.735,.265),s)
           +vec3(.26,.31,.44)*sq(sq(sq(s)));
}
float star(vec2 p) {
    p=abs(p);
    return length(p)*.24 + 1.7*sqrt(p.x*p.y);
}
float glint(vec2 p) {
    return .52*glow(1.8*length(p))+1.1*glow(4.*star(p));
}
// Lacquer, edge shadow, one long window reflection and a short rim light.
vec3 lathe(vec3 dye,float x) {
    return dye*(1.-.57*x*x-.19*x)
        +vec3(1.,.83,.66)*(.22*glow((x+.52)*5.)+.25*glow((x-.89)*17.));
}
void toy(inout vec3 c,vec2 p,vec2 size,float bevel,vec3 dye) {
    float d=box(p,size,bevel);
    put(c,d-.009,ink);
    put(c,d,lathe(dye,clamp(p.x/size.x,-1.,1.))*(1.-.3*glow(d*55.)));
}

// The guards are painted in a two-unit local frame, from boots to plume.
void guard(inout vec3 c,vec2 p,float t) {
    float x=p.x,y=p.y;
    vec2 m=vec2(abs(x),y);
    vec3 blue=vec3(.068,.155,.36);
    vec3 gold=brass(11.*x+1.7+.55*sin(t));
    vec3 black=vec3(.051,.038,.095);
    vec3 ivory=mix(vec3(.54,.63,.81),milk,.51+.46*cos(54.*x-6.*y));
    // Pedestal and patent boots.
    toy(c,p+vec2(0,.948),vec2(.327,.046),.036,red*.8);
    if(abs(x)<.322)line(c,y+.928,.009,gold);
    vec2 leg=m-vec2(.109,-.554);
    toy(c,leg,vec2(.094,.19),.039,blue*1.44);
    put(c,box(leg-vec2(.068,0),vec2(.011,.144),.006),gilt);
    toy(c,m-vec2(.109,-.734),vec2(.095,.153),.032,black);
    toy(c,m-vec2(.151,-.851),vec2(.144,.055),.04,black);
    toy(c,m-vec2(.109,-.618),vec2(.107,.032),.012,gilt);
    put(c,box(m-vec2(.108,-.789),vec2(.045,.016),.005),gold);
    // Pivoting arms with white gloves, braid and fringed epaulettes.
    vec2 arm=m-vec2(.283,.031);
    arm.x+=arm.y*(.091+.066*cos(t*2.));
    toy(c,arm+vec2(0,.432),vec2(.069,.085),.063,milk);
    toy(c,arm+vec2(0,.18),vec2(.073,.219),.046,red);
    toy(c,arm+vec2(0,.327),vec2(.08,.056),.012,blue);
    if(abs(arm.x)<.081)line(c,abs(arm.y+.326)-.043,.009,gold);
    toy(c,arm,vec2(.105,.065),.024,brass(arm.x*183.));
    toy(c,arm-vec2(.0,.06),vec2(.117,.032),.027,gilt);
    // Tailcoat.
    toy(c,p+vec2(0,.181),vec2(.215,.27),.044,red);
    if(abs(x)<.213 && y<.046 && y>-.45) {
        put(c,abs(x)-.086,lathe(blue,x/.09));
        line(c,abs(x)-.085,.009,gilt);
        float braid=mod(y+.035-.21*abs(x),.09)-.045;
        if(y>-.27 && y<.012 && abs(x)<.154) {
            line(c,braid,.011,flame);
            put(c,disc(vec2(m.x-.146,braid),.023),milk);
        }
        line(c,y+.426,.012,gold);
    }
    toy(c,p+vec2(0,.325),vec2(.221,.047),.008,black);
    toy(c,p+vec2(0,.325),vec2(.067,.05),.009,gilt);
    put(c,box(p+vec2(0,.325),vec2(.038,.026),.003),black);
    // Scalloped curls of powdered hair, walnut face, hinged lower jaw.
    for(int i=0;i<3;i++) {
        vec2 lock=m-vec2(.226,.125+.12*float(i));
        float hair=disc(lock,.09);
        put(c,hair-.009,ink);
        put(c,hair,mix(milk,vec3(.42,.47,.67),sat(length(lock)*9.+.17)));
        line(c,hair+.029,.01,milk);
    }
    toy(c,p-vec2(0,.291),vec2(.232,.213),.071,vec3(1.,.691,.441));
    vec2 beard=p-vec2(0,.037);
    put(c,box(beard,vec2(.097+.22*beard.y,.122),.045),ivory);
    put(c,box(p-vec2(0,.143),vec2(.103,.063),.012),ink);
    put(c,box(p-vec2(0,.148),vec2(.088,.044),.006),milk);
    if(abs(x)<.09 && abs(y-.148)<.045) {
        line(c,mod(x+.022,.044)-.022,.003,black);
        line(c,y-.148,.006,black);
    }
    c=mix(c,vec3(.97,.152,.143),.85*glow(19.*length(m-vec2(.161,.247))));
    vec2 eye=m-vec2(.103,.335);
    put(c,disc(eye*vec2(1.,.81),.044),milk);
    put(c,disc(eye,.031),vec3(.03,.08,.16));
    put(c,disc(eye+vec2(.011,-.013),.01),ice);
    put(c,bar(eye,vec2(-.052,.054),vec2(.062,.087))-.019,black);
    float curl=length(m-vec2(.139,.253))-.06;
    put(c,min(bar(m,vec2(.016,.235),vec2(.116,.198))-.032,
              max(abs(curl)-.013,.112-m.x+max(0.,y-.264)*2.)),black);
    toy(c,p-vec2(0,.284),vec2(.032,.068),.014,vec3(.98,.431,.206));
    // Plume and tall shako, with an enamel sunburst.
    vec2 plume=p-vec2(.04,.82);
    plume.x-=plume.y*(.34+.13*sin(t*2.));
    put(c,disc(plume*vec2(1.,.46),.081),ivory);
    put(c,bar(plume,vec2(0,-.07),vec2(0,.14))-.008,flame);
    toy(c,p-vec2(0,.603),vec2(.241,.154),.025,blue);
    toy(c,p-vec2(0,.743),vec2(.258,.035),.024,red);
    if(m.x<.248) {
        line(c,abs(y-.743)-.03,.011,gold);
        line(c,y-.478,.025,gold);
        line(c,y-.528-2.4*x*x,.012,flame);
    }
    toy(c,p-vec2(0,.451),vec2(.276,.022),.02,black);
    vec2 pin=p-vec2(0,.615);
    put(c,disc(pin,.082),gold);
    put(c,disc(pin,.063),red*.77);
    put(c,star(pin)-.025,milk);
}

// A little onion dome, a finial and staggered rows of arched windows.
void spire(inout vec3 c,vec2 p,float w,float top,float t,float n) {
    vec2 q=vec2(abs(p.x),p.y-top)/w;
    if(q.x>1.9 || q.y>4.)return;
    float old=aa;
    aa/=w;
    float x=q.x, y=q.y;
    vec3 gold=brass(5.*x+1.5);
    vec3 wall=mix(vec3(.62,.555,.756),vec3(.15,.135,.316),x);
    vec3 roof=mix(vec3(.102,.307,.585),vec3(.432,.038,.163),n);
    float tip=2.84;
    put(c,bar(q,vec2(0,1.76),vec2(0,tip))-.04,flame);
    put(c,max(x-.87,y),wall);
    if(y<0. && x<.86) {
        float v=mod(-y,1.17);
        float u=abs(x-.397);
        float window=box(vec2(u,v-.61),vec2(.166,.341),.134);
        put(c,window-.067,ink);
        put(c,window,mix(gilt,milk,.6+.32*sin(4.*v+t)));
        if(v<.18) c=gold;
        c+=.23*gilt*glow(3.*u)*glow(2.6*(v-.62))*candlelight;
    }
    float h=sat((y+.03)/2.24);
    float width=1.1*sqrt(max(0.,1.-sq(1.95*h-.65)))*(1.-.62*h)+.044;
    width=mix(width,.055, smoothstep(.54,.83,h));
    float dome=max(x-width,max(-y,y-2.25));
    put(c,dome-.05,gold);
    put(c,dome,lathe(roof,x/width));
    if(dome<0.) {
        line(c,x-.61*width,.041,gold);
        line(c,x,.038,gold);
        c+=.32*ice*glow(6.*(x-.34*width));
    }
    put(c,box(q,vec2(1.06,.13),.071),milk);
    put(c,box(q+vec2(0,.13),vec2(1.04,.05),.03),gold);
    put(c,disc(q-vec2(0,2.19),.143),gold);
    c+=flame*glint((q-vec2(0,tip))*1.45)*candlelight*(1.-smoothstep(.89,1.14,abs(y-tip)));
    aa=old;
}

// Build each forest as a continuous silhouette, with a broken line
// of moonlit snow along the sweeping tips of the branches.
void firs(inout vec3 c,float a,float r,float count,float base,float height,vec3 dye) {
    float id=floor(a*count/TAU+.5);
    float seed=hash(vec2(mod(id,count),count));
    vec2 p=fold(a,r,count);
    float h=height*(.36+.64*seed);
    float y=(base-p.y)/h;
    if(y>1.05)return;
    float x=abs(p.x)*count/(PI*base);
    float v=y+.071*x*x+.054*x;
    float branch=fract((1.-v)*5.);
    float jag=.044*sin(x*39.+seed*17.)+.031*sin(x*63.);
    float span=(1.04-v)*(.58+.48*branch)+jag;
    float mask=max(max(x-span,v-1.),x-.978);
    float cover=1.-smoothstep(-aa*count*.34,aa*count*.34,mask);
    float snow=smoothstep(.59,.98,branch)*.65+.42*smoothstep(.56,1.,v);
    vec3 pine=dye*(.57+.6*y+.34*x)+snow*vec3(.31,.42,.51);
    float fog=smoothstep(-.04,.127,-y);
    c=mix(c,mix(pine,dye*.71,fog),max(cover,fog));
}

// Gold gallery at the outer rim, with deep blue velvet beyond it.
vec3 garden(float a,float r,float t,vec3 c) {
    float f=a+.041*sin(.39*t);
    firs(c,f,r,84.,1.012,.32,vec3(.156,.256,.409));
    vec2 v=fold(f+PI/6.,r,6.);
    vec2 q=vec2(abs(v.x),.942-v.y);
    if(q.x<.238 && r<1.06) {
        spire(c,q-vec2(.152,0),.041,.156,t,0.);
        spire(c,q,.061,.225,t,1.);
        spire(c,q-vec2(.083,0),.044,.115,t,.3);
        float arch=box(q-vec2(0,.031),vec2(.042,.082),.038);
        put(c,arch-.009,gilt);
        put(c,arch,ink);
        put(c,arch+.009,mix(vec3(.954,.271,.099),milk,sat(1.-9.*q.y)));
        if(arch<-.009) {
            line(c,q.x,.003,ink);
            line(c,q.y-.066,.003,ink);
        }
    }
    float bank=r-(.938+.011*cos(18.*f)+.014*sin(24.*f));
    put(c,-bank,mix(vec3(.76,.871,.99),vec3(.09,.15,.31),smoothstep(0.,.081,bank)));
    line(c,bank,.005,milk);
    firs(c,f+.26,r,61.,1.119,.254,vec3(.05,.113,.225));
    firs(c,f+.13,r,47.,1.27,.247,vec3(.027,.056,.132));
    if(r>1.04) {
        float u=a+.009*t;
        vec2 gate=fold(u,r,12.);
        float arch=length(gate-vec2(0,1.10))-.281;
        float rim=max(arch,1.12-r);
        float outer=1.237+.14*cos(u*12.);
        vec3 g=brass(31.*u+1.4*sin(56.*r));
        c=mix(c,vec3(.058,.028,.114)+vec3(.24,.018,.083)*(.55+.43*cos(60.*u)),
              smoothstep(.0,.023,r-outer));
        line(c,r-outer,.008,g);
        line(c,r-outer-.027,.003,flame);
        if(r>1.107) {
            line(c,rim,.007,g);
            line(c,rim+.024,.003,flame);
        }
        float pearlRadius=1.302+.14*cos(floor(u*144./TAU+.5)*PI/6.);
        vec2 bead=fold(u,r,144.)-vec2(0,pearlRadius);
        put(c,disc(bead,.012),milk);
        vec2 jewel=fold(u+PI/12.,r,12.)-vec2(0,1.163);
        float cut=dot(abs(jewel),vec2(1.,.68));
        put(c,cut-.069,g);
        put(c,cut-.051,mix(red,vec3(.25,.015,.078),sat(15.*length(jewel))));
        c+=flame*glint((jewel+vec2(.021,.016))*18.)*candlelight;
        // Gold leaves stitched in pairs on curved stems.
        vec2 b=fold(u,r,24.);
        b.x=abs(b.x);
        float curve=.104+.077*sin(18.*(b.y-1.42));
        float stem=b.x-curve;
        if(b.y>1.38) {
            line(c,stem,.004,g);
            vec2 leaf=vec2(abs(stem),mod(b.y+stem*.35,.105)-.052);
            float blade=length((leaf-vec2(.039,0))*vec2(1.,2.4))-.037;
            put(c,blade,g*(.7+.3*cos(105.*leaf.y)));
        }
        vec2 bud=b-vec2(.055,1.382);
        put(c,disc(bud,.025),g);
        put(c,disc(bud,.017),red);
        c*=1.-.65*smoothstep(1.46,2.03,r);
    }
    return c;
}

// A six-arm crystal with bevelled facets and a second, offset tier.
// Keep this in its own rotating frame so the chandelier floats free.
vec3 chandelier(vec3 c,float a,float r,float t) {
    float u=a+.058*t;
    vec2 p=fold(u,r,6.);
    p.x=abs(p.x);
    vec2 v=fold(u+PI/6.,r,6.);
    v.x=abs(v.x);
    vec3 gold=brass(18.*a+31.*r+.6*t);
    c=mix(c,vec3(.018,.069,.193)+vec3(.025,.19,.416)*glow(6.*(r-.158)),
          1.-smoothstep(.326,.337,r));
    c+=vec3(.031,.139,.217)*glow(11.*(r-.302));
    // Scalloped watch dial and pearl settings.
    float scallop=.347+.021*cos(12.*u);
    line(c,r-scallop,.006,gold);
    line(c,r-scallop-.013,.0025,flame);
    line(c,r-.316,.003,gold);
    vec2 pearl=fold(u,r,72.)-vec2(0,.299);
    put(c,disc(pearl,.0045),ice);
    vec2 gem=fold(u,r,12.)-vec2(0,.367);
    float cut=dot(abs(gem),vec2(1.,.72));
    put(c,cut-.026,gold);
    put(c,cut-.019,vec3(.81,.015,.099));
    put(c,disc(gem+vec2(.006),.005),milk);
    // Tall spears with a loop of smaller crossed branches in the spaces.
    float spine=max(p.x-.011,.047-p.y);
    spine=max(spine,p.y-.274);
    float fork=min(bar(p,vec2(0,.118),vec2(.079,.192))-.009,
                   bar(p,vec2(0,.191),vec2(.046,.235))-.007);
    fork=min(fork,bar(p,vec2(.046,.155),vec2(.049,.193))-.006);
    float kite=dot(abs(p-vec2(0,.26)),vec2(1.,.41))-.022;
    float side=bar(v,vec2(0,.074),vec2(.0,.238))-.005;
    side=min(side,bar(v,vec2(0,.144),vec2(.036,.18))-.006);
    float lace=min(abs(dot(abs(v-vec2(0,.133)),vec2(1.,.67))-.055)-.005,side);
    float d=min(min(spine,kite),min(fork,lace));
    c+=vec3(.092,.31,.41)*glow(54.*max(0.,d));
    put(c,d-.003,vec3(.23,.63,.84));
    put(c,d,mix(ice,milk,.48+.5*cos(91.*r+6.*u+t)));
    line(c,d,.0025,vec3(.94,1.,1.));
    put(c,disc(v-vec2(0,.232),.014),flame);
    put(c,disc(p-vec2(.078,.192),.01),milk);
    float light=.67+.33*sin(3.*a+1.8*t);
    c+=ice*glint((p-vec2(0,.306))*16.)*light;
    c+=flame*glint((v-vec2(0,.231))*23.)*(1.-.66*light);
    float ruby=dot(p,vec2(.5,.866))-.068;
    put(c,ruby-.008,gold);
    put(c,ruby,mix(vec3(.58,.018,.133),red,.55+.44*sin(12.*u)));
    float starburst=r-.035-.027*pow(.5+.5*cos(6.*u),2.);
    put(c,starburst,gold);
    c+=flame*glint(p*13.)*candlelight;
    return c;
}

// Offset each flake within its own cell. Varying the layer's rotation and
// scale makes the snow seem to pass overhead instead of falling sideways.
vec3 snow(vec2 p,float density,float t,float seed) {
    float phase=t*(.076+seed*.031);
    float s=sin(phase),co=cos(phase);
    vec2 q=mat2(co,s,-s,co)*p*density*(1.+.085*sin(t*.5+seed));
    q+=vec2(sin(t*.63+seed),-.56*t)+seed*45.;
    vec2 id=floor(q);
    float n=hash(id);
    vec2 b=fract(q)-.29-.42*vec2(n,hash(id+5.));
    float pulse=.5+.5*cos(t*2.4+TAU*n);
    float size=.028+.038*n;
    float d=length(b);
    float flake=glow(d/size)*.91+.21*glow(d/(size*2.6));
    if(n>.875) {
        vec2 beam=abs(b);
        float spikes=glow(beam.x*67.)*glow(beam.y*6.)+glow(beam.y*67.)*glow(beam.x*6.);
        flake+=.32*glow(d*9.)+.98*spikes;
    }
    flake*=1.-smoothstep(.21,.29,d);
    return mix(ice,flame,smoothstep(.69,.97,n))*flake*(.28+.72*pulse);
}

void main() {
    float scale=2./(min(RENDERSIZE.x,RENDERSIZE.y)*framing);
    vec2 p=(isf_FragNormCoord-.5)*RENDERSIZE*scale;
    aa=.66*scale;
    float r=length(p);
    float a=atan(p.y,p.x+1.e-7);
    float t=TIME*procession;
    float u=a-.106*t-PI/6.;
    // Ultramarine vault, silken shafts of light, rose light on the horizon.
    vec2 sky=p*2.+vec2(.073*t,.27*sin(.4*t));
    float n=.56*mist(sky)+.27*mist(sky*2.7)+.17*mist(sky*6.);
    float shafts=.5+.25*cos(18.*u+3.*n)+.15*cos(47.*a+4.*n+t)+.10*sin(73.*a-t);
    vec3 c=mix(vec3(.017,.025,.127),vec3(.102,.254,.545),n);
    c+=vec3(.024,.205,.256)*glow(5.7*(r-.49))*(.38+shafts);
    c+=vec3(.54,.19,.197)*glow(6.1*(r-.8-.083*n));
    c+=vec3(.26,.175,.067)*glow(11.*(r-.84))*candlelight;
    c+=snow(p,19.,t*.22,1.)*.53;
    // Palace through the open bays, and the circling wooden figures.
    if(r>.38)c=garden(u,r,t,c);
    vec2 sector=fold(u,r,6.);
    vec2 q=vec2(sector.x,.684-sector.y)/.284;
    if(r>.38 && r<1.005) {
        float halo=length(q*vec2(1.82,.87));
        c+=vec3(.41,.208,.104)*glow(halo)*candlelight*smoothstep(.38,.46,r)*(1.-smoothstep(.94,1.004,r));
        if(abs(q.x)<.58 && abs(q.y)<1.08) {
            aa/=.284;
            guard(c,q,t);
            aa*=.284;
        }
    }
    if(r<.47)c=mix(chandelier(c,a,r,t),c,smoothstep(.377,.465,r));
    float away=smoothstep(.36,.53,r);
    float density=mix(.26,1.,away*smoothstep(.08,.172,abs(sector.x)));
    c+=flurry*density*(snow(p,8.2,t,2.)+.79*snow(p,3.8,t,3.));
    c*=1.-.21*smoothstep(.83,1.67,r);
    // Soft highlight knee preserves coloured haloes at projector white.
    vec3 hi=max(c-.81,vec3(0.));
    gl_FragColor=vec4(min(c,vec3(.81))+.19*hi/(.19+hi),1.);
}
