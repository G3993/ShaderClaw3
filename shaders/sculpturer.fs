/*{
  "DESCRIPTION": "Sculpturer — a block of Carrara marble on a plinth is cut from the top down by four coloured lasers (red, cyan, green, violet) riding a gantry, revealing the Statue of Liberty inside. The cut front descends layer by layer with molten craters, glowing fresh-cut edges, spark sprays and stone chunks breaking off and tumbling to the floor. A particle field is born from the statue itself: the moment the stone over a patch of her skin is cut away, motes lift off it in that laser's colour, cool to marble white and drift upward; the rest of the skin glitters with the highs. When she is free the lasers converge on the torch, it ignites, embers rise and copper-green patina climbs up from the base, then the block grows back and the cut starts again. Bass drives laser power and the crater glow, beats kick the sparks and particles, highs make the skin glitter. From the Sculpturer web scene (sculpturer.vercel.app).",
  "CREDIT": "Easel / ShaderClaw house shader, 2026-11-26 — original. Statue: Lu's statue_of_liberty.glb baked to a signed distance field (sculpturer_liberty.png, 61x148x54 voxels as z-slices).",
  "CATEGORIES": ["Generator", "3D", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "carveTime",    "LABEL": "Carve Time (s)",   "TYPE": "float", "AUDIO": false, "MIN": 8.0,  "MAX": 120.0, "DEFAULT": 26.0, "GROUP": "Sequence" },
    { "NAME": "revealTime",   "LABEL": "Reveal Hold (s)",  "TYPE": "float", "AUDIO": false, "MIN": 3.0,  "MAX": 60.0,  "DEFAULT": 11.0, "GROUP": "Sequence" },
    { "NAME": "scrub",        "LABEL": "Manual Progress (−1 = auto)", "TYPE": "float", "AUDIO": false, "MIN": -1.0, "MAX": 1.0, "DEFAULT": -1.0, "GROUP": "Sequence" },
    { "NAME": "laserPower",   "LABEL": "Laser Power",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Lasers" },
    { "NAME": "beamWidth",    "LABEL": "Beam Width",       "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0, "GROUP": "Lasers" },
    { "NAME": "laserCol1",    "LABEL": "Laser 1",          "TYPE": "color", "DEFAULT": [1.0, 0.07, 0.04, 1.0], "GROUP": "Lasers" },
    { "NAME": "laserCol2",    "LABEL": "Laser 2",          "TYPE": "color", "DEFAULT": [0.05, 0.75, 1.0, 1.0], "GROUP": "Lasers" },
    { "NAME": "laserCol3",    "LABEL": "Laser 3",          "TYPE": "color", "DEFAULT": [0.2, 1.0, 0.25, 1.0],  "GROUP": "Lasers" },
    { "NAME": "laserCol4",    "LABEL": "Laser 4",          "TYPE": "color", "DEFAULT": [0.7, 0.15, 1.0, 1.0],  "GROUP": "Lasers" },
    { "NAME": "particleAmt",  "LABEL": "Statue Particles", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Particles" },
    { "NAME": "particleRise", "LABEL": "Particle Rise",    "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Particles" },
    { "NAME": "glitter",      "LABEL": "Skin Glitter",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Particles" },
    { "NAME": "sparkAmt",     "LABEL": "Sparks",           "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Particles" },
    { "NAME": "debrisAmt",    "LABEL": "Falling Chunks",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Particles" },
    { "NAME": "patina",       "LABEL": "Patina on Reveal", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Look" },
    { "NAME": "torchFire",    "LABEL": "Torch Fire",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Look" },
    { "NAME": "exposure",     "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.5, "DEFAULT": 1.0, "GROUP": "Look" },
    { "NAME": "showRig",      "LABEL": "Gantry Rings",     "TYPE": "bool",  "DEFAULT": true, "GROUP": "Look" },
    { "NAME": "orbitSpeed",   "LABEL": "Orbit Speed",      "TYPE": "float", "AUDIO": false, "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.18, "GROUP": "Camera" },
    { "NAME": "camAngle",     "LABEL": "Camera Angle",     "TYPE": "float", "AUDIO": false, "MIN": -3.1416, "MAX": 3.1416, "DEFAULT": 0.35, "GROUP": "Camera" },
    { "NAME": "camDist",      "LABEL": "Distance",         "TYPE": "float", "AUDIO": false, "MIN": 1.6, "MAX": 6.0, "DEFAULT": 3.7, "GROUP": "Camera" },
    { "NAME": "camHeight",    "LABEL": "Height",           "TYPE": "float", "AUDIO": false, "MIN": -0.6, "MAX": 1.8, "DEFAULT": 0.45, "GROUP": "Camera" },
    { "NAME": "audioReact",   "LABEL": "Audio React",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.85, "GROUP": "Audio Reactivity" },
    { "NAME": "bgColor",      "LABEL": "Background",       "TYPE": "color", "DEFAULT": [0.012, 0.012, 0.016, 1.0], "GROUP": "Background" },
    { "NAME": "transparentBg","LABEL": "Transparent BG",   "TYPE": "bool",  "DEFAULT": false, "GROUP": "Background" }
  ],
  "IMPORTED": {
    "sdfTex": { "PATH": "sculpturer_liberty.png" }
  }
}*/

// ─────────────────────────────────────────────────────────────────────────
// Sculpturer — single pass raymarch. Units are the web scene's block-local
// frame: the marble block is a rounded box ±(0.46, 0.80, 0.42), the statue
// stands on a base slab at y = -0.66, torch tip at (-0.2406, 0.745, 0.136).
// The carve is a pure function of time (no buffers), so it scrubs cleanly.
// ─────────────────────────────────────────────────────────────────────────

#define PI  3.14159265359
#define TAU 6.28318530718

float h11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float h13(vec3 p)  { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
vec3  h33(vec3 p)  { p = fract(p * vec3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return fract((p.xxy + p.yxx) * p.zyx); }
float vn3(vec3 x) {
    vec3 i = floor(x), f = fract(x); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(h13(i), h13(i + vec3(1, 0, 0)), f.x), mix(h13(i + vec3(0, 1, 0)), h13(i + vec3(1, 1, 0)), f.x), f.y),
               mix(mix(h13(i + vec3(0, 0, 1)), h13(i + vec3(1, 0, 1)), f.x), mix(h13(i + vec3(0, 1, 1)), h13(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}
float fbm3(vec3 p) { float a = 0.5, s = 0.0; for (int i = 0; i < 4; i++) { s += a * vn3(p); p = p * 2.03 + 7.1; a *= 0.5; } return s; }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

// ── audio (soft knees + idle floors so it is alive in silence) ──────────
float gBass, gMid, gHigh, gBeat;
void readAudio() {
    float k = audioReact;
    gBass = smoothstep(0.04, 0.85, audioBass) * k;
    gMid  = smoothstep(0.06, 0.85, audioMid) * k;
    gHigh = smoothstep(0.06, 0.9, audioHigh) * k;
    gBeat = clamp(audioBeatPulse, 0.0, 1.0) * k;
}

vec3 laserCol(float i) {
    if (i < 0.5) return laserCol1.rgb;
    if (i < 1.5) return laserCol2.rgb;
    if (i < 2.5) return laserCol3.rgb;
    return laserCol4.rgb;
}

// ── statue SDF atlas ─────────────────────────────────────────────────────
const vec3  A_LO = vec3(-0.31264530, -0.71, -0.27669234);
const vec3  A_N  = vec3(61.0, 148.0, 54.0);
const float A_VOX = 0.0105, A_RANGE = 0.12;
const float A_TW = 63.0, A_TH = 150.0, A_COLS = 12.0, A_W = 756.0, A_H = 750.0;
const vec3  A_C = vec3(0.0, 0.06, 0.0);
const vec3  A_HALF = vec3(0.315, 0.776, 0.279);
float gFlip;

float atl(vec2 xy, float k) {
    float tx = mod(k, A_COLS), ty = floor(k / A_COLS);
    float px = tx * A_TW + 1.0 + xy.x + 0.5;
    float py = ty * A_TH + 1.0 + xy.y + 0.5;
    float v = gFlip > 0.5 ? py / A_H : 1.0 - py / A_H;
    return texture2D(sdfTex, vec2(px / A_W, v)).r;
}
float statue(vec3 p) {
    vec3 q = abs(p - A_C) - A_HALF;
    float bd = length(max(q, 0.0));
    if (bd > 0.04) return bd + 0.02;
    vec3 g = (p - A_LO) / A_VOX;
    vec3 gc = clamp(g, vec3(0.0), A_N - 1.0);
    float outside = length(g - gc) * A_VOX;
    float k0 = floor(gc.z), k1 = min(k0 + 1.0, A_N.z - 1.0);
    float r = mix(atl(gc.xy, k0), atl(gc.xy, k1), gc.z - k0);
    return (r - 0.5) * 2.0 * A_RANGE + outside;
}

// ── timeline ─────────────────────────────────────────────────────────────
const float H_TOP = 0.9, H_BOT = -0.69, REFORM = 1.8, IGNITE = 2.2;
const vec3 TORCH = vec3(-0.2406, 0.745, 0.136);
float gFront, gPhase, gRevT, gCarveK, gPatina, gFire, gRing1Y;   // gPhase: 0 carve, 1 reveal, 2 reform

float frontAt(float tc) {
    if (tc < carveTime) { float k = tc / carveTime; return mix(H_TOP, H_BOT, k * (0.85 + 0.15 * k)); }
    if (tc < carveTime + revealTime) return H_BOT;
    float k = clamp((tc - carveTime - revealTime) / REFORM, 0.0, 1.0);
    return mix(H_BOT, H_TOP, k * k * (3.0 - 2.0 * k));
}
void timeline() {
    float cyc = carveTime + revealTime + REFORM;
    float tc = scrub >= 0.0 ? scrub * (carveTime + revealTime) : mod(TIME, cyc);
    gFront = frontAt(tc);
    gPhase = tc < carveTime ? 0.0 : (tc < carveTime + revealTime ? 1.0 : 2.0);
    gRevT = tc - carveTime;
    gCarveK = clamp(tc / carveTime, 0.0, 1.0);
    float ign = gPhase > 0.5 && gPhase < 1.5 ? smoothstep(IGNITE, IGNITE + 0.5, gRevT) : 0.0;
    gFire = ign * torchFire;
    gPatina = gPhase > 0.5 && gPhase < 1.5 ? clamp((gRevT - IGNITE - 0.5) / 6.0, 0.0, 1.0) * patina : 0.0;
    gRing1Y = clamp(gFront + 0.32, -0.45, 1.55);
}

// ── lasers ───────────────────────────────────────────────────────────────
vec3 gE[4]; vec3 gH[4]; float gP[4];
float baseFront(vec2 xz) {
    return gFront + 0.045 * vn3(vec3(xz * 7.0, gFront * 5.0)) + 0.022 * vn3(vec3(xz * 19.0, gFront * 9.0)) - 0.035;
}
void setupLasers() {
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        bool top = i < 2;
        float R = top ? 1.35 : 1.65;
        float y = top ? 1.95 : gRing1Y;
        float a = fi * 1.5708 + 0.3 + TIME * (top ? 0.22 : -0.17);
        gE[i] = vec3(cos(a) * R, y + 0.05 * sin(TIME * 0.4 + fi), sin(a) * R);
        // sweep the cut front, like roughing passes
        float s = TIME * (0.55 + 0.12 * fi);
        vec2 xz = vec2(0.39 * sin(s + fi * 1.9 + 1.4 * sin(TIME * 0.29 + fi)),
                       0.35 * sin(TIME * (0.43 + 0.09 * fi) + fi * 0.8));
        vec3 H = vec3(xz.x, baseFront(xz) - 0.02, xz.y);
        float pw = (0.28 + 0.85 * gBass + 0.45 * gBeat) * laserPower;
        if (gPhase > 0.5) {
            // reveal: converge on the torch, then shut down; reform: off
            H = TORCH + vec3(0.012 * sin(TIME * 9.0 + fi), 0.015 * cos(TIME * 7.0 + fi), 0.0);
            pw = gPhase < 1.5 ? (0.6 + 0.5 * gRevT) * laserPower * (1.0 - smoothstep(IGNITE - 0.1, IGNITE + 0.25, gRevT)) : 0.0;
        }
        gH[i] = H; gP[i] = pw;
    }
}

// ── scene SDF ────────────────────────────────────────────────────────────
float sdBox(vec3 p, vec3 b) { vec3 q = abs(p) - b; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0); }
float sdRoundBox(vec3 p, vec3 b, float r) { vec3 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r; }
float sdTorus(vec3 p, float R, float r) { return length(vec2(length(p.xz) - R, p.y)) - r; }

float frontH(vec2 xz) {
    float h = baseFront(xz);
    if (gPhase < 0.5) {
        for (int i = 0; i < 4; i++) {            // molten craters under each beam
            vec2 d = xz - gH[i].xz;
            h -= 0.045 * gP[i] * exp(-dot(d, d) / 0.0018);
        }
    }
    return h;
}
// falling chunks: spawned at the cut edge, thrown outward, bounce on the plinth/floor
const float DEB_P = 2.4;
vec4 debris(float j, out mat2 R1, out mat2 R2) {
    float off = j / 6.0 * DEB_P;
    float tau = mod(TIME + off, DEB_P);
    float id = floor((TIME + off) / DEB_P) * 7.0 + j;
    float th = h11(id * 1.7) * TAU;
    vec2 dir = vec2(cos(th), sin(th));
    float ex = 0.46 / max(abs(dir.x), 1e-3), ez = 0.42 / max(abs(dir.y), 1e-3);
    vec2 edge = dir * min(ex, ez) * 0.92;
    float cycTime = carveTime + revealTime + REFORM;
    float tc0 = scrub >= 0.0 ? scrub * (carveTime + revealTime) : mod(TIME - tau, cycTime);
    float y0 = frontAt(tc0) - 0.04;
    float sz = (0.025 + 0.04 * h11(id * 3.1)) * debrisAmt;
    if (tc0 > carveTime * 0.97 || y0 < -0.6 || sz < 0.004) return vec4(0.0, -9.0, 0.0, 0.0);
    vec2 v = dir * (0.35 + 0.4 * h11(id * 5.3));
    vec3 p = vec3(edge + v * tau, y0 + (0.5 + 0.4 * h11(id * 2.2)) * tau - 2.4 * tau * tau);
    bool onPl = abs(p.x) < 0.62 && abs(p.z) < 0.58;
    float fl = onPl ? -0.8 : -1.4;
    p.y = max(p.y, fl + sz);
    sz *= 1.0 - smoothstep(DEB_P * 0.65, DEB_P, tau);
    R1 = rot(tau * (2.0 + 3.0 * h11(id)));
    R2 = rot(tau * (1.5 + 2.0 * h11(id * 9.0)));
    return vec4(p, sz);
}

float gD[6]; vec4 gDP[6]; mat2 gR1[6]; mat2 gR2[6];
void setupDebris() {
    for (int j = 0; j < 6; j++) {
        mat2 a, b;
        gDP[j] = debris(float(j), a, b);
        if (gPhase > 0.5) gDP[j].w = 0.0;
        gR1[j] = a; gR2[j] = b;
    }
}

vec2 map(vec3 p) {
    vec2 res = vec2(p.y + 1.4, 0.0);                                   // floor
    float pl = sdBox(p - vec3(0.0, -1.1, 0.0), vec3(0.62, 0.3, 0.58)) - 0.01;
    if (pl < res.x) res = vec2(pl, 1.0);                               // plinth
    if (showRig) {
        float rg = min(sdTorus(p - vec3(0.0, 1.95, 0.0), 1.35, 0.016), sdTorus(p - vec3(0.0, gRing1Y, 0.0), 1.65, 0.018));
        vec2 q = vec2(abs(p.x), abs(p.z)) - vec2(1.167);
        rg = min(rg, max(length(q) - 0.016, abs(p.y - 0.3) - 1.7));
        if (rg < res.x) res = vec2(rg, 2.0);
    }
    // marble block, cut top-down; the base slab below y=-0.66 always stays
    float bx = sdRoundBox(p, vec3(0.46, 0.8, 0.42), 0.012);
    if (bx < 0.25) {
        float fh = frontH(p.xz);
        float scar = smoothstep(0.22, 0.0, fh - p.y) * 0.012 * vn3(p * 16.0);
        float st = max(bx + scar, min(p.y - fh, p.y + 0.66));
        if (st < res.x) res = vec2(st, 3.0);
    } else res.x = min(res.x, bx);
    float sd = statue(p);
    if (sd < res.x) res = vec2(sd, 4.0);
    for (int j = 0; j < 6; j++) {
        vec4 D = gDP[j];
        if (D.w <= 0.0) continue;
        vec3 q = p - D.xyz;
        q.xy = gR1[j] * q.xy; q.yz = gR2[j] * q.yz;
        float d = sdBox(q, vec3(D.w, D.w * 0.75, D.w * 0.9)) - D.w * 0.15;
        if (d < res.x) res = vec2(d, 3.0);
    }
    return res;
}

vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.0015, -0.0015);
    return normalize(e.xyy * map(p + e.xyy).x + e.yyx * map(p + e.yyx).x + e.yxy * map(p + e.yxy).x + e.xxx * map(p + e.xxx).x);
}
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.02;
    for (int i = 0; i < 22; i++) {
        float h = map(ro + rd * t).x;
        res = min(res, 10.0 * h / t);
        t += clamp(h, 0.02, 0.25);
        if (res < 0.01 || t > 4.0) break;
    }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float occ = 0.0, w = 1.0;
    for (int i = 0; i < 4; i++) {
        float h = 0.02 + 0.05 * float(i);
        occ += (h - map(p + n * h).x) * w; w *= 0.7;
    }
    return clamp(1.0 - 2.2 * occ, 0.0, 1.0);
}

// ── marble ───────────────────────────────────────────────────────────────
vec3 marble(vec3 p) {
    float f = fbm3(p * 2.6);
    float v = abs(sin(dot(p, vec3(2.6, 1.3, 1.9)) * 3.2 + f * 7.0));
    float vein = smoothstep(0.1, 0.0, v) * 0.55 + smoothstep(0.35, 0.0, v) * 0.15;
    vec3 base = mix(vec3(0.93, 0.91, 0.88), vec3(0.97, 0.955, 0.94), fbm3(p * 9.0));
    return mix(base, vec3(0.5, 0.53, 0.58), vein);
}

// ── volumetric extras ────────────────────────────────────────────────────
// closest approach between the view ray and a segment a→b: (distance, ray t)
vec2 raySeg(vec3 ro, vec3 rd, vec3 a, vec3 b) {
    vec3 ba = b - a, oa = ro - a;
    float baba = dot(ba, ba), bard = dot(ba, rd), baoa = dot(ba, oa), rdoa = dot(rd, oa);
    float den = baba - bard * bard;
    float s = clamp((baoa - bard * rdoa) / max(den, 1e-6), 0.0, 1.0);   // along segment
    vec3 pt = a + ba * s;
    float t = max(dot(pt - ro, rd), 0.0);
    return vec2(length(ro + rd * t - pt), t);
}

vec3 beams(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    float w = 0.0045 * beamWidth;
    for (int i = 0; i < 4; i++) {
        if (gP[i] < 0.02) continue;
        vec3 c = laserCol(float(i));
        vec2 q = raySeg(ro, rd, gE[i], gH[i]);
        if (q.y > tHit + 0.01) continue;
        float core = exp(-q.x * q.x / (w * w));
        float glow = exp(-q.x / (w * 6.0)) * 0.22 + exp(-q.x / (w * 22.0)) * 0.045;
        acc += (vec3(1.0) * core * 1.6 + c * (core * 1.4 + glow)) * gP[i];
        // emitter lens + impact flare
        vec3 le = gE[i] - ro; float tl = dot(le, rd);
        if (tl > 0.0 && tl < tHit + 0.02) acc += c * exp(-length(le - rd * tl) / 0.012) * 0.6 * min(gP[i] * 2.0, 1.0);
        vec3 lh = gH[i] - ro; float th = dot(lh, rd);
        if (th > 0.0 && th < tHit + 0.06) {
            float d = length(lh - rd * th);
            acc += (vec3(1.0, 0.85, 0.7) * exp(-d / 0.008) * 1.4 + c * exp(-d / 0.05) * 0.35 + vec3(1.0, 0.5, 0.2) * exp(-d / 0.12) * 0.06) * gP[i];
        }
    }
    return acc;
}

vec3 sparks(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    if (sparkAmt <= 0.0) return acc;
    for (int i = 0; i < 4; i++) {
        if (gP[i] < 0.08) continue;
        vec3 c = laserCol(float(i));
        for (int j = 0; j < 9; j++) {
            float s = h11(float(i) * 31.0 + float(j) * 7.3);
            float life = fract(TIME * (1.1 + 0.9 * s) + s * 5.0);
            float ang = TAU * h11(s * 91.0 + floor(TIME * (1.1 + 0.9 * s) + s * 5.0));
            vec3 v = vec3(cos(ang) * 0.55, 0.8 + 0.6 * h11(s * 13.0), sin(ang) * 0.55) * (0.6 + 0.6 * gBass + 0.5 * gBeat);
            vec3 p = gH[i] + v * life * 0.55 + vec3(0.0, -1.6, 0.0) * life * life * 0.55;
            vec3 vel = v - vec3(0.0, 1.6, 0.0) * life * 1.1;
            vec2 q = raySeg(ro, rd, p, p - vel * 0.035);
            if (q.y > tHit) continue;
            float k = (1.0 - life) * exp(-q.x * q.x / 0.000012);
            acc += mix(vec3(1.0, 0.6, 0.25), c, 0.35 + 0.4 * life) * k * 1.6 * sparkAmt * min(gP[i] * 1.5, 1.2);
        }
    }
    return acc;
}

// particles born from the statue: a cell field over her surface, drifting up in staggered layers.
// a mote only exists if its home point lies on her skin AND the stone above it is already cut away.
vec3 statueMotes(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    if (particleAmt <= 0.0) return acc;
    vec3 lo = vec3(-0.38, max(gFront - 0.02, -0.7), -0.34), hi = vec3(0.38, 1.15, 0.34);
    vec3 inv = 1.0 / rd;
    vec3 t0v = (lo - ro) * inv, t1v = (hi - ro) * inv;
    vec3 tmn = min(t0v, t1v), tmx = max(t0v, t1v);
    float t0 = max(max(tmn.x, tmn.y), max(tmn.z, 0.0)), t1 = min(min(tmx.x, tmx.y), min(tmx.z, tHit));
    if (t1 <= t0) return acc;
    const float CS = 0.036, RAD = 0.0055;
    float reveal = gPhase > 0.5 && gPhase < 1.5 ? 1.0 : 0.0;
    for (int L = 0; L < 3; L++) {
        float fl = float(L);
        float rate = (0.12 + 0.04 * fl) * (1.0 + 0.7 * reveal + 0.4 * gMid);
        float life = fract(TIME * rate + fl * 0.333);
        vec3 drift = vec3(sin(TIME * 0.7 + fl * 3.0) * 0.04 * life,
                          life * life * (0.18 + 0.2 * gHigh + 0.3 * reveal) * particleRise + life * 0.04,
                          cos(TIME * 0.6 + fl * 2.0) * 0.04 * life);
        vec3 o = ro - drift + fl * vec3(0.0123, 0.0171, 0.0097);
        float fade = smoothstep(0.0, 0.1, life) * (1.0 - life);
        float dt = (t1 - t0) / 46.0;
        vec3 last = vec3(-999.0);
        for (int k = 0; k < 46; k++) {
            float t = t0 + (float(k) + 0.5) * dt;
            vec3 cell = floor((o + rd * t) / CS);
            if (cell == last) continue;
            last = cell;
            vec3 hh = h33(cell + fl * 17.0);
            vec3 pp = (cell + 0.15 + 0.7 * hh) * CS;
            vec3 rel = pp - o;
            float tp = dot(rel, rd);
            if (tp < 0.0 || tp > tHit) continue;
            float d = length(rel - rd * tp);
            if (d > RAD * 3.0) continue;
            vec3 home = pp - fl * vec3(0.0123, 0.0171, 0.0097);
            float sd = statue(home);
            if (sd < -0.006 || sd > 0.018) continue;
            float above = home.y - (gFront + 0.01);
            if (above < 0.0 && reveal < 0.5) continue;
            float fresh = gPhase < 0.5 ? exp(-above / 0.09) : 0.0;
            vec3 lc = laserCol(floor(hh.z * 3.999));
            vec3 col = mix(vec3(1.0, 0.96, 0.92), lc * 1.5, clamp(fresh * 1.2 + 0.12, 0.0, 1.0));
            float w = exp(-d * d / (RAD * RAD));
            acc += col * w * fade * (0.55 + 0.6 * gBeat + 0.25 * gBass + fresh * 0.8);
        }
    }
    return acc * particleAmt * 0.9;
}

vec3 torchFlame(vec3 ro, vec3 rd, float tHit) {
    if (gFire <= 0.0) return vec3(0.0);
    vec3 acc = vec3(0.0);
    vec3 lt = TORCH + vec3(0.0, 0.03, 0.0) - ro; float tl = dot(lt, rd);
    if (tl > 0.0 && tl < tHit + 0.1) {
        vec3 d3 = lt - rd * tl;
        float fl = 0.85 + 0.15 * sin(TIME * 23.0) + 0.1 * sin(TIME * 37.0) + 0.3 * gBass;
        float d = length(d3 * vec3(1.0, 0.55, 1.0));
        acc += (vec3(1.0, 0.85, 0.55) * exp(-d / 0.012) * 1.6 + vec3(1.0, 0.45, 0.12) * exp(-d / 0.05) * 0.5 + vec3(1.0, 0.35, 0.1) * exp(-d / 0.2) * 0.08) * fl;
    }
    for (int j = 0; j < 12; j++) {                 // embers
        float s = h11(float(j) * 11.7 + 3.0);
        float life = fract(TIME * (0.5 + 0.6 * s) + s * 7.0);
        vec3 p = TORCH + vec3(sin(TIME * 2.0 + s * 30.0) * 0.05 * life, 0.04 + life * (0.5 + 0.4 * gHigh), cos(TIME * 1.7 + s * 20.0) * 0.05 * life);
        vec3 rel = p - ro; float tp = dot(rel, rd);
        if (tp < 0.0 || tp > tHit) continue;
        float d = length(rel - rd * tp);
        acc += vec3(1.0, 0.55, 0.2) * exp(-d * d / 0.00002) * (1.0 - life) * 1.4;
    }
    return acc * gFire;
}

// ── shading ──────────────────────────────────────────────────────────────
const vec3 KEY = vec3(-0.45, 0.78, 0.43);
vec3 shade(vec3 p, vec3 rd, float m) {
    vec3 n = calcNormal(p);
    vec3 L = normalize(KEY);
    float sh = softShadow(p + n * 0.004, L);
    float ao = calcAO(p, n);
    float fre = pow(1.0 - max(dot(n, -rd), 0.0), 4.0);
    vec3 alb; float spec = 0.0, rough = 0.6;
    if (m < 0.5) { alb = vec3(0.025); spec = 0.25; }                                   // floor
    else if (m < 1.5) { alb = vec3(0.03); spec = 0.35; }                               // plinth
    else if (m < 2.5) { alb = vec3(0.04, 0.04, 0.045); spec = 1.0; rough = 0.25; }     // gantry
    else {
        alb = marble(p);
        spec = m > 3.5 ? 0.5 : 0.22; rough = m > 3.5 ? 0.3 : 0.55;
        // patina climbs from the base after ignition
        float pm = gPatina * 1.35 - (p.y + 0.7) / 1.6 + (fbm3(p * 6.0) - 0.5) * 0.25;
        alb = mix(alb, mix(vec3(0.27, 0.55, 0.47), vec3(0.42, 0.7, 0.6), fbm3(p * 14.0)), smoothstep(0.0, 0.12, pm));
    }
    float wrap = m > 2.5 ? 0.35 : 0.0;
    float dif = clamp((dot(n, L) + wrap) / (1.0 + wrap), 0.0, 1.0) * sh;
    vec3 hv = normalize(L - rd);
    float sp = pow(max(dot(n, hv), 0.0), mix(16.0, 90.0, 1.0 - rough)) * spec * sh;
    vec3 col = alb * (vec3(1.0, 0.96, 0.9) * dif * 2.4 + vec3(0.32, 0.36, 0.45) * (0.5 + 0.5 * n.y) * 0.32 * ao);
    // cool rim from behind
    vec3 R = normalize(vec3(0.6, 0.35, -0.75));
    col += alb * vec3(0.55, 0.65, 0.85) * pow(clamp(dot(n, R), 0.0, 1.0), 2.0) * 0.9 * ao;
    col += vec3(1.0, 0.97, 0.92) * sp * 1.6;
    col += vec3(0.6, 0.7, 0.9) * fre * 0.12 * ao * step(2.5, m);
    if (m > 2.5) col += alb * vec3(1.0, 0.95, 0.9) * 0.08 * (1.0 - ao);                 // fake subsurface fill
    // laser impact lights + heat
    for (int i = 0; i < 4; i++) {
        if (gP[i] < 0.02) continue;
        vec3 c = laserCol(float(i));
        vec3 dl = gH[i] + vec3(0.0, 0.03, 0.0) - p;
        float dd = dot(dl, dl);
        float lam = max(dot(n, dl * inversesqrt(dd)), 0.0);
        col += alb * (c * 0.7 + vec3(0.5, 0.25, 0.1)) * lam * gP[i] * 0.05 / (dd + 0.01);
        float heat = exp(-dd / 0.0035) * gP[i];
        col += mix(vec3(1.0, 0.35, 0.08), vec3(1.0, 0.85, 0.6), heat) * heat * 1.6 * step(2.5, m);
    }
    // freshly cut stone glows along the descending front
    if (m > 2.5 && m < 3.5 && gPhase < 0.5) {
        float fh = frontH(p.xz);
        float e = exp(-max(fh - p.y, 0.0) / 0.012) * smoothstep(-0.66, -0.6, p.y);
        col += vec3(1.0, 0.42, 0.14) * e * (0.12 + 0.35 * gBass);
    }
    // statue skin glitter
    if (m > 3.5 && glitter > 0.0) {
        vec3 cell = floor(p * 95.0);
        float g = step(0.965, h13(cell + floor(TIME * 7.0)));
        float exposed = step(gFront, p.y) + (gPhase > 0.5 ? 1.0 : 0.0);
        col += mix(vec3(1.0), laserCol(floor(h13(cell * 1.3) * 3.999)), 0.4) * g * (0.15 + 1.4 * gHigh) * glitter * min(exposed, 1.0);
    }
    // torch light on the statue
    if (gFire > 0.0) {
        vec3 dl = TORCH + vec3(0.0, 0.05, 0.0) - p; float dd = dot(dl, dl);
        col += alb * vec3(1.0, 0.55, 0.2) * max(dot(n, dl * inversesqrt(dd)), 0.0) * gFire * (0.06 + 0.03 * gBass) / (dd + 0.02);
    }
    // LED strip on the plinth edge
    if (m > 0.5 && m < 1.5) {
        float e = exp(-abs(p.y + 0.82) / 0.006);
        col += vec3(1.0, 0.08, 0.04) * e * (0.4 + 1.6 * gBass);
    }
    return col;
}

vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    gFlip = texture2D(sdfTex, vec2(0.5 / A_W, 0.5 / A_H)).b > 0.5 ? 1.0 : 0.0;
    readAudio();
    timeline();
    setupLasers();
    setupDebris();

    float ca = camAngle + TIME * orbitSpeed * 0.25;
    vec3 ro = vec3(sin(ca) * camDist, camHeight + 0.08 * sin(TIME * 0.13), cos(ca) * camDist);
    vec3 ta = vec3(0.0, 0.1, 0.0);
    vec3 fw = normalize(ta - ro), rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    // a touch of camera shake on hits
    ro += (rt * sin(TIME * 41.0) + up * cos(TIME * 37.0)) * 0.003 * gBeat * step(gPhase, 0.5);
    vec3 rd = normalize(fw * 1.75 + uv.x * rt + uv.y * up);

    float t = 0.0, m = -1.0;
    for (int i = 0; i < 110; i++) {
        vec2 h = map(ro + rd * t);
        if (h.x < 0.0008 * (1.0 + t)) { m = h.y; break; }
        t += h.x * 0.85;
        if (t > 14.0) break;
    }
    vec3 bg = bgColor.rgb * (1.0 - 0.35 * length(uv));
    vec3 col = bg;
    float alpha = 0.0;
    if (m >= 0.0) {
        vec3 p = ro + rd * t;
        col = shade(p, rd, m);
        col = mix(col, bg, 1.0 - exp(-0.012 * t * t));
        alpha = 1.0;
    } else t = 30.0;

    vec3 fx = beams(ro, rd, t) + sparks(ro, rd, t) + statueMotes(ro, rd, t) + torchFlame(ro, rd, t);
    // dust haze around the impacts
    for (int i = 0; i < 4; i++) {
        vec3 rel = gH[i] - ro; float tp = clamp(dot(rel, rd), 0.0, t);
        float d = length(rel - rd * tp);
        fx += vec3(0.75, 0.72, 0.7) * exp(-d * d / 0.02) * 0.035 * gP[i] * step(gPhase, 0.5);
    }
    col += fx;
    alpha = max(alpha, clamp(dot(fx, vec3(0.33)), 0.0, 1.0));

    col *= exposure;
    col = aces(col);
    col = pow(col, vec3(1.0 / 2.2));
    col *= 1.0 - 0.25 * dot(uv, uv);
    // whole-frame breath with the music, after the tonemap so it stays linear
    col *= 1.0 + (0.25 * audioBass + 0.15 * audioMid + 0.1 * audioBeatPulse) * audioReact;
    col += (h13(vec3(gl_FragCoord.xy, TIME * 60.0)) - 0.5) * 0.012;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), transparentBg ? alpha : 1.0);
}
