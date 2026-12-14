/*{
  "DESCRIPTION": "Fire Escape Shadows: a flat wall of worn, paint-flecked brick. The fire escape itself is never seen, only its shadow: zig-zag stairs, slatted landings and railings, each at its own depth, sliding and stretching across the wall as the sun swings through its arc. The brick is pleated in chevrons that catch and lose the light. Bass deepens the light, highs lift the paint flecks; a touch bends the shadows around the hand.",
  "CREDIT": "shader-line / Shades of New York swipe build (card 041B). 2D analytic shadow projection of layered occluders with depth-scaled penumbra, analytic sawtooth self-shadowing, procedural running-bond brick.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "sunSpeed",    "LABEL": "Sun Speed",          "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "driftSpeed",  "LABEL": "Climb Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",               "TYPE": "float", "MIN": 0.5, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "stairShadow", "LABEL": "Stair Zig-Zag",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Shadows" },
    { "NAME": "landingShadow","LABEL": "Landing Slats",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Shadows" },
    { "NAME": "railShadow",  "LABEL": "Railings",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Shadows" },
    { "NAME": "shadowReach", "LABEL": "Shadow Reach",       "TYPE": "float", "MIN": 0.2, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Shadows" },
    { "NAME": "softness",    "LABEL": "Shadow Softness",    "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6,  "GROUP": "Shadows" },
    { "NAME": "pleat",       "LABEL": "Chevron Pleats",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.22, "GROUP": "Wall" },
    { "NAME": "paint",       "LABEL": "Faded Paint",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Wall" },
    { "NAME": "brickColor",  "LABEL": "Brick Colour",       "TYPE": "color", "DEFAULT": [0.60, 0.15, 0.07, 1.0],      "GROUP": "Wall" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "sunColor",    "LABEL": "Sun Colour",         "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.58, 1.0],       "GROUP": "Light" },
    { "NAME": "shadowDepth", "LABEL": "Shadow Depth",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.9,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_sunSpeed (TIME * sunSpeed)
#define ACC_driftSpeed (TIME * driftSpeed)


// One flat pass. The wall is the picture plane; the fire escape hangs in front of it at several depths and is
// only ever drawn as shadow: each wall point looks back toward the sun and asks what it would have passed through.

#define ZERO min(FRAMEINDEX, 0)
const float PX = 3.6;     // spacing of fire escapes along the wall
const float FH = 2.0;     // floor height
const float ZA = 1.7;     // how far the stair zig-zags sideways
const float LW = 1.25;    // half width of a landing

float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float vnoise2(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm2(vec2 p) { return 0.5 * vnoise2(p) + 0.3 * vnoise2(p * 2.1 + 5.0) + 0.2 * vnoise2(p * 4.3 + 11.0); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float tri(float x) { return abs(fract(x) - 0.5) * 2.0; }
float zig(float y) { return ZA * (tri(y / (2.0 * FH)) - 0.5); }
float zigSlope(float y) { return (fract(y / (2.0 * FH)) < 0.5 ? -1.0 : 1.0) * ZA / FH; }
float cellX(float x) { return mod(x + 0.5 * PX, PX) - 0.5 * PX; }
// 1 inside a band of half-width w around 0, with edge softness s
float band(float d, float w, float s) { return 1.0 - smoothstep(w - s, w + s, abs(d)); }

// how much of the sun the fire escape blocks at wall point w. toL = L.xy / L.z (wall offset per unit of depth).
float escapeShadow(vec2 w, vec2 toL, float px) {
    float pen = 0.045 * softness;
    float occ = 0.0;
    // stair: two stringers with treads between, at depth 0.55
    {
        float z = 0.55, s = px + pen * z;
        vec2 o = w + toL * z;
        float cs = 1.0 / sqrt(1.0 + (ZA / FH) * (ZA / FH));
        float dz = (cellX(o.x) - zig(o.y)) * cs;
        float str = max(band(dz - 0.2, 0.05, s), band(dz + 0.2, 0.05, s));
        float tr = band(dz, 0.2, s) * band(mod(o.y, 0.22) - 0.11, 0.04, s);
        // handrail, a little further out and higher
        vec2 o2 = w + toL * 0.8;
        float dr = (cellX(o2.x) - zig(o2.y - 0.55) - 0.2 * sign(zigSlope(o2.y - 0.55))) * cs;
        float hr = band(dr, 0.022, px + pen * 0.8);
        occ = max(occ, max(max(str, tr), hr * 0.9) * stairShadow);
    }
    // landings: a slatted floor from the wall out to depth 0.85; its shadow is a sheared strip of stripes
    {
        float D = 0.85;
        float ty = max(toL.y, 0.05);
        float yk = ceil(w.y / FH) * FH;
        float z = (yk - w.y) / ty;
        float s = px + pen * min(z, D);
        float xo = cellX(w.x + toL.x * z);
        float inX = 1.0 - smoothstep(LW - s, LW + s, abs(xo));
        float inZ = 1.0 - smoothstep(D - s / ty, D + s / ty, z);
        float slat = 0.12 + 0.68 * band(mod(xo, 0.14) - 0.07, 0.042, s);
        float beam = band(z - D, 0.05 / ty, s / ty) * inX;
        occ = max(occ, max(slat * inX * inZ, beam) * landingShadow);
    }
    // railings at the landing's outer edge: balusters and two rails
    {
        float D = 0.85, s = px + pen * D;
        vec2 o = w + toL * D;
        float fr = o.y - floor(o.y / FH) * FH;
        float xo = cellX(o.x);
        float inX = 1.0 - smoothstep(LW - s, LW + s, abs(xo));
        float bal = band(mod(xo, 0.17) - 0.085, 0.016, s) * (1.0 - smoothstep(0.92 - s, 0.92 + s, fr));
        float rails = max(band(fr - 0.92, 0.022, s), band(fr - 0.46, 0.016, s));
        occ = max(occ, max(bal, rails) * inX * railShadow * 0.92);
    }
    return occ;
}

void main() {
    vec2 res = RENDERSIZE;
    float scale = 2.4 / zoom;                                     // half the view height, in wall units
    vec2 uv = (2.0 * gl_FragCoord.xy - res) / res.y;
    vec2 w = uv * scale + vec2(0.9, ACC_driftSpeed * 0.5);
    float px = scale * 2.0 / res.y;

    // the sun: swings east to west and back, lower at the ends of its arc
    float ph = ACC_sunSpeed * 0.16 + 0.6;
    float az = 1.05 * sin(ph) + 0.12 * sin(ph * 2.7 + 1.0) + 0.10 * audioReact * (audioMid - 0.0) * 0.5;
    float lowness = sin(az) * sin(az);
    vec3 L = normalize(vec3(sin(az) * 1.15, 0.55 + 0.35 * cos(az), (0.62 - 0.30 * lowness) / shadowReach));
    vec2 toL = L.xy / L.z;

    // touch: the hand is a second, near light; shadows around it lean away
    float touchAmt = touchReact * max(mouseDown, pinchHold);
    vec2 tw = ((2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0)) * scale + vec2(0.9, ACC_driftSpeed * 0.5);
    vec2 dt = w - tw; float td = dot(dt, dt);
    float tfall = exp(-td * 0.55);
    vec2 toLw = toL + touchAmt * tfall * (dt * 1.0 + mouseDelta * 30.0);

    // brick
    vec2 bs = vec2(0.36, 0.115);
    vec2 bu = w / bs; float row = floor(bu.y);
    bu.x += 0.5 * mod(row, 2.0);
    vec2 bid = vec2(floor(bu.x), row), bf = fract(bu);
    vec2 be = min(bf, 1.0 - bf) * bs;
    float mortar = smoothstep(0.004, 0.012 + px, min(be.x, be.y));
    float h1 = hash21(bid), h2 = hash21(bid + 5.3), h3 = hash21(bid + 11.9);
    float grain = fbm2(w * 5.0);
    vec3 alb = brickColor.rgb * (0.62 + 0.75 * h1);
    alb = mix(alb, vec3(0.60, 0.22, 0.06), smoothstep(0.66, 0.97, h2) * 0.7);            // rust-orange bricks
    alb = mix(alb, alb * 0.5, smoothstep(0.75, 1.0, h3) * 0.7);                           // burnt ones
    // faded paint: old coats left in patches, chipped at brick scale
    float region = fbm2(w * 0.45 + 3.0);
    float chips = smoothstep(0.42, 0.62, fbm2(w * 5.5 + h1 * 7.0) + (h2 - 0.5) * 0.5);
    float pm = paint * smoothstep(0.52, 0.72, region + (h3 - 0.5) * 0.35) * chips;
    vec3 paintCol = mix(vec3(0.50, 0.56, 0.58), vec3(0.82, 0.74, 0.60), smoothstep(0.35, 0.65, fbm2(w * 0.21 + 9.0)));
    alb = mix(alb, paintCol * (0.8 + 0.3 * grain), pm * (1.0 + 0.5 * audioReact * audioHigh) * 0.85);
    alb *= 0.72 + 0.56 * grain;
    alb = mix(vec3(0.17, 0.12, 0.10), alb, mortar);

    // chevron pleats: the wall is folded along the same zig-zag as the stairs. Sawtooth lit and self-shadowed analytically.
    float Pp = PX / 3.0;
    vec2 gu = vec2(1.0, -zigSlope(w.y));
    float gl = length(gu);
    vec2 gh = gu / gl;
    float f = fract((cellX(w.x) - zig(w.y)) / Pp);
    float m = pleat * 1.25;
    float a = dot(L.xy, gh), c = L.z;
    float fa = a > 0.0 ? f : 1.0 - f;
    float e = c / max(abs(a), 1e-3);
    float fw = px / Pp * gl + 0.004;
    float faceLit = 1.0 - smoothstep(0.5 - fw, 0.5 + fw, fa);                   // 1 on the face turned to the sun
    faceLit *= 1.0 - smoothstep(0.0, fw, 0.5 - abs(fa - 0.5) - 0.5 + fw);       // soften the ridge itself
    float nlLit = (c + m * abs(a)) / sqrt(1.0 + m * m);
    float nlAway = max(c - m * abs(a), 0.0) / sqrt(1.0 + m * m);
    float ridgeSh = smoothstep(-fw * 2.0, fw * 2.0, fa - e / (m + e + 1e-4)) * step(0.0, m - e + 0.02) ;   // the next ridge's shadow on the lit face
    ridgeSh *= smoothstep(0.0, 0.05, m - e + 0.02);
    float f2 = fract((cellX(w.x) - zig(w.y)) / Pp);
    float sideMix = 1.0 - smoothstep(0.5 - fw, 0.5 + fw, a > 0.0 ? f2 : 1.0 - f2);
    float nl = mix(nlAway, nlLit * (1.0 - ridgeSh), sideMix);
    // ridge lines read as a thin edge
    float ridge = 1.0 - smoothstep(0.0, fw * 1.5 + 0.006, min(f, 1.0 - f));
    float valley = 1.0 - smoothstep(0.0, fw * 1.5 + 0.006, abs(f - 0.5));

    // brick relief under the raking light
    vec2 gdir = vec2(vnoise2(w * 16.0) - 0.5, vnoise2(w * 16.0 + 17.0) - 0.5);
    float rel = 1.0 + dot(gdir, L.xy) * 0.9 + (1.0 - mortar) * -0.35;

    float occ = escapeShadow(w, toLw, px);
    float sunAmt = (1.0 + 0.30 * audioReact * audioBass);
    // slow cloud: the whole light breathes, never cuts
    float cloud = 0.82 + 0.18 * sin(ACC_sunSpeed * 0.9 + 0.7 * sin(ACC_sunSpeed * 0.37));
    vec3 sunC = mix(sunColor.rgb, sunColor.rgb * vec3(1.0, 0.72, 0.45), lowness) * sunAmt * cloud;
    float direct = nl * (1.0 - occ * (0.55 + 0.45 * shadowDepth)) * clamp(rel, 0.0, 2.0) / 0.55;
    vec3 amb = mix(vec3(0.16, 0.10, 0.12), vec3(0.05, 0.02, 0.024), shadowDepth) * (1.0 + 0.5 * (1.0 - mortar));
    vec3 col = alb * (sunC * direct * 1.5 + amb);
    col *= 1.0 - 0.35 * valley * pleat;
    col += alb * sunC * ridge * pleat * 0.25 * (1.0 - occ);
    // the hand's own warm light
    col += alb * vec3(1.0, 0.75, 0.5) * touchAmt * 0.9 * exp(-td * 1.2);

    col *= exposure;
    vec2 vg = isf_FragNormCoord - 0.5;
    col *= 1.0 - 0.5 * dot(vg, vg);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
