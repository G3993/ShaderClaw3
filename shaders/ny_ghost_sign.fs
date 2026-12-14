/*{
  "DESCRIPTION": "A brick wall carved into serpentine bands and discs, carrying what is left of old painted advertisements: faded blocks of blue, cream and yellow and ghostly glyph-like marks that no longer spell anything. The bands slowly snake, the discs ride the wave and turn, and the paint fades away and comes back in drifting patches under a raking light. Bass lifts the relief and brings colour back; a touch repaints the wall fresh around the finger.",
  "CREDIT": "shader-line: 2D heightfield of S-bands and discs with running-bond brick that follows the forms, layered flaking paint fields and abstract stroke glyphs, relief normals, marched heightfield shadows and contact occlusion. After the ghost signs on New York brick.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "2D"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "flowSpeed",   "LABEL": "Snake Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "fadeSpeed",   "LABEL": "Ghosting Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",             "TYPE": "float", "MIN": 0.6, "MAX": 3.0, "DEFAULT": 1.45, "GROUP": "Scene" },
    { "NAME": "palette",     "LABEL": "Paint Palette",    "TYPE": "long",  "VALUES": [0, 1, 2], "LABELS": ["Blue Cream Yellow", "Teal and Ochre", "Black and White"], "DEFAULT": 0, "GROUP": "Scene" },
    { "NAME": "bands",       "LABEL": "Serpentine Bands", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "discs",       "LABEL": "Discs",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "curve",       "LABEL": "Curve",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Wall" },
    { "NAME": "brickColor",  "LABEL": "Brick Colour",     "TYPE": "color", "DEFAULT": [0.50, 0.14, 0.055, 1.0],     "GROUP": "Wall" },
    { "NAME": "brickSize",   "LABEL": "Brick Size",       "TYPE": "float", "MIN": 0.5, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "paint",       "LABEL": "Paint Left",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Paint" },
    { "NAME": "glyphs",      "LABEL": "Ghost Glyphs",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Paint" },
    { "NAME": "colourAmt",   "LABEL": "Colour",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Paint" },
    { "NAME": "paintCool",   "LABEL": "Paint: Cool Block", "TYPE": "color", "DEFAULT": [0.07, 0.24, 0.50, 1.0],     "GROUP": "Paint" },
    { "NAME": "paintCream",  "LABEL": "Paint: Cream",     "TYPE": "color", "DEFAULT": [0.80, 0.72, 0.58, 1.0],      "GROUP": "Paint" },
    { "NAME": "paintWarm",   "LABEL": "Paint: Warm Block", "TYPE": "color", "DEFAULT": [0.85, 0.55, 0.05, 1.0],     "GROUP": "Paint" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lightAngle",  "LABEL": "Light Angle",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.37, "GROUP": "Light" },
    { "NAME": "lightHeight", "LABEL": "Light Height",     "TYPE": "float", "MIN": 0.1, "MAX": 1.0, "DEFAULT": 0.42, "GROUP": "Light" },
    { "NAME": "relief",      "LABEL": "Relief Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.72, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_fadeSpeed (TIME * fadeSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float PX = 2.3;      // band pitch
const float HW = 0.43;     // band half width
const float KY = 1.9635;   // 2 pi / 3.2
const float DR = 0.56;     // disc radius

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
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gPhase, gAmp, gLift;

// the carved forms: x = band inset (positive inside), y = disc inset, plus what is needed to paint and brick them
struct Forms { float band; float disc; vec2 bandUV; vec2 discUV; float bandId; float discId; };

Forms forms(vec2 p) {
    Forms f;
    float ph = KY * p.y + gPhase;
    float xc = gAmp * sin(ph);
    float slope = gAmp * KY * cos(ph);
    float k = floor((p.x - xc) / PX + 0.5);
    float x = p.x - xc - k * PX;
    f.band = HW - abs(x) / sqrt(1.0 + slope * slope);
    f.bandUV = vec2(x, p.y);
    f.bandId = k;
    // discs ride the wave in the gaps, one per half wavelength, on alternating sides
    float kg = floor((p.x - xc) / PX);
    float m = floor((ph - 0.5 * PI) / PI + 0.5);
    float yd = (m * PI + 0.5 * PI - gPhase) / KY;
    vec2 c = vec2((kg + 0.5) * PX + gAmp * sin(m * PI + 0.5 * PI), yd);
    f.discUV = p - c;
    f.disc = DR - length(f.discUV);
    f.discId = kg * 7.0 + m * 13.0;
    return f;
}

float profile(float inset, float edge) { float t = clamp(inset / edge, 0.0, 1.0); return sqrt(1.0 - (1.0 - t) * (1.0 - t)); }   // quarter-round bevel

// macro height only (cheap: used for shadows)
float macroH(vec2 p) {
    Forms f = forms(p);
    return gLift * max(0.20 * bands * profile(f.band, 0.16), 0.13 * discs * profile(f.disc, 0.10));
}

// running bond: returns distance to the nearest joint (in wall units), and the brick id
float bond(vec2 q, out vec2 id) {
    vec2 bs = vec2(0.30, 0.095) * brickSize;
    float row = floor(q.y / bs.y);
    q.x += 0.5 * bs.x * mod(row, 2.0);
    id = vec2(floor(q.x / bs.x), row);
    vec2 f = fract(q / bs);
    return min(min(f.x, 1.0 - f.x) * bs.x, min(f.y, 1.0 - f.y) * bs.y);
}

// full height with bricks; also hands back the surface description
float surfaceH(vec2 p, out Forms f, out float joint, out vec2 bid, out float region) {
    f = forms(p);
    float hb = 0.20 * bands * profile(f.band, 0.16), hd = 0.13 * discs * profile(f.disc, 0.10);
    float onBand = smoothstep(0.0, 0.02, f.band) * step(0.001, bands);
    float onDisc = smoothstep(0.0, 0.02, f.disc) * step(0.001, discs) * (1.0 - onBand);
    region = onBand > 0.5 ? 1.0 : (onDisc > 0.5 ? 2.0 : 0.0);
    vec2 q = p;
    if (region > 1.5) q = rot(0.6 + f.discId) * f.discUV + f.discId;
    else if (region > 0.5) q = f.bandUV + vec2(f.bandId * 3.7, 0.0);
    joint = bond(q, bid);
    bid += region * 37.0 + (region > 1.5 ? f.discId : 0.0);
    float groove = smoothstep(0.0, 0.012, joint);
    float bh = (hash21(bid) - 0.5) * 0.012;                         // bricks sit proud or shy of their neighbours
    return gLift * max(hb, hd) + (groove - 1.0) * 0.016 + bh * groove;
}

// stroke helpers for the glyph marks
float seg(vec2 p, vec2 a, vec2 b) { vec2 pa = p - a, ba = b - a; return length(pa - ba * clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0)); }
float arc(vec2 p, float r, float a0, float a1) {
    float an = atan(p.y, p.x);
    float mid = 0.5 * (a0 + a1), half_w = 0.5 * (a1 - a0);
    float da = abs(mod(an - mid + PI, 2.0 * PI) - PI);
    return da < half_w ? abs(length(p) - r) : min(length(p - r * vec2(cos(a0), sin(a0))), length(p - r * vec2(cos(a1), sin(a1))));
}
// abstract marks: the bones of sign-painter's lettering, never a letter
float glyph(vec2 p) {
    vec2 cs = vec2(0.95, 1.30);
    vec2 g = p / cs;
    vec2 id = floor(g);
    vec2 q = (fract(g) - 0.5) * cs;
    float h = hash21(id + 11.0), h2 = hash21(id + 23.0);
    q = rot((h2 - 0.5) * 2.4) * q;                                   // never upright: these are marks, not letters
    q.x *= h2 < 0.5 ? 1.0 : -1.0;
    float d = 1e3;
    float kind = h * 6.0;
    if (kind < 1.0) { d = min(seg(q, vec2(-0.28, -0.30), vec2(0.10, 0.36)), min(seg(q, vec2(-0.08, -0.34), vec2(0.20, 0.14)), seg(q, vec2(0.14, -0.36), vec2(0.28, -0.12)))); }
    else if (kind < 2.0) { d = min(arc(q, 0.34, 0.3, PI * 1.1), arc(q, 0.17, 0.3, PI * 1.1)); }
    else if (kind < 3.0) { d = min(min(seg(q, vec2(-0.26, 0.34), vec2(0.0, 0.10)), seg(q, vec2(0.0, 0.10), vec2(0.26, 0.34))), min(seg(q, vec2(-0.26, -0.06), vec2(0.0, -0.30)), seg(q, vec2(0.0, -0.30), vec2(0.26, -0.06)))); }
    else if (kind < 4.0) { d = min(arc(q + vec2(0.10, 0.10), 0.30, 0.0, PI * 0.5), min(length(q + vec2(0.10, 0.10)) - 0.03, seg(q, vec2(-0.30, -0.36), vec2(0.24, -0.36)))); }
    else if (kind < 5.0) { d = min(arc(q - vec2(0.0, 0.30), 0.42, PI * 1.25, PI * 1.75), seg(q, vec2(-0.22, -0.34), vec2(0.22, -0.26))); }
    return d - 0.062;
}

vec3 paintCol(int role) {   // 0 cool, 1 cream, 2 warm
    vec3 a = paintCool.rgb, b = paintCream.rgb, c = paintWarm.rgb;
    // Teal and Ochre is a shift of the chosen colours (exact on the defaults); Black and White stays black and white
    if (palette == 1) { a = clamp(a + vec3(0.01, 0.16, -0.12), 0.0, 1.0); c = clamp(c + vec3(-0.15, -0.13, 0.05), 0.0, 1.0); }
    if (palette == 2) { a = vec3(0.04, 0.04, 0.05); c = vec3(0.50, 0.48, 0.44); }
    vec3 col = role == 0 ? a : (role == 1 ? b : c);
    float g = dot(col, vec3(0.3, 0.55, 0.15));
    return mix(vec3(g), col, role == 1 ? 1.0 : colourAmt);
}

void main() {
    vec2 res = RENDERSIZE;
    vec2 uv = (gl_FragCoord.xy - 0.5 * res) / res.y;
    float px = 2.0 * zoom / res.y;
    float tf = ACC_flowSpeed, tg = ACC_fadeSpeed;
    float bass = audioReact * audioBass, mid = audioReact * audioMid;

    gPhase = tf * 0.22;
    gAmp = 0.62 * curve * (1.0 + 0.12 * sin(tf * 0.07));
    gLift = relief * (1.0 + 0.22 * bass);
    vec2 p = uv * 2.0 * zoom + vec2(0.35 + 0.25 * sin(tf * 0.031), tf * 0.05);

    float la = mix(0.3, PI - 0.3, lightAngle) + 0.12 * sin(tg * 0.05);
    vec3 L = normalize(vec3(cos(la), sin(la), lightHeight));

    // touch: fresh paint under the finger, and the relief presses out toward it
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (mousePos - 0.5) * vec2(res.x / res.y, 1.0);
    vec2 dm = uv - mp - mouseDelta * 0.6;
    float touch = press * exp(-dot(dm, dm) * 7.0);

    Forms f; float joint; vec2 bid; float region;
    float h0 = surfaceH(p, f, joint, bid, region);
    Forms f2; float j2; vec2 b2; float r2;
    float e = max(px * 1.5, 0.004);
    float hx = surfaceH(p + vec2(e, 0.0), f2, j2, b2, r2);
    float hy = surfaceH(p + vec2(0.0, e), f2, j2, b2, r2);
    vec3 n = normalize(vec3(-(hx - h0) / e, -(hy - h0) / e, 1.0));
    // weathered brick faces
    float gr = fbm(p * 22.0 + bid);
    float gr2 = fbm(p * 22.0 + bid + L.xy * 0.05);
    n = normalize(n + vec3(L.xy * (gr - gr2) * 3.0, 0.0));

    // brick and mortar
    float bh = hash21(bid + 3.0), bh2 = hash21(bid + 9.0);
    vec3 brick = mix(brickColor.rgb * vec3(0.44, 0.35714, 0.54545), brickColor.rgb, bh);
    brick = mix(brick, brickColor.rgb * vec3(0.32, 0.42857, 0.90909), step(0.82, bh2) * 0.8);       // the odd burnt header
    brick *= 0.75 + 0.5 * gr;
    float mortarM = 1.0 - smoothstep(0.004, 0.014, joint);
    vec3 mortar = vec3(0.34, 0.29, 0.24) * (0.7 + 0.5 * vnoise(p * 40.0));

    // what the sign painters left
    vec3 pc = vec3(0.0); float pa = 0.0;
    if (region > 1.5) {
        vec2 d = rot(hash11(f.discId) * 6.283 + tf * 0.05 * (hash11(f.discId + 5.0) - 0.5)) * f.discUV;
        float s = d.y + 0.22 * sin(d.x * 2.6 + f.discId);
        float cream = smoothstep(-0.02, 0.0, s + 0.14) * (1.0 - smoothstep(0.0, 0.02, s - 0.16));
        float low = 1.0 - smoothstep(-0.02, 0.0, s + 0.14);
        pc = mix(paintCol(1), paintCol(hash11(f.discId + 2.0) < 0.6 ? 2 : 0), low);
        pa = max(cream, low) * smoothstep(0.0, 0.3, discs);
    } else if (region > 0.5) {
        float v = f.bandUV.y * 0.42 + f.bandUV.x * 0.55 + f.bandId * 0.37 + 0.10 * sin(f.bandUV.y * 3.0);
        float z = fract(v);
        float cool = smoothstep(0.0, 0.015, z) * (1.0 - smoothstep(0.42, 0.435, z));
        float cream = smoothstep(0.42, 0.435, z) * (1.0 - smoothstep(0.66, 0.675, z));
        pc = mix(paintCol(0), paintCol(1), cream);
        pa = max(cool, cream) * smoothstep(0.0, 0.3, bands);
    } else {
        float g = glyph(p + vec2(3.0, 0.0));
        pa = (1.0 - smoothstep(-px, px, g)) * glyphs;
        pc = mix(paintCol(1), paintCol(0), step(0.6, hash21(floor((p + vec2(3.0, 0.0)) / vec2(0.95, 1.30)) + 31.0))) * 0.92;
    }
    // how much of it survives: flaking per brick and per grain, drifting patches that fade out and come back
    float ghost = vnoise(p * 0.33 + vec2(tg * 0.05, -tg * 0.031)) + 0.5 * vnoise(p * 0.9 - vec2(tg * 0.04, 0.0)) - 0.75;
    float keep = mix(-0.30, 1.0, paint) + 0.5 * ghost + 0.9 * touch + 0.12 * mid;
    keep *= region < 0.5 ? 0.9 : 1.0;
    float flake = fbm(p * 13.0) * 0.65 + hash21(bid + 17.0) * 0.35 + 0.12 * (vnoise(p * 60.0) - 0.5);
    float alive = smoothstep(0.0, 0.06, keep - flake + 0.25);
    float thin = smoothstep(-0.35, 0.5, keep - flake);                  // thin washed paint before it goes
    pa *= alive * mix(0.55, 1.0, thin);
    vec3 alb = mix(brick, mortar, mortarM);
    alb = mix(alb, pc * (0.7 + 0.4 * gr) * mix(0.8, 1.0, 1.0 - mortarM), pa * (1.0 - 0.55 * mortarM));

    // shadows: march the carved forms toward the light
    float sh = 1.0;
    float st = 0.03;
    for (int i = ZERO; i < 10; i++) {
        float hm = macroH(p + L.xy * st);
        float ray = h0 + L.z * st * 0.55;
        sh = min(sh, clamp(1.0 + (ray - hm) * 34.0 / (0.4 + st * 6.0), 0.0, 1.0));
        st += 0.035 + 0.012 * float(i);
    }
    // contact darkening on the wall at the foot of the forms
    float foot = min(-f.band * step(0.001, bands) + 1.0 - step(0.001, bands), -f.disc * step(0.001, discs) + 1.0 - step(0.001, discs));
    float occ = region < 0.5 ? mix(0.55, 1.0, smoothstep(0.0, 0.22, foot)) : 1.0;
    occ *= mix(0.6, 1.0, smoothstep(0.0, 0.012, joint));

    float dif = max(dot(n, L), 0.0);
    vec3 key = tint.rgb * 2.5;
    vec3 col = alb * (dif * sh * key + occ * vec3(0.10, 0.11, 0.16) * (0.6 + 0.4 * n.z) + occ * vec3(0.10, 0.04, 0.02) * max(-dot(n.xy, L.xy), 0.0));
    vec3 hv = normalize(L + vec3(0.0, 0.0, 1.0));
    col += pa * pow(max(dot(n, hv), 0.0), 24.0) * sh * 0.10 * key;      // old enamel still has a little shine
    col += alb * touch * vec3(1.0, 0.8, 0.6) * 0.25;

    col *= 1.0 + 0.14 * dot(uv, L.xy);
    col *= 1.0 - 0.28 * dot(uv, uv);
    col = pow(aces(col * exposure), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
