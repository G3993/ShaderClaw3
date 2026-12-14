/*{
  "DESCRIPTION": "A wall of pedestrian signal heads seen at an angle: chrome barrels with recessed black lenses, each a matrix of LED dots drawing an orange raised hand or a white walking figure whose legs really stride, dot by dot. Waves of change sweep the wall so signals dissolve from hand to walker and back, while black bands weave between the rows over an orange glow. Bass swells the LEDs and the glow, highs sparkle single dots.",
  "CREDIT": "shader-line, Shades of New York swipe build (card 034B): staggered lattice with two-layer parallax (bezel, recessed lens, barrel), LED matrices sampled from animated capsule figures, procedural softbox environment",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "driftSpeed",  "LABEL": "Glide Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.14, "GROUP": "Scene" },
    { "NAME": "cycleSpeed",  "LABEL": "Signal Cycle Speed", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "walkSpeed",   "LABEL": "Walker Stride Speed","TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.4,  "GROUP": "Scene" },
    { "NAME": "balance",     "LABEL": "Hands to Walkers",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Signals" },
    { "NAME": "dotCount",    "LABEL": "LED Density",        "TYPE": "float", "MIN": 7.0, "MAX": 20.0, "DEFAULT": 12.0, "GROUP": "Signals" },
    { "NAME": "ledGlow",     "LABEL": "LED Bloom",          "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.7,  "GROUP": "Signals" },
    { "NAME": "handColor",   "LABEL": "Hand Colour",        "TYPE": "color", "DEFAULT": [1.0, 0.36, 0.03, 1.0],       "GROUP": "Signals" },
    { "NAME": "walkColor",   "LABEL": "Walker Colour",      "TYPE": "color", "DEFAULT": [0.82, 0.92, 1.0, 1.0],       "GROUP": "Signals" },
    { "NAME": "chromeAmt",   "LABEL": "Chrome Barrels",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "bands",       "LABEL": "Black Bands",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "weave",       "LABEL": "Weave",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "floorGlow",   "LABEL": "Orange Glow",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.8,  "GROUP": "Wall" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tilt",        "LABEL": "Camera Tilt",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.42, "GROUP": "Camera" },
    { "NAME": "camHeight",   "LABEL": "Camera Height",      "TYPE": "float", "MIN": 0.6, "MAX": 3.5, "DEFAULT": 1.35, "GROUP": "Camera" },
    { "NAME": "swaySpeed",   "LABEL": "Camera Sway Speed",  "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",       "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_cycleSpeed (TIME * cycleSpeed)
#define ACC_walkSpeed (TIME * walkSpeed)
#define ACC_swaySpeed (TIME * swaySpeed)

// Fly-camera uniforms exist only in the newer Easel engine; zero here
#define easelPadPos vec3(0.0)
#define easelPadLook vec2(0.0)


// Card 034B. No marching: one ray-plane hit, then two parallax layers (the lens sits below the bezel, the
// orange floor below that), so barrels and recesses shift correctly as the camera glides. The hand and the
// walker are capsule figures sampled at LED dot centres; the walker's limbs are animated, so it strides.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const float RS = 0.9;
const float R_OUT = 0.41;
const float R_IN = 0.335;

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sat(float x) { return clamp(x, 0.0, 1.0); }
float sdCap(vec2 p, vec2 a, vec2 b, float r) { vec2 pa = p - a, ba = b - a; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); return length(pa - ba * h) - r; }

float handSdf(vec2 f) {
    vec2 b = abs(f - vec2(0.0, -0.30)) - vec2(0.24, 0.20);
    float d = length(max(b, 0.0)) + min(max(b.x, b.y), 0.0) - 0.05;
    d = min(d, sdCap(f, vec2(-0.215, -0.1), vec2(-0.235, 0.36), 0.056));
    d = min(d, sdCap(f, vec2(-0.072, -0.1), vec2(-0.08, 0.54), 0.058));
    d = min(d, sdCap(f, vec2(0.072, -0.1), vec2(0.072, 0.60), 0.058));
    d = min(d, sdCap(f, vec2(0.215, -0.1), vec2(0.225, 0.47), 0.056));
    d = min(d, sdCap(f, vec2(0.27, -0.38), vec2(0.50, -0.04), 0.062));
    return d;
}
float walkerSdf(vec2 f, float ph) {
    f.y -= 0.02 * cos(2.0 * ph);
    float d = length(f - vec2(0.09, 0.63)) - 0.115;
    d = min(d, sdCap(f, vec2(0.05, 0.40), vec2(-0.02, 0.03), 0.085));
    vec2 hip = vec2(-0.02, 0.02), sh = vec2(0.05, 0.40);
    for (int i = ZERO; i < 2; i++) {
        float p = ph + float(i) * PI;
        float a = 0.55 * sin(p);
        float kb = 0.75 * (0.5 - 0.5 * cos(p + 0.6));
        vec2 knee = hip + 0.31 * vec2(sin(a), -cos(a));
        vec2 foot = knee + 0.33 * vec2(sin(a - kb), -cos(a - kb));
        d = min(d, min(sdCap(f, hip, knee, 0.06), sdCap(f, knee, foot, 0.052)));
        float aa = -0.6 * sin(p);
        vec2 elbow = sh + 0.21 * vec2(sin(aa), -cos(aa));
        vec2 hnd = elbow + 0.20 * vec2(sin(aa + 0.6), -cos(aa + 0.6));
        d = min(d, min(sdCap(f, sh, elbow, 0.044), sdCap(f, elbow, hnd, 0.04)));
    }
    return d;
}

vec3 envMap(vec3 rd, vec3 glowC) {
    // long softboxes overhead, the orange floor glow coming up from below
    float sb = smoothstep(0.1, 0.4, sin(rd.x * 3.5 + rd.z * 2.0 + 0.6)) * smoothstep(0.2, 0.7, rd.y);
    return vec3(1.5) * sb + vec3(0.012) + glowC * (0.03 + 0.55 * smoothstep(0.35, -0.7, rd.y));
}

// nearest signal head on the staggered lattice
vec2 cellOf(vec2 p) {
    float row = floor(p.y / RS);
    float off = 0.5 * mod(row, 2.0);
    return vec2(floor(p.x - off) + 0.5 + off, (row + 0.5) * RS);
}

vec3 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    float dr = ACC_driftSpeed;
    float yaw = 0.30 * sin(ACC_swaySpeed) + 0.12;
    float pitch = mix(0.02, 1.0, tilt);
    vec3 f = vec3(sin(yaw) * sin(pitch), -cos(pitch), cos(yaw) * sin(pitch));
    vec3 rt = vec3(cos(yaw), 0.0, -sin(yaw));
    vec3 up = cross(f, rt);
    vec2 path = vec2(dr * 0.6 + 0.3 * sin(dr * 0.21), dr * 0.22 + 0.4 * sin(dr * 0.17 + 1.0));
    vec3 ro = vec3(path.x, camHeight, path.y) + vec3(easelPadPos.x, 0.0, easelPadPos.z);
    ro.xz -= f.xz * camHeight * tan(pitch) * 0.8;
    vec3 rd = normalize(uv.x * rt + uv.y * up + 1.7 * f);
    if (rd.y > -0.03) return vec3(0.0);

    vec2 mu = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 md = normalize(mu.x * rt + mu.y * up + 1.7 * f);
    vec2 touchP = (ro + md * ro.y / max(-md.y, 0.05)).xz;
    float press = touchReact * max(mouseDown, pinchHold);

    float t = ro.y / (-rd.y);
    vec2 p0 = (ro + rd * t).xz;
    vec2 slope = rd.xz / (-rd.y);
    float e = max(0.002, t * 1.3 / RENDERSIZE.y);
    vec3 glowC = handColor.rgb * vec3(1.0, 0.8, 0.6) * floorGlow * (1.0 + 0.5 * audioReact * audioMid);

    // ---------- the signal head under this pixel
    vec2 c = cellOf(p0);
    vec2 q0 = p0 - c;
    float r0 = length(q0);
    float id = hash21(c);
    // state: 0 = hand, 1 = walker. A slow wave crosses the wall; a touch calls walkers up around it
    float wv = 0.5 + 0.5 * sin(ACC_cycleSpeed * 0.9 - dot(c, vec2(0.55, 0.33)) + id * 2.2);
    float st = smoothstep(-0.16, 0.16, wv - mix(1.2, -0.2, balance));
    float td = dot(c - touchP, c - touchP);
    float tl = sat(press) * exp(-td * 0.9);
    st = max(st, tl);
    float swell = 1.0 + 0.35 * audioReact * audioBass * (0.5 + 0.5 * fract(id * 7.7)) + 0.6 * tl;

    // lens, recessed below the bezel
    float lensDepth = 0.10;
    vec2 q1 = q0 + slope * lensDepth;
    float r1 = length(q1);
    vec2 ff = q1 / R_IN;
    float N = dotCount;
    vec2 gi = floor(ff * N + 0.5);
    vec2 dc = gi / N;
    float dd = length(ff * N - gi);
    float ed = e * N / R_IN;
    float dotM = 1.0 - smoothstep(0.36 - ed, 0.36 + ed, dd);
    dotM = mix(dotM, 0.40, smoothstep(0.25, 0.9, ed));                   // far away the dots melt into their average
    dotM *= 1.0 - smoothstep(0.90, 0.96, length(dc));
    float ph = ACC_walkSpeed * 3.0 + id * 6.0;
    float dh = handSdf(dc * 1.08), dw = walkerSdf(dc * 1.08 + vec2(0.0, 0.03), ph);
    float litH = smoothstep(0.035, -0.035, dh), litW = smoothstep(0.035, -0.035, dw);
    float ord = hash21(gi + id * 31.0);                                   // each dot changes at its own moment
    float sH = 1.0 - smoothstep(ord * 0.6, ord * 0.6 + 0.3, st);
    float sW = smoothstep(0.1 + ord * 0.6, 0.4 + ord * 0.6, st);
    float breath = 0.85 + 0.15 * sin(ACC_cycleSpeed * 5.0 + id * 4.0);
    float spark = 1.0 + 1.5 * audioReact * audioHigh * smoothstep(0.75, 0.95, hash21(gi + 3.0 + id));
    vec3 led = (handColor.rgb * litH * sH * breath + walkColor.rgb * litW * sW) * spark * swell;
    float haloH = smoothstep(0.16, -0.05, handSdf(ff * 1.08)) * (1.0 - smoothstep(0.0, 0.5, st));
    float haloW = smoothstep(0.16, -0.05, walkerSdf(ff * 1.08 + vec2(0.0, 0.03), ph)) * smoothstep(0.5, 1.0, st);
    vec3 halo = (handColor.rgb * haloH + walkColor.rgb * haloW) * ledGlow * swell;
    vec3 lensN = normalize(vec3(q1.x * 0.6, 1.0, q1.y * 0.6));
    vec3 faceCol = vec3(0.012) * dotM + led * dotM * 3.2 + halo * 0.22
                 + envMap(reflect(rd, lensN), glowC) * 0.035 * (0.5 + pow(clamp(1.0 - dot(lensN, -rd), 0.0, 1.0), 3.0) * 4.0);
    vec3 avgLed = (handColor.rgb * (1.0 - st) + walkColor.rgb * st) * swell;

    // inside wall of the barrel: chrome catching its own LEDs
    vec3 wn = normalize(vec3(-q1.x, 0.25, -q1.y));
    vec3 wallCol = envMap(reflect(rd, wn), glowC) * 0.35 * chromeAmt + avgLed * 0.16 * ledGlow;
    wallCol *= 0.35 + 0.65 * sat((r1 - R_IN) / (lensDepth * 0.6));
    vec3 inner = mix(faceCol, wallCol, smoothstep(R_IN - e, R_IN + e, r1));

    // bezel: a rounded chrome lip
    float bt = sat((r0 - R_IN) / (R_OUT - R_IN));
    vec2 rdir = q0 / max(r0, 1e-3);
    vec3 bn = normalize(vec3(rdir.x * (bt - 0.45) * 2.2, 1.0, rdir.y * (bt - 0.45) * 2.2));
    float bfre = 0.6 + 0.4 * pow(clamp(1.0 - dot(bn, -rd), 0.0, 1.0), 5.0);
    vec3 bezelCol = mix(vec3(0.02), envMap(reflect(rd, bn), glowC) * bfre, chromeAmt) + avgLed * 0.10 * ledGlow * (1.0 - bt);
    vec3 head = mix(inner, bezelCol, smoothstep(R_IN - e, R_IN + e, r0));

    // ---------- between the heads: barrels going down to a glowing floor
    float floorDepth = 0.34;
    vec2 pf = p0 + slope * floorDepth;
    vec2 c2 = cellOf(pf);
    vec2 qf = pf - c2;
    float rf = length(qf);
    // also the head we just left: its barrel hides the floor behind it
    float rb = length(pf - c);
    vec2 qb = (rb < rf) ? (pf - c) : qf;
    float rmin = min(rb, rf);
    vec3 cn = normalize(vec3(qb.x, 0.0, qb.y) + vec3(0.0, 0.08, 0.0));
    float down = sat(length(pf - p0) > 0.0 ? 1.0 - (R_OUT - rmin) / (floorDepth * length(slope) + 1e-3) : 0.0);
    vec3 barrel = mix(vec3(0.02), envMap(reflect(rd, cn), glowC) * 0.85, chromeAmt);
    barrel = barrel * (0.25 + 0.75 * (1.0 - down)) + glowC * 0.35 * down * down;                                  // warmer toward the floor
    // band path (shared by the floor glow and the band itself)
    float j = floor(p0.y / RS + 0.5);
    float par = mod(j, 2.0);
    float phx = TAU * (p0.x - 0.5 * (1.0 - par) - 0.5);
    float A = 0.13 * weave;
    float sl = A * TAU * sin(phx);
    float d = (p0.y - (j * RS + A * cos(phx))) / sqrt(1.0 + sl * sl);
    float jf = floor(pf.y / RS + 0.5);
    float parf = mod(jf, 2.0);
    float phf = TAU * (pf.x - 0.5 * (1.0 - parf) - 0.5);
    float df = pf.y - (jf * RS + A * cos(phf));
    vec3 floorCol = glowC * (0.03 + 0.9 * exp(-abs(df) * 9.0)) * (0.2 + 0.8 * smoothstep(R_OUT, R_OUT + 0.14, rmin));
    floorCol *= 0.8 + 0.4 * vnoise(pf * 30.0);
    vec3 gap = mix(barrel, floorCol, smoothstep(R_OUT - e, R_OUT + e, rmin));
    vec3 col = mix(head, gap, smoothstep(R_OUT - e, R_OUT + e, r0));

    // ---------- black bands riding over everything
    float bw = 0.075;
    float bm = (1.0 - smoothstep(bw - e, bw + e, abs(d))) * bands;
    float bx = clamp(d / bw, -1.0, 1.0);
    vec3 bnn = normalize(vec3(-sl * 0.0, 1.0, bx * 0.9));
    float tex = 0.7 + 0.6 * vnoise(p0 * 160.0) * (1.0 - smoothstep(1.5, 4.0, t));
    vec3 bandCol = vec3(0.010) * tex + envMap(reflect(rd, bnn), glowC * 0.4) * 0.03 * tex
                 + glowC * 0.10 * smoothstep(0.55, 1.0, abs(bx));          // edges lit from underneath
    // soft contact shadow of the band on what is below it
    col *= 1.0 - 0.55 * bands * (1.0 - smoothstep(bw, bw + 0.07, abs(d - 0.03)));
    col = mix(col, bandCol, bm);

    col *= exp(-max(t - 1.6, 0.0) * 0.13);
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        col *= 1.0 - 0.7 * dot(uv - 0.5, uv - 0.5);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
