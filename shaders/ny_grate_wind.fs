/*{
  "DESCRIPTION": "Grate Wind: ribbons of street grate, each with a safety-orange stripe and a chrome lip, rolling in slow waves over a furnace-orange glow. Hot air rises through the slots as lit haze. Wave Height 0 lays it flat like a real sidewalk grate; Heat 0 leaves cold black iron and chrome. Bass lifts the waves and the glow; a finger presses the ribbons down and the heat pushes up around it.",
  "CREDIT": "shader-line / Shades of New York: SDF ray march of wave-bent slabs with repeated slot cuts, analytic studio environment for the chrome, short volumetric pass for the updraft (two-octave advected noise). After swipe card 027B.",
  "CATEGORIES": ["Generator", "Shades of New York", "Street", "3D"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "waveAmp",    "LABEL": "Wave Height",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Scene" },
    { "NAME": "waveLen",    "LABEL": "Wave Length",       "TYPE": "float", "MIN": 0.4, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "waveSpeed",  "LABEL": "Wave Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "travel",     "LABEL": "Travel Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "slotSize",   "LABEL": "Slot Size",         "TYPE": "float", "MIN": 0.3, "MAX": 1.4, "DEFAULT": 1.0,  "GROUP": "Grate" },
    { "NAME": "orangeBand", "LABEL": "Orange Stripe",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Grate" },
    { "NAME": "chromeBand", "LABEL": "Chrome Lip",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Grate" },
    { "NAME": "stripeColor","LABEL": "Stripe Colour",     "TYPE": "color", "DEFAULT": [0.95, 0.20, 0.01, 1.0],      "GROUP": "Grate" },
    { "NAME": "chromeColor","LABEL": "Chrome Colour",     "TYPE": "color", "DEFAULT": [0.78, 0.80, 0.84, 1.0],      "GROUP": "Grate" },
    { "NAME": "heat",       "LABEL": "Heat Glow",         "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Updraft" },
    { "NAME": "haze",       "LABEL": "Rising Haze",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Updraft" },
    { "NAME": "updraft",    "LABEL": "Updraft Speed",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.5,  "GROUP": "Updraft" },
    { "NAME": "tint",       "LABEL": "Heat Colour",       "TYPE": "color", "DEFAULT": [1.0, 0.36, 0.03, 1.0],       "GROUP": "Updraft" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "studio",     "LABEL": "Studio Light",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "keyColor",   "LABEL": "Studio Light Colour","TYPE": "color", "DEFAULT": [1.0, 0.98, 0.95, 1.0],      "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camPitch",   "LABEL": "Camera Pitch",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.36, "GROUP": "Camera" },
    { "NAME": "camYaw",     "LABEL": "Camera Turn",       "TYPE": "float", "MIN": -1.0,"MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Camera" },
    { "NAME": "camDist",    "LABEL": "Camera Distance",   "TYPE": "float", "MIN": 3.0, "MAX": 12.0,"DEFAULT": 4.8,  "GROUP": "Camera" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale","LABEL": "Render Scale",      "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_waveSpeed (TIME * waveSpeed)
#define ACC_travel (TIME * travel)
#define ACC_updraft (TIME * updraft)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float PITCH = 2.3;       // ribbon spacing in x
const float HALFW = 1.06;      // ribbon half width
const float TH = 0.055;        // slab half thickness

float gId, gXl;                // which ribbon was nearest, and the position across it
float gT, gAmp, gPress;
vec2 gTouch;

float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float hash31(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float vn3(vec3 p) {
    vec3 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash31(i), hash31(i + vec3(1.0, 0.0, 0.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 0.0)), hash31(i + vec3(1.0, 1.0, 0.0)), f.x), f.y),
               mix(mix(hash31(i + vec3(0.0, 0.0, 1.0)), hash31(i + vec3(1.0, 0.0, 1.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 1.0)), hash31(i + vec3(1.0, 1.0, 1.0)), f.x), f.y), f.z);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// height of ribbon `id` at z, and its slope; neighbours run out of phase so the field reads as a weave
vec2 ribbonH(vec2 xz, float id) {
    float k = 0.95 / waveLen;
    float ph = id * 2.2 + gT;
    float a = waveAmp * gAmp;
    float h = a * (0.85 * sin(xz.y * k + ph) + 0.22 * sin(xz.y * k * 0.41 - ph * 0.7 + 1.3));
    float dh = a * (0.85 * k * cos(xz.y * k + ph) + 0.22 * k * 0.41 * cos(xz.y * k * 0.41 - ph * 0.7 + 1.3));
    // a finger presses the ribbons down
    vec2 dv = xz - gTouch; float e = gPress * 0.75 * exp(-dot(dv, dv) * 0.35);
    h -= e; dh += e * 0.7 * dv.y;
    return vec2(h, dh);
}

float slab(vec3 p, float id, out float xl) {
    xl = p.x - id * PITCH;
    vec2 hh = ribbonH(p.xz, id);
    float lip = 0.035 * chromeBand * smoothstep(0.66, 0.78, xl) * smoothstep(HALFW, HALFW - 0.10, xl);
    float dy = (abs(p.y - hh.x - lip * 0.5) - TH - lip * 0.5) / sqrt(1.0 + hh.y * hh.y);
    float dx = abs(xl) - HALFW;
    float d = max(dy, dx);
    d = min(d, 0.0) + length(max(vec2(dy, dx), 0.0)) - 0.012;
    // slots: two columns in the iron part
    float sx = abs(abs(xl + 0.40) - 0.31) - 0.235;
    float sz = abs(mod(p.z, 0.40) - 0.20) - 0.105 * slotSize;
    float slot = max(sx, sz) + 0.02;
    slot = min(slot, 0.0) + length(max(vec2(sx, sz) + 0.02, 0.0)) - 0.02;
    return max(d, -slot);
}

float map(vec3 p) {
    float id = floor(p.x / PITCH + 0.5);
    float xa, xb;
    float da = slab(p, id, xa);
    float side = (p.x - id * PITCH) > 0.0 ? 1.0 : -1.0;
    float db = slab(p, id + side, xb);
    if (da < db) { gId = id; gXl = xa; return da * 0.8; }
    gId = id + side; gXl = xb; return db * 0.8;
}

vec3 calcNormal(vec3 p) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 e = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += e * map(p + e * 0.003);
    }
    return normalize(n);
}
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.05;
    for (int i = ZERO; i < 12; i++) { float h = map(ro + rd * t); res = min(res, 7.0 * h / t); t += clamp(h, 0.05, 0.4); if (res < 0.01 || t > 3.0) break; }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, s = 1.0;
    for (int i = ZERO; i < 4; i++) { float h = 0.04 + 0.13 * float(i); o += (h - map(p + n * h)) * s; s *= 0.7; }
    return clamp(1.0 - 1.5 * o, 0.0, 1.0);
}

// a studio: black room, one big soft key, a grid of ceiling panels for the chrome to drink
vec3 studioEnv(vec3 d, vec3 hot) {
    vec3 col = vec3(0.004);
    if (d.y > 0.0) {
        vec2 q = d.xz / (d.y + 0.25);
        float panel = smoothstep(0.42, 0.34, abs(fract(q.x * 0.55 + 0.2) - 0.5)) * smoothstep(0.46, 0.40, abs(fract(q.y * 0.35) - 0.5));
        col += keyColor.rgb * panel * 1.5 * studio * smoothstep(0.0, 0.25, d.y);
        col += vec3(1.0) * 3.0 * studio * pow(max(dot(d, normalize(vec3(-0.45, 0.8, -0.4))), 0.0), 24.0);
    }
    col += hot * (0.015 + 0.8 * smoothstep(0.05, -0.7, d.y));                // the furnace underneath
    return col;
}

vec3 renderScene(vec2 fragCoord, vec2 res) {
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    float bass = audioReact * audioBass, hi = audioReact * audioHigh;
    gT = ACC_waveSpeed * 1.6;
    gAmp = 1.0 + 0.22 * bass;
    gPress = touchReact * max(mouseDown, pinchHold);
    vec3 hot = tint.rgb * heat * (1.0 + 0.35 * bass);

    // camera
    float pitch = mix(0.25, 1.45, camPitch), yaw = camYaw * 1.1;
    vec3 ta = vec3(0.0, 0.0, ACC_travel * 1.5);
    vec3 ro = ta + camDist * vec3(sin(yaw) * cos(pitch), sin(pitch), -cos(yaw) * cos(pitch));
    vec3 fw = normalize(ta - ro), rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw)), up = cross(fw, rt);
    vec3 rd = normalize(uv.x * rt + uv.y * up + 1.6 * fw);
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 mrd = normalize(muv.x * rt + muv.y * up + 1.6 * fw);
    gTouch = ro.xz + mrd.xz * (-ro.y / min(mrd.y, -0.05));

    // march only inside the slab of space the ribbons can occupy
    float top = waveAmp * 1.35 + 0.25, bot = -waveAmp * 1.35 - 0.9 - gPress;
    float t0 = (rd.y < -1e-3) ? max((top - ro.y) / rd.y, 0.0) : 0.0;
    float t = t0, d = 0.0; bool hit = false, under = false;
    for (int i = ZERO; i < 72; i++) {
        vec3 p = ro + rd * t;
        if (p.y < bot) { under = true; break; }
        d = map(p);
        if (d < 0.0015 * t) { hit = true; break; }
        t += d;
        if (t > 60.0) break;
    }
    vec3 col = vec3(0.0);
    float fogD = t;
    if (hit) {
        float id = gId, xl = gXl;
        vec3 p = ro + rd * t, n = calcNormal(p);
        vec3 L = normalize(vec3(-0.45, 0.8, -0.4));
        float ao = calcAO(p, n), sh = softShadow(p + n * 0.02, L);
        float lod = exp(-t * 0.05);
        // which material across the ribbon: iron, orange paint, chrome lip
        float mOrange = smoothstep(0.30, 0.33, xl) * smoothstep(0.72, 0.69, xl) * orangeBand;
        float mChrome = smoothstep(0.69, 0.72, xl) * chromeBand;
        vec2 sp = vec2(xl, p.z);
        float grit = vn(sp * 55.0), grit2 = vn(sp * 14.0 + id * 7.0);
        vec3 nn = normalize(n + (vec3(vn(sp * 55.0 + 3.0), 0.0, vn(sp * 55.0 + 9.0)) - 0.5) * 0.35 * lod * (1.0 - mChrome));
        float dif = max(dot(nn, L), 0.0) * sh;
        vec3 hv = normalize(L - rd);
        float cosv = clamp(dot(nn, -rd), 0.0, 1.0);
        float fre = pow(1.0 - cosv, 5.0);
        vec3 keyC = keyColor.rgb * 1.7 * studio;
        // cast iron: near black, sparkling grit
        vec3 iron = vec3(0.016, 0.016, 0.018) * (0.6 + 0.9 * grit2) * (dif * keyC + 0.04);
        iron += keyC * pow(max(dot(nn, hv), 0.0), 40.0) * dif * 0.10 * (0.3 + 1.6 * smoothstep(0.65, 0.9, grit) * lod);
        iron += studioEnv(reflect(rd, nn), hot) * (0.03 + 0.25 * fre);
        // safety orange paint, worn
        float wear = smoothstep(0.62, 0.8, vn(sp * vec2(9.0, 2.5) + id * 3.0) * 0.6 + grit * 0.4) * lod;
        vec3 paint = mix(stripeColor.rgb, vec3(0.03), wear * 0.85);
        vec3 orangeC = paint * (dif * keyC * 0.55 + 0.05) + keyC * pow(max(dot(nn, hv), 0.0), 90.0) * dif * 0.35 * (1.0 - wear);
        orangeC += studioEnv(reflect(rd, nn), hot) * (0.04 + 0.5 * fre) * (1.0 - wear);
        // chrome: all reflection
        vec3 chrome = studioEnv(reflect(rd, n), hot) * mix(chromeColor.rgb, vec3(1.0), fre) * (0.5 + 0.5 * ao);
        chrome += keyC * pow(max(dot(n, hv), 0.0), 300.0) * sh * 1.5;
        col = mix(iron, orangeC, mOrange);
        col = mix(col, chrome, mChrome);
        // the heat from below: undersides and slot walls glow, tops catch a little
        float below = max(-n.y, 0.0) + 0.5 * (1.0 - abs(n.y));
        col += hot * vec3(1.0, 0.7, 0.5) * below * (0.34 - 0.18 * mChrome) * (0.35 + 0.65 * ao);
        col *= 0.3 + 0.7 * ao;
    } else if (under) {
        // looked straight through a slot or past an edge into the furnace
        t = (bot - ro.y) / rd.y;                                                          // land exactly on the furnace floor
        vec3 p = ro + rd * t;
        float nz = vn3(vec3(p.xz * 0.8, ACC_updraft * 0.4)) * 0.6 + vn3(vec3(p.xz * 2.6 + 4.0, ACC_updraft * 0.7)) * 0.4;
        float ember = smoothstep(0.35, 0.75, nz);
        col = heat * (1.0 + 0.35 * bass) * mix(0.30 * pow(max(tint.rgb, 0.0), vec3(2.65)), tint.rgb * vec3(1.0, 0.8, 0.6), ember) * (0.04 + 0.5 * ember * ember) * (1.0 + 0.5 * hi * smoothstep(0.6, 0.9, vn(p.xz * 6.0)));
        // a finger lets more heat through
        vec2 dv = p.xz - gTouch; col *= 1.0 + 1.5 * gPress * exp(-dot(dv, dv) * 0.3);
    } else {
        col = vec3(0.003);
    }

    // rising haze, lit from below: twelve samples between the top of the ribbons and the hit
    float tEnd = min(t, 40.0);
    float tA = max(t0 - 3.0, 0.0);
    float stepL = (tEnd - tA) / 9.0;
    float jit = ign(fragCoord);
    vec3 hz = vec3(0.0); float trans = 1.0;
    float rise = ACC_updraft * 1.3;
    for (int i = ZERO; i < 9; i++) {
        vec3 p = ro + rd * (tA + (float(i) + jit) * stepL);
        vec3 q = vec3(p.x * 0.9, p.y * 0.55 - rise, p.z * 0.9);
        q.xz += 0.35 * vec2(sin(p.y * 1.3 + rise * 0.7), cos(p.y * 1.1 - rise * 0.5));          // the column sways as it climbs
        float n1 = vn3(q * 1.3) * 0.65 + vn3(q * 3.1 + 5.0) * 0.35;
        float dens = smoothstep(0.56, 0.86, n1);
        float hgt = p.y + waveAmp + 0.6;                                                  // height above the furnace
        vec2 dv = p.xz - gTouch;
        float boost = 1.0 + 2.0 * gPress * exp(-dot(dv, dv) * 0.25);
        dens *= exp(-max(hgt, 0.0) * 0.55) * smoothstep(-1.2, 0.2, hgt) * haze * boost;
        float a = 1.0 - exp(-dens * stepL * 0.55);
        hz += trans * a * hot * vec3(1.0, 0.75, 0.6) * (0.32 + 0.45 * exp(-max(hgt, 0.0) * 1.2));
        trans *= 1.0 - a * 0.55;
    }
    col = col * trans + hz;
    // distance falls to black
    col *= exp(-max(fogD - camDist, 0.0) * 0.045);
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy, RENDERSIZE), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        vec2 c = uv - 0.5;
        col *= 1.0 - 0.8 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
