/*{
  "DESCRIPTION": "Bucket Seats: endless rows of moulded orange and yellow subway seats, flowing along a white tiled wall as slow twisting waves on curved steel. Glossy fibreglass picks up the tube lights sliding by overhead as the camera glides down the car. Bass deepens the waves, a touch presses the seats under the finger back toward the wall.",
  "CREDIT": "shader-line, Shades of New York swipe build (cards 019A and 019B). SDF ray march: seats as a twisted, dished rounded slab swept along a sine, per-row domain repetition, clearcoat reflection of a procedural fluorescent ceiling, tiled wall, soft shadow and AO.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "glideSpeed",  "LABEL": "Glide Speed",      "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "waveSpeed",   "LABEL": "Wave Travel",      "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.20, "GROUP": "Scene" },
    { "NAME": "waveHeight",  "LABEL": "Wave Height",      "TYPE": "float", "MIN": 0.0, "MAX": 0.4, "DEFAULT": 0.24, "GROUP": "Scene" },
    { "NAME": "waveLength",  "LABEL": "Wave Length",      "TYPE": "float", "MIN": 2.0, "MAX": 8.0, "DEFAULT": 4.2,  "GROUP": "Scene" },
    { "NAME": "twist",       "LABEL": "Ribbon Twist",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Scene" },
    { "NAME": "dish",        "LABEL": "Bucket Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 0.2, "DEFAULT": 0.11, "GROUP": "Seats" },
    { "NAME": "seatA",       "LABEL": "Seat Orange",      "TYPE": "color", "DEFAULT": [0.86, 0.15, 0.02, 1.0],     "GROUP": "Seats" },
    { "NAME": "seatB",       "LABEL": "Seat Yellow",      "TYPE": "color", "DEFAULT": [0.88, 0.38, 0.015, 1.0],      "GROUP": "Seats" },
    { "NAME": "colorMix",    "LABEL": "Yellow Share",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Seats" },
    { "NAME": "steelAmount", "LABEL": "Steel Rails",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Seats" },
    { "NAME": "wallGreen",   "LABEL": "Tile Band Colour", "TYPE": "color", "DEFAULT": [0.02, 0.30, 0.07, 1.0],      "GROUP": "Seats" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Tube Light Colour","TYPE": "color", "DEFAULT": [1.0, 0.96, 0.88, 1.0],       "GROUP": "Light" },
    { "NAME": "gloss",       "LABEL": "Gloss",            "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "lightSpeed",  "LABEL": "Passing Lights",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camYaw",      "LABEL": "Camera Turn",      "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.5, "GROUP": "Camera" },
    { "NAME": "camRoll",     "LABEL": "Camera Roll",      "TYPE": "float", "MIN": -0.6, "MAX": 0.6, "DEFAULT": -0.16, "GROUP": "Camera" },
    { "NAME": "camZoom",     "LABEL": "Zoom",             "TYPE": "float", "MIN": 1.0, "MAX": 4.0, "DEFAULT": 2.2,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "quality",     "LABEL": "Quality",          "TYPE": "float", "MIN": 0.4, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" },
    { "NAME": "renderScale", "LABEL": "Render Scale",     "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_glideSpeed (TIME * glideSpeed)
#define ACC_waveSpeed (TIME * waveSpeed)
#define ACC_lightSpeed (TIME * lightSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float ROWP = 1.42;     // spacing between bench rows
const float SEATW = 0.64;    // one seat
const float SEATZ = 0.62;    // how far the benches stand off the wall

float gA, gK, gTravel, gLightT;
float gGuard;                // 1 while the camera ray marches (rows are stepped into carefully), 0 for shading rays
vec3 gTouch;                 // xy = point on the bench plane under the finger, z = strength

float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sdBox2(vec2 p, vec2 b) { vec2 d = abs(p) - b; return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0); }

// x = distance, y = material: 0 wall, 1 seat, 2 steel
vec2 mapM(vec3 p) {
    vec2 res = vec2(p.z, 0.0);
    float row = floor(p.y / ROWP + 0.5);
    float ry = p.y - row * ROWP;
    float ph = gK * p.x + row * 2.1 + gTravel * (1.0 + 0.15 * sin(row * 1.3));
    float sn = sin(ph), cn = cos(ph);
    vec2 dt = p.xy - gTouch.xy;
    float tp = gTouch.z * exp(-dot(dt, dt) * 1.1);
    float slope = gA * gK * cn;
    float inv = inversesqrt(1.0 + slope * slope);

    // seats: one moulded slab per cell, leaning with the wave, dished in the middle, lip curled forward
    float ly = (ry - gA * sn) * inv;
    float lz = p.z - SEATZ + 0.15 * tp;
    float tw = twist * 0.9 * cn * (1.0 - 0.7 * tp);
    float ct = cos(tw), stw = sin(tw);
    vec2 yz = vec2(ct * ly - stw * lz, stw * ly + ct * lz);
    float cell = floor(p.x / SEATW);
    float xi = p.x - (cell + 0.5) * SEATW;
    float nx = clamp(xi / (0.5 * SEATW), -1.0, 1.0), ny = clamp(yz.x / 0.36, -1.0, 1.0);
    float scoop = dish * (1.0 - nx * nx) * (1.0 - ny * ny);
    float lip = 0.10 * max(-ny, 0.0) * max(-ny, 0.0);
    vec3 q = vec3(xi, yz.x, yz.y + scoop - lip);
    vec3 dq = abs(q) - vec3(0.5 * SEATW - 0.060, 0.305, 0.0);
    float dS = (length(max(dq, 0.0)) + min(max(dq.x, max(dq.y, dq.z)), 0.0) - 0.05) * 0.62;
    if (dS < res.x) res = vec2(dS, 1.0);

    // steel: a flat band riding the opposite wave between the seats and the wall
    float lyb = (ry + gA * 1.5 * sn) * inversesqrt(1.0 + 2.25 * slope * slope);
    float dB = sdBox2(vec2(lyb, p.z - 0.30 - (1.0 - steelAmount) * -0.5), vec2(0.020, 0.10)) - 0.006;
    dB = max(dB, -(p.z + 0.02)) + (1.0 - steelAmount) * 0.4;
    if (dB < res.x) res = vec2(dB, 2.0);

    res.x = min(res.x, 0.5 * ROWP - abs(ry) + 0.06 + (1.0 - gGuard) * 10.0);
    return res;
}
float map(vec3 p) { return mapM(p).x; }

vec3 calcNormal(vec3 p, float e) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 k = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += k * map(p + k * e);
    }
    return normalize(n);
}
float softShadow(vec3 ro, vec3 rd, float t0) {
    float res = 1.0, t = t0, ph = 1e9;
    for (int i = ZERO; i < 22; i++) {
        float h = map(ro + rd * t);
        float y = h * h / (2.0 * ph), dd = sqrt(max(h * h - y * y, 0.0));   // penumbra from the closest miss between two steps: no bands
        res = min(res, 5.0 * dd / max(t - y, 1e-3));
        ph = h; t += clamp(h, 0.03, 0.20);
        if (res < 0.01 || t > 3.0) break;
    }
    res = clamp(res, 0.0, 1.0);
    return res * res * (3.0 - 2.0 * res);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, sca = 1.0;
    for (int i = ZERO; i < 4; i++) { float h = 0.025 + 0.08 * float(i); o += (h - map(p + n * h)) * sca; sca *= 0.75; }
    return clamp(1.0 - 2.6 * o, 0.0, 1.0);
}
// the car's ceiling, seen only in reflections: rows of fluorescent tubes sliding past
vec3 ceilingLight(vec3 r) {
    float v = r.y + 0.25 * r.z;
    float tubes = exp(-pow((v - 0.58) / 0.13, 2.0)) + 0.45 * exp(-pow((v - 0.12) / 0.09, 2.0));
    float seg = smoothstep(0.04, 0.30, abs(fract(r.x * 0.55 + gLightT) - 0.5));
    vec3 base = mix(vec3(0.015, 0.016, 0.02), vec3(0.22, 0.24, 0.27), smoothstep(-0.4, 1.0, r.y));
    return base + tint.rgb * tubes * seg * 3.2;
}

vec3 renderScene(vec2 fragCoord, vec2 res) {
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    float bass = audioReact * audioBass;
    gA = waveHeight * (1.0 + 0.15 * bass);
    gK = 2.0 * PI / waveLength;
    gTravel = ACC_waveSpeed;
    gLightT = ACC_lightSpeed + 0.5 * ACC_glideSpeed;

    float cr = cos(camRoll), sr = sin(camRoll);
    vec3 fw = normalize(vec3(sin(camYaw), -0.04, -cos(camYaw)));
    vec3 rt0 = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up0 = cross(rt0, fw);
    vec3 rt = cr * rt0 + sr * up0, up = -sr * rt0 + cr * up0;
    vec3 tgt = vec3(ACC_glideSpeed, 0.18 * sin(ACC_glideSpeed * 0.17), SEATZ);
    vec3 ro = tgt - fw * 3.1;
    vec3 rd = normalize(fw * camZoom + rt * uv.x + up * uv.y);

    float present = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 md = normalize(fw * camZoom + rt * mu.x + up * mu.y);
    float tm = (SEATZ - ro.z) / min(md.z, -0.05);
    gTouch = vec3((ro + md * tm).xy, present);

    gGuard = 1.0;
    int steps = int(40.0 + 70.0 * quality);
    float t = max((1.25 - ro.z) / min(rd.z, -0.05), 0.0), d = 0.0; bool hit = false;   // nothing stands further out than z = 1.25
    for (int i = ZERO; i < steps; i++) {
        d = map(ro + rd * t);
        if (d < 0.0006 * t) { hit = true; break; }
        t += d; if (t > 18.0) break;
    }
    if (hit) { for (int i = ZERO; i < 3; i++) t += map(ro + rd * t); }   // settle onto the surface so shading does not terrace
    gGuard = 0.0;
    vec3 col = vec3(0.004, 0.004, 0.005);
    if (hit) {
        vec3 p = ro + rd * t;
        float id = mapM(p).y;
        vec3 n = calcNormal(p, 0.003);
        float fade = exp(-t * 0.09);
        float row = floor(p.y / ROWP + 0.5), ry = p.y - row * ROWP;

        vec3 alb; float rough = 0.5, metal = 0.0, coat = 0.0;
        if (id < 0.5) {            // wall: white subway tile, running bond, a green course between rows
            vec2 c = vec2(p.x / 0.30, p.y / 0.15);
            c.x += 0.5 * floor(c.y);
            vec2 f = abs(fract(c) - 0.5);
            float e = min((0.5 - f.x) * 2.0, 0.5 - f.y);
            float face = mix(1.0, smoothstep(0.02, 0.07 + 0.01 * t, e), fade);
            float band = smoothstep(0.155, 0.145, 0.5 * ROWP - abs(ry));
            alb = mix(vec3(0.80, 0.80, 0.77), wallGreen.rgb, band) * (0.95 + 0.10 * (hash21(floor(c)) - 0.5) * fade);
            alb *= 0.4 + 0.6 * face;
            rough = mix(0.6, 0.15, face); coat = 0.6 * face;
        } else if (id < 1.5) {     // seat: gel-coated fibreglass, slightly uneven colour, worn where people sit
            float cell = floor(p.x / SEATW);
            float pick = hash21(vec2(floor((cell + row * 3.0) * 0.5 + 0.25 * hash21(vec2(row, 5.0))), row));
            float which = smoothstep(-0.04, 0.04, colorMix - pick);
            alb = mix(seatA.rgb, seatB.rgb, which);
            float fleck = vnoise(p.xy * 90.0) * 0.5 + vnoise(p.xy * 23.0) * 0.5;
            alb *= 0.90 + 0.18 * fleck * fade;
            rough = 0.20 + 0.15 * vnoise(p.xy * 6.0 + cell) * fade; coat = 1.0;
        } else {                   // steel band
            float br = vnoise(vec2(p.x * 4.0, p.y * 150.0 + p.z * 150.0));
            alb = vec3(0.60, 0.62, 0.65) * (0.8 + 0.3 * br * fade);
            metal = 1.0; rough = 0.35;
        }

        vec3 L = normalize(vec3(-0.45, 0.62, 0.64));
        float sh = softShadow(p + n * 0.03, L, mix(0.08, 0.30, step(0.5, id) * step(id, 1.5)));
        float ao = calcAO(p, n);
        float ndl = dot(n, L);
        float dif = max(ndl, 0.0) * sh;
        vec3 hv = normalize(L - rd);
        float nh = max(dot(n, hv), 0.0);
        float a2 = rough * rough; a2 *= a2;
        float ggx = min(a2 / (PI * pow(nh * nh * (a2 - 1.0) + 1.0, 2.0) + 1e-4), 10.0);
        float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        vec3 refl = ceilingLight(reflect(rd, n)) * (1.0 + 0.5 * bass);
        vec3 key = tint.rgb * 1.25;
        vec3 fill = vec3(0.11, 0.125, 0.15);

        vec3 body = alb * (key * dif + fill * ao * (0.6 + 0.4 * n.y));
        body += alb * alb * key * 0.10 * ao * (1.0 - dif) * step(0.5, id);          // light soaking through the gel coat keeps shadows warm
        vec3 gl = (refl * (0.05 + 0.75 * fre) * ao + key * dif * ggx * 0.10) * gloss * coat;
        vec3 met = alb * (refl * 1.3 * ao + key * dif * ggx * 0.3 + fill * ao);
        col = mix(body + gl, met, metal);
        col = mix(vec3(0.004, 0.004, 0.005), col, exp(-max(t - 5.5, 0.0) * 0.22));
    }
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy, RENDERSIZE), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        vec2 q = uv - 0.5;
        col *= 1.0 - 0.8 * dot(q, q);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
