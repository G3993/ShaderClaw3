/*{
  "DESCRIPTION": "An endless street of cast-iron covers set in wet asphalt, each one a relief of spokes, bosses, block rings and a ring of glyph marks, turning in slow eased clicks like combination dials while safety-orange grate ribbons and chrome strips weave between the rows. The camera glides over it under sodium light. Bass lifts the covers a little and warms the glow leaking from underneath; highs glint on the wet iron.",
  "CREDIT": "shader-line, Shades of New York swipe build (cards 029A + 029B): heightfield relief march over a staggered polar-pattern lattice, GGX-style wet metal, procedural sodium / softbox environment",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "driftSpeed",  "LABEL": "Glide Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.16, "GROUP": "Scene" },
    { "NAME": "turnSpeed",   "LABEL": "Dial Turn Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "style",       "LABEL": "Spokes to Blocks",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Covers" },
    { "NAME": "reliefDepth", "LABEL": "Relief Depth",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Covers" },
    { "NAME": "glyphs",      "LABEL": "Glyph Ring",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Covers" },
    { "NAME": "rust",        "LABEL": "Rust",               "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Covers" },
    { "NAME": "underglow",   "LABEL": "Glow From Below",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Covers" },
    { "NAME": "glowColor",   "LABEL": "Glow Colour",        "TYPE": "color", "DEFAULT": [1.0, 0.36, 0.06, 1.0],       "GROUP": "Covers" },
    { "NAME": "ribbons",     "LABEL": "Orange Ribbons",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Ribbons" },
    { "NAME": "chromeAmt",   "LABEL": "Chrome Strips",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Ribbons" },
    { "NAME": "weave",       "LABEL": "Weave",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Ribbons" },
    { "NAME": "flowSpeed",   "LABEL": "Grate Flow Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Ribbons" },
    { "NAME": "ribbonColor", "LABEL": "Ribbon Colour",      "TYPE": "color", "DEFAULT": [1.0, 0.30, 0.02, 1.0],       "GROUP": "Ribbons" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "wet",         "LABEL": "Wetness",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Light" },
    { "NAME": "rainRate",    "LABEL": "Rain Ripple Rate",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.4,  "GROUP": "Light" },
    { "NAME": "mood",        "LABEL": "Studio to Sodium",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Light" },
    { "NAME": "steam",       "LABEL": "Steam",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Key Light Colour",   "TYPE": "color", "DEFAULT": [1.0, 0.70, 0.38, 1.0],       "GROUP": "Light" },
    { "NAME": "lampColor",   "LABEL": "Street Lamp Colour", "TYPE": "color", "DEFAULT": [1.0, 0.55, 0.16, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tilt",        "LABEL": "Camera Tilt",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Camera" },
    { "NAME": "camHeight",   "LABEL": "Camera Height",      "TYPE": "float", "MIN": 0.6, "MAX": 3.0, "DEFAULT": 1.25, "GROUP": "Camera" },
    { "NAME": "orbitSpeed",  "LABEL": "Orbit Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.06, "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",       "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_turnSpeed (TIME * turnSpeed)
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_rainRate (TIME * rainRate)
#define ACC_orbitSpeed (TIME * orbitSpeed)

// Fly-camera uniforms exist only in the newer Easel engine; zero here
#define easelPadPos vec3(0.0)
#define easelPadLook vec2(0.0)


// Cards 029A (photoreal wet cover under sodium light) and 029B (covers + orange grate + chrome ribbons as a
// pattern), fused from the idea down: the street is one heightfield. Covers are polar reliefs on a staggered
// lattice, the ribbons are a sine path threading between the rows, and all of it is lit as wet metal.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const float RS = 0.9;      // row spacing

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sat(float x) { return clamp(x, 0.0, 1.0); }
float bandf(float x, float a, float b, float e) { return smoothstep(a - e, a + e, x) * (1.0 - smoothstep(b - e, b + e, x)); }
float hexd(vec2 p) { p = abs(p); return max(p.x * 0.866 + p.y * 0.5, p.y); }

// set once per pixel
vec2 gTouch; float gPress;
// written by surf(): material weights and extras for the last evaluated point
vec3 gMat;      // x orange, y chrome, z iron (0 everywhere = asphalt)
float gWorn; float gGlow; float gSlot;

// relief of one cover in its own rotated frame. Returns height above the cover plate (0..~0.03)
float coverRelief(vec2 q, float id, float e) {
    float r = length(q), a = atan(q.y, q.x);
    float rr = max(r, 0.02);
    // --- spokes and hex bosses (card A)
    float hub = 1.0 - smoothstep(0.045 - e, 0.045 + e, r);
    float rings = max(bandf(r, 0.060, 0.072, e), max(bandf(r, 0.162, 0.176, e), bandf(r, 0.298, 0.310, e)));
    float sd = abs(fract(a / TAU * 16.0) - 0.5) * (TAU / 16.0) * rr;
    float spokes = (1.0 - smoothstep(0.0055 - e, 0.0055 + e, (TAU / 32.0) * rr - sd)) * 0.0;
    spokes = (1.0 - smoothstep(0.005 - e, 0.005 + e, abs(sd - (TAU / 32.0) * rr))) * bandf(r, 0.066, 0.168, e);
    float af = (fract(a / TAU * 10.0 + 0.5) - 0.5) * (TAU / 10.0);
    vec2 lp = vec2(r * cos(af) - 0.236, r * sin(af));
    float hx = hexd(lp);
    float boss = max(bandf(hx, 0.044, 0.056, e), 1.0 - smoothstep(0.022 - e, 0.022 + e, length(lp)));
    float rib = (1.0 - smoothstep(0.005 - e, 0.005 + e, r * sin(PI / 10.0 - abs(af)))) * bandf(r, 0.176, 0.300, e);
    float hA = max(max(hub, rings), max(max(spokes, boss), rib));
    // --- concentric brick blocks (card B)
    float w = 0.052;
    float k = floor(r / w), fr = fract(r / w);
    float n = max(1.0, 6.0 * k);
    float fa = fract(a / TAU * n + 0.5 * mod(k, 2.0));
    float ga = 0.0055 * n / (TAU * rr), ea = e * n / (TAU * rr);
    float blk = bandf(fr, 0.13, 0.87, e / w) * mix(1.0, bandf(fa, ga, 1.0 - ga, ea), step(0.5, k));
    float hB = blk * (1.0 - smoothstep(0.31 - e, 0.31 + e, r));
    float m = smoothstep(0.0, 0.2, style * 1.2 - fract(id * 13.7));
    float h = mix(hA, hB, m) * 0.028;
    // --- ring of glyph marks: where lettering would be, small block signs in word-like groups
    float gf = a / TAU * 30.0, gi = floor(gf); gf = fract(gf);
    float gr = (r - 0.320) / 0.034;
    vec2 gc = floor(vec2(gf * 4.0, gr * 3.0));
    float on = step(0.42, hash21(gc + vec2(gi * 7.0, id * 91.0))) * step(gc.x, 2.5) * step(0.3, hash21(vec2(floor(gi / 5.0), id * 17.0)));
    float eg = e * 30.0 * 4.0 / (TAU * rr);
    float gl = on * bandf(fract(gf * 4.0), 0.08, 0.92, eg) * bandf(gr, 0.0, 1.0, e / 0.034);
    h = max(h, gl * 0.016 * glyphs);
    // --- rim and two pick slots
    float rim = bandf(r, 0.366, 0.5, e);
    float slotA = bandf(abs(q.x), -1.0, 0.022, e) * bandf(abs(q.y), 0.372, 0.5, e);
    h = max(h, rim * 0.026) * (1.0 - 0.9 * slotA);
    return h * reliefDepth;
}

// the street as a heightfield. e = edge softness (pixel footprint in world units)
float surf(vec2 p, float e) {
    // covers on a staggered lattice
    float row = floor(p.y / RS);
    float off = 0.5 * mod(row, 2.0);
    vec2 c = vec2(floor(p.x - off) + 0.5 + off, (row + 0.5) * RS);
    vec2 q = p - c;
    float r = length(q);
    float id = hash21(c);
    float td = dot(c - gTouch, c - gTouch);
    float tl = touchReact * gPress * exp(-td * 1.3);
    float u = ACC_turnSpeed * 0.35 + id * 7.0;
    float th = (id > 0.5 ? 1.0 : -1.0) * (floor(u) + smoothstep(0.28, 0.72, fract(u))) * (TAU / 10.0) + tl * 1.2;
    float cs = cos(th), sn = sin(th);
    vec2 qr = vec2(cs * q.x - sn * q.y, sn * q.x + cs * q.y);
    float lift = audioReact * 0.03 * audioBass * (0.4 + 0.6 * fract(id * 5.3)) + tl * 0.07;
    float inDisc = 1.0 - smoothstep(0.405 - e, 0.405 + e, r);
    float rel = 0.0;
    if (r < 0.43) rel = coverRelief(qr, id, e);
    float hc = inDisc * (0.05 + lift + rel);
    float collar = bandf(r, 0.42, 0.458, e);
    hc = max(hc, collar * 0.036);
    float glow = exp(-pow((r - 0.4125) * 110.0, 2.0)) * (underglow + 0.6 * audioReact * audioMid + 2.5 * tl + 4.0 * lift);

    // ribbons threading between the rows
    float j = floor(p.y / RS + 0.5);
    float par = mod(j, 2.0);
    float ph = TAU * (p.x - 0.5 * (1.0 - par) - 0.5);
    float A = 0.13 * weave;
    float yc = j * RS + A * cos(ph);
    float sl = A * TAU * sin(ph);
    float d = (p.y - yc) / sqrt(1.0 + sl * sl);
    float ad = abs(d);
    float inO = 1.0 - smoothstep(0.062 - e, 0.062 + e, ad);
    float inC = bandf(d, 0.062, 0.092, e);
    float su = p.x * 9.0 + (par * 2.0 - 1.0) * ACC_flowSpeed * 0.8;
    float slot = bandf(fract(su), 0.3, 0.72, e * 9.0) * (1.0 - smoothstep(0.04 - e, 0.04 + e, ad));
    float hO = ribbons * inO * (0.088 + 0.022 * cos(min(ad / 0.062, 1.0) * 1.5708) - 0.075 * slot);
    float hC = chromeAmt * inC * (0.098 + 0.02 * sin(sat((d - 0.062) / 0.03) * PI));
    float hr = max(hO, hC);

    float top = smoothstep(0.0, 0.006, hr - hc);
    float isC = top * step(hO, hC);
    float isO = top * (1.0 - step(hO, hC));
    gMat = vec3(isO, isC, (1.0 - top) * max(inDisc, collar));
    gWorn = (1.0 - top) * sat(rel / max(0.028 * reliefDepth, 0.001)) * inDisc;
    gGlow = glow * (1.0 - top);
    gSlot = slot * isO;
    return max(hc, hr);
}

vec3 envMap(vec3 rd) {
    // studio: long white softboxes over black. night: sodium lamps, one red and one green signal, faint sky
    float sb = smoothstep(0.15, 0.35, sin(rd.x * 4.0 + rd.z * 2.5)) * smoothstep(0.25, 0.7, rd.y);
    vec3 studio = vec3(1.3) * sb + vec3(0.012);
    vec3 night = vec3(0.012, 0.016, 0.03) * (0.5 + rd.y);
    night += lampColor.rgb * (5.0 * pow(sat(dot(rd, normalize(vec3(0.55, 0.75, -0.35)))), 50.0)
                                    + 3.5 * pow(sat(dot(rd, normalize(vec3(-0.6, 0.6, 0.5)))), 70.0)
                                    + 2.5 * pow(sat(dot(rd, normalize(vec3(0.1, 0.5, 0.86)))), 90.0));
    night += vec3(1.0, 0.06, 0.03) * 3.0 * pow(sat(dot(rd, normalize(vec3(-0.8, 0.45, -0.4)))), 120.0);
    night += vec3(0.1, 1.0, 0.45) * 1.6 * pow(sat(dot(rd, normalize(vec3(0.75, 0.4, 0.5)))), 160.0);
    return mix(studio, night, mood);
}

vec3 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    float dr = ACC_driftSpeed;
    float yaw = ACC_orbitSpeed + 0.35;
    float pitch = mix(0.02, 1.02, tilt);
    vec3 f = vec3(sin(yaw) * sin(pitch), -cos(pitch), cos(yaw) * sin(pitch));
    vec3 rt = vec3(cos(yaw), 0.0, -sin(yaw));
    vec3 up = cross(f, rt);
    vec2 path = vec2(dr * 0.55 + 0.25 * sin(dr * 0.23), dr * 0.3 + 0.35 * sin(dr * 0.31 + 1.0));
    vec3 ro = vec3(path.x, camHeight, path.y) + vec3(easelPadPos.x, 0.0, easelPadPos.z);
    ro.xz -= f.xz * camHeight * tan(pitch) * 0.8;
    vec3 rd = normalize(uv.x * rt + uv.y * up + 1.7 * f);

    // touch point on the street
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 md = normalize(mu.x * rt + mu.y * up + 1.7 * f);
    gTouch = (ro + md * (ro.y - 0.08) / max(-md.y, 0.05)).xz;
    gPress = max(mouseDown, pinchHold);

    vec3 col = vec3(0.0);
    float t = 0.0;
    if (rd.y < -0.02) {
        float HT = 0.125 + 0.075 * touchReact * gPress + 0.035 * audioReact * audioBass;
        float tTop = (ro.y - HT) / (-rd.y), tBot = ro.y / (-rd.y);
        const int N = 20;
        float dt = (tBot - tTop) / float(N);
        float e0 = max(0.0022, tTop * 1.1 / RENDERSIZE.y);
        t = tTop + dt * ign(fragCoord);
        float tp = tTop;
        for (int i = ZERO; i < N; i++) {
            vec3 p = ro + rd * t;
            if (p.y < surf(p.xz, e0)) break;
            tp = t; t += dt;
        }
        t = min(t, tBot);
        for (int i = ZERO; i < 5; i++) {
            float tm = 0.5 * (tp + t);
            vec3 p = ro + rd * tm;
            if (p.y < surf(p.xz, e0)) t = tm; else tp = tm;
        }
        vec3 p = ro + rd * t;
        float e = max(0.0022, t * 1.1 / RENDERSIZE.y);
        float ne = max(0.003, e);
        float hx0 = surf(p.xz - vec2(ne, 0.0), e), hx1 = surf(p.xz + vec2(ne, 0.0), e);
        float hz0 = surf(p.xz - vec2(0.0, ne), e), hz1 = surf(p.xz + vec2(0.0, ne), e);
        float h = surf(p.xz, e);
        vec3 mat = gMat; float worn = gWorn, glow = gGlow, slot = gSlot;
        vec3 n = normalize(vec3(hx0 - hx1, 2.0 * ne, hz0 - hz1));
        float asph = 1.0 - sat(mat.x + mat.y + mat.z);

        // micro detail: cast-iron pebble, asphalt aggregate, faded with distance
        float lod = 1.0 - smoothstep(1.5, 5.0, t);
        float g1 = vnoise(p.xz * 90.0), g2 = vnoise(p.xz * 37.0 + 5.0), g3 = vnoise(p.xz * 6.0 + 11.0);
        vec2 gb = vec2(vnoise(p.xz * 90.0 + vec2(0.02, 0.0)) - g1, vnoise(p.xz * 90.0 + vec2(0.0, 0.02)) - g1);
        float puddle = asph * smoothstep(0.52, 0.72, vnoise(p.xz * 1.3 + 3.0)) * wet;
        n = normalize(n + vec3(gb.x, 0.0, gb.y) * lod * (mat.z * 0.16 + asph * 0.35 * (1.0 - puddle) + mat.x * 0.07));
        // rain rings in the puddles and on the wet street
        vec2 rc = floor(p.xz * 2.5), rf = fract(p.xz * 2.5);
        float rh = hash21(rc + 3.0);
        float rph = fract(ACC_rainRate * (0.35 + 0.3 * rh) + rh * 9.0);
        float rdist = length(rf - (0.25 + 0.5 * vec2(hash21(rc + 7.0), hash21(rc + 13.0))));
        float ring = sin((rdist - rph * 0.45) * 55.0) * exp(-pow((rdist - rph * 0.45) * 9.0, 2.0)) * (1.0 - rph) * smoothstep(0.0, 0.12, rainRate);
        n = normalize(n + vec3(1.0, 0.0, 1.0) * ring * 0.25 * (puddle + 0.25 * asph * wet) * lod);

        // materials
        float rustM = smoothstep(0.35, 0.8, g3 * 0.6 + g2 * 0.5) * rust;
        vec3 ironA = mix(vec3(0.014, 0.0135, 0.014), vec3(0.11, 0.042, 0.014), rustM * (1.0 - 0.6 * worn));
        vec3 asphA = vec3(0.012, 0.0125, 0.014) * (0.6 + 0.9 * g1 * lod + 0.4 * g2);
        vec3 orA = ribbonColor.rgb * vec3(1.0, 0.8, 0.6) * (0.5 + 0.2 * g2) * (1.0 - 0.93 * slot);
        vec3 alb = asphA * asph + ironA * mat.z + orA * mat.x + vec3(0.02) * mat.y;
        float f0 = 0.04 * asph + mix(0.10, 0.55, worn) * mat.z + 0.05 * mat.x + 0.92 * mat.y;
        float rough = (0.75 - 0.5 * puddle) * asph + mix(0.6, 0.3, worn) * mat.z + 0.45 * mat.x + 0.1 * mat.y;
        rough = mix(rough, rough * 0.55, wet * (1.0 - mat.y));

        // light: key lamp with a short heightfield shadow, occlusion from the relief around the point
        vec3 l = normalize(vec3(0.55, 0.62, -0.45));
        float sh = 1.0;
        float sj = ign(fragCoord + 17.0);
        for (int i = ZERO; i < 5; i++) {
            float s = 0.014 * (float(i) + 0.4 + sj) * (1.0 + 0.3 * float(i));
            vec3 sp = vec3(p.x, h, p.z) + l * s;
            sh = min(sh, 1.0 - sat((surf(sp.xz, e) - sp.y) * 14.0 / (0.4 + float(i) * 0.3)));
        }
        float ao = 1.0;
        for (int i = ZERO; i < 3; i++) {
            float an = float(i) * 2.0944 + 0.6;
            ao -= 0.33 * sat((surf(p.xz + 0.035 * vec2(cos(an), sin(an)), e) - h) * 16.0);
        }
        ao = 0.25 + 0.75 * ao;
        vec3 key = tint.rgb * 2.2;
        float dif = max(dot(n, l), 0.0) * sh;
        vec3 hv = normalize(l - rd);
        float ndh = max(dot(n, hv), 0.0);
        float a2 = max(rough * rough, 0.004);
        float dterm = a2 / (PI * pow(ndh * ndh * (a2 - 1.0) + 1.0, 2.0));
        float fre = f0 + (1.0 - f0) * pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        vec3 refl = reflect(rd, n);
        vec3 env = envMap(refl);
        vec3 metalTint = mix(vec3(1.0), vec3(1.0, 0.86, 0.7), mat.z);
        col = alb * (dif * key + ao * vec3(0.035, 0.045, 0.07)) * (1.0 - mat.y);
        col += metalTint * key * dterm * fre * dif * 0.25 * (1.0 + 1.2 * audioReact * audioHigh);
        col += metalTint * env * fre * ao * mix(1.0 - rough, 1.0, mat.y) * (0.35 + 0.65 * max(wet, mat.y));
        // light leaking from under the covers, spilling onto what is next to it
        col += glowColor.rgb * glow * 2.2;
        // distance falls to black
        col *= exp(-max(t - 1.5, 0.0) * 0.16);
    }
    // steam: slow warm wisps crossing the frame, lit by the key
    vec2 sv = uv * vec2(0.9, 1.4) + vec2(ACC_driftSpeed * 0.35, -ACC_driftSpeed * 0.2);
    float st = vnoise(sv + 2.0 * vnoise(sv * 0.7 + 4.0)) * vnoise(sv * 2.3 + 9.0);
    st = smoothstep(0.3, 0.8, st) * steam * (1.0 + 0.5 * audioReact * audioLevel);
    col = mix(col, tint.rgb * 0.3 + vec3(0.05), st * 0.6);
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        col *= 1.0 - 0.35 * dot(uv - 0.5, uv - 0.5) * 2.0;
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
