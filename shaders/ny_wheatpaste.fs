/*{
  "DESCRIPTION": "A wall of wheat-pasted posters, many layers deep. Halftones, zebra waves, warped checks, sunbursts and drips tear away in ragged pieces to show the posters underneath, forever. Bass lifts the torn edges and swells the halftone dots; a touch rips a hole down through the layers.",
  "CREDIT": "shader-line: endless stack of fbm tear masks composited front to back, procedural halftone and op-art poster fields, raking-light edge and wrinkle shading. After the layered, torn poster walls of downtown New York.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "2D"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "tearSpeed",   "LABEL": "Tear Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "driftSpeed",  "LABEL": "Wall Drift",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",             "TYPE": "float", "MIN": 0.5, "MAX": 3.0, "DEFAULT": 1.5, "GROUP": "Scene" },
    { "NAME": "palette",     "LABEL": "Palette",          "TYPE": "long",  "VALUES": [0, 1, 2, 3], "LABELS": ["Hot Pink Street", "Newsprint", "Subway Orange", "Night Blue"], "DEFAULT": 0, "GROUP": "Scene" },
    { "NAME": "tearAmount",  "LABEL": "How Torn",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.72, "GROUP": "Posters" },
    { "NAME": "ragged",      "LABEL": "Ragged Edges",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Posters" },
    { "NAME": "pieceSize",   "LABEL": "Piece Size",       "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 0.8,  "GROUP": "Posters" },
    { "NAME": "halftone",    "LABEL": "Halftone Layer",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Posters" },
    { "NAME": "opArt",       "LABEL": "Op-Art Layer",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Posters" },
    { "NAME": "colourAmt",   "LABEL": "Colour",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Posters" },
    { "NAME": "posterA",     "LABEL": "Poster Colour A",  "TYPE": "color", "DEFAULT": [0.95, 0.10, 0.52, 1.0],      "GROUP": "Posters" },
    { "NAME": "posterB",     "LABEL": "Poster Colour B",  "TYPE": "color", "DEFAULT": [0.95, 0.74, 0.08, 1.0],      "GROUP": "Posters" },
    { "NAME": "paperColor",  "LABEL": "Paper Colour",     "TYPE": "color", "DEFAULT": [0.86, 0.82, 0.74, 1.0],      "GROUP": "Posters" },
    { "NAME": "inkColor",    "LABEL": "Ink Colour",       "TYPE": "color", "DEFAULT": [0.035, 0.033, 0.04, 1.0],    "GROUP": "Posters" },
    { "NAME": "wear",        "LABEL": "Wear and Grime",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Posters" },
    { "NAME": "wall",        "LABEL": "Bare Plywood",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Posters" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lightAngle",  "LABEL": "Sun Angle",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.36, "GROUP": "Light" },
    { "NAME": "relief",      "LABEL": "Paper Relief",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Sun Colour",       "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.76, 1.0],        "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_tearSpeed (TIME * tearSpeed)
#define ACC_driftSpeed (TIME * driftSpeed)


// One pass, 2D. An endless stack of poster layers: layer j is whole until the clock reaches j - K, then is torn away
// through an fbm mask until it is gone at j. We always look at the K+2 layers below the clock, front to back.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float KDEPTH = 4.0;

float hash11(float n) { return fract(sin(n * 127.1) * 43758.5453); }
float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm(vec2 p) {
    float a = 0.5, s = 0.0;
    for (int i = ZERO; i < 4; i++) { s += a * vnoise(p); p = p * 2.03 + vec2(17.3, 9.1); a *= 0.5; }
    return s / 0.9375;
}
float fbm2(vec2 p) { return (vnoise(p) * 0.65 + vnoise(p * 2.1 + 7.7) * 0.35); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

// palette roles: 0 paper, 1 ink, 2 accent A, 3 accent B
vec3 pal(int role) {
    // the colour inputs are the Hot Pink Street set; the other palettes shift whatever colours are chosen by a fixed step
    vec3 paper = paperColor.rgb, ink = inkColor.rgb, a = posterA.rgb, b = posterB.rgb;
    if (palette == 1) { a += vec3(-0.23, -0.02, -0.46); b += vec3(-0.33, -0.16, 0.42); }
    if (palette == 2) { a += vec3(0.0, 0.26, -0.47); b += vec3(-0.89, -0.44, 0.54); }
    if (palette == 3) { paper += vec3(-0.16, -0.06, 0.10); a += vec3(-0.85, 0.12, 0.28); b += vec3(-0.90, -0.02, 0.62); }
    paper = clamp(paper, 0.0, 1.0); a = clamp(a, 0.0, 1.0); b = clamp(b, 0.0, 1.0);
    // the ink is pulled darker than the paper whenever the two are close in value, so prints always read
    vec3 lw = vec3(0.3, 0.55, 0.15);
    ink *= min(1.0, 0.45 * dot(paper, lw) / max(dot(ink, lw), 1e-3));
    vec3 c = role == 0 ? paper : (role == 1 ? ink : (role == 2 ? a : b));
    float g = dot(c, vec3(0.3, 0.55, 0.15));
    return mix(vec3(g), c, role < 2 ? 1.0 : colourAmt);
}

// signed value -> coverage, w = how much the value changes over one pixel
float aa(float v, float w) { return clamp(v / max(w, 1e-5) + 0.5, 0.0, 1.0); }

float dots(vec2 q, float cell, float radius01, float px) {
    vec2 g = rot(0.785) * q / cell;
    vec2 f = fract(g) - 0.5;
    float r = 0.72 * sqrt(clamp(radius01, 0.0, 1.0));
    float fade = clamp(cell / (px * 2.5), 0.0, 1.0);          // dots smaller than ~2 px melt into a flat tone
    return mix(radius01, aa(r - length(f), px / cell), fade);
}

// one sheet of posters for layer seed s
vec3 poster(vec2 p, float s, float px, float swell) {
    vec2 cs = vec2(0.92, 1.22) * mix(0.75, 1.35, hash11(s + 3.1));
    vec2 g = p / cs + vec2(hash11(s) * 9.0, hash11(s + 1.7) * 9.0);
    g.y += 0.5 * floor(g.x) * hash11(s + 5.0);                 // columns of posters pasted at different heights
    vec2 id = floor(g);
    vec2 q = (fract(g) - 0.5) * cs;
    float h = hash21(id + s * 13.7), h2 = hash21(id + s * 5.3 + 40.0), h3 = hash21(id - s * 3.1 + 80.0);
    q = rot((h3 - 0.5) * 0.16) * q;
    vec3 paper = pal(0), ink = pal(1);
    vec3 accA = h2 < 0.55 ? pal(2) : pal(3);
    vec3 accB = h2 < 0.55 ? pal(3) : pal(2);
    vec3 col;
    float kind = h * 7.0;
    if (kind < 1.7) {
        // halftone field with a solid disc carrying paper dots
        float cell = 0.05 * mix(0.7, 1.5, h3);
        float ramp = clamp(0.5 + q.y * 0.9 + 0.25 * sin(q.x * 3.0 + s), 0.03, 0.97);
        float d = dots(q, cell, ramp * (1.0 + 0.25 * swell), px);
        col = mix(paper, ink, mix(step(0.5, ramp), d, halftone));
        float disc = aa(0.46 - length(q - vec2(0.22, 0.25) * (h2 - 0.3) * 2.0), px);
        float d2 = dots(q + 3.0, cell * 0.55, 0.20 + 0.10 * swell, px);
        col = mix(col, mix(accA, paper, d2 * halftone), disc);
    } else if (kind < 2.3) {
        // zebra waves
        float f = 15.0 * mix(0.7, 1.3, h3);
        float ph = q.y * f + 2.6 * sin(q.x * 3.4 + 4.0 * h2) + 1.8 * sin(q.x * 1.3 - q.y * 2.0);
        float st = aa(sin(ph), px * f * 1.6);
        col = mix(paper, mix(ink, mix(ink, accA, 0.9), step(0.8, h2)), mix(0.5, st, opArt));
    } else if (kind < 3.3) {
        // warped check
        vec2 w = q * (1.0 + 0.9 * dot(q, q)) * 5.0 * mix(0.8, 1.4, h3);
        w = rot(0.3 * sin(length(q) * 3.0)) * w;
        float c = sin(w.x * PI) * sin(w.y * PI);
        col = mix(paper, ink, mix(0.5, aa(c, px * 26.0), opArt));
    } else if (kind < 4.2) {
        // sunburst from a corner
        vec2 o = q - vec2(-0.55, -0.75) * (h2 < 0.5 ? vec2(1.0) : vec2(-1.0, 1.0));
        float an = atan(o.y, o.x), r = length(o);
        float c = sin(an * 26.0);
        float ring = aa(r - 0.16, px);
        col = mix(accB, mix(ink, accB, mix(0.5, aa(c, 26.0 * px / max(r, 0.05)), opArt)), ring);
    } else if (kind < 5.1) {
        // big discs on ink
        float cell = 0.24 * mix(0.8, 1.3, h3);
        vec2 f = fract(q / cell) - 0.5;
        float c = aa(0.42 - length(f), px / cell);
        col = mix(ink, mix(paper, accA, step(0.7, h2) * 0.6), c);
    } else if (kind < 6.1) {
        // liquid marbling
        vec2 w = q * 2.2 + s;
        float n = fbm2(w + 1.6 * vec2(fbm2(w * 1.3 + 3.1), fbm2(w * 1.3 - 5.2)));
        float c = sin(n * 21.0);
        col = mix(ink, accA, mix(0.5, aa(c, px * 60.0), opArt));
    } else {
        // flat colour with running drips
        float cw = 0.11;
        float cx = floor(q.x / cw), fx = (fract(q.x / cw) - 0.5) * cw;
        float len = 0.25 + 0.9 * hash11(cx + s * 7.0 + id.x);
        float on = step(0.45, hash11(cx * 3.1 + s + id.y));
        float top = 0.55, tip = top - len;
        float wd = 0.022 + 0.016 * hash11(cx + 9.0);
        float dd = max(abs(fx) - wd, tip - q.y);
        dd = min(dd, length(vec2(fx, q.y - tip)) - wd * 1.25);
        float drip = max(aa(-dd, px) * on, aa(q.y - top + 0.05 * sin(q.x * 9.0), px));
        col = mix(accB, accA, drip);
    }
    // a thin unprinted margin where sheets meet
    vec2 e = 0.5 * cs - abs(q);
    col = mix(col, paper * 0.93, 1.0 - aa(min(e.x, e.y) - 0.012, px));
    return col;
}

vec3 plywood(vec2 p) {
    float g = fbm(vec2(p.x * 1.4, p.y * 14.0) + 2.0 * fbm2(p * 0.8));
    vec2 k = p - vec2(0.7, -0.3); k = mod(k + 2.5, 5.0) - 2.5;
    float knot = exp(-dot(k, k) * 9.0);
    float rings = 0.5 + 0.5 * sin(length(k * vec2(1.0, 2.4)) * 70.0 * knot + g * 9.0);
    vec3 c = mix(vec3(0.33, 0.19, 0.09), vec3(0.62, 0.42, 0.22), g);
    c *= 0.82 + 0.18 * rings;
    c *= 1.0 - 0.6 * smoothstep(0.35, 0.9, knot);
    return c;
}

// how far inside the sheet we are (positive = paper still on the wall)
float sheet(vec2 p, float s, float thr, float fine) {
    vec2 q = p * 1.05 / pieceSize + vec2(s * 7.31, s * 3.17);
    float m = fbm(q + 0.55 * vec2(vnoise(q * 0.7 + 3.0), vnoise(q * 0.7 - 8.0)));
    m = (m - 0.5) * 2.3 + 0.5;                                  // spread it so every depth of the stack shows somewhere
    return m + fine - thr;
}

void main() {
    vec2 res = RENDERSIZE;
    vec2 uv = (gl_FragCoord.xy - 0.5 * res) / res.y;
    float px = zoom / res.y;
    float tw = ACC_driftSpeed;
    vec2 p = uv * zoom + vec2(tw * 0.11, 0.45 * sin(tw * 0.05));   // a slow walk along the wall

    float bass = audioReact * audioBass, lvl = audioReact * audioLevel;
    float la = mix(-0.4, PI + 0.4, lightAngle);
    vec2 L = vec2(cos(la), sin(la));                                // direction toward the low sun, in the wall plane

    // touch: a soft-edged rip around the finger, leaning the way the finger moves
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (mousePos - 0.5) * vec2(res.x / res.y, 1.0);
    vec2 dm = uv - mp - mouseDelta * 0.6;
    float touch = press * exp(-dot(dm, dm) * 9.0);

    float T = 3.0 + ACC_tearSpeed * 0.14;
    // gusts: regions of the wall run ahead of and behind the clock, so tears come in events, not one tide
    float gust = vnoise(p * 0.35 + vec2(0.0, T * 0.6)) - 0.5;
    float Tl = T + 0.9 * gust;
    float j0 = floor(T);

    float fine = ((abs(vnoise(p * 3.1) - 0.5) - 0.25) * 0.55 + (fbm(p * 9.0) - 0.5) * 0.34 + (vnoise(p * 46.0) - 0.5) * 0.08) * ragged;
    float bare = wall * 2.4 * smoothstep(0.35, 0.85, fbm2(p * 0.45 + 31.0));
    float lift = 0.03 * (1.0 + 0.6 * bass) * relief;

    vec3 col = vec3(0.0);
    float acc = 0.0, shadow = 0.0, hl = 0.0, seedMix = 0.0;
    for (int i = ZERO; i < 6; i++) {
        float j = j0 + 1.0 + float(i);
        float age = clamp((Tl - j + KDEPTH) / KDEPTH, 0.0, 1.0);
        float s = hash11(j * 1.37) * 50.0 + j;
        float torn = pow(age, mix(3.2, 0.45, tearAmount));
        torn = torn * torn * (3.0 - 2.0 * torn) * 0.35 + torn * 0.65;
        float thr = mix(-0.45, 1.55, torn) + bare + touch * 0.75;
        float e = sheet(p, s, thr, fine);
        float off = lift * (1.0 + 2.5 * age + 2.0 * touch);
        float eL = sheet(p + L * off, s, thr, fine);
        float a = aa(e, px * 1.6);
        if (a > 0.001) {
            vec3 c = poster(p, s, px, bass);
            // ink scuffed back to paper, stains, the paste showing through
            float sc = fbm(p * vec2(26.0, 9.0) + s) + 0.3 * (vnoise(p * 80.0 + s) - 0.5) + 0.25 * (vnoise(p * 1.7 - s) - 0.5);
            c = mix(c, pal(0) * 0.9, wear * 0.8 * smoothstep(0.62, 0.70, sc));
            c *= 1.0 - wear * 0.45 * smoothstep(0.3, 0.9, fbm2(p * 1.3 - s));
            // torn edge: the white fibre of the paper's back
            float rw = (0.03 + 0.09 * ragged) * (0.35 + 1.3 * vnoise(p * 13.0 + s));
            float rim = 1.0 - aa(e - rw, px * 2.0);
            c = mix(c, min(paperColor.rgb * vec3(1.081395, 1.097561, 1.121622), 1.0) * (0.72 + 0.28 * vnoise(p * 70.0)), rim * 0.92);
            c *= 1.0 - 0.72 * shadow;
            float w = a * (1.0 - acc);
            col += c * w;
            hl += w * clamp((e - eL) * 9.0, -1.0, 1.0) * (1.0 - smoothstep(0.0, 0.14, e));
            seedMix += w * s;
            acc += w;
        }
        shadow = max(shadow * 0.8, smoothstep(0.0, 0.07, eL) * (1.0 - a));
        if (acc > 0.995) break;
    }
    if (acc < 0.995) {
        vec3 c = plywood(p) * (1.0 - 0.62 * shadow);
        col += c * (1.0 - acc);
        seedMix += (1.0 - acc) * 3.3;
    }

    // raking light: paper wrinkles and paste bubbles, plus the lit / shaded side of every torn edge
    vec2 wq = p * 4.0 + seedMix;
    float w0 = fbm2(wq) + 0.5 * vnoise(wq * 3.1), w1 = fbm2(wq + L * 0.09) + 0.5 * vnoise((wq + L * 0.05) * 3.1);
    float shade = 1.0 + relief * ((w0 - w1) * 1.5 + hl * 0.35);
    col *= clamp(shade, 0.35, 1.7);
    col *= mix(vec3(1.0), tint.rgb, 0.8);
    col *= 1.0 + 0.10 * lvl;

    // the sun rakes across: a slow falloff away from it, then a gentle vignette
    col *= 1.0 + 0.16 * dot(uv, L);
    col *= 1.0 - 0.22 * dot(uv, uv);
    col *= exposure;
    col = pow(clamp(col, 0.0, 1.0), vec3(0.92));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
