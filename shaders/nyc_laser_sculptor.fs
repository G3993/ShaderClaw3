/*{
  "DESCRIPTION": "NYC Laser Sculptor — up to twelve lasers fire in from outside the frame, from every edge of the screen, and carve New York out of a block of marble on a stage above the Hudson. Seven models: Statue of Liberty, Empire State, Chrysler, Flatiron, One World Trade, Brooklyn Bridge tower (with its deck and cables) and a whole mini Manhattan skyline. Two carve styles: Top Down (the cut front sinks layer by layer, molten and cratered) or Peel (the stone burns away from the outside in, hugging the building). Sparks, chunks that tumble onto the stage, marble motes lifting off the fresh skin, a laser light-sheet that scans the stone like a 3D scanner. When a model is free the beams converge on its tip, the windows switch on floor by floor, the crown lights up in the laser colours, an aviation beacon blinks, searchlights sweep and fireworks go up over the skyline across the river; then the block grows back and the next landmark starts. Behind it all: the Manhattan skyline with flickering windows mirrored in the water, a glowing street grid on the stage with taxi light streaks. Laid out for the Launch Control XL: the 24 knobs are lasers / carving / city, the 8 faders are audio, exposure and camera. Bass drives laser power and lasers waking up, beats kick sparks, chunks and window flashes, highs make the skin glitter.",
  "CREDIT": "Easel / ShaderClaw house shader, 2026-12-05 — original. Liberty SDF from sculpturer_liberty.png (Lu's statue_of_liberty.glb); buildings are procedural SDFs.",
  "CATEGORIES": ["Generator", "3D", "Sculpture", "Lasers", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "modelSel",    "LABEL": "Model", "TYPE": "long", "DEFAULT": 0, "VALUES": [0,1,2,3,4,5,6,7], "LABELS": ["Auto Cycle","Statue of Liberty","Empire State","Chrysler","Flatiron","One World Trade","Brooklyn Bridge","Manhattan Skyline"], "GROUP": "Lasers" },
    { "NAME": "laserCount",  "LABEL": "Lasers",          "TYPE": "float", "AUDIO": false, "MIN": 1.0, "MAX": 12.0, "DEFAULT": 9.0, "GROUP": "Lasers" },
    { "NAME": "laserPower",  "LABEL": "Laser Power",     "TYPE": "float", "MIN": 0.0, "MAX": 2.5, "DEFAULT": 1.0, "GROUP": "Lasers" },
    { "NAME": "beamWidth",   "LABEL": "Beam Width",      "TYPE": "float", "MIN": 0.3, "MAX": 4.0, "DEFAULT": 1.0, "GROUP": "Lasers" },
    { "NAME": "converge",    "LABEL": "Converge",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Lasers" },
    { "NAME": "scanSpeed",   "LABEL": "Scan Speed",      "TYPE": "float", "AUDIO": false, "MIN": 0.1, "MAX": 4.0, "DEFAULT": 1.0, "GROUP": "Lasers" },
    { "NAME": "strobe",      "LABEL": "Strobe",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Lasers" },
    { "NAME": "laserPal",    "LABEL": "Laser Colours", "TYPE": "long", "DEFAULT": 0, "VALUES": [0,1,2,3,4,5], "LABELS": ["Times Square","Empire Red White Blue","Taxi","Neon Rainbow","Ice","Custom"], "GROUP": "Lasers" },

    { "NAME": "carveTime",   "LABEL": "Carve Time (s)",  "TYPE": "float", "AUDIO": false, "MIN": 6.0, "MAX": 120.0, "DEFAULT": 24.0, "GROUP": "Carving" },
    { "NAME": "scrub",       "LABEL": "Manual Progress (-1 = auto)", "TYPE": "float", "AUDIO": false, "MIN": -1.0, "MAX": 1.0, "DEFAULT": -1.0, "GROUP": "Carving" },
    { "NAME": "carveOrder",  "LABEL": "Carve Style", "TYPE": "long", "DEFAULT": 2, "VALUES": [0,1,2], "LABELS": ["Top Down","Peel (outside in)","Alternate"], "GROUP": "Carving" },
    { "NAME": "sparkAmt",    "LABEL": "Sparks",          "TYPE": "float", "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.0, "GROUP": "Carving" },
    { "NAME": "debrisAmt",   "LABEL": "Falling Chunks",  "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0, "GROUP": "Carving" },
    { "NAME": "particleAmt", "LABEL": "Marble Motes",    "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Carving" },
    { "NAME": "heatGlow",    "LABEL": "Molten Glow",     "TYPE": "float", "MIN": 0.0, "MAX": 2.5, "DEFAULT": 1.0, "GROUP": "Carving" },
    { "NAME": "scanSheet",   "LABEL": "Scan Sheet",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6, "GROUP": "Carving" },

    { "NAME": "windowLights","LABEL": "Window Lights",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "City" },
    { "NAME": "cityGlow",    "LABEL": "Skyline",         "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "City" },
    { "NAME": "searchlights","LABEL": "Searchlights",    "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.7, "GROUP": "City" },
    { "NAME": "fireworks",   "LABEL": "Fireworks",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8, "GROUP": "City" },
    { "NAME": "streetGrid",  "LABEL": "Street Grid",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8, "GROUP": "City" },
    { "NAME": "hazeAmt",     "LABEL": "Haze",            "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8, "GROUP": "City" },
    { "NAME": "marbleSel",   "LABEL": "Marble", "TYPE": "long", "DEFAULT": 0, "VALUES": [0,1,2,3], "LABELS": ["Carrara White","Black Marquina","Calacatta Gold","Liquid Chrome"], "GROUP": "City" },
    { "NAME": "emitDist",    "LABEL": "Laser Edge Distance", "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "City" },

    { "NAME": "audioReact",  "LABEL": "Audio React",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.85, "GROUP": "Faders" },
    { "NAME": "exposure",    "LABEL": "Exposure",        "TYPE": "float", "MIN": 0.3, "MAX": 2.5, "DEFAULT": 1.0, "GROUP": "Faders" },
    { "NAME": "orbitSpeed",  "LABEL": "Orbit Speed",     "TYPE": "float", "AUDIO": false, "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.15, "GROUP": "Faders" },
    { "NAME": "camAngle",    "LABEL": "Camera Angle",    "TYPE": "float", "AUDIO": false, "MIN": -3.1416, "MAX": 3.1416, "DEFAULT": 0.3, "GROUP": "Faders" },
    { "NAME": "camDist",     "LABEL": "Distance",        "TYPE": "float", "AUDIO": false, "MIN": 1.8, "MAX": 7.0, "DEFAULT": 3.9, "GROUP": "Faders" },
    { "NAME": "camHeight",   "LABEL": "Height",          "TYPE": "float", "AUDIO": false, "MIN": -0.8, "MAX": 2.0, "DEFAULT": 0.35, "GROUP": "Faders" },
    { "NAME": "zoom",        "LABEL": "Zoom",            "TYPE": "float", "AUDIO": false, "MIN": 0.6, "MAX": 2.2, "DEFAULT": 1.0, "GROUP": "Faders" },
    { "NAME": "shake",       "LABEL": "Drop Shake",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3, "GROUP": "Faders" },

    { "NAME": "revealTime",  "LABEL": "Reveal Hold (s)", "TYPE": "float", "AUDIO": false, "MIN": 3.0, "MAX": 60.0, "DEFAULT": 12.0, "GROUP": "More" },
    { "NAME": "laserColA",   "LABEL": "Custom Colour A", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.5, 1.0], "GROUP": "More" },
    { "NAME": "laserColB",   "LABEL": "Custom Colour B", "TYPE": "color", "DEFAULT": [0.05, 0.85, 1.0, 1.0], "GROUP": "More" },
    { "NAME": "transparentBg","LABEL": "Transparent BG", "TYPE": "bool",  "DEFAULT": false, "GROUP": "More" }
  ],
  "IMPORTED": {
    "sdfTex": { "PATH": "sculpturer_liberty.png" }
  }
}*/

// ─────────────────────────────────────────────────────────────────────────
// NYC Laser Sculptor — single-pass raymarch, carve is a pure function of
// time so it scrubs. Block-local frame: marble block ±(0.46, 0.80, 0.42),
// models stand on y = -0.66 (yb = p.y + 0.66 is height above the base).
// Emitters are placed in CAMERA space just outside the frame edges, so the
// beams always enter from off-screen.
// ─────────────────────────────────────────────────────────────────────────

#define PI  3.14159265359
#define TAU 6.28318530718
#define NL 12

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

// ── audio ────────────────────────────────────────────────────────────────
float gBass, gMid, gHigh, gBeat, gEnergy;
void readAudio() {
    float k = audioReact;
    gBass = smoothstep(0.04, 0.85, audioBass) * k;
    gMid  = smoothstep(0.06, 0.85, audioMid) * k;
    gHigh = smoothstep(0.06, 0.9, audioHigh) * k;
    gBeat = clamp(audioBeatPulse, 0.0, 1.0) * k;
    gEnergy = clamp(gBass + 0.5 * gMid + 0.7 * gBeat, 0.0, 1.0);
}

vec3 hue(float h) { return clamp(abs(fract(h + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0); }
vec3 laserCol(float i) {
    float pal = floor(laserPal + 0.5);
    float j = mod(floor(i + 0.5), 4.0);
    if (pal < 0.5) {            // Times Square
        if (j < 0.5) return vec3(1.0, 0.05, 0.55);
        if (j < 1.5) return vec3(0.05, 0.8, 1.0);
        if (j < 2.5) return vec3(1.0, 0.82, 0.05);
        return vec3(1.0, 0.08, 0.04);
    }
    if (pal < 1.5) {            // Empire red / white / blue
        if (j < 0.5) return vec3(1.0, 0.06, 0.05);
        if (j < 1.5) return vec3(0.85, 0.9, 1.0);
        if (j < 2.5) return vec3(0.08, 0.25, 1.0);
        return vec3(1.0, 0.06, 0.05);
    }
    if (pal < 2.5) {            // Taxi
        if (j < 0.5) return vec3(1.0, 0.78, 0.02);
        if (j < 1.5) return vec3(1.0, 0.45, 0.02);
        if (j < 2.5) return vec3(1.0, 0.95, 0.8);
        return vec3(1.0, 0.78, 0.02);
    }
    if (pal < 3.5) return hue(i / 12.0 + TIME * 0.05);
    if (pal < 4.5) {            // Ice
        if (j < 0.5) return vec3(0.05, 0.85, 1.0);
        if (j < 1.5) return vec3(0.7, 0.85, 1.0);
        if (j < 2.5) return vec3(0.35, 0.3, 1.0);
        return vec3(0.05, 0.95, 0.85);
    }
    return mod(j, 2.0) < 0.5 ? laserColA.rgb : laserColB.rgb;
}

// ── primitives ───────────────────────────────────────────────────────────
float sdBox(vec3 p, vec3 b) { vec3 q = abs(p) - b; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0); }
float sdRoundBox(vec3 p, vec3 b, float r) { vec3 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r; }
// box on the base: half extents in xz, from yb0 to yb1
float boxY(vec3 p, vec2 hx, float y0, float y1) { return sdBox(p - vec3(0.0, 0.5 * (y0 + y1) - 0.66, 0.0), vec3(hx.x, 0.5 * (y1 - y0), hx.y)); }
float taper(vec3 p, vec3 a, vec3 b, float r1, float r2) {
    vec3 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h) - mix(r1, r2, h);
}
float extrude(float d2, float yb, float y0, float y1) {
    vec2 w = vec2(d2, abs(yb - 0.5 * (y0 + y1)) - 0.5 * (y1 - y0));
    return min(max(w.x, w.y), 0.0) + length(max(w, 0.0));
}
float sdTri(vec2 p, vec2 p0, vec2 p1, vec2 p2) {
    vec2 e0 = p1 - p0, e1 = p2 - p1, e2 = p0 - p2;
    vec2 v0 = p - p0, v1 = p - p1, v2 = p - p2;
    vec2 pq0 = v0 - e0 * clamp(dot(v0, e0) / dot(e0, e0), 0.0, 1.0);
    vec2 pq1 = v1 - e1 * clamp(dot(v1, e1) / dot(e1, e1), 0.0, 1.0);
    vec2 pq2 = v2 - e2 * clamp(dot(v2, e2) / dot(e2, e2), 0.0, 1.0);
    float s = sign(e0.x * e2.y - e0.y * e2.x);
    vec2 d = min(min(vec2(dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x)),
                     vec2(dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x))),
                     vec2(dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x)));
    return -sqrt(d.x) * sign(d.y);
}

// ── Statue of Liberty SDF atlas (same bake as Sculpturer) ───────────────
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
float liberty(vec3 p) {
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

// ── buildings ────────────────────────────────────────────────────────────
float empireState(vec3 p) {
    float yb = p.y + 0.66;
    float d = boxY(p, vec2(0.30, 0.22), 0.0, 0.12);
    d = min(d, boxY(p, vec2(0.25, 0.18), 0.12, 0.22));
    float sh = min(boxY(p, vec2(0.18, 0.13), 0.22, 0.86), boxY(p, vec2(0.12, 0.16), 0.22, 0.80));
    sh += 0.0028 * (abs(sin(p.x * 92.0)) + abs(sin(p.z * 92.0)));          // vertical piers
    d = min(d, sh);
    d = min(d, boxY(p, vec2(0.13, 0.10), 0.86, 0.98));
    d = min(d, boxY(p, vec2(0.09, 0.075), 0.98, 1.08));
    d = min(d, boxY(p, vec2(0.065, 0.055), 1.08, 1.13));
    d = min(d, boxY(p, vec2(0.045, 0.04), 1.13, 1.17));
    d = min(d, taper(p, vec3(0.0, 1.17 - 0.66, 0.0), vec3(0.0, 1.27 - 0.66, 0.0), 0.03, 0.022));
    d = min(d, taper(p, vec3(0.0, 1.27 - 0.66, 0.0), vec3(0.0, 1.43 - 0.66, 0.0), 0.014, 0.002));
    return d;
}
float chrysler(vec3 p) {
    float yb = p.y + 0.66;
    float d = boxY(p, vec2(0.21, 0.19), 0.0, 0.2);
    d = min(d, boxY(p, vec2(0.17, 0.15), 0.2, 0.45));
    float sh = boxY(p, vec2(0.125, 0.125), 0.45, 0.86) + 0.0025 * (abs(sin(p.x * 110.0)) + abs(sin(p.z * 110.0)));
    d = min(d, sh);
    vec2 a = abs(p.xz);                                                        // corner eagles
    d = min(d, min(sdBox(vec3(a.x - 0.15, yb - 0.83, a.y - 0.125), vec3(0.03, 0.006, 0.008)),
                   sdBox(vec3(a.x - 0.125, yb - 0.83, a.y - 0.15), vec3(0.008, 0.006, 0.03))));
    for (int k = 0; k < 5; k++) {                                              // terraced sunburst crown
        float fk = float(k);
        float w = 0.12 - 0.022 * fk, yc = 0.86 + 0.068 * fk;
        float e = boxY(p, vec2(w, w), 0.86, yc + w);
        float up = max(yb - yc, 0.0);
        e = max(e, length(vec2(p.z, up)) - w);
        e = max(e, length(vec2(p.x, up)) - w);
        d = min(d, e);
    }
    d = min(d, taper(p, vec3(0.0, 1.15 - 0.66, 0.0), vec3(0.0, 1.44 - 0.66, 0.0), 0.017, 0.002));
    return d;
}
float flatiron(vec3 p) {
    float yb = p.y + 0.66;
    float t = sdTri(p.xz, vec2(-0.36, -0.33), vec2(0.32, -0.33), vec2(-0.24, 0.39)) + 0.02;
    t -= 0.02;
    float body = extrude(t + 0.004 * abs(sin(yb * 140.0)), yb, 0.0, 0.92);
    float cor = extrude(t - 0.016, yb, 0.90, 0.97);
    float base = extrude(t - 0.01, yb, 0.0, 0.1);
    return min(body, min(cor, base));
}
float oneWTC(vec3 p) {
    float yb = p.y + 0.66;
    float d = boxY(p, vec2(0.16, 0.16), 0.0, 0.18);
    float t = clamp((yb - 0.18) / 0.86, 0.0, 1.0);
    float hA = mix(0.16, 0.125, t), hB = mix(0.235, 0.088, t);
    vec2 q = vec2(p.x + p.z, p.x - p.z) * 0.70710678;
    float d2 = max(max(abs(p.x), abs(p.z)) - hA, max(abs(q.x), abs(q.y)) - hB);
    d = min(d, extrude(d2 * 0.95, yb, 0.18, 1.04));
    d = min(d, boxY(p, vec2(0.05, 0.05), 1.04, 1.07));
    d = min(d, taper(p, vec3(0.0, 1.07 - 0.66, 0.0), vec3(0.0, 1.44 - 0.66, 0.0), 0.011, 0.003));
    d = min(d, extrude(length(p.xz) - 0.03, yb, 1.1, 1.11));
    return d;
}
float bridgeTower(vec3 p) {
    float yb = p.y + 0.66;
    float d = boxY(p, vec2(0.36, 0.085), 0.0, 1.15);
    // two gothic arches
    float xx = abs(p.x) - 0.15, aw = 0.075, R = 0.12, yA = 0.68;
    float rect = max(abs(xx) - aw, abs(yb - 0.5 * (0.22 + yA)) - 0.5 * (yA - 0.22));
    float arch = max(max(length(vec2(xx - (R - aw), yb - yA)), length(vec2(xx + (R - aw), yb - yA))) - R, yA - yb);
    d = max(d, -min(rect, arch));
    d = min(d, boxY(p, vec2(0.38, 0.1), 1.1, 1.16));
    d = min(d, boxY(p, vec2(0.30, 0.095), 0.0, 0.05));
    // roadway through the arches, out to the block edge
    d = min(d, sdBox(vec3(xx, yb - 0.27, p.z), vec3(aw * 0.95, 0.018, 0.44)));
    // main cables (sagging, two segments each) + suspenders
    vec3 c = vec3(abs(p.x), p.y, abs(p.z));
    vec3 A = vec3(0.30, 1.12 - 0.66, 0.09), M = vec3(0.30, 0.62 - 0.66, 0.24), B = vec3(0.30, 0.33 - 0.66, 0.44);
    d = min(d, min(taper(c, A, M, 0.007, 0.007), taper(c, M, B, 0.007, 0.007)));
    float zz = clamp(c.z, 0.12, 0.42);
    float zs = floor(zz / 0.035 + 0.5) * 0.035;
    float hc = zs < M.z ? mix(A.y, M.y, (zs - A.z) / (M.z - A.z)) : mix(M.y, B.y, (zs - M.z) / (B.z - M.z));
    d = min(d, taper(c, vec3(0.30, 0.29 - 0.66, zs), vec3(0.30, hc, zs), 0.0025, 0.0025));
    return d;
}
float skyline(vec3 p) {
    float yb = p.y + 0.66;
    float s = 0.115;
    vec2 raw = floor(p.xz / s + 0.5);
    vec2 id = clamp(raw, vec2(-3.0), vec2(3.0));
    vec2 q = p.xz - id * s;
    float hh = h13(vec3(id, 4.0));
    float hgt = 0.22 + 0.95 * pow(hh, 1.5) * (1.0 - 0.13 * length(id));
    float w = 0.034 + 0.012 * h13(vec3(id, 9.0));
    float d;
    if (id.x == 0.0 && id.y == 0.0) {             // the Empire State in the middle
        d = extrude(max(abs(q.x), abs(q.y)) - 0.045, yb, 0.0, 1.05);
        d = min(d, extrude(max(abs(q.x), abs(q.y)) - 0.03, yb, 1.05, 1.17));
        d = min(d, taper(vec3(q.x, p.y, q.y), vec3(0.0, 1.17 - 0.66, 0.0), vec3(0.0, 1.42 - 0.66, 0.0), 0.012, 0.002));
    } else {
        d = extrude(max(abs(q.x), abs(q.y)) - w, yb, 0.0, hgt * 0.78);
        d = min(d, extrude(max(abs(q.x), abs(q.y)) - w * 0.66, yb, 0.0, hgt));
        if (hh > 0.7) d = min(d, taper(vec3(q.x, p.y, q.y), vec3(0.0, hgt - 0.66, 0.0), vec3(0.0, hgt + 0.12 - 0.66, 0.0), 0.006, 0.001));
    }
    d = min(d, boxY(p, vec2(0.43, 0.39), 0.0, 0.03));           // the island slab
    if (raw == id) d = min(d, 0.5 * s - max(abs(q.x), abs(q.y)) + 0.012);
    return d;
}

int gModel;
float mdl(vec3 p) {
    vec3 q = abs(p - vec3(0.0, 0.06, 0.0)) - vec3(0.47, 0.79, 0.45);
    float bd = length(max(q, 0.0));
    if (bd > 0.05) return bd + 0.03;
    if (gModel == 0) return liberty(p);
    if (gModel == 1) return empireState(p);
    if (gModel == 2) return chrysler(p);
    if (gModel == 3) return flatiron(p);
    if (gModel == 4) return oneWTC(p);
    if (gModel == 5) return bridgeTower(p);
    return skyline(p);
}
vec3 topPoint() {
    if (gModel == 0) return vec3(-0.2406, 0.745, 0.136);
    if (gModel == 3) return vec3(-0.24, 0.31, 0.37);
    if (gModel == 5) return vec3(0.0, 0.50, 0.0);
    return vec3(0.0, 0.77, 0.0);
}
bool isBuilding() { return gModel == 1 || gModel == 2 || gModel == 3 || gModel == 4 || gModel == 6; }

// ── timeline ─────────────────────────────────────────────────────────────
const float H_TOP = 0.9, H_BOT = -0.69, REFORM = 1.8, IGNITE = 2.2, SH0 = 0.55;
float gFront, gShell, gPhase, gRevT, gCarveK, gFire, gReveal;
bool gPeel;
float frontAt(float tc) {
    if (tc < carveTime) { float k = tc / carveTime; return mix(H_TOP, H_BOT, k * (0.85 + 0.15 * k)); }
    if (tc < carveTime + revealTime) return H_BOT;
    float k = clamp((tc - carveTime - revealTime) / REFORM, 0.0, 1.0);
    return mix(H_BOT, H_TOP, k * k * (3.0 - 2.0 * k));
}
float shellAt(float tc) {
    if (tc < carveTime) { float k = tc / carveTime; return SH0 * pow(1.0 - k, 1.6); }
    if (tc < carveTime + revealTime) return 0.0;
    float k = clamp((tc - carveTime - revealTime) / REFORM, 0.0, 1.0);
    return SH0 * k * k * (3.0 - 2.0 * k);
}
float cycLen() { return carveTime + revealTime + REFORM; }
float tcAt(float T) { return scrub >= 0.0 ? scrub * (carveTime + revealTime) : mod(T, cycLen()); }
void timeline() {
    float tc = tcAt(TIME);
    float blk = scrub >= 0.0 ? 0.0 : floor(TIME / cycLen());
    float sel = floor(modelSel + 0.5);
    gModel = sel < 0.5 ? int(mod(blk, 7.0)) : int(sel) - 1;
    float co = floor(carveOrder + 0.5);
    gPeel = co > 0.5 && (co < 1.5 || mod(blk, 2.0) > 0.5);
    gFront = gPeel ? H_TOP + 1.0 : frontAt(tc);
    gShell = gPeel ? shellAt(tc) : 0.0;
    if (gPeel && tc > carveTime + revealTime) gFront = H_TOP + 1.0;
    gPhase = tc < carveTime ? 0.0 : (tc < carveTime + revealTime ? 1.0 : 2.0);
    gRevT = tc - carveTime;
    gCarveK = clamp(tc / carveTime, 0.0, 1.0);
    gReveal = gPhase > 0.5 && gPhase < 1.5 ? smoothstep(IGNITE - 0.3, IGNITE + 0.6, gRevT) : 0.0;
    gFire = gReveal;
}
float exposedAt(vec3 p) {
    if (gPhase > 0.5 && gPhase < 1.5) return 1.0;
    if (gPeel) return 1.0 - smoothstep(0.0, 0.035, gShell);
    return step(gFront, p.y);
}

// ── lasers ───────────────────────────────────────────────────────────────
vec3 gE[NL]; vec3 gH[NL]; float gP[NL];
float baseFront(vec2 xz) {
    return gFront + 0.045 * vn3(vec3(xz * 7.0, gFront * 5.0)) + 0.022 * vn3(vec3(xz * 19.0, gFront * 9.0)) - 0.035;
}
void setupLasers(vec3 ro, vec3 fw, vec3 rt, vec3 up, float f, float asp) {
    float nOn = laserCount * mix(1.0, 0.45 + 0.55 * gEnergy, clamp(audioReact, 0.0, 1.0));
    float strb = mix(1.0, step(0.5, fract(TIME * (5.0 + 15.0 * strobe))), strobe);
    float ts = TIME * scanSpeed;
    vec2 focus = vec2(0.3 * sin(ts * 0.37), 0.26 * sin(ts * 0.29 + 1.0));
    float fy = mix(-0.55, 0.65, 0.5 + 0.5 * sin(ts * 0.21));
    vec3 TOP = topPoint();
    for (int i = 0; i < NL; i++) {
        float fi = float(i);
        float on = clamp(nOn - fi, 0.0, 1.0);
        gP[i] = 0.0; gE[i] = vec3(0.0); gH[i] = vec3(0.0);
        if (on <= 0.0) continue;
        // emitter: a point just outside the frame, in camera space (top + sides, a few low)
        float th = mix(-0.45, PI + 0.45, fract(fi * 0.6180339 + 0.31)) + 0.22 * sin(TIME * 0.09 * scanSpeed + fi * 1.7);
        vec2 d2 = vec2(cos(th), sin(th));
        float kk = 1.0 / max(abs(d2.x) / (0.5 * asp), abs(d2.y) / 0.5);
        vec2 s = d2 * kk * (1.07 + 0.25 * h11(fi * 7.7) + 0.7 * emitDist);
        float dep = mix(1.0, 2.5, h11(fi * 3.3)) * (0.75 + 0.7 * emitDist);
        gE[i] = ro + normalize(fw * f + s.x * rt + s.y * up) * dep;
        // impact point
        vec3 H;
        float sg = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
        if (!gPeel) {
            float sp = ts * (0.5 + 0.09 * fi);
            vec2 xz = vec2(0.40 * sin(sp + fi * 1.9 + 1.3 * sin(ts * 0.29 + fi)),
                           0.36 * sin(ts * (0.41 + 0.07 * fi) + fi * 0.8));
            xz = mix(xz, focus + 0.03 * vec2(sin(fi * 2.1), cos(fi * 1.3)), converge);
            H = vec3(xz.x, baseFront(xz) - 0.02, xz.y);
        } else {
            float phi = ts * (0.33 + 0.05 * fi) * sg + fi * 2.4;
            float y = mix(-0.6, min(TOP.y + gShell, 0.78), 0.5 + 0.5 * sin(ts * (0.27 + 0.04 * fi) + fi * 1.3));
            phi = mix(phi, ts * 0.4 + fi * 0.08, converge);
            y = mix(y, fy, converge);
            vec3 ax = vec3(0.0, y, 0.0);
            float r = max(-mdl(ax), 0.015);
            H = ax + vec3(cos(phi), 0.0, sin(phi)) * (r + gShell);
            H.xz = clamp(H.xz, vec2(-0.46, -0.42), vec2(0.46, 0.42));
        }
        float pw = (0.32 + 0.8 * gBass + 0.55 * gBeat) * laserPower * on * strb;
        if (gPhase > 0.5) {   // reveal: converge on the tip, then shut off; reform: off
            H = TOP + vec3(0.012 * sin(TIME * 9.0 + fi), 0.015 * cos(TIME * 7.0 + fi), 0.0);
            pw = gPhase < 1.5 ? (0.6 + 0.5 * gRevT) * laserPower * on * (1.0 - smoothstep(IGNITE - 0.1, IGNITE + 0.25, gRevT)) : 0.0;
        }
        gH[i] = H; gP[i] = pw;
    }
}

// ── scene ────────────────────────────────────────────────────────────────
float frontH(vec2 xz) {
    float h = baseFront(xz);
    if (gPhase < 0.5) {
        for (int i = 0; i < NL; i++) {
            if (gP[i] <= 0.0) continue;
            vec2 d = xz - gH[i].xz;
            h -= 0.04 * min(gP[i], 1.5) * exp(-dot(d, d) / 0.0016);
        }
    }
    return h;
}

const float DEB_P = 2.4;
vec4 debris(float j, out mat2 R1, out mat2 R2) {
    float off = j / 6.0 * DEB_P;
    float tau = mod(TIME + off, DEB_P);
    float id = floor((TIME + off) / DEB_P) * 7.0 + j;
    float th = h11(id * 1.7) * TAU;
    vec2 dir = vec2(cos(th), sin(th));
    float tc0 = tcAt(TIME - tau);
    float y0; vec2 edge;
    if (!gPeel) {
        float ex = 0.46 / max(abs(dir.x), 1e-3), ez = 0.42 / max(abs(dir.y), 1e-3);
        edge = dir * min(ex, ez) * 0.92;
        y0 = frontAt(tc0) - 0.04;
    } else {
        edge = clamp(dir * (0.12 + shellAt(tc0)), vec2(-0.44, -0.4), vec2(0.44, 0.4));
        y0 = mix(-0.5, 0.7, h11(id * 4.4));
    }
    float sz = (0.022 + 0.04 * h11(id * 3.1)) * debrisAmt * (0.7 + 0.6 * gEnergy);
    if (tc0 > carveTime * 0.97 || y0 < -0.6 || sz < 0.004) return vec4(0.0, -9.0, 0.0, 0.0);
    vec2 v = dir * (0.35 + 0.4 * h11(id * 5.3));
    vec3 p = vec3(edge.x + v.x * tau, y0 + (0.5 + 0.4 * h11(id * 2.2)) * tau - 2.4 * tau * tau, edge.y + v.y * tau);
    bool onPl = abs(p.x) < 0.62 && abs(p.z) < 0.58;
    float fl = onPl ? -0.8 : -1.4;
    p.y = max(p.y, fl + sz);
    sz *= 1.0 - smoothstep(DEB_P * 0.65, DEB_P, tau);
    R1 = rot(tau * (2.0 + 3.0 * h11(id)));
    R2 = rot(tau * (1.5 + 2.0 * h11(id * 9.0)));
    return vec4(p, sz);
}
vec4 gDP[6]; mat2 gR1[6]; mat2 gR2[6];
void setupDebris() {
    for (int j = 0; j < 6; j++) {
        mat2 a, b;
        gDP[j] = debris(float(j), a, b);
        if (gPhase > 0.5) gDP[j].w = 0.0;
        gR1[j] = a; gR2[j] = b;
    }
}

// materials: 0 stage, 1 plinth, 3 stone, 4 model
vec2 map(vec3 p) {
    vec2 res = vec2(max(p.y + 1.4, length(p.xz) - 4.6), 0.0);       // round stage over the river
    float pl = sdBox(p - vec3(0.0, -1.1, 0.0), vec3(0.62, 0.3, 0.58)) - 0.01;
    if (pl < res.x) res = vec2(pl, 1.0);
    float bx = sdRoundBox(p, vec3(0.46, 0.8, 0.42), 0.012);
    float md = mdl(p);
    if (bx < 0.25) {
        float region;
        if (gPeel) {
            region = md - gShell;
            for (int i = 0; i < NL; i++) {                            // burn pits at each impact
                if (gP[i] <= 0.02 || gPhase > 0.5) continue;
                region = max(region, 0.03 * min(gP[i], 1.5) - length(p - gH[i]));
            }
        } else {
            region = p.y - frontH(p.xz);
        }
        float scar = smoothstep(0.22, 0.0, abs(region)) * 0.01 * vn3(p * 16.0);
        float st = max(bx + scar, min(region, p.y + 0.66));
        if (st < res.x) res = vec2(st, 3.0);
    } else res.x = min(res.x, bx);
    if (md < res.x) res = vec2(md, 4.0);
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
    for (int i = 0; i < 20; i++) {
        float h = map(ro + rd * t).x;
        res = min(res, 10.0 * h / t);
        t += clamp(h, 0.02, 0.25);
        if (res < 0.01 || t > 4.0) break;
    }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float occ = 0.0, w = 1.0;
    for (int i = 0; i < 4; i++) { float h = 0.02 + 0.05 * float(i); occ += (h - map(p + n * h).x) * w; w *= 0.7; }
    return clamp(1.0 - 2.2 * occ, 0.0, 1.0);
}

// ── marble ───────────────────────────────────────────────────────────────
vec3 marble(vec3 p, out float spec, out float chrome) {
    float mt = floor(marbleSel + 0.5);
    float f = fbm3(p * 2.6);
    float v = abs(sin(dot(p, vec3(2.6, 1.3, 1.9)) * 3.2 + f * 7.0));
    float vein = smoothstep(0.1, 0.0, v) * 0.55 + smoothstep(0.35, 0.0, v) * 0.15;
    float fine = fbm3(p * 9.0);
    spec = 0.35; chrome = 0.0;
    if (mt < 0.5) return mix(mix(vec3(0.93, 0.91, 0.88), vec3(0.97, 0.955, 0.94), fine), vec3(0.5, 0.53, 0.58), vein);
    if (mt < 1.5) { spec = 0.6; return mix(vec3(0.03, 0.03, 0.035) + 0.02 * fine, vec3(0.85, 0.84, 0.82), vein * 1.2); }
    if (mt < 2.5) return mix(mix(vec3(0.95, 0.93, 0.88), vec3(0.98, 0.97, 0.94), fine), vec3(0.78, 0.56, 0.22), vein * 1.1);
    spec = 1.0; chrome = 1.0;
    return mix(vec3(0.55, 0.57, 0.62), vec3(0.8, 0.82, 0.86), fine);
}

// ── the city across the river ───────────────────────────────────────────
// x = building mask, y = lit window
vec2 cityLayer(float a, float e, float cw, float hm, float sd, float rowH) {
    float id = floor(a / cw);
    float h1 = h11(id * 1.37 + sd);
    float hgt = 0.008 + hm * pow(h1, 2.0) + hm * 0.25 * h11(id * 5.1 + sd);
    float lx = fract(a / cw);
    float bw = 0.72 + 0.22 * h11(id * 2.1 + sd);
    float mid = abs(lx - 0.5 * bw);
    float top = hgt;
    if (h1 > 0.78) top += step(mid, 0.05) * hgt * 0.35 + step(mid, bw * 0.3) * hgt * 0.08;
    float inB = step(e, top) * step(lx, bw) * step(-0.002, e);
    float wx = fract(lx / bw * 7.0), wy = fract(e / rowH);
    vec3 wid = vec3(id, floor(lx / bw * 7.0), floor(e / rowH)) + sd;
    float lit = step(0.6, h13(wid)) * step(0.2, wx) * step(wx, 0.75) * step(0.3, wy) * step(wy, 0.85);
    lit *= 0.6 + 0.8 * step(0.85, h13(wid * 1.7 + floor(TIME * 2.0))) * gBeat + 0.4 * step(0.9, h13(wid + 3.0)) * gBass;
    return vec2(inB, lit * inB * step(e, top - rowH * 0.5));
}
vec3 skyCol(vec3 rd) {
    float a = atan(rd.x, rd.z), e = rd.y;
    float glow = cityGlow;
    vec3 col = mix(vec3(0.012, 0.012, 0.03), vec3(0.06, 0.03, 0.07), exp(-max(e, 0.0) * 8.0));
    col += (laserCol(0.0) * 0.6 + vec3(0.4, 0.2, 0.1)) * 0.03 * exp(-abs(e) * 18.0) * (0.6 + gBass) * glow;
    if (e > 0.0) {
        // searchlights from behind the skyline
        for (int k = 0; k < 4; k++) {
            float fk = float(k);
            float a0 = -2.4 + fk * 1.6 + 0.4 * sin(TIME * 0.11 + fk);
            float tilt = 1.2 * sin(TIME * (0.23 + 0.05 * fk) * (0.6 + scanSpeed * 0.4) + fk * 2.0);
            float da = abs(mod(a - a0 - tilt * e + PI, TAU) - PI);
            col += laserCol(fk) * exp(-da / (0.012 + 0.03 * e)) * exp(-e * 2.5) * 0.12 * searchlights * (0.5 + gEnergy);
        }
        vec2 far = cityLayer(a, e, 0.013, 0.05, 11.0, 0.0035);
        vec2 nr  = cityLayer(a, e, 0.032, 0.12, 3.0, 0.0055);
        vec3 farC = mix(col, vec3(0.03, 0.03, 0.05), far.x * 0.8) + vec3(1.0, 0.75, 0.45) * far.y * 0.25 * glow;
        col = mix(farC, vec3(0.008, 0.008, 0.014), nr.x);
        col += mix(vec3(1.0, 0.78, 0.5), vec3(0.75, 0.85, 1.0), step(0.7, h11(floor(a / 0.032)))) * nr.y * 0.55 * glow;
    } else {
        // the river: rippled reflection of the skyline
        float me = -e + 0.0025 * sin(a * 140.0 + TIME * 1.7) * (1.0 + 4.0 * -e) + 0.0015 * sin(a * 330.0 - TIME * 2.3);
        vec2 nr = cityLayer(a, me, 0.032, 0.12, 3.0, 0.0055);
        vec2 far = cityLayer(a, me, 0.013, 0.05, 11.0, 0.0035);
        vec3 w = vec3(0.006, 0.008, 0.014);
        w += vec3(1.0, 0.75, 0.45) * (nr.y * 0.35 + far.y * 0.12) * glow * exp(e * 12.0);
        w += laserCol(1.0) * 0.02 * exp(e * 30.0) * glow * (0.5 + gBass);
        col = w;
    }
    return col;
}
vec3 fireworksFx(vec3 rd, float camA) {
    float amt = fireworks * (gReveal + 0.3 * gEnergy);
    if (amt < 0.01 || rd.y < 0.0) return vec3(0.0);
    float a = atan(rd.x, rd.z), e = rd.y;
    vec3 acc = vec3(0.0);
    for (int k = 0; k < 3; k++) {
        float fk = float(k);
        float P = 2.1 + 0.4 * fk;
        float tt = TIME + fk * 0.77;
        float cyc = floor(tt / P), life = fract(tt / P);
        float sd = cyc * 3.1 + fk * 17.0;
        vec2 c = vec2(camA + PI + (h11(sd) - 0.5) * 1.3, 0.14 + 0.16 * h11(sd * 1.7));   // in front of the camera
        vec2 dd = vec2(mod(a - c.x + PI, TAU) - PI, e - c.y);
        if (length(dd) > 0.2) continue;
        vec3 fc = laserCol(floor(h11(sd * 2.9) * 4.0));
        float R = 0.11 * (1.0 - pow(1.0 - life, 3.0)) * (0.7 + 0.5 * h11(sd * 5.0));
        for (int j = 0; j < 20; j++) {
            float ang = float(j) / 20.0 * TAU + h11(sd);
            vec2 pp = vec2(cos(ang), sin(ang)) * R - vec2(0.0, 0.05 * life * life);
            float d = length(dd - pp);
            acc += fc * exp(-d * d / 0.000006) * (1.0 - life) * 1.3;
            acc += fc * exp(-length(dd - pp * 0.85) / 0.004) * (1.0 - life) * 0.05;
        }
    }
    return acc * amt;
}

// ── volumetrics ──────────────────────────────────────────────────────────
vec2 raySeg(vec3 ro, vec3 rd, vec3 a, vec3 b) {
    vec3 ba = b - a, oa = ro - a;
    float baba = dot(ba, ba), bard = dot(ba, rd), baoa = dot(ba, oa), rdoa = dot(rd, oa);
    float den = baba - bard * bard;
    float s = clamp((baoa - bard * rdoa) / max(den, 1e-6), 0.0, 1.0);
    vec3 pt = a + ba * s;
    float t = max(dot(pt - ro, rd), 0.0);
    return vec2(length(ro + rd * t - pt), t);
}
vec3 beams(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    float w = 0.0045 * beamWidth;
    float hz = 0.3 + 0.7 * hazeAmt;
    for (int i = 0; i < NL; i++) {
        if (gP[i] < 0.02) continue;
        vec3 c = laserCol(float(i));
        vec2 q = raySeg(ro, rd, gE[i], gH[i]);
        if (q.y > tHit + 0.01) continue;
        float core = exp(-q.x * q.x / (w * w));
        float glow = exp(-q.x / (w * 6.0)) * 0.22 * hz + exp(-q.x / (w * 24.0)) * 0.05 * hz;
        acc += (vec3(1.0) * core * 1.5 + c * (core * 1.4 + glow)) * gP[i];
        vec3 lh = gH[i] - ro; float th = dot(lh, rd);
        if (th > 0.0 && th < tHit + 0.06) {
            float d = length(lh - rd * th);
            acc += (vec3(1.0, 0.85, 0.7) * exp(-d / 0.008) * 1.4 + c * exp(-d / 0.05) * 0.35 + vec3(1.0, 0.5, 0.2) * exp(-d / 0.12) * 0.06 * hz) * gP[i];
        }
    }
    return acc;
}
vec3 sparks(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    if (sparkAmt <= 0.0) return acc;
    for (int i = 0; i < NL; i++) {
        if (gP[i] < 0.08) continue;
        vec3 c = laserCol(float(i));
        for (int j = 0; j < 6; j++) {
            float s = h11(float(i) * 31.0 + float(j) * 7.3);
            float rate = 1.1 + 0.9 * s;
            float life = fract(TIME * rate + s * 5.0);
            float ang = TAU * h11(s * 91.0 + floor(TIME * rate + s * 5.0));
            vec3 v = vec3(cos(ang) * 0.55, 0.8 + 0.6 * h11(s * 13.0), sin(ang) * 0.55) * (0.6 + 0.6 * gBass + 0.6 * gBeat);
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
vec3 motes(vec3 ro, vec3 rd, float tHit) {
    vec3 acc = vec3(0.0);
    if (particleAmt <= 0.0) return acc;
    vec3 lo = vec3(-0.48, -0.66, -0.44), hi = vec3(0.48, 1.15, 0.44);
    if (!gPeel) lo.y = max(gFront - 0.02, -0.66);
    vec3 inv = 1.0 / rd;
    vec3 t0v = (lo - ro) * inv, t1v = (hi - ro) * inv;
    vec3 tmn = min(t0v, t1v), tmx = max(t0v, t1v);
    float t0 = max(max(tmn.x, tmn.y), max(tmn.z, 0.0)), t1 = min(min(tmx.x, tmx.y), min(tmx.z, tHit));
    if (t1 <= t0) return acc;
    const float CS = 0.036, RAD = 0.0055;
    float reveal = gPhase > 0.5 && gPhase < 1.5 ? 1.0 : 0.0;
    for (int L = 0; L < 2; L++) {
        float fl = float(L);
        float rate = (0.12 + 0.05 * fl) * (1.0 + 0.7 * reveal + 0.4 * gMid);
        float life = fract(TIME * rate + fl * 0.5);
        vec3 drift = vec3(sin(TIME * 0.7 + fl * 3.0) * 0.04 * life,
                          life * life * (0.2 + 0.2 * gHigh + 0.3 * reveal) + life * 0.04,
                          cos(TIME * 0.6 + fl * 2.0) * 0.04 * life);
        vec3 o = ro - drift + fl * vec3(0.0123, 0.0171, 0.0097);
        float fade = smoothstep(0.0, 0.1, life) * (1.0 - life);
        float dt = (t1 - t0) / 40.0;
        vec3 last = vec3(-999.0);
        for (int k = 0; k < 40; k++) {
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
            float sd = mdl(home);
            if (sd < -0.006 || sd > 0.018) continue;
            if (exposedAt(home) < 0.5) continue;
            float fresh = gPhase < 0.5 && !gPeel ? exp(-(home.y - gFront) / 0.09) : 0.0;
            vec3 col = mix(vec3(1.0, 0.96, 0.92), laserCol(floor(hh.z * 3.999)) * 1.5, clamp(fresh * 1.2 + 0.15, 0.0, 1.0));
            acc += col * exp(-d * d / (RAD * RAD)) * fade * (0.55 + 0.6 * gBeat + 0.25 * gBass + fresh * 0.8);
        }
    }
    return acc * particleAmt;
}
vec3 tipFx(vec3 ro, vec3 rd, float tHit) {
    if (gFire <= 0.0) return vec3(0.0);
    vec3 TOP = topPoint();
    vec3 acc = vec3(0.0);
    vec3 lt = TOP + vec3(0.0, 0.03, 0.0) - ro; float tl = dot(lt, rd);
    if (gModel == 0) {
        if (tl > 0.0 && tl < tHit + 0.1) {
            float fl = 0.85 + 0.15 * sin(TIME * 23.0) + 0.1 * sin(TIME * 37.0) + 0.3 * gBass;
            float d = length((lt - rd * tl) * vec3(1.0, 0.55, 1.0));
            acc += (vec3(1.0, 0.85, 0.55) * exp(-d / 0.012) * 1.6 + vec3(1.0, 0.45, 0.12) * exp(-d / 0.05) * 0.5 + vec3(1.0, 0.35, 0.1) * exp(-d / 0.2) * 0.08) * fl;
        }
        for (int j = 0; j < 10; j++) {
            float s = h11(float(j) * 11.7 + 3.0);
            float life = fract(TIME * (0.5 + 0.6 * s) + s * 7.0);
            vec3 p = TOP + vec3(sin(TIME * 2.0 + s * 30.0) * 0.05 * life, 0.04 + life * (0.5 + 0.4 * gHigh), cos(TIME * 1.7 + s * 20.0) * 0.05 * life);
            vec3 rel = p - ro; float tp = dot(rel, rd);
            if (tp < 0.0 || tp > tHit) continue;
            acc += vec3(1.0, 0.55, 0.2) * exp(-dot(rel - rd * tp, rel - rd * tp) / 0.00002) * (1.0 - life) * 1.4;
        }
    } else if (tl > 0.0 && tl < tHit + 0.05) {
        // aviation beacon + a tip flare that breathes with the bass
        float d = length(lt - rd * tl);
        float blink = step(0.55, fract(TIME * 0.8));
        acc += vec3(1.0, 0.08, 0.04) * exp(-d / 0.006) * 2.0 * blink;
        acc += vec3(1.0, 0.15, 0.08) * exp(-d / 0.05) * 0.25 * blink;
        acc += laserCol(0.0) * exp(-d / 0.09) * 0.12 * (0.5 + gBass);
    }
    return acc * gFire;
}

// ── shading ──────────────────────────────────────────────────────────────
const vec3 KEY = vec3(-0.45, 0.78, 0.43);
float gScanY; vec3 gScanC;
vec3 shade(vec3 p, vec3 rd, float m) {
    vec3 n = calcNormal(p);
    vec3 L = normalize(KEY);
    float sh = softShadow(p + n * 0.004, L);
    float ao = calcAO(p, n);
    float fre = pow(1.0 - max(dot(n, -rd), 0.0), 4.0);
    vec3 alb; float spec = 0.0, rough = 0.6, chrome = 0.0;
    float yb = p.y + 0.66;
    if (m < 0.5) { alb = vec3(0.02); spec = 0.5; rough = 0.2; }
    else if (m < 1.5) { alb = vec3(0.03); spec = 0.35; }
    else {
        alb = marble(p, spec, chrome);
        if (m > 3.5) { spec = max(spec, 0.5); rough = 0.3; } else rough = 0.55;
    }
    float wrap = m > 2.5 ? 0.35 : 0.0;
    float dif = clamp((dot(n, L) + wrap) / (1.0 + wrap), 0.0, 1.0) * sh;
    vec3 hv = normalize(L - rd);
    float sp = pow(max(dot(n, hv), 0.0), mix(16.0, 90.0, 1.0 - rough)) * spec * sh;
    vec3 col = alb * (vec3(1.0, 0.96, 0.9) * dif * 2.2 + vec3(0.32, 0.36, 0.5) * (0.5 + 0.5 * n.y) * 0.32 * ao);
    vec3 R = normalize(vec3(0.6, 0.35, -0.75));
    col += alb * vec3(0.55, 0.65, 0.95) * pow(clamp(dot(n, R), 0.0, 1.0), 2.0) * 0.9 * ao;
    col += vec3(1.0, 0.97, 0.92) * sp * 1.6;
    col += vec3(0.6, 0.7, 0.9) * fre * 0.12 * ao * step(2.5, m);
    if (chrome > 0.5 && m > 2.5) col += skyCol(reflect(rd, n)) * (0.9 + 2.0 * fre) * ao + alb * 0.05;
    if (m > 2.5) col += alb * vec3(1.0, 0.95, 0.9) * 0.08 * (1.0 - ao);
    // laser impacts light the stone and heat it
    for (int i = 0; i < NL; i++) {
        if (gP[i] < 0.02) continue;
        vec3 c = laserCol(float(i));
        vec3 dl = gH[i] + n * 0.0 + vec3(0.0, 0.03, 0.0) - p;
        float dd = dot(dl, dl);
        float lam = max(dot(n, dl * inversesqrt(dd)), 0.0);
        col += max(alb, vec3(0.08)) * (c * 0.7 + vec3(0.5, 0.25, 0.1)) * lam * gP[i] * 0.05 / (dd + 0.01);
        float heat = exp(-dd / 0.0035) * gP[i] * heatGlow;
        col += mix(vec3(1.0, 0.35, 0.08), vec3(1.0, 0.85, 0.6), clamp(heat, 0.0, 1.0)) * heat * 1.5 * step(2.5, m);
    }
    // the fresh cut glows molten
    if (m > 2.5 && m < 3.5 && gPhase < 0.5) {
        float e;
        if (gPeel) e = exp(-max(mdl(p) - gShell, 0.0) / 0.02) * 0.6;
        else e = exp(-max(frontH(p.xz) - p.y, 0.0) / 0.012) * smoothstep(-0.66, -0.6, p.y);
        col += vec3(1.0, 0.42, 0.14) * e * (0.12 + 0.35 * gBass) * heatGlow;
    }
    if (m > 3.5) {
        float ex = exposedAt(p);
        // skin glitter with the highs
        vec3 cell = floor(p * 95.0);
        float g = step(0.965, h13(cell + floor(TIME * 7.0)));
        col += mix(vec3(1.0), laserCol(floor(h13(cell * 1.3) * 3.999)), 0.4) * g * (0.12 + 1.3 * gHigh) * ex;
        if (isBuilding() && windowLights > 0.0 && abs(n.y) < 0.45 && yb > 0.12) {
            vec2 tg = normalize(vec2(-n.z, n.x) + 1e-5);
            float u = dot(p.xz, tg);
            float fid = floor(atan(n.z, n.x) * 1.27 + 8.0);
            float fu = fract(u / 0.021), fv = fract(yb / 0.022);
            vec3 wid = vec3(floor(u / 0.021), floor(yb / 0.022), fid);
            float mask = step(0.25, fu) * step(fu, 0.72) * step(0.28, fv) * step(fv, 0.78);
            float climb = gReveal > 0.0 ? clamp((gRevT - IGNITE) * 0.35 - yb * 0.6 + 0.2, 0.0, 1.0) : 0.0;
            float frac = 0.1 + 0.25 * gMid + 0.55 * climb;
            float lit = step(h13(wid), frac) + step(0.93, h13(wid * 1.9 + floor(TIME * 4.0))) * gBeat;
            vec3 wc = mix(vec3(1.0, 0.72, 0.4), laserCol(floor(h13(wid * 2.3) * 4.0)), step(0.75, h13(wid * 3.7)));
            col += wc * mask * min(lit, 1.0) * 1.3 * windowLights * ex;
        }
        // crown lights
        float crown = ex * windowLights * (0.4 + 0.6 * gReveal);
        if (gModel == 1 && yb > 0.98 && yb < 1.27) {
            float tier = yb < 1.08 ? 0.0 : (yb < 1.17 ? 1.0 : 2.0);
            col += laserCol(tier + floor(TIME * 0.5)) * (0.5 + 0.9 * gBass) * crown * 0.9;
        }
        if (gModel == 2 && yb > 0.86 && yb < 1.16)
            col += vec3(1.0, 0.86, 0.6) * smoothstep(0.75, 1.0, fract(yb * 46.0 + length(p.xz) * 20.0)) * (0.6 + 0.8 * gBass) * crown;
        if (gModel == 4 && yb > 1.07)
            col += vec3(0.85, 0.9, 1.0) * (0.4 + 0.8 * gBass) * crown;
        if (gModel == 5 && yb > 0.3 && abs(p.z) > 0.1 && abs(p.x) > 0.27)
            col += laserCol(1.0) * step(0.75, fract(p.z * 28.0 - TIME * 0.6)) * (0.5 + gBass) * crown;
    }
    // the laser scan sheet draws a contour line on everything it crosses
    if (scanSheet > 0.0 && m > 0.5)
        col += gScanC * exp(-abs(p.y - gScanY) / 0.0035) * 1.6 * scanSheet;
    // stage: Manhattan street grid with taxi streaks
    if (m < 0.5) {
        vec2 g = rot(0.506) * p.xz;
        float av = abs(fract(g.x / 0.62) - 0.5) * 0.62, st = abs(fract(g.y / 0.2) - 0.5) * 0.2;
        float lines = exp(-av / 0.006) + 0.5 * exp(-st / 0.004);
        float r = length(p.xz);
        float fadeR = smoothstep(0.75, 1.0, r) * smoothstep(4.6, 3.6, r);
        vec3 gc = mix(vec3(0.15, 0.4, 1.0), laserCol(1.0), 0.4) * lines * 0.12;
        float lane = floor(g.x / 0.62);
        float taxi = smoothstep(0.85, 1.0, fract(g.y * 0.8 - TIME * (0.6 + 0.3 * h11(lane)) * (1.0 + gEnergy) + h11(lane * 3.0)));
        gc += vec3(1.0, 0.75, 0.1) * taxi * exp(-av / 0.01) * 0.8;
        float xs = floor(g.y / 0.2);
        float cross = smoothstep(0.9, 1.0, fract(g.x * 0.5 + TIME * 0.5 * (0.5 + h11(xs)) + h11(xs * 7.0)));
        gc += vec3(1.0, 0.2, 0.15) * cross * exp(-st / 0.006) * 0.4;
        col += gc * fadeR * streetGrid * (0.6 + 0.8 * gBass);
        // laser pools on the stage
        for (int i = 0; i < NL; i += 3) {
            if (gP[i] < 0.02) continue;
            vec2 d = p.xz - gH[i].xz;
            col += laserCol(float(i)) * exp(-dot(d, d) / 0.6) * 0.04 * gP[i];
        }
        col += skyCol(reflect(rd, n)) * 0.35 * fre;
    }
    if (m > 0.5 && m < 1.5) col += laserCol(0.0) * exp(-abs(p.y + 0.82) / 0.006) * (0.4 + 1.6 * gBass);
    return col;
}

vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    gFlip = texture2D(sdfTex, vec2(0.5 / A_W, 0.5 / A_H)).b > 0.5 ? 1.0 : 0.0;
    readAudio();
    timeline();

    float ca = camAngle + TIME * orbitSpeed * 0.25;
    vec3 ro = vec3(sin(ca) * camDist, camHeight + 0.08 * sin(TIME * 0.13), cos(ca) * camDist);
    vec3 ta = vec3(0.0, 0.05, 0.0);
    vec3 fw = normalize(ta - ro), rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    ro += (rt * sin(TIME * 41.0) + up * cos(TIME * 37.0)) * 0.012 * shake * gBeat;
    float f = 1.75 * zoom;
    vec3 rd = normalize(fw * f + uv.x * rt + uv.y * up);

    setupLasers(ro, fw, rt, up, f, asp);
    setupDebris();
    gScanY = mix(0.85, -0.7, fract(TIME * 0.11 * scanSpeed));
    gScanC = laserCol(floor(TIME * 0.11 * scanSpeed) + 1.0);

    float t = 0.0, m = -1.0;
    for (int i = 0; i < 120; i++) {
        vec2 h = map(ro + rd * t);
        if (h.x < 0.0008 * (1.0 + t)) { m = h.y; break; }
        t += h.x * 0.85;
        if (t > 16.0) break;
    }
    vec3 bg = skyCol(rd) + fireworksFx(rd, ca);
    vec3 col = bg;
    float alpha = 0.0;
    if (m >= 0.0) {
        vec3 p = ro + rd * t;
        col = shade(p, rd, m);
        col = mix(col, bg, 1.0 - exp(-0.01 * t * t));
        alpha = 1.0;
    } else t = 40.0;

    vec3 fx = beams(ro, rd, t) + sparks(ro, rd, t) + motes(ro, rd, t) + tipFx(ro, rd, t);
    // dust haze around the impacts
    for (int i = 0; i < NL; i++) {
        if (gP[i] < 0.02) continue;
        vec3 rel = gH[i] - ro; float tp = clamp(dot(rel, rd), 0.0, t);
        float d = length(rel - rd * tp);
        fx += (vec3(0.75, 0.72, 0.7) + laserCol(float(i)) * 0.3) * exp(-d * d / 0.02) * 0.03 * gP[i] * hazeAmt * step(gPhase, 0.5);
    }
    // the scan sheet as a thin plane of light in the haze
    if (scanSheet > 0.0 && abs(rd.y) > 1e-4) {
        float tp = (gScanY - ro.y) / rd.y;
        if (tp > 0.0 && tp < t) {
            float r = length((ro + rd * tp).xz);
            fx += gScanC * min(0.004 / abs(rd.y), 0.5) * smoothstep(1.8, 0.5, r) * scanSheet * (0.4 + 0.6 * hazeAmt) * (0.6 + gMid);
        }
    }
    col += fx;
    alpha = max(alpha, clamp(dot(fx, vec3(0.33)), 0.0, 1.0));

    col *= exposure;
    col = aces(col);
    col = pow(col, vec3(1.0 / 2.2));
    col *= 1.0 - 0.22 * dot(uv, uv);
    col *= 1.0 + (0.2 * audioBass + 0.12 * audioMid + 0.1 * audioBeatPulse) * audioReact;
    col += (h13(vec3(gl_FragCoord.xy, TIME * 60.0)) - 0.5) * 0.012;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), transparentBg ? alpha : 1.0);
}
