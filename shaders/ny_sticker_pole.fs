/*{
  "DESCRIPTION": "A sticker-bombed lamp post at night: strata of torn abstract stickers (checker, bullseye, sunburst, dots, waves, stars) wrap a slowly turning pole, get slapped on, weather and tear away in patches to show the layers under them. Bass makes the paper breathe, highs glint the vinyl; a touch peels the layers back where the finger is.",
  "CREDIT": "shader-line: layered jittered-grid sticker SDFs with noise-torn edges on a cylinder mapping, stateless life cycles, analytic anti-aliasing. After Lu's swipe card 057A Sticker Pole.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "spin",        "LABEL": "Pole Turn",        "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Scene" },
    { "NAME": "rise",        "LABEL": "Rise",             "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.06, "GROUP": "Scene" },
    { "NAME": "poleWidth",   "LABEL": "Pole Width",       "TYPE": "float", "MIN": 0.25, "MAX": 3.0, "DEFAULT": 0.66, "GROUP": "Scene" },
    { "NAME": "layers",      "LABEL": "Sticker Layers",   "TYPE": "float", "MIN": 0.0, "MAX": 6.0, "DEFAULT": 6.0,  "GROUP": "Stickers" },
    { "NAME": "density",     "LABEL": "Density",          "TYPE": "float", "MIN": 1.0, "MAX": 6.0, "DEFAULT": 2.6,  "GROUP": "Stickers" },
    { "NAME": "stickerSize", "LABEL": "Sticker Size",     "TYPE": "float", "MIN": 0.3, "MAX": 1.3, "DEFAULT": 1.0,  "GROUP": "Stickers" },
    { "NAME": "churn",       "LABEL": "Churn Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Stickers" },
    { "NAME": "tear",        "LABEL": "Torn Edges",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Stickers" },
    { "NAME": "wear",        "LABEL": "Weathering",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Stickers" },
    { "NAME": "colorMix",    "LABEL": "Colour (0 = Xerox)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Stickers" },
    { "NAME": "inkA",        "LABEL": "Ink 1 (Magenta, Pink)",   "TYPE": "color", "DEFAULT": [0.88, 0.10, 0.46, 1.0], "GROUP": "Stickers" },
    { "NAME": "inkB",        "LABEL": "Ink 2 (Teal, Sky)",       "TYPE": "color", "DEFAULT": [0.04, 0.50, 0.52, 1.0], "GROUP": "Stickers" },
    { "NAME": "inkC",        "LABEL": "Ink 3 (Yellow, Orange)",  "TYPE": "color", "DEFAULT": [0.96, 0.68, 0.06, 1.0], "GROUP": "Stickers" },
    { "NAME": "inkD",        "LABEL": "Ink 4 (Cobalt, Purple)",  "TYPE": "color", "DEFAULT": [0.08, 0.14, 0.52, 1.0], "GROUP": "Stickers" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.93, 0.82, 1.0],       "GROUP": "Light" },
    { "NAME": "gloss",       "LABEL": "Vinyl Gloss",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Light" },
    { "NAME": "streetGlow",  "LABEL": "Street Glow",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_spin (TIME * spin)
#define ACC_rise (TIME * rise)
#define ACC_churn (TIME * churn)


// Stateless, single pass, 2D. Six sticker layers painted bottom-up on a cylinder's unrolled surface.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const vec3 CREAM = vec3(0.90, 0.85, 0.74);
const vec3 INK   = vec3(0.045, 0.04, 0.055);

float h21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
vec2 h22(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.xx + p3.yz) * p3.zy); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h21(i), h21(i + vec2(1.0, 0.0)), f.x), mix(h21(i + vec2(0.0, 1.0)), h21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm(vec2 p) {
    float a = 0.5, s = 0.0;
    for (int i = ZERO; i < 3; i++) { s += a * vn(p); p = p * 2.03 + 7.1; a *= 0.5; }
    return s / 0.875;
}
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
float sdRoundBox(vec2 p, vec2 b, float r) { vec2 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r; }

vec3 pal(float h) {
    float i = floor(h * 8.0);
    // four ink inputs; each also prints a sister shade that follows it (defaults: magenta/pink, teal/sky, yellow/orange, cobalt/purple)
    vec3 c = inkA.rgb;                                                                        // magenta
    c = mix(c, inkB.rgb, step(1.0, i));                                                       // teal
    c = mix(c, inkC.rgb, step(2.0, i));                                                       // cab yellow
    c = mix(c, clamp(inkC.rgb + vec3(-0.08, -0.48, 0.02), 0.0, 1.0), step(3.0, i));           // orange red
    c = mix(c, inkD.rgb, step(4.0, i));                                                       // cobalt
    c = mix(c, clamp(inkD.rgb + vec3(0.32, 0.06, 0.06), 0.0, 1.0), step(5.0, i));             // purple
    c = mix(c, clamp(inkA.rgb + vec3(0.07, 0.32, 0.16), 0.0, 1.0), step(6.0, i));             // pink
    c = mix(c, clamp(inkB.rgb + vec3(0.06, -0.14, 0.20), 0.0, 1.0), step(7.0, i));            // sky
    return c;
}

// the printed face of one sticker; q is local (-1..1), w the pixel footprint in local units
vec3 art(vec2 q, vec3 hs, float w) {
    float ty = floor(pow(hs.x, 0.72) * 8.0);          // checker and sunburst are the rarer ones
    vec3 a = pal(hs.y);
    vec3 b = pal(fract(hs.y + 0.37 + 0.25 * hs.z));
    b = mix(b, mix(INK, CREAM, step(0.14, hs.z)), step(hs.z, 0.4));
    float m = 0.0;
    if (ty < 0.5) {                                        // checker
        vec2 c = q * 2.6 + hs.yz;
        m = clamp(0.5 + 0.5 * sin(c.x * PI) * sin(c.y * PI) / (w * 2.6 * PI), 0.0, 1.0);
        a = INK; b = CREAM;
    } else if (ty < 1.5) {                                 // bullseye
        float r = length(q - (hs.yz - 0.5) * 0.6);
        m = clamp(0.5 + 0.5 * sin(r * 11.0) / (w * 11.0), 0.0, 1.0);
        b = CREAM;
    } else if (ty < 2.5) {                                 // sunburst
        vec2 c = q + vec2(0.0, 0.85);
        float r = max(length(c), 0.06);
        m = clamp(0.5 + 0.5 * sin(atan(c.x, c.y) * 14.0) / (w * 14.0 / r), 0.0, 1.0);
        m = mix(m, 1.0, smoothstep(0.22 + w, 0.22 - w, r));
        a = CREAM; b = INK;
    } else if (ty < 3.5) {                                 // polka dots
        vec2 c = q * 3.4; c.x += 0.5 * floor(c.y);
        m = clamp(0.5 + 0.5 * (0.30 - length(fract(c) - 0.5)) / (w * 3.4), 0.0, 1.0);
        a = CREAM;
    } else if (ty < 4.5) {                                 // wavy stripes, three colours
        float v = q.y * 8.0 + 2.2 * sin(q.x * 3.0 + hs.z * 6.0);
        m = clamp(0.5 + 0.5 * sin(v) / (w * 12.0), 0.0, 1.0);
        float m2 = clamp(0.5 + 0.5 * sin(v * 0.5 + 0.8) / (w * 6.0), 0.0, 1.0);
        a = mix(a, CREAM, m2);
    } else if (ty < 5.5) {                                 // starburst
        float r = length(q), an = atan(q.y, q.x) + hs.z * 3.0;
        float tri = abs(fract(an * 7.0 / (2.0 * PI)) - 0.5) * 2.0;
        m = clamp(0.5 + 0.5 * (0.34 + 0.40 * tri - r) / w, 0.0, 1.0);
        b = pal(fract(hs.y + 0.25));
    } else if (ty < 6.5) {                                 // soft blobs
        float v = vn(q * 2.3 + hs.yz * 19.0) - 0.5;
        m = clamp(0.5 + 0.5 * v / (w * 2.2), 0.0, 1.0);
        float ring = clamp(0.5 + 0.5 * (abs(v) - 0.06) / (w * 2.2), 0.0, 1.0);
        a = mix(INK, a, ring); b = mix(INK, CREAM, ring);
    } else {                                               // animal speckle
        float v = vn(q * 6.5 + hs.yz * 31.0) - 0.56;
        m = clamp(0.5 + 0.5 * v / (w * 5.0), 0.0, 1.0);
        b = INK;
    }
    return mix(a, b, m);
}

// one stratum of stickers. Returns colour and coverage; dUv = signed distance to the nearest sticker edge (uv units)
vec4 stickerLayer(vec2 uv, float li, float px, float peel, float swell, out float dUv) {
    float fr = density * (0.82 + 0.31 * h21(vec2(li, 4.0)));
    vec2 g = rot(li * 1.3 + 0.4) * uv * fr + li * vec2(3.7, 1.9);
    vec2 base = floor(g - 0.5);
    float tn = fbm(g * 2.6 + li * 5.0);
    float best = -1.0, bd = 1.0, bw = 1.0;
    vec2 bq = vec2(0.0); vec3 bh = vec3(0.0);
    dUv = 1.0;
    for (int k = ZERO; k < 4; k++) {
        vec2 c = base + vec2(float(k & 1), float(k >> 1));
        vec2 hc = h22(c + li * 17.3);
        float cyc = ACC_churn * 0.1 * (0.6 + 0.8 * hc.x) + hc.y * 7.0;
        float kk = floor(cyc), f = cyc - kk;
        vec2 h1 = h22(c * 1.7 + kk * 3.1 + li * 5.0), h2 = h22(c * 2.3 - kk * 1.9 + li * 9.0 + 40.0);
        vec2 ctr = c + 0.5 + (h1 - 0.5) * 0.5;
        float ain = f / 0.07;
        float slap = 1.0 - exp(-ain * 4.0) * cos(ain * 4.5);           // slapped on: eases in with a little overshoot
        float r = max(0.5 * mix(0.62, 1.0, h2.x) * stickerSize * swell * slap, 0.002);
        vec2 q = rot(h2.y * 6.2832) * (g - ctr) / r;
        float asp = mix(0.55, 1.0, h1.x);
        float d = mix(sdRoundBox(q, vec2(0.92, 0.92 * asp), 0.18), length(q) - 0.92, step(0.62, h1.y));
        float n2 = vn(g * 1.3 + h2 * 20.0);
        d += (tn - 0.5) * tear * 1.1 + (n2 - 0.5) * tear * 0.5;
        // many are only a ripped remainder: cut by a ragged line
        vec2 rd = vec2(cos(h1.x * 40.0), sin(h1.x * 40.0));
        d = max(d, mix(-2.0, dot(q, rd) - 0.25 + (tn - 0.5) * 1.6, step(0.45, h2.x) * tear));
        float gone = smoothstep(0.78, 1.0, f);                          // weathers away in patches, never pops
        d += max(0.0, gone * 3.3 - (1.0 - n2) * 1.9);
        d += max(0.0, peel * (0.08 + 0.2 * li) * 3.3 - (1.0 - n2) * 1.2);
        float w = px * fr / r;
        dUv = min(dUv, d * r / fr);
        float pri = hc.y;
        if (d < w && pri > best) { best = pri; bd = d; bq = q; bw = w; bh = vec3(h1.y * 0.37 + h2.x * 3.1, h2.y, h1.x); }
    }
    if (best < 0.0) return vec4(0.0);
    bh.x = fract(bh.x * 7.0);
    vec3 col = art(bq, bh, bw);
    float lum = dot(col, vec3(0.3, 0.55, 0.15));
    col = mix(mix(INK, CREAM, smoothstep(0.25, 0.45, lum)), col, colorMix);
    // weathering: scuffs abrade the print down to paper, grime sits in the low spots
    float sn = vn(g * 21.0 + bh.yz * 40.0) * 0.55 + vn(g * 47.0 + 5.0) * 0.45;
    float scuff = smoothstep(0.80 - 0.30 * wear, 0.82 - 0.30 * wear + 4.0 * bw, sn * (0.6 + 0.8 * tn));
    vec3 paper = CREAM * (0.74 + 0.26 * tn);
    col = mix(col, paper, scuff * 0.9);
    col *= 1.0 - 0.45 * wear * smoothstep(0.35, 0.9, vn(g * 1.1 + li * 3.0));
    col *= 0.86 + 0.28 * vn(g * 7.0 + li);                               // crinkled paper catches the light unevenly
    // torn white paper edge of irregular width
    float rimW = (0.02 + 0.26 * tn * tn * tn) * tear + 0.008;
    col = mix(paper * 1.06, col, smoothstep(rimW - bw, rimW + bw, -bd));
    return vec4(col, clamp(0.5 - 0.5 * bd / bw, 0.0, 1.0));
}

vec3 street(vec2 p) {
    vec3 col = mix(vec3(0.012, 0.014, 0.022), vec3(0.03, 0.022, 0.02), smoothstep(-0.6, 0.6, p.y));
    float glow = streetGlow * (1.0 + 0.5 * audioReact * audioLevel);
    for (int i = ZERO; i < 10; i++) {
        float fi = float(i);
        vec2 h = h22(vec2(fi * 3.7, 9.1)), h2 = h22(vec2(fi * 5.3, 2.7));
        vec2 c = vec2((h.x - 0.5) * 2.6 - ACC_spin * 0.06 * (0.4 + h2.x), (h.y - 0.5) * 1.1 + 0.02 * sin(ACC_churn * 0.3 + fi));
        c.x = mod(c.x + 1.3, 2.6) - 1.3;
        float r = 0.05 + 0.10 * h2.y;
        float disc = smoothstep(r, r * 0.72, length(p - c));
        vec3 lc = mix(vec3(1.0, 0.55, 0.22), vec3(0.25, 0.5, 1.0), step(0.6, h2.x));
        lc = mix(lc, vec3(1.0, 0.15, 0.2), step(0.88, h2.x));
        col += lc * disc * 0.2 * glow * (0.5 + 0.5 * h.y);
    }
    return col;
}

void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
    float px = 1.0 / RENDERSIZE.y;
    float bass = audioReact * audioBass;
    vec3 col = street(p);

    float sx = p.x / poleWidth;
    float inside = smoothstep(1.0, 1.0 - 2.0 * px / poleWidth, abs(sx));
    if (abs(sx) < 1.0) {
        float cz = sqrt(max(1.0 - sx * sx, 0.0));
        vec2 uv = vec2(asin(clamp(sx, -1.0, 1.0)) * poleWidth + ACC_spin * 0.25, p.y + ACC_rise * 0.25);
        float pxs = px / max(cz, 0.12);

        // touch: a press peels the strata back under the finger, a moving finger drags the paper a little
        vec2 m = (mousePos - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        float press = touchReact * max(mouseDown, pinchHold);
        vec2 dm = p - m;
        float fall = exp(-dot(dm, dm) / 0.035);
        float peel = press * fall;
        uv -= mouseDelta * press * fall * 0.6;

        // bare pole: dark painted metal with old paste and paper residue
        float res = fbm(uv * 9.0 + 3.0);
        vec3 surf = mix(vec3(0.045, 0.06, 0.055), CREAM * 0.42, smoothstep(0.55, 0.75, res) * 0.7);
        surf *= 0.7 + 0.6 * vn(uv * vec2(40.0, 6.0));

        // newest stratum first; stop as soon as the paper is opaque
        vec3 acc = vec3(0.0); float tr = 1.0, shade = 1.0;
        for (int i = ZERO; i < 6; i++) {
            float li = 5.0 - float(i);
            float on = clamp(layers - li, 0.0, 1.0);
            if (on <= 0.0) continue;
            float dU;
            float swell = 1.0 + 0.07 * bass * (0.5 + 0.5 * sin(li * 2.1 + uv.y * 3.0));
            vec4 s = stickerLayer(uv, li, pxs, peel, swell, dU);
            acc += tr * on * s.a * s.rgb * shade;
            tr *= 1.0 - on * s.a;
            shade *= 1.0 - 0.6 * on * (1.0 - smoothstep(0.0, 0.03, dU));  // contact shadow under the paper edge
            if (tr < 0.01) break;
        }
        surf = acc + tr * surf * shade;

        // light the cylinder: warm key from the upper left, cool street fill from the right, dark limbs
        vec3 n = normalize(vec3(sx, 0.0, cz) + vec3(0.06 * (fbm(uv * 30.0) - 0.5), 0.0, 0.0));
        vec3 l = normalize(vec3(-0.55, 0.35, 0.76));
        float dif = clamp(dot(n, l) * 0.75 + 0.3, 0.0, 1.0);
        float fill = clamp(dot(n, normalize(vec3(0.9, 0.0, 0.3))), 0.0, 1.0);
        vec3 lit = surf * (tint.rgb * dif * 1.18 + vec3(0.25, 0.4, 0.75) * fill * 0.35 * streetGlow);
        vec3 hv = normalize(l + vec3(0.0, 0.0, 1.0));
        float sp = pow(max(dot(n, hv), 0.0), 48.0) * (0.5 + 0.5 * vn(uv * 14.0));
        lit += tint.rgb * sp * gloss * 0.35 * (1.0 + 1.2 * audioReact * audioHigh);
        lit *= mix(0.35, 1.0, smoothstep(0.0, 0.45, cz));
        lit += press * fall * 0.05 * tint.rgb;                             // a faint warmth under the finger
        col = mix(col, lit, inside);
    }

    col *= exposure;
    col *= 1.0 - 0.22 * dot(p, p);
    col = mix(col, 0.72 + 0.28 * tanh((col - 0.72) / 0.28), step(0.72, col));   // soft shoulder, no clipping
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(max(col, 0.0), 1.0);
}
