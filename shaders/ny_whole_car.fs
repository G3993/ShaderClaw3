/*{
  "DESCRIPTION": "Whole Car: painted 1980s subway cars sliding past on black, row over row, each row its own direction and speed. Steel, rust and window glass under top-to-bottom paint: colour fields, zigzag bolts, cloud puffs and glints, never a letter. Wave bends the tracks into interleaved ribbons; Rows zooms from one car side to a stacked pattern. Bass swells the waves; a finger bulges the car under it and lays fresh wet paint.",
  "CREDIT": "shader-line / Shades of New York: 2D ribbon coordinates along sine tracks, layered procedural paint (rotated zigzag bands with outline and shine, cloud SDFs), box motion blur along the track. After swipe cards 097A + 097B.",
  "CATEGORIES": ["Generator", "Shades of New York", "Culture", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "rows",       "LABEL": "Rows",              "TYPE": "float", "MIN": 1.0, "MAX": 6.0, "DEFAULT": 2.8,  "GROUP": "Scene" },
    { "NAME": "wave",       "LABEL": "Wave",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Scene" },
    { "NAME": "waveLen",    "LABEL": "Wave Length",       "TYPE": "float", "MIN": 0.4, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "speed",      "LABEL": "Train Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.3, "GROUP": "Scene" },
    { "NAME": "drift",      "LABEL": "Row Drift",         "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "blur",       "LABEL": "Motion Blur",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.04, "GROUP": "Scene" },
    { "NAME": "coverage",   "LABEL": "Paint Coverage",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Paint" },
    { "NAME": "bolts",      "LABEL": "Bolts",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Paint" },
    { "NAME": "paintScale", "LABEL": "Mark Size",         "TYPE": "float", "MIN": 0.5, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Paint" },
    { "NAME": "hueShift",   "LABEL": "Palette Shift",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Paint" },
    { "NAME": "vivid",      "LABEL": "Vivid",             "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Paint" },
    { "NAME": "wear",       "LABEL": "Rust and Wear",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Paint" },
    { "NAME": "paintA",     "LABEL": "Paint Colour 1",    "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.52, 1.0],        "GROUP": "Paint" },
    { "NAME": "paintB",     "LABEL": "Paint Colour 2",    "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.04, 1.0],        "GROUP": "Paint" },
    { "NAME": "paintC",     "LABEL": "Paint Colour 3",    "TYPE": "color", "DEFAULT": [0.06, 0.62, 1.0, 1.0],        "GROUP": "Paint" },
    { "NAME": "paintD",     "LABEL": "Paint Colour 4",    "TYPE": "color", "DEFAULT": [1.0, 0.36, 0.03, 1.0],        "GROUP": "Paint" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lamps",      "LABEL": "Lamps and Windows", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_speed (TIME * speed)
#define ACC_drift (TIME * drift)


// One pass, 2D. Each row is a ribbon with coordinates (s along the track, v across the car, -1 skirt .. +1 roof).

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float HALFH = 0.40;      // half height of a car, in row spacings
const float CL = 9.0;          // car length in units of half height

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// six cans: four are inputs, purple and mint keep their own colour at the defaults and move with cans 1 and 3
vec3 pal(float h) {
    float i = floor(fract(h + hueShift) * 6.0);
    vec3 c = paintA.rgb;                                  // hot pink
    if (i > 0.5) c = paintB.rgb;                          // yellow
    if (i > 1.5) c = paintC.rgb;                          // blue
    if (i > 2.5) c = paintD.rgb;                          // orange
    if (i > 3.5) c = clamp(vec3(0.56, 0.24, 0.92) + paintA.rgb - vec3(1.0, 0.08, 0.52), 0.0, 1.0);   // purple
    if (i > 4.5) c = clamp(vec3(0.50, 0.90, 0.86) + paintC.rgb - vec3(0.06, 0.62, 1.0), 0.0, 1.0);   // mint
    float l = dot(c, vec3(0.3, 0.55, 0.15));
    return max(mix(vec3(l), c, 0.35 + 0.65 * vivid), 0.0);
}

// the paint on one car: fields, bolts, clouds, glints. p = (along, across); aa = pixel size in these units
vec3 paintLayer(vec2 p, float seed, float aa, float sparkle) {
    p.x /= paintScale; p.y /= mix(1.0, paintScale, 0.5);
    aa /= paintScale;
    // two big colour fields with a torn edge
    float f0 = vn(vec2(p.x * 0.45 + seed * 5.0, p.y * 0.5 + seed)) + 0.25 * (vn(p * 2.2 + seed) - 0.5);
    vec3 col = mix(pal(seed * 0.37 + 0.10), pal(seed * 0.61 + 0.55), smoothstep(0.48, 0.52, f0)) * 0.9;
    col *= 0.82 + 0.3 * vn(p * vec2(3.0, 9.0) + seed);                               // uneven coats
    // three layers of zigzag bolts at different slants, each with a black outline and a line of shine
    for (int L = ZERO; L < 3; L++) {
        float fl = float(L);
        float ang = (0.55 + 0.35 * fl) * (mod(fl + floor(seed), 2.0) < 0.5 ? 1.0 : -1.0);
        float ca = cos(ang), sa = sin(ang);
        vec2 q = vec2(ca * p.x - sa * p.y, sa * p.x + ca * p.y) * (0.55 + 0.28 * fl) + vec2(seed * 3.1 + fl * 7.7, fl * 2.3 + seed);
        float tri = abs(fract(q.y * 0.8) - 0.5) * 2.0;
        float x = q.x + 0.42 * tri;
        float id = floor(x), fx = fract(x);
        float hsh = hash21(vec2(id, fl * 13.0 + seed));
        float on = smoothstep(0.02, -0.02, hsh - mix(0.0, 0.62, bolts));
        float wdt = 0.20 + 0.22 * hash11(id * 1.7 + fl + seed);
        float dE = (wdt - abs(fx - 0.5)) / (0.55 + 0.28 * fl);                       // > 0 inside, in p units
        float sc = 1.0;
        float fill = smoothstep(0.035 * sc, 0.035 * sc + aa, dE) * on;
        float outl = smoothstep(-0.045 * sc - aa, -0.045 * sc, dE) * on;
        vec3 c = pal(hsh * 7.3 + fl * 0.21 + seed * 0.13);
        c *= 0.85 + 0.25 * tri;                                                      // a fade along each bolt
        c = mix(c, vec3(1.0), 0.75 * smoothstep(0.02 + aa, 0.02, abs(dE - 0.10)) * step(0.5, hash11(id + fl * 3.0)));
        col = mix(col, vec3(0.015), outl);
        col = mix(col, c, fill);
    }
    // cloud puffs along the skirt
    float pitch = 0.40;
    float ci = floor(p.x / pitch);
    float dcl = 1e3;
    for (int k = ZERO; k < 2; k++) {
        float cc = ci + float(k);
        float hh = hash11(cc * 3.3 + seed);
        vec2 ctr = vec2((cc + 0.2 + 0.6 * hh) * pitch, -0.86 + 0.14 * hh);
        dcl = min(dcl, length(p - ctr) - (0.17 + 0.10 * hash11(cc + seed * 2.0)));
    }
    vec3 cloudC = mix(pal(seed * 0.9 + 0.83), vec3(0.86, 0.97, 0.95), 0.7);
    col = mix(col, vec3(0.015), smoothstep(0.05 + aa, 0.05, dcl));
    col = mix(col, cloudC * (0.8 + 0.2 * smoothstep(-0.25, 0.0, dcl)), smoothstep(aa, 0.0, dcl));
    // four-point glints
    vec2 g = p * 0.8 + seed * 1.7;
    vec2 gi = floor(g), gf = fract(g) - 0.5;
    vec2 gp = gf - (vec2(hash21(gi + 3.0), hash21(gi + 8.0)) - 0.5) * 0.6;
    float star = smoothstep(0.22, 0.0, length(gp)) / (1.0 + 900.0 * abs(gp.x * gp.y)) * step(0.62, hash21(gi + seed));
    col += vec3(1.0) * star * (1.2 + 2.0 * sparkle);
    return col;
}

// one car side: rgb + coverage
vec4 carTex(float s, float v, float row, float aa, float fresh, float sparkle) {
    float id = floor(s / CL), u = s - id * CL;
    float h = hash21(vec2(id, row));
    float seed = row * 17.0 + id * 3.0 + floor(h * 40.0);
    // steel: ribbed below the windows, plain above; rust creeping from seams
    float lower = smoothstep(0.12, 0.06, v);
    vec3 steelC = vec3(0.34, 0.35, 0.37) * (0.72 + 0.28 * (0.5 + 0.5 * cos(v * 46.0)) * lower) * (0.85 + 0.3 * vn(vec2(s * 3.0, v * 1.5 + row)));
    float rn = vn(vec2(s * 0.9 + row * 9.0, v * 1.6)) * 0.65 + vn(vec2(s * 7.0, v * 11.0 + row)) * 0.35;
    float rust = smoothstep(0.70 - 0.3 * wear, 0.86 - 0.2 * wear, rn + 0.10 * smoothstep(0.6, 1.0, abs(v)));
    steelC = mix(steelC, vec3(0.26, 0.11, 0.045) * (0.6 + 0.8 * vn(vec2(s * 14.0, v * 20.0))), rust * 0.85);
    // paint: always on the lower body, climbing over windows and roof with Coverage
    vec3 pc = paintLayer(vec2(u - CL * 0.5, v), seed, aa, sparkle);
    float cov = clamp(coverage + fresh, 0.0, 1.0);
    float topEdge = mix(0.10, 0.78, cov) + 0.3 * smoothstep(0.85, 1.0, cov) + 0.16 * (vn(vec2(s * 1.7 + row, id)) - 0.5) * (1.0 - cov * cov);
    float pm = smoothstep(topEdge + 0.02 + aa, topEdge - 0.02, v);
    // drips off the skirt and chips where the steel shows through
    pm *= smoothstep(-1.02 - 0.10 * pow(vn(vec2(s * 26.0, row)), 3.0), -0.98, v) * 0.0 + 1.0;
    float chip = smoothstep(0.80 - 0.25 * wear, 0.92 - 0.2 * wear, vn(vec2(s * 5.0 + 3.0, v * 7.0 + row * 3.0)) * 0.6 + rn * 0.5) * (1.0 - fresh);
    pm *= 1.0 - chip;
    pc *= 1.0 + 0.5 * fresh;
    vec3 col = mix(steelC, pc, pm);
    // grime rising from the skirt
    col *= 0.75 + 0.25 * smoothstep(-1.0, -0.6, v + 0.15 * vn(vec2(s * 2.0, row)));
    // windows
    float wv = smoothstep(0.18, 0.18 + 0.03 + aa, v) * smoothstep(0.66 + aa, 0.63, v);
    float wi = floor(u), wu = abs(fract(u) - 0.5);
    float isDoor = step(0.5, mod(wi, 3.0)) * 0.0 + smoothstep(0.1, 0.0, abs(mod(wi, 3.0) - 1.0));
    float ww = mix(0.36, 0.20, isDoor);
    float wm = smoothstep(ww + aa, ww - 0.02, wu) * wv;
    float hw = hash21(vec2(wi + id * 31.0, row));
    vec3 glass = vec3(0.012, 0.016, 0.022) + vec3(1.0, 0.72, 0.38) * (0.10 + 0.9 * smoothstep(0.45, 1.0, hw)) * lamps * (0.6 + 0.4 * smoothstep(0.2, 0.6, v));
    glass += vec3(0.5, 0.6, 0.7) * 0.10 * smoothstep(0.08, 0.0, abs(fract(u) - 0.3 - (v - 0.4) * 0.5));       // a slash of reflection
    float over = smoothstep(0.0, 0.25, cov * 0.45 - hw) * pm;                                                    // some windows are painted shut
    glass = mix(glass, pc * 0.8, over);
    float frame = smoothstep(ww + 0.05 + aa, ww + 0.03, wu) * smoothstep(0.14, 0.17, v) * smoothstep(0.70, 0.67, v) * (1.0 - wm);
    col = mix(col, steelC * 0.55, frame * (1.0 - 0.7 * over));
    col = mix(col, glass, wm);
    // door seams
    float seam = smoothstep(0.03 + aa, 0.012, abs(fract(u) - 0.5) - 0.0) * isDoor * smoothstep(0.75, 0.7, v);
    col *= 1.0 - 0.6 * seam * (1.0 - wm);
    // marker lamps at the car ends
    vec2 lp = vec2(min(u, CL - u) - 0.30, v + 0.05);
    float lamp = smoothstep(0.075, 0.03, length(lp)) + smoothstep(0.075, 0.03, length(lp - vec2(0.0, -0.22)));
    col = mix(col, vec3(0.02), smoothstep(0.11, 0.08, min(length(lp), length(lp - vec2(0.0, -0.22)))) * 0.8);
    col += vec3(1.0, 0.42, 0.06) * lamp * 2.2 * lamps;
    float body = smoothstep(0.10, 0.14 + aa, u) * smoothstep(CL - 0.10, CL - 0.14 - aa, u);
    return vec4(col, 1.0) * body;
}

// centre line of a row's track and its slope at x
vec2 track(float x, float row, float amp) {
    float k = 2.1 / waveLen, ph = row * 2.0;
    return vec2(row + amp * sin(x * k + ph), amp * k * cos(x * k + ph));
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float bass = audioReact * audioBass, hi = audioReact * audioHigh, lvl = audioReact * audioLevel;
    float zoomK = rows * 0.5;
    vec2 P = uv * zoomK;
    float pxs = zoomK * 2.0 / RENDERSIZE.y;

    // touch: the car under the finger swells toward you and takes fresh paint
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * zoomK;
    vec2 dm = P - mp;
    float g = clamp(press, 0.0, 2.0) * exp(-dot(dm, dm) * 2.2);
    P = mp + dm * (1.0 - 0.28 * g);

    P.y += ACC_drift * 0.12;
    float amp = wave * 0.44 * (1.0 + 0.22 * bass);
    float dith = ign(gl_FragCoord.xy);
    float aa = pxs / HALFH * 1.2;

    vec3 col = vec3(0.0);
    float rowBase = floor(P.y + 0.5);
    // rows above first, so nearer (lower) rows overlap them
    for (int r = ZERO; r < 3; r++) {
        float row = rowBase + 1.0 - float(r);
        vec2 tr = track(P.x, row, amp);
        float cs = 1.0 / sqrt(1.0 + tr.y * tr.y);
        float dy = (P.y - tr.x) * cs;
        float v = dy / HALFH;
        if (abs(v) > 1.75) continue;
        float h = hash11(row * 5.3 + 2.0);
        float dir = mod(row, 2.0) < 0.5 ? 1.0 : -1.0;
        float rate = 0.6 + 0.8 * h;
        // perpendicular foot along the track, so marks stay square to the car as it bends
        float s = (P.x - dy * tr.y * cs) / HALFH + dir * ACC_speed * rate * 4.0 + h * 40.0;
        // contact shadow on whatever is behind
        col *= 1.0 - 0.55 * smoothstep(-1.75, -1.25, v) * smoothstep(1.15, 0.9, v);
        // motion blur along the track
        float len = blur * (0.3 + speed) * rate * 2.2;
        vec4 acc = vec4(0.0);
        for (int i = ZERO; i < 3; i++) {
            float o = (float(i) + dith) / 3.0 - 0.5;
            acc += carTex(s + o * len, v, row, aa, g, hi);
        }
        acc /= 3.0;
        // the car as a volume: roof rolls away, a sheen runs along the shoulder, the skirt falls into shadow
        float shade = 0.68 + 0.50 * smoothstep(-1.0, 0.75, v) - 0.45 * smoothstep(0.78, 1.0, v);
        shade += 0.55 * exp(-pow((v - 0.80) * 8.0, 2.0)) + 0.12 * exp(-pow((v + 0.05) * 6.0, 2.0));
        shade *= 1.0 + 0.10 * tr.y * cs;                                             // slopes facing the light are brighter
        vec3 c = acc.rgb * shade * (1.0 + 0.6 * g);
        float bodyA = acc.a * smoothstep(1.0 + aa, 1.0 - aa, abs(v));
        // undercarriage: a dark rail of trucks under each car
        float uc = smoothstep(-1.42 - aa, -1.38, v) * smoothstep(-0.95, -1.0, v);
        float truck = 0.5 + 0.5 * cos(s * 2.0 * PI / (CL * 0.5));
        vec3 under = vec3(0.022, 0.020, 0.019) * (0.5 + 1.2 * smoothstep(0.3, 0.9, truck)) * (0.6 + 0.8 * smoothstep(-1.4, -1.0, v));
        col = mix(col, under, uc * acc.a);
        col = mix(col, c, bodyA);
    }

    col *= exposure * (1.0 + 0.10 * lvl);
    col *= 1.0 - 0.16 * dot(uv * 0.6, uv * 0.6);
    // gentle shoulder, then display gamma (the paint is authored in display colour, so no extra curve)
    col = col / (1.0 + 0.18 * col * col);
    col = pow(clamp(col, 0.0, 1.0), vec3(0.92));
    col += (dith - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
