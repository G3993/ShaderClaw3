/*{
  "DESCRIPTION": "Platform Puddle: oil-slick water lying in wet concrete under tunnel tube lights. The film swirls slowly, drips send rings across it, and the Pattern knob folds the puddle into repeating S-curved channels with signal-green pools. Bass swells the rings; a finger drops into the water where it touches.",
  "CREDIT": "shader-line / Shades of New York: analytic ground-plane trace, thin-film interference (three wavelengths), domain-warped fbm film, analytic drip rings, meniscus normals. After swipe cards 021A + 021B.",
  "CATEGORIES": ["Generator", "Shades of New York", "Underground", "Material"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "pattern",    "LABEL": "Pattern (puddle to channels)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Scene" },
    { "NAME": "waterLevel", "LABEL": "Water Level",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Scene" },
    { "NAME": "travel",     "LABEL": "Travel Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.18, "GROUP": "Scene" },
    { "NAME": "waveBend",   "LABEL": "Channel Bend",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.8,  "GROUP": "Scene" },
    { "NAME": "concreteColor", "LABEL": "Concrete Colour", "TYPE": "color", "DEFAULT": [0.22, 0.215, 0.21, 1.0],     "GROUP": "Scene" },
    { "NAME": "oil",        "LABEL": "Oil Amount",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.66, "GROUP": "Oil Film" },
    { "NAME": "filmBands",  "LABEL": "Film Thickness",    "TYPE": "float", "MIN": 0.2, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Oil Film" },
    { "NAME": "filmFlow",   "LABEL": "Film Flow Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Oil Film" },
    { "NAME": "swirl",      "LABEL": "Film Swirl",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Oil Film" },
    { "NAME": "green",      "LABEL": "Signal Green Pools","TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.28, "GROUP": "Water" },
    { "NAME": "drips",      "LABEL": "Drips",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Water" },
    { "NAME": "dripRate",   "LABEL": "Drip Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6,  "GROUP": "Water" },
    { "NAME": "meniscus",   "LABEL": "Surface Bulge",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Water" },
    { "NAME": "poolColor",  "LABEL": "Pool Colour",       "TYPE": "color", "DEFAULT": [0.01, 0.55, 0.07, 1.0],      "GROUP": "Water" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "studio",     "LABEL": "Tunnel to Studio Light", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.12, "GROUP": "Light" },
    { "NAME": "tubes",      "LABEL": "Tube Lights",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tint",       "LABEL": "Warm Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.72, 0.38, 1.0],       "GROUP": "Light" },
    { "NAME": "tubeColor",  "LABEL": "Tube Light Colour", "TYPE": "color", "DEFAULT": [0.86, 0.95, 1.0, 1.0],       "GROUP": "Light" },
    { "NAME": "signalColor", "LABEL": "Signal Lamp Colour", "TYPE": "color", "DEFAULT": [0.1, 1.0, 0.35, 1.0],      "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tilt",       "LABEL": "Camera Tilt",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Camera" },
    { "NAME": "zoom",       "LABEL": "Zoom",              "TYPE": "float", "MIN": 0.5, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Camera" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_travel (TIME * travel)
#define ACC_filmFlow (TIME * filmFlow)
#define ACC_dripRate (TIME * dripRate)


// One pass, no march: the camera ray meets the ground plane analytically; everything else is a 2D height
// field (concrete) with a water level, lit and reflected.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float CEIL_H = 3.2;
const float CAM_H = 2.3;

float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
vec2 hash22(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.xx + q.yz) * q.zy); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm(vec2 p, int oct) {
    float a = 0.5, s = 0.0;
    for (int i = ZERO; i < oct; i++) { s += a * vn(p); p = mat2(1.6, 1.2, -1.2, 1.6) * p + 7.3; a *= 0.5; }
    return s;
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// camera: fixed position, tilt goes from grazing (0) to straight down (1)
void camRay(vec2 uv, out vec3 ro, out vec3 rd) {
    float a = mix(0.30, 1.35, tilt);
    vec3 f = vec3(0.0, -sin(a), cos(a)), r = vec3(1.0, 0.0, 0.0), u = cross(f, r);
    ro = vec3(0.0, CAM_H / zoom, 0.0);
    rd = normalize(uv.x * r + uv.y * u + 1.5 * f);
}

// concrete height: an organic low slab (puddle) morphing into S-curved ridges (channels)
float terrain(vec2 P) {
    float n = fbm(P * 0.5 + 3.1, 3);
    float org = (n - 0.47) * 1.5;
    float u = P.x * 0.95 + P.y * 0.32 + waveBend * 0.75 * sin(P.y * 1.15 + 0.5 * sin(P.x * 0.6));
    float rid = 0.5 + 0.5 * cos(PI * 2.0 * u / 1.9);
    rid = rid * rid * (3.0 - 2.0 * rid);
    float pat = rid - 0.5 + (n - 0.5) * 0.25;
    return mix(org, pat, pattern);
}

// analytic drip rings on a jittered grid: returns (gradient.xy, height)
vec3 dripField(vec2 P, float t) {
    const float CELL = 3.0;
    vec3 acc = vec3(0.0);
    vec2 c0 = floor(P / CELL);
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 c = c0 + vec2(float(i), float(j));
        vec2 rnd = hash22(c);
        float w = smoothstep(rnd.y - 0.15, rnd.y + 0.15, drips * 1.15);
        vec2 ctr = (c + 0.2 + 0.6 * rnd) * CELL;
        float per = 4.0 + 5.0 * hash21(c + 9.1);
        float a = fract(t / per + rnd.x * 7.0) * per;
        float life = exp(-a * 0.55) * smoothstep(0.0, 0.3, a) * w;
        vec2 dv = P - ctr; float r = length(dv) + 1e-4;
        float x = r - 0.5 * a;
        float e = exp(-x * x * 9.0) * life / (1.0 + 1.5 * r);
        const float K = 20.0;
        acc.z += sin(K * x) * e;
        acc.xy += (dv / r) * (K * cos(K * x) - 18.0 * x * sin(K * x)) * e;
    }
    return acc;
}

// tunnel ceiling seen in the water: rows of fluorescent tubes, a warm row, a soft pale wall band
vec3 envLight(vec3 ro, vec3 d, float zoff, float swell) {
    vec3 col = vec3(0.004, 0.005, 0.007);
    float up = max(d.y, 0.0);
    col += mix(vec3(0.03, 0.035, 0.04), vec3(0.42, 0.44, 0.46), studio) * (0.25 + 0.75 * smoothstep(0.0, 0.5, up)) * mix(0.35, 1.0, studio);
    if (d.y > 0.02) {
        float tt = (CEIL_H - ro.y) / d.y;
        vec2 q = ro.xz + d.xz * tt; q.y += zoff;
        float fade = exp(-tt * 0.045);
        // cool tubes: long along x, repeated along z
        float cz = abs(fract(q.y / 2.6) - 0.5) * 2.6;
        float idz = floor(q.y / 2.6);
        float breathe = 0.82 + 0.18 * sin(TIME * 0.7 + idz * 2.4);
        float tubeA = smoothstep(0.22, 0.10, cz) * smoothstep(1.9, 1.5, abs(q.x - 0.9));
        col += tubeColor.rgb * tubeA * 9.0 * breathe * fade * tubes * swell;
        // warm row further left (train lamps, sodium)
        float cz2 = abs(fract((q.y + 1.3) / 5.2) - 0.5) * 5.2;
        float lampB = smoothstep(0.5, 0.15, length(vec2(cz2, q.x + 3.2) * vec2(1.0, 0.8)));
        col += tint.rgb * lampB * 7.0 * fade * tubes;
        // a green signal lamp, rare
        float cz3 = abs(fract((q.y + 4.0) / 10.4) - 0.5) * 10.4;
        col += signalColor.rgb * smoothstep(0.35, 0.1, length(vec2(cz3, q.x - 4.2))) * 5.0 * fade * tubes * (0.3 + green);
    }
    return col;
}

vec3 thinFilm(float d, float c) {
    vec3 ph = 4.0 * PI * 1.42 * d * c / vec3(650.0, 532.0, 450.0);
    return 0.5 - 0.5 * cos(ph);
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    vec3 ro, rd; camRay(uv, ro, rd);
    float zoff = ACC_travel * 1.2;
    float bass = audioReact * audioBass, lvl = audioReact * audioLevel, hi = audioReact * audioHigh;
    float swell = 1.0 + 0.2 * lvl;
    vec3 col;

    if (rd.y > -0.015) {
        col = envLight(ro, rd, zoff, swell) * 0.35;
    } else {
        float t = -ro.y / rd.y;
        vec2 P = ro.xz + rd.xz * t; P.y += zoff;
        float foot = t * 2.0 / (RENDERSIZE.y * 1.5) / max(-rd.y, 0.05);   // world size of a pixel on the ground
        float lod = smoothstep(0.08, 0.004, foot);

        // touch: where the finger meets the ground
        float press = touchReact * max(mouseDown, pinchHold);
        vec3 mro, mrd; camRay((2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0), mro, mrd);
        vec2 Pm = mro.xz + mrd.xz * (-mro.y / min(mrd.y, -0.05)); Pm.y += zoff;
        vec2 dm = P - Pm; float rm = length(dm) + 1e-4;

        // concrete height and its slope
        const float E = 0.03;
        float h0 = terrain(P), hx = terrain(P + vec2(E, 0.0)), hz = terrain(P + vec2(0.0, E));
        vec2 gh = vec2(hx - h0, hz - h0) / E;
        float level = mix(-0.45, 0.35, waterLevel) + press * 0.22 * exp(-rm * rm * 0.9);
        float depth = level - h0;
        float wet = smoothstep(-0.012, 0.012, depth);

        // ---------- concrete ----------
        float sp1 = vn(P * 38.0), sp2 = vn(P * 11.0 + 4.0), sp3 = vn(P * 90.0 + 9.0);
        vec2 gb = vec2(vn(P * 38.0 + vec2(0.3, 0.0)) - sp1, vn(P * 38.0 + vec2(0.0, 0.3)) - sp1) * 1.2 * lod;
        vec3 nc = normalize(vec3(-gh.x * 0.55 - gb.x, 1.0, -gh.y * 0.55 - gb.y));
        vec3 L = normalize(vec3(0.45, 0.75, -0.35));
        float pits = smoothstep(0.72, 0.9, sp3) * lod;
        vec3 alb = mix(vec3(0.085, 0.085, 0.09) * (concreteColor.rgb / vec3(0.22, 0.215, 0.21)), concreteColor.rgb, sp2) * (0.8 + 0.4 * sp1 * lod) * (1.0 - 0.6 * pits);
        float damp = smoothstep(-0.30, 0.0, depth);                         // darker and glossier near the water line
        alb *= mix(1.0, 0.32, damp);
        float ao = smoothstep(-0.25, 0.45, h0 - level) * 0.75 + 0.25;
        float dif = max(dot(nc, L), 0.0);
        vec3 keyC = mix(vec3(0.75, 0.86, 1.0) * (tubeColor.rgb / vec3(0.86, 0.95, 1.0)), vec3(1.0), studio) * mix(1.05, 2.4, studio) * tubes * swell;
        vec3 conc = alb * (dif * keyC + mix(vec3(0.03, 0.035, 0.05), vec3(0.35), studio)) * ao;
        vec3 hc = normalize(L - rd);
        conc += keyC * pow(max(dot(nc, hc), 0.0), mix(18.0, 90.0, damp)) * mix(0.05, 0.6, damp) * dif;
        conc += envLight(ro + rd * t, reflect(rd, nc), zoff, swell) * 0.06 * damp;

        // ---------- water ----------
        vec3 dr = dripField(P, ACC_dripRate);
        float amp = 0.13 * (1.0 + 1.2 * bass);
        // finger: rings that leave from the touch point
        float ring = sin(15.0 * rm - 7.0 * TIME);
        float fenv = press * exp(-rm * 1.1) * 1.4;
        vec2 gw = dr.xy * amp + (dm / rm) * 15.0 * cos(15.0 * rm - 7.0 * TIME) * fenv * 0.03;
        float hw = dr.z + ring * fenv;
        // faint standing shimmer, faded with distance
        vec2 sq = P * 6.0 + vec2(0.0, ACC_filmFlow * 0.6);
        float ms = vn(sq);
        gw += (vec2(vn(sq + vec2(0.2, 0.0)), vn(sq + vec2(0.0, 0.2))) - ms) * 0.10 * lod;
        // meniscus: the surface bulges up to meet the concrete
        float men = meniscus * exp(-max(depth, 0.0) * 9.0);
        gw += gh * men * 1.6;
        gw *= lod * 0.85 + 0.15;
        vec3 nw = normalize(vec3(-gw.x, 1.0, -gw.y));
        vec3 R = reflect(rd, nw);
        float cosv = clamp(dot(nw, -rd), 0.0, 1.0);
        float F = 0.02 + 0.98 * pow(1.0 - cosv, 5.0);
        float mirror = mix(0.22, 0.55, studio) + 0.78 * F;
        vec3 env = envLight(ro + rd * t, R, zoff, swell);

        // what lies under the surface: dark concrete, or a body of signal green
        float gsel = smoothstep(0.1, -0.1, vn(P * 0.33 + 17.0) - mix(-0.2, 1.2, green));
        float dep = 1.0 - exp(-max(depth, 0.0) * 5.0);
        vec3 under = conc * 0.5 * (1.0 - dep) + vec3(0.004, 0.006, 0.008);
        vec3 greenBody = poolColor.rgb * (0.12 + 0.9 * dep * dep) * (0.5 + 0.8 * max(dot(nw, L), 0.0)) * mix(0.8, 1.6, studio);
        under = mix(under, greenBody, gsel * dep);

        // oil film: thickness is a warped, slowly advected field; the finger and the rings push it around
        float ft = ACC_filmFlow * 0.25;
        vec2 q = P * 0.8 + dm / rm * press * 0.25 * exp(-rm * 1.2);
        vec2 wv = vec2(fbm(q + vec2(ft, 1.7), 3), fbm(q + vec2(5.2, -ft), 3)) - 0.5;
        q += wv * 2.2 * swirl;
        vec2 wv2 = vec2(fbm(q * 1.7 - ft * 0.7, 2), fbm(q * 1.7 + 3.3 + ft * 0.5, 2)) - 0.5;
        q += wv2 * 0.9 * swirl;
        float th = fbm(q * 1.3 + 2.0, 4) + hw * 0.14 * (1.0 + bass);
        float patch0 = fbm(q * 0.55 + 11.0, 2);
        float oilM = smoothstep(0.03, -0.10, patch0 - mix(0.2, 0.85, oil)) * (1.0 - 0.8 * gsel) * (1.0 - 0.9 * min(press, 1.0) * exp(-rm * rm * 5.0));
        // thickness thins to nothing toward the edge of a slick: the film goes black there, as real oil does
        float edge = smoothstep(-0.10, -0.42, patch0 - mix(0.2, 0.85, oil));
        float dnm = (max(th - 0.26, 0.0) * 2100.0 * filmBands) * (0.25 + 0.75 * edge) + 40.0 * hi;
        float cosr = sqrt(1.0 - (1.0 - cosv * cosv) / (1.42 * 1.42));
        vec3 film = thinFilm(dnm, cosr);
        film = mix(vec3(dot(film, vec3(0.333))), film, 1.25);
        film *= film;
        film = clamp(film, 0.0, 1.5);
        vec3 amb = mix(vec3(0.20, 0.22, 0.25), vec3(0.5), studio) * tubes;

        vec3 water = under * (1.0 - mirror * 0.8) * (1.0 - 0.85 * oilM);
        water += env * mirror * mix(vec3(1.0), film * 1.7, oilM);
        water += film * amb * oilM * swell * 1.15;
        // sun-glint of the key on the ripples
        water += keyC * pow(max(dot(nw, hc), 0.0), 260.0) * 1.2;

        col = mix(conc, water, wet);
        // thin bright rim where water meets concrete
        col += keyC * 0.10 * smoothstep(0.03, 0.0, abs(depth)) * lod * (0.3 + 0.7 * men);
        // distance haze into the tunnel dark
        col = mix(col, vec3(0.006, 0.007, 0.01) + 0.02 * studio, 1.0 - exp(-max(t - 3.0, 0.0) * mix(0.16, 0.012, studio)));
    }

    col *= exposure;
    col *= 1.0 - 0.22 * dot(uv * 0.55, uv * 0.55);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
