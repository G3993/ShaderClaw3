/*{
  "DESCRIPTION": "Express: glossy spheres in subway-line colours race along five weaving rails through an endless, gently bending tunnel of white tile, ribs and caged lamps. Speed smears the tiles into streaks. Bass swells the spheres and the lamps, highs glint the tile; a touch swells the spheres under the hand.",
  "CREDIT": "shader-line / Shades of New York swipe build (card V02). SDF ray march in a bent tunnel space, procedural running-bond tile, radial speed blur toward the vanishing point.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "travelSpeed", "LABEL": "Travel Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "raceSpeed",   "LABEL": "Race Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "curve",       "LABEL": "Tunnel Bend",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "weave",       "LABEL": "Rail Weave",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "ballSize",    "LABEL": "Sphere Size",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Spheres" },
    { "NAME": "lineColor",   "LABEL": "Line Colours",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Spheres" },
    { "NAME": "railColor1",  "LABEL": "Line 1 Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.32, 0.02, 1.0],       "GROUP": "Spheres" },
    { "NAME": "railColor2",  "LABEL": "Line 2 Colour",     "TYPE": "color", "DEFAULT": [0.0, 0.42, 0.08, 1.0],       "GROUP": "Spheres" },
    { "NAME": "railColor3",  "LABEL": "Line 3 Colour",     "TYPE": "color", "DEFAULT": [0.85, 0.03, 0.03, 1.0],      "GROUP": "Spheres" },
    { "NAME": "railColor4",  "LABEL": "Line 4 Colour",     "TYPE": "color", "DEFAULT": [0.0, 0.06, 0.62, 1.0],       "GROUP": "Spheres" },
    { "NAME": "trailGlow",   "LABEL": "Trails",            "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Spheres" },
    { "NAME": "streak",      "LABEL": "Speed Streaks",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.45, "GROUP": "Spheres" },
    { "NAME": "tileGloss",   "LABEL": "Tile Gloss",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Tunnel" },
    { "NAME": "tileBand",    "LABEL": "Black Tile Band",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Tunnel" },
    { "NAME": "tileColor",   "LABEL": "Tile Colour",       "TYPE": "color", "DEFAULT": [0.80, 0.77, 0.70, 1.0],      "GROUP": "Tunnel" },
    { "NAME": "haze",        "LABEL": "Haze",              "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Tunnel" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lampColor",   "LABEL": "Lamp Colour",       "TYPE": "color", "DEFAULT": [1.0, 0.74, 0.46, 1.0],       "GROUP": "Light" },
    { "NAME": "lampPower",   "LABEL": "Lamps",             "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camSway",     "LABEL": "Camera Sway",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.1,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",      "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_travelSpeed (TIME * travelSpeed)
#define ACC_raceSpeed (TIME * raceSpeed)
#define ACC_camSway (TIME * camSway)


// Pass 0: the tunnel in linear HDR (alpha = 1 on spheres, so the speed blur leaves them sharp).
// Last pass: blur toward the vanishing point (the motion streaks), tone map.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float RAD = 3.0;      // tunnel radius
const float LSP = 7.0;      // lamp and rib spacing
const float RAILY = -1.55;
const float FOCAL = 1.45;

float hash11(float x) { return fract(sin(x * 127.1 + 3.7) * 43758.5453); }
float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// the tunnel's centre line: everything is modelled in the straight space q = p.xy - cz(p.z)
vec2 cz(float z) { return curve * vec2(2.4 * sin(z * 0.043) + 1.1 * sin(z * 0.019 + 1.0), 0.4 * sin(z * 0.031)); }
float railX(float i, float z) { return (i - 2.0) * 0.86 + 0.2 * weave * sin(z * 0.17 + i * 1.7); }
float camZ() { return ACC_travelSpeed * 3.0; }
// where rail i's spheres are: offset along z and spacing
vec2 ballTrack(float i) {
    float h = hash11(i + 1.0);
    float o = camZ() + ACC_raceSpeed * 4.0 * (0.7 + 0.8 * h) + 1.3 * sin(ACC_raceSpeed * 1.1 * (0.6 + h) + i * 2.1) + h * 30.0;
    return vec2(o, 9.0 + 5.0 * hash11(i + 7.0));
}
vec3 lineCol(float i) {
    vec3 c = railColor1.rgb;                                          // orange
    c = mix(c, railColor2.rgb, step(0.5, i));                         // green
    c = mix(c, railColor3.rgb, step(1.5, i));                         // red
    c = mix(c, railColor4.rgb, step(2.5, i));                         // blue
    c = mix(c, vec3(0.95, 0.60, 0.0), step(3.5, i));                  // yellow
    return mix(vec3(dot(c, vec3(0.3, 0.5, 0.2))) * vec3(1.0, 0.95, 0.9) + 0.25, c, lineColor);
}

void camBasis(out vec3 ro, out vec3 f, out vec3 r, out vec3 u) {
    float z0 = camZ(), s = ACC_camSway;
    ro = vec3(cz(z0) + vec2(-0.43 + 0.25 * sin(s * 0.8), -0.62 + 0.18 * sin(s * 0.53 + 1.0)), z0);
    vec3 ta = vec3(cz(z0 + 8.0) + vec2(0.35, -0.85), z0 + 8.0);
    f = normalize(ta - ro);
    r = normalize(cross(vec3(0.03 * sin(s * 0.4), 1.0, 0.0), f));
    u = cross(f, r);
}

vec3 gTro, gTrd; float gTouchAmt;

float ballRadius(vec3 c) {
    vec3 v = c - gTro;
    float dl = length(cross(v, gTrd));
    return 0.37 * ballSize * (1.0 + 0.07 * audioReact * audioBass) * (1.0 + 0.55 * gTouchAmt * exp(-dl * dl * 1.6));
}

vec2 map(vec3 p) {
    vec2 q = p.xy - cz(p.z);
    float r = length(q);
    float d = RAD - r, id = 1.0;
    float zr = mod(p.z + 0.5 * LSP, LSP) - 0.5 * LSP;                  // ribs at z = k * LSP
    float rib = max(abs(zr) - 0.17, (RAD - 0.2) - r);
    if (rib < d) { d = rib; id = 2.0; }
    float zl = mod(p.z, LSP) - 0.5 * LSP;                              // lamps half way between ribs
    float lamp = length(vec3(q - vec2(0.0, RAD - 0.5), zl) * vec3(1.0, 0.8, 1.0)) - 0.2;
    if (lamp < d) { d = lamp; id = 3.0; }
    float pipe = length(q - vec2(0.75, RAD - 0.42)) - 0.07;            // conduit along the crown
    if (pipe < d) { d = pipe; id = 2.0; }
    float topY = -0.15;
    if (q.y > topY + 0.25) return vec2(min(d, q.y - topY), id);
    float zt = mod(p.z, 1.75) - 0.875;                                 // steel ties under the rails
    vec3 tb = abs(vec3(q.x, q.y - (RAILY - 0.2), zt)) - vec3(2.25, 0.07, 0.11);
    float tie = length(max(tb, 0.0)) + min(max(tb.x, max(tb.y, tb.z)), 0.0) - 0.015;
    if (tie < d) { d = tie; id = 4.0; }
    for (int i = ZERO; i < 5; i++) {
        float fi = float(i);
        vec2 rb = abs(q - vec2(railX(fi, p.z), RAILY)) - vec2(0.2, 0.035);
        float rail = length(max(rb, 0.0)) + min(max(rb.x, rb.y), 0.0) - 0.03;
        if (rail < d) { d = rail; id = 10.0 + fi; }
        vec2 bt = ballTrack(fi);
        float zc = bt.x + bt.y * floor((p.z - bt.x) / bt.y + 0.5);
        vec3 wc = vec3(cz(zc) + vec2(railX(fi, zc), RAILY), zc);
        float br = ballRadius(wc + vec3(0.0, 0.45, 0.0));
        float ball = length(vec3(q - vec2(railX(fi, zc), RAILY + 0.06 + br), p.z - zc)) - br;
        if (ball < d) { d = ball; id = 20.0 + fi; }
    }
    return vec2(d, id);
}
vec3 calcNormal(vec3 p) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 e = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += e * map(p + e * 0.003).x;
    }
    return normalize(n);
}

// what a glossy thing sees in the tunnel: warm tile, rows of lamp-lit tile squares overhead, dark below
vec3 envRefl(vec3 r) {
    float up = smoothstep(-0.1, 0.7, r.y);
    float a = atan(r.x, max(r.y, 0.05));
    float zc = r.z / max(length(r.xy), 0.2);
    float grid = smoothstep(0.06, 0.2, abs(sin(a * 8.0))) * smoothstep(0.06, 0.2, abs(sin(zc * 5.0)));
    float lampRow = pow(0.5 + 0.5 * cos(zc * 2.2), 6.0) * smoothstep(0.5, 0.0, abs(a));
    vec3 tile = tileColor.rgb * vec3(0.625, 0.5714, 0.5143) * (0.06 + 0.42 * up) * (0.35 + 0.65 * grid);
    return (tile + lampColor.rgb * lampRow * up * 2.2) * lampPower;
}

vec4 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    vec3 ro, f, r, u; camBasis(ro, f, r, u);
    vec3 rd = normalize(f * FOCAL + r * uv.x + u * uv.y);
    gTouchAmt = touchReact * max(mouseDown, pinchHold);
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    gTro = ro; gTrd = normalize(f * FOCAL + r * muv.x + u * muv.y);

    float t = 0.02; vec2 h = vec2(1.0, 0.0); bool hit = false;
    for (int i = ZERO; i < 90; i++) {
        h = map(ro + rd * t);
        if (h.x < 0.0015 * t) { hit = true; break; }
        t += h.x * 0.85;
        if (t > 70.0) break;
    }
    t = min(t, 70.0);
    vec3 p = ro + rd * t;
    vec3 n = calcNormal(p);
    vec2 q = p.xy - cz(p.z);
    float id = h.y;
    float fp = t / (RENDERSIZE.y * FOCAL);

    // material
    vec3 alb = vec3(0.5); float gloss = 0.3, metal = 0.0; vec3 emit = vec3(0.0); float isBall = 0.0;
    if (id < 1.5) {
        // running-bond tile on the wall: s runs around the tunnel, z along it
        float a = atan(q.x, -q.y);
        vec2 tu = vec2(p.z / 0.84, a * RAD / 0.42);
        float row = floor(tu.y);
        tu.x += 0.5 * mod(row, 2.0);
        vec2 tid = vec2(floor(tu.x), row);
        vec2 tf = fract(tu);
        float th = hash21(tid);
        vec2 ed = min(tf, 1.0 - tf) * vec2(0.84, 0.42);
        float gw = 0.012 + fp * 1.5;
        float grout = smoothstep(0.0, gw, min(ed.x, ed.y));
        float groutFade = 1.0 / (1.0 + fp * 60.0);
        float band = tileBand * step(abs(row + 0.5 - sign(a) * 13.0), 0.6) * step(0.5, mod(floor(tu.x), 2.0));
        alb = mix(tileColor.rgb * (0.86 + 0.14 * th), vec3(0.03, 0.035, 0.05), band);
        alb *= mix(1.0, 0.45 + 0.55 * grout, groutFade);
        // each tile sits a little crooked, so the lamp glints break up tile by tile
        vec3 tz = vec3(0.0, 0.0, 1.0), tx = normalize(cross(n, tz));
        n = normalize(n + (tx * (th - 0.5) + tz * (hash21(tid + 9.1) - 0.5)) * 0.07 * groutFade
                        + (tx * (0.5 - tf.y) + tz * (0.5 - tf.x)) * 0.05 * groutFade * (1.0 - grout));
        gloss = (0.75 + 0.25 * th) * tileGloss * (1.0 + 0.5 * audioReact * audioHigh);
    } else if (id < 2.5) { alb = vec3(0.16, 0.15, 0.14); gloss = 0.35; metal = 0.6; }
    else if (id < 3.5) {
        float cage = smoothstep(0.35, 0.5, abs(sin(atan(n.x, n.z) * 5.0))) * smoothstep(0.3, 0.45, abs(sin(n.y * 7.0)));
        emit = lampColor.rgb * lampPower * (1.0 + 0.35 * audioReact * audioBass) * (1.5 + 5.0 * cage); alb = vec3(0.1);
    }
    else if (id < 5.0) { alb = vec3(0.10, 0.10, 0.11); gloss = 0.5; metal = 0.8; }
    else {
        float fi = id < 15.0 ? id - 10.0 : id - 20.0;
        alb = lineCol(fi) * (id > 15.0 ? 1.0 : 0.55); gloss = 1.0;
        if (id > 15.0) isBall = 1.0;
        else {
            // the trail a sphere leaves glowing on its rail
            vec2 bt = ballTrack(fi);
            float ahead = fract((bt.x - p.z) / bt.y) * bt.y;
            emit = alb * trailGlow * 2.4 * exp(-ahead * 0.55) * smoothstep(0.0, 0.5, ahead) * (1.0 + 0.5 * audioReact * audioBass);
        }
    }

    // lamps: the four nearest light the point
    vec3 col = alb * vec3(0.035, 0.03, 0.028) * lampPower;
    float k0 = floor(p.z / LSP);
    float lampSwell = lampPower * (1.0 + 0.35 * audioReact * audioBass);
    float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
    vec3 spec = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        float zk = (k0 + float(i) - 1.0 + 0.5) * LSP;
        vec3 lp = vec3(cz(zk) + vec2(0.0, RAD - 0.55), zk);
        vec3 lv = lp - p; float ld = length(lv); lv /= ld;
        float att = 3.4 / (1.0 + ld * ld * 0.55);
        float nl = max(dot(n, lv), 0.0);
        col += alb * lampColor.rgb * nl * att * lampSwell * (1.0 - 0.7 * metal);
        vec3 hv = normalize(lv - rd);
        float sp = pow(max(dot(n, hv), 0.0), mix(30.0, 220.0, clamp(gloss, 0.0, 1.0)));
        spec += lampColor.rgb * sp * att * nl * lampSwell * gloss * 5.0;
    }
    vec3 F0 = mix(vec3(0.05), alb, metal);
    col += spec * (F0 + (1.0 - F0) * fre) * 11.0;
    col += envRefl(reflect(rd, n)) * (F0 * 1.2 + fre * 0.9) * gloss * (id > 5.0 ? 1.6 : 0.5);

    // occlusion: a few taps along the normal
    float ao = 0.0;
    for (int i = ZERO; i < 3; i++) { float hd = 0.08 + 0.16 * float(i); ao += (hd - map(p + n * hd).x) / hd; }
    col *= clamp(1.0 - 0.35 * ao, 0.25, 1.0);
    // below the rails it falls away into the dark
    col *= mix(1.0, smoothstep(-2.9, -1.5, q.y), step(id, 1.5) * 0.85 + 0.0);

    // coloured light off the racing spheres smeared along the tiles
    if (id < 1.5) {
        float tierow = hash11(floor(atan(q.x, -q.y) * RAD / 0.42));
        for (int i = ZERO; i < 5; i++) {
            float fi = float(i);
            vec2 bt = ballTrack(fi);
            float ahead = fract((bt.x - p.z) / bt.y) * bt.y;
            float near = min(ahead, bt.y - ahead);
            vec2 dq = q - vec2(railX(fi, p.z), RAILY + 0.4);
            float w = exp(-dot(dq, dq) * 0.16) * (exp(-ahead * 0.35) + exp(-near * near * 0.8));
            col += lineCol(fi) * w * trailGlow * 0.55 * (0.35 + 0.65 * tierow) * (1.0 + 0.6 * audioReact * audioBass);
        }
    }
    col += emit;

    // warm haze down the tunnel
    float fogT = 1.0 - exp(-t * 0.022 * haze);
    vec3 fogCol = (lampColor.rgb * 0.55 + vec3(0.18, 0.17, 0.16)) * lampPower * 0.42;
    col = mix(col, fogCol, fogT);
    // glow around the lamps in the haze
    float kc = floor(ro.z / LSP);
    for (int i = ZERO; i < 7; i++) {
        float zk = (kc + float(i) + 0.5) * LSP;
        vec3 lp = vec3(cz(zk) + vec2(0.0, RAD - 0.5), zk);
        vec3 v = lp - ro; float tl = dot(v, rd);
        float dl = length(v - rd * tl);
        float vis = smoothstep(-0.5, 0.5, t - tl) * step(0.0, tl);
        col += lampColor.rgb * lampSwell * vis * haze * (0.012 / (dl * dl + 0.03)) * exp(-tl * 0.02);
    }
    return vec4(col, isBall);
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = renderScene(gl_FragCoord.xy);
    } else {
        vec2 uv = isf_FragNormCoord;
        // the vanishing point: a far point of the tunnel, projected
        vec3 ro, f, r, u; camBasis(ro, f, r, u);
        float zf = ro.z + 26.0;
        vec3 v = vec3(cz(zf) + vec2(0.0, -0.4), zf) - ro;
        vec2 vp = 0.5 + 0.5 * vec2(dot(v, r), dot(v, u)) / dot(v, f) * FOCAL * vec2(RENDERSIZE.y / RENDERSIZE.x, 1.0);
        vec4 c0 = texture(sceneBuf, uv);
        vec2 dv = vp - uv;
        float amt = streak * 0.16 * (1.0 - c0.a) * smoothstep(0.05, 0.75, length(dv * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0)));
        amt *= 0.35 + 0.65 * smoothstep(0.0, 0.6, travelSpeed + raceSpeed);
        vec3 acc = c0.rgb; float ws = 1.0;
        float jit = ign(gl_FragCoord.xy);
        for (int i = ZERO; i < 16; i++) {
            float k = (float(i) + 0.5 + 0.6 * (jit - 0.5)) / 16.0;
            vec4 s = texture(sceneBuf, uv + dv * amt * k);
            float w = 1.0 - 0.6 * k;
            acc += s.rgb * w; ws += w;
        }
        vec3 col = acc / ws * exposure;
        vec2 vg = uv - 0.5;
        col *= 1.0 - 0.5 * dot(vg, vg);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
