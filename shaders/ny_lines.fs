/*{
  "DESCRIPTION": "A reduced transit diagram that draws itself: coloured strokes running only at 45 and 90 degrees with rounded corners, stations popping in behind the pen, small trains easing from stop to stop, each route erasing and re-routing in its own time. Bass thickens the strokes, highs swell the stations. Paper, night and mono looks.",
  "CREDIT": "shader-line: analytic octilinear polylines with filleted corners and arc-length masks, stateless. After Vignelli's 1972 diagram and Harry Beck.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Minimal"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "drawSpeed",   "LABEL": "Draw Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "lineCount",   "LABEL": "Routes",            "TYPE": "float", "MIN": 1.0, "MAX": 10.0, "DEFAULT": 10.0, "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom Out",          "TYPE": "float", "MIN": 0.5, "MAX": 1.6, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "swayDrift",   "LABEL": "Map Drift",         "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "thickness",   "LABEL": "Stroke Width",      "TYPE": "float", "MIN": 0.3, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Lines" },
    { "NAME": "cornerRadius","LABEL": "Corner Radius",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Lines" },
    { "NAME": "stations",    "LABEL": "Stations",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Lines" },
    { "NAME": "trains",      "LABEL": "Trains",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Lines" },
    { "NAME": "trainSpeed",  "LABEL": "Train Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Lines" },
    { "NAME": "night",       "LABEL": "Night",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Look" },
    { "NAME": "mono",        "LABEL": "Mono (one red)",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Look" },
    { "NAME": "water",       "LABEL": "Water",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Look" },
    { "NAME": "paperTex",    "LABEL": "Paper Texture",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Look" },
    { "NAME": "lineColorA",  "LABEL": "Line Colour 1",     "TYPE": "color", "DEFAULT": [0.933, 0.208, 0.180, 1.0],    "GROUP": "Look" },
    { "NAME": "lineColorB",  "LABEL": "Line Colour 2",     "TYPE": "color", "DEFAULT": [0.000, 0.224, 0.651, 1.0],    "GROUP": "Look" },
    { "NAME": "lineColorC",  "LABEL": "Line Colour 3",     "TYPE": "color", "DEFAULT": [1.000, 0.388, 0.098, 1.0],    "GROUP": "Look" },
    { "NAME": "lineColorD",  "LABEL": "Line Colour 4",     "TYPE": "color", "DEFAULT": [0.988, 0.800, 0.039, 1.0],    "GROUP": "Look" },
    { "NAME": "paperColor",  "LABEL": "Paper Colour",      "TYPE": "color", "DEFAULT": [0.965, 0.945, 0.905, 1.0],    "GROUP": "Look" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [
    { "TARGET": "routeBuf", "WIDTH": "11", "HEIGHT": "12", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_drawSpeed (TIME * drawSpeed)
#define ACC_swayDrift (TIME * swayDrift)
#define ACC_trainSpeed (TIME * trainSpeed)


// Stateless (the one buffer is not persistent: it is rebuilt every frame). Every route is an octilinear polyline
// built from hashes; pass 0 writes the vertices into a tiny texture, the pixel finds its distance to each route and
// its arc length along it, and the "pen" is just a moving limit on arc length.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const int NV = 10;            // vertices per route
const float G = 0.13;         // grid cell

float hash11(float x) { x = fract(x * 0.1031); x *= x + 33.33; x *= x + x; return fract(x); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise2(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
float sstep5(float x) { x = clamp(x, 0.0, 1.0); return x * x * x * (x * (x * 6.0 - 15.0) + 10.0); }
float snapG(float x) { return floor(x / G + 0.5) * G; }

// step along one of 8 directions, sized so diagonals land on the grid
vec2 dir8(float k) {
    float tx = abs(mod(k, 8.0) - 4.0), ty = abs(mod(k - 2.0, 8.0) - 4.0);
    return clamp(vec2(tx, ty) - 2.0, -1.0, 1.0);
}

// Four route colours are inputs (red, blue, orange, yellow by default). The other routes keep their own
// colour at the defaults and move with the input they are paired with, so the whole map recolours together.
vec3 mta(int i) {
    if (i == 0) return lineColorA.rgb;              // red
    if (i == 1) return lineColorB.rgb;              // blue
    if (i == 2 || i == 8) return lineColorC.rgb;    // orange
    if (i == 3) return lineColorD.rgb;              // yellow
    if (i == 5) return clamp(vec3(0.725, 0.200, 0.678) + lineColorA.rgb - vec3(0.933, 0.208, 0.180), 0.0, 1.0);   // purple
    if (i == 6) return clamp(vec3(0.600, 0.400, 0.200) + lineColorC.rgb - vec3(1.000, 0.388, 0.098), 0.0, 1.0);   // brown
    if (i == 7) return clamp(vec3(0.655, 0.663, 0.675) + lineColorD.rgb - vec3(0.988, 0.800, 0.039), 0.0, 1.0);   // grey
    return clamp(vec3(0.000, 0.576, 0.235) + lineColorB.rgb - vec3(0.000, 0.224, 0.651), 0.0, 1.0);               // green
}

const float ASP = 1.7777778;   // the map is laid out for 16:9; other shapes crop or show more ground
const vec2 BUFSZ = vec2(11.0, 12.0);

float routePhase(float fi) {
    float per = 30.0 + 22.0 * hash11(fi * 13.7 + 1.9);
    return ACC_drawSpeed * 4.0 / per + hash11(fi * 7.3 + 4.4) + fi * 0.37;
}
float baseRad() { return max(0.012 + 0.16 * cornerRadius, 0.013 * thickness * (1.0 + 0.14 * audioReact * audioBass)); }

// Pass 0, once per frame into an 11 x 12 texture: every route's vertices, so no pixel ever walks the hashes.
// One row per route. Column v: (vertex xy, arc length there, corner trim). Column 10: the bounding box.
vec4 routeData(vec2 fc) {
    float vi = floor(fc.x), ri = floor(fc.y);
    float seed, trunk = -1.0, rad;
    if (ri < 10.0) { seed = ri * 17.0 + floor(routePhase(ri)) * 7.31 + 2.0; trunk = ri < 4.0 ? ri : -1.0; rad = baseRad(); }
    else { seed = 91.0 + (ri - 10.0) * 37.0; rad = 0.07; }

    float h0 = hash11(seed * 1.31 + 0.7);
    float k0 = h0 < 0.42 ? 0.0 : (h0 < 0.60 ? 4.0 : (h0 < 0.82 ? 2.0 : 6.0));
    float perpPos = hash11(seed * 2.17 + 3.1) * 2.0 - 1.0;
    if (trunk >= 0.0) { k0 = 2.0; }
    vec2 a0 = dir8(k0), pp = vec2(-a0.y, a0.x);
    float horiz = abs(a0.x);
    float ext = mix(1.0, ASP, horiz), extP = mix(ASP, 1.0, horiz);
    vec2 pos = -a0 * snapG(ext + 0.2) + pp * snapG(perpPos * extP * 0.86);
    if (trunk >= 0.0) pos = vec2(snapG(-ASP * 0.42) + trunk * G * 0.5, -snapG(1.2));

    float o = 0.0, L = 0.0;
    vec2 lo = pos, hi = pos, aPrev = vec2(0.0);
    vec4 outA = vec4(pos, 0.0, 0.0);
    for (int j = ZERO + 1; j < NV; j++) {
        float fj = float(j);
        float n = 2.0 + floor(hash11(seed * 3.7 + fj * 5.3) * 4.0);
        if (j == 1 && trunk >= 0.0) n = 5.0 + trunk;
        vec2 d8 = dir8(k0 + o);
        float dg = abs(d8.x * d8.y);                 // 1 on a diagonal
        vec2 a = d8 * mix(1.0, 0.70710678, dg);
        if (vi == fj - 1.0) {
            float cr = aPrev.x * a.y - aPrev.y * a.x;
            outA = vec4(pos, L, abs(cr) > 0.01 ? rad * 0.41421 : 0.0);
        }
        pos += d8 * G * n; L += G * n * mix(1.0, 1.41421356, dg);
        lo = min(lo, pos); hi = max(hi, pos);
        aPrev = a;
        o = clamp(o + (hash11(seed * 7.9 + fj * 11.1) < 0.5 ? -1.0 : 1.0), -1.0, 1.0);
    }
    if (vi == float(NV - 1)) outA = vec4(pos, L, 0.0);
    if (vi == float(NV)) outA = vec4(lo, hi);
    return outA;
}

vec4 rd(float col, float row) { return texture(routeBuf, (vec2(col, row) + 0.5) / BUFSZ); }

// Distance to route ri and arc length along it. headF / tailF: the visible window as fractions of its length.
// returns (distance to the nearest visible piece, arc length there, route length, 0)
vec4 routeDist(vec2 p, float ri, float rad, float headF, float tailF, float reach) {
    float L = rd(float(NV - 1), ri).z;
    vec4 bx = rd(float(NV), ri);
    vec2 bb = max(bx.xy - p, p - bx.zw);
    if (max(bb.x, bb.y) > reach) return vec4(1e3, 0.0, L, 0.0);
    float head = L * headF, tail = L * tailF;
    float bestD = 1e3, bestS = 0.0;
    vec4 vA = rd(0.0, ri), vB = rd(1.0, ri);
    for (int j = ZERO; j < NV - 1; j++) {
        vec4 vC = rd(min(float(j) + 2.0, float(NV - 1)), ri);
        // skip a segment whose box is out of reach
        vec2 sb = max(min(vA.xy, vB.xy) - p, p - max(vA.xy, vB.xy));
        if (max(sb.x, sb.y) < reach) {
            float len = vB.z - vA.z, S = vA.z, tlPrev = vA.w, tlNext = vB.w;
            vec2 a = (vB.xy - vA.xy) / len;
            if (tlNext > 0.0) {
                vec2 b = (vC.xy - vB.xy) / (vC.z - vB.z);
                float cr = a.x * b.y - a.y * b.x;
                vec2 nrm = sign(cr) * vec2(-a.y, a.x);
                vec2 q = p - (vB.xy - a * tlNext + nrm * rad);
                if (dot(q, a) >= 0.0 && dot(q, b) <= 0.0) {
                    vec2 m = (a + b) * 0.5411961;      // unit bisector of a 45 degree turn
                    float d = abs(length(q) - rad);
                    float s = S + len + dot(p - vB.xy, m) * 1.0823922;
                    d += max(max(s - head, tail - s), 0.0) * 40.0;
                    if (d < bestD) { bestD = d; bestS = s; }
                }
            }
            float hh = dot(p - vA.xy, a);
            if (hh >= tlPrev && hh <= len - tlNext) {
                float d = abs((p.x - vA.x) * a.y - (p.y - vA.y) * a.x);
                float s = S + hh;
                d += max(max(s - head, tail - s), 0.0) * 40.0;       // hidden parts recede steeply: a clean cut at the pen
                if (d < bestD) { bestD = d; bestS = s; }
            }
        }
        vA = vB; vB = vC;
    }
    return vec4(bestD, bestS, L, 0.0);
}

void main() {
    if (PASSINDEX == 0) { gl_FragColor = routeData(gl_FragCoord.xy); return; }
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y * zoom;

    // the map breathes on a slow arc (two clocks, never a straight slide)
    float sw = ACC_swayDrift;
    vec2 p = uv * zoom + 0.05 * vec2(sin(sw * 0.31), sin(sw * 0.23 + 1.3)) * min(swayDrift * 5.0, 1.0);

    // touch: a soft lens where the finger is, sheared a little by the gesture. Nothing when untouched.
    float touch = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0) * zoom;
    vec2 dm = p - mp;
    float lens = exp(-dot(dm, dm) / 0.16);
    p -= dm * 0.38 * touch * lens;
    p -= mouseDelta * vec2(asp, 1.0) * 2.5 * touch * lens;

    float bass = audioReact * audioBass, high = audioReact * audioHigh, mid = audioReact * audioMid;
    float w = 0.026 * thickness * (1.0 + 0.14 * bass) * (1.0 + 0.5 * touch * lens);
    float rad = baseRad();

    // ground
    vec3 paper = paperColor.rgb;
    float paperDark = smoothstep(0.45, 0.25, dot(paper, vec3(0.3, 0.55, 0.15)));   // a dark paper turns the ink light
    vec3 dark = vec3(0.016, 0.018, 0.026);
    vec3 ground = mix(paper, dark, night);
    float fib = vnoise2(gl_FragCoord.xy * vec2(0.9, 0.35)) * 0.6 + vnoise2(gl_FragCoord.xy * 0.13) * 0.4;
    ground *= 1.0 - paperTex * 0.07 * (fib - 0.5) * (1.0 - 0.6 * night);
    vec3 col = ground;

    // water: two wide octilinear bands, fixed
    vec3 waterCol = mix(vec3(0.565, 0.765, 0.905), vec3(0.035, 0.075, 0.14), night);
    waterCol = mix(waterCol, mix(vec3(0.86, 0.85, 0.82), vec3(0.05, 0.052, 0.06), night), mono);
    for (int i = ZERO; i < 2; i++) {
        float fi = float(i);
        vec4 r = routeDist(p, 10.0 + fi, 0.07, 1.0, 0.0, 0.3);
        float ww = 0.10 + 0.07 * fi;
        float a = smoothstep(ww + px, ww - px, r.x);
        col = mix(col, waterCol, a * water);
    }

    vec3 ink = mix(vec3(0.10, 0.10, 0.11), vec3(0.92, 0.92, 0.90), max(night, paperDark));
    vec3 dotFill = mix(vec3(1.0), vec3(0.02, 0.022, 0.03), max(night, paperDark));
    float sp = G * 3.0;
    vec3 glow = vec3(0.0);

    for (int i = ZERO; i < 10; i++) {
        float fi = float(i);
        float on = smoothstep(fi, fi + 1.0, lineCount);
        if (on <= 0.0) continue;
        float hp = hash11(fi * 13.7 + 1.9);
        float u = fract(routePhase(fi));
        float headF = sstep5(u / 0.30);
        float tailF = sstep5((u - 0.74) / 0.26);
        vec4 r = routeDist(p, fi, rad, headF, tailF, 0.2);
        if (r.x > 0.2) continue;                     // nothing of this route near this pixel
        float d = r.x, s = r.y, L = r.z;
        float head = L * headF, tail = L * tailF;
        float wl = w * on;

        vec3 lc = mta(i);
        vec3 lcN = mix(lc, lc * 1.15 + 0.06, night);
        vec3 lcol = mix(lcN, i == 0 ? lcN : ink, mono);

        float a = smoothstep(wl * 0.5 + px, wl * 0.5 - px, d);
        col = mix(col, lcol, a);
        if (night > 0.0) glow += lcol * exp(-max(d - wl * 0.5, 0.0) * 22.0) * 0.22 * on * smoothstep(0.2, 0.12, d);

        // train: eases from stop to stop, dwells, leaves
        float q = ACC_trainSpeed * (0.9 + 0.5 * hp) + hp * 9.0;
        float Lr = max(floor(L / sp), 1.0);
        float stn = mod(floor(q), Lr), f = fract(q);
        float ts = (stn + sstep5((f - 0.2) / 0.6)) * sp;
        float endFade = smoothstep(0.0, 0.5, stn + f) * smoothstep(Lr, Lr - 0.5, stn + f);
        float tl = 0.055 * (1.0 + 0.6 * sin(PI * sstep5((f - 0.2) / 0.6)));   // stretches while it travels
        float td = max(abs(s - ts) - tl, 0.0);
        float ta = smoothstep(wl * 0.26 + px, wl * 0.26 - px, length(vec2(td, d)));
        col = mix(col, mix(dotFill, vec3(1.0), 0.0), ta * trains * endFade * a * (0.85 + 0.15 * min(mid, 1.0)));

        // stations: pop in behind the pen with a little overshoot, shrink away before the eraser
        float sk = floor(s / sp + 0.5) * sp;
        float kk = max(head - sk, 0.0) / 0.09;
        float pop = (1.0 - exp(-5.0 * kk) * cos(7.0 * kk)) * step(0.0001, kk);
        pop *= smoothstep(0.0, 0.12, sk - tail) * step(0.5 * sp, sk);
        float rs = wl * 0.62 * pop * stations * (1.0 + 0.22 * high);
        float dd = length(vec2(s - sk, d));
        float ring = smoothstep(rs + px, rs - px, dd);
        float fill = smoothstep(rs * 0.72 + px, rs * 0.72 - px, dd);
        float sa = step(0.002, rs);
        col = mix(col, mix(ink, lcol, 0.25 * night), ring * sa);
        col = mix(col, dotFill, fill * sa);

        // the pen: a round head leading the stroke while it is drawing
        float pen = (1.0 - smoothstep(0.92, 1.0, headF)) * smoothstep(0.0, 0.03, headF);
        float dp = length(vec2(s - head, d));
        float pr = wl * 0.5;
        col = mix(col, lcol, smoothstep(pr + px, pr - px, dp) * pen * step(0.0, head - s + pr));
    }

    col += glow * night * (0.8 + 0.4 * bass);
    col *= 1.0 - 0.10 * dot(uv * vec2(0.55, 1.0), uv * vec2(0.55, 1.0)) * (0.4 + 0.6 * night);
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
