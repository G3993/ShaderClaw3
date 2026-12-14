/*{
  "DESCRIPTION": "A terracotta frieze of snarling grotesques on scrolled corbels, seen close along the wall under a low raking sun that slowly swings while the camera glides down the row and blue hour gathers in the sky beyond. Jaws ease open and shut out of step; bass opens them wider and lifts the light. A touch holds a warm lamp against the clay and the nearest beast answers.",
  "CREDIT": "shader-line: domain-repeated SDF ray march (smooth-union beast heads with per-head variation, scroll corbels, egg band, dentil cornice), fired-clay material with soot and mineral bloom, raking key with soft shadows, AO, cool sky fill. After the terracotta ornament of old New York fronts.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "glideSpeed",  "LABEL": "Glide Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "sunSpeed",    "LABEL": "Sun Swing Speed",  "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "jawSpeed",    "LABEL": "Jaw Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "spacing",     "LABEL": "Head Spacing",     "TYPE": "float", "MIN": 1.5, "MAX": 3.2, "DEFAULT": 1.9,  "GROUP": "Scene" },
    { "NAME": "snarl",       "LABEL": "Snarl",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Ornament" },
    { "NAME": "headSize",    "LABEL": "Head Size",        "TYPE": "float", "MIN": 0.5, "MAX": 1.3, "DEFAULT": 1.0,  "GROUP": "Ornament" },
    { "NAME": "variety",     "LABEL": "Variety",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Ornament" },
    { "NAME": "erosion",     "LABEL": "Erosion",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Ornament" },
    { "NAME": "soot",        "LABEL": "Soot",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Ornament" },
    { "NAME": "clayCol",     "LABEL": "Clay Colour",      "TYPE": "color", "DEFAULT": [0.50, 0.19, 0.08, 1.0],      "GROUP": "Ornament" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "hour",        "LABEL": "Golden to Blue Hour", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3, "GROUP": "Light" },
    { "NAME": "rake",        "LABEL": "Raking Angle",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Sun Colour",       "TYPE": "color", "DEFAULT": [1.0, 0.70, 0.40, 1.0],       "GROUP": "Light" },
    { "NAME": "skyCol",      "LABEL": "Sky Colour",       "TYPE": "color", "DEFAULT": [0.05, 0.09, 0.24, 1.0],      "GROUP": "Light" },
    { "NAME": "horizonCol",  "LABEL": "Horizon Haze Colour", "TYPE": "color", "DEFAULT": [0.60, 0.20, 0.06, 1.0],   "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camYaw",      "LABEL": "Camera Angle",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.62, "GROUP": "Camera" },
    { "NAME": "camDist",     "LABEL": "Camera Distance",  "TYPE": "float", "MIN": 1.6, "MAX": 5.0, "DEFAULT": 2.4,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",     "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" },
    { "NAME": "quality",     "LABEL": "Quality",          "TYPE": "float", "MIN": 0.4, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_glideSpeed (TIME * glideSpeed)
#define ACC_sunSpeed (TIME * sunSpeed)
#define ACC_jawSpeed (TIME * jawSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float n) { return fract(sin(n * 127.1) * 43758.5453); }
float hash31(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float vnoise(vec3 p) {
    vec3 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash31(i), hash31(i + vec3(1.0, 0.0, 0.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 0.0)), hash31(i + vec3(1.0, 1.0, 0.0)), f.x), f.y),
               mix(mix(hash31(i + vec3(0.0, 0.0, 1.0)), hash31(i + vec3(1.0, 0.0, 1.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 1.0)), hash31(i + vec3(1.0, 1.0, 1.0)), f.x), f.y), f.z);
}
float fbm3(vec3 p) { return vnoise(p) * 0.55 + vnoise(p * 2.07 + 5.1) * 0.29 + vnoise(p * 4.3 + 11.7) * 0.16; }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float smin(float a, float b, float k) { float h = clamp(0.5 + 0.5 * (b - a) / k, 0.0, 1.0); return mix(b, a, h) - k * h * (1.0 - h); }
float smax(float a, float b, float k) { return -smin(-a, -b, k); }
float sdBox(vec3 p, vec3 b, float r) { vec3 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r; }
float sdEll(vec3 p, vec3 r) { float k0 = length(p / r); return (k0 - 1.0) * min(r.x, min(r.y, r.z)); }

// how wide each head's jaw is open: eased, each on its own clock, bass and a near touch open it further
float jawOf(float id) {
    float ph = ACC_jawSpeed * (0.35 + 0.25 * hash11(id + 4.0)) + 6.283 * hash11(id);
    float s = 0.5 + 0.5 * sin(ph + 0.6 * sin(ph * 0.37));
    s = s * s * (3.0 - 2.0 * s);
    return mix(0.25, 1.0, s) * mix(0.35, 1.0, snarl) + 0.35 * audioReact * audioBass;
}

float gTouchJaw;   // set once per pixel in renderScene: extra jaw from a touch near this column of the picture

float head(vec3 h, float id) {
    float v1 = (hash11(id + 1.0) - 0.5) * variety, v2 = (hash11(id + 2.0) - 0.5) * variety, v3 = (hash11(id + 3.0) - 0.5) * variety;
    float open = (0.05 + 0.15 * (jawOf(id) + gTouchJaw));
    h.yz = mat2(0.985, -0.174, 0.174, 0.985) * h.yz;               // chin tucked, glaring down at the street
    vec3 a = vec3(abs(h.x), h.yz);
    float d = sdEll(h - vec3(0.0, 0.06, -0.12), vec3(0.42, 0.46, 0.50));
    // mane: ropes of clay swept back from the face
    float an = atan(h.y - 0.05, h.x);
    d -= 0.075 * pow(abs(sin(an * 6.0 + h.z * 7.0 + 2.0 * sin(h.z * 9.0 + id))), 0.6) * smoothstep(0.18, -0.15, h.z);
    d -= 0.012 * sin(an * 38.0 + h.z * 30.0) * smoothstep(0.18, -0.15, h.z);
    // snout and upper lip
    d = smin(d, sdEll(h - vec3(0.0, -0.05, 0.36 + 0.08 * v1), vec3(0.23, 0.17, 0.34 + 0.10 * v1)), 0.12);
    // brow: a heavy ridge that drops toward the nose
    vec3 b = a - vec3(0.16, 0.20 + 0.10 * (a.x - 0.16) * (1.0 + 2.0 * snarl) + 0.05 * v2, 0.33);
    d = smin(d, sdEll(b, vec3(0.19, 0.08, 0.13)), 0.06);
    // furrows over the muzzle and between the brows
    d += 0.013 * sin(h.z * 52.0 + a.x * 14.0) * smoothstep(0.14, 0.26, h.z) * smoothstep(0.66, 0.46, h.z) * smoothstep(-0.06, 0.06, h.y);
    d += 0.012 * sin(a.x * 60.0) * smoothstep(0.12, 0.0, a.x) * smoothstep(0.1, 0.25, h.y) * smoothstep(0.1, 0.3, h.z);
    // cheeks
    d = smin(d, sdEll(a - vec3(0.24, -0.06, 0.22), vec3(0.14, 0.13, 0.16)), 0.09);
    // eye sockets and eyes
    d = smax(d, -(length(a - vec3(0.17, 0.08, 0.41)) - 0.085), 0.03);
    d = min(d, length(a - vec3(0.17, 0.075, 0.345)) - 0.045);
    // nose
    d = smin(d, sdEll(h - vec3(0.0, 0.03, 0.70 + 0.14 * v1), vec3(0.10, 0.075, 0.08)), 0.06);
    // mouth cavity
    vec3 m = h - vec3(0.0, -0.17 - 0.5 * open, 0.50 + 0.08 * v1);
    d = smax(d, -sdEll(m, vec3(0.19, 0.02 + 0.5 * open, 0.30)), 0.035);
    // lower jaw, hinged back by the ears
    vec3 j = h - vec3(0.0, -0.20 - open, 0.30 + 0.06 * v1);
    j.yz = mat2(cos(open * 1.6), -sin(open * 1.6), sin(open * 1.6), cos(open * 1.6)) * j.yz;
    float jaw = sdEll(j, vec3(0.20, 0.075, 0.30));
    jaw = smax(jaw, -sdEll(j - vec3(0.0, 0.07, 0.03), vec3(0.14, 0.06, 0.24)), 0.03);
    d = smin(d, jaw, 0.06);
    // fangs
    d = min(d, sdEll(a - vec3(0.105, -0.155, 0.63 + 0.08 * v1), vec3(0.026, 0.07, 0.026)));
    d = min(d, sdEll(vec3(abs(j.x), j.yz) - vec3(0.09, 0.07, 0.24), vec3(0.022, 0.055, 0.022)));
    // ears, swept back
    vec3 e = a - vec3(0.34, 0.40, -0.02);
    e.xy = mat2(0.866, -0.5, 0.5, 0.866) * e.xy;
    d = smin(d, sdEll(e, vec3(0.085, 0.20 + 0.12 * v3, 0.05)), 0.07);
    return d;
}

float map(vec3 p) {
    float W = spacing;
    float id = floor(p.x / W + 0.5);
    vec3 q = vec3(p.x - W * id, p.y, p.z);

    // wall of terracotta blocks
    float cy = p.y / 0.42, cx = p.x / 0.9 + 0.5 * floor(cy);
    float joint = min(abs(fract(cy) - 0.5) * 0.42, abs(fract(cx) - 0.5) * 0.9);
    float d = p.z + 0.018 * smoothstep(0.03, 0.0, 0.5 * min(0.42, 0.9) - joint - 0.19);
    d = p.z + 0.02 * (1.0 - smoothstep(0.0, 0.03, min((0.5 - abs(fract(cy) - 0.5)) * 0.42, (0.5 - abs(fract(cx) - 0.5)) * 0.9)));

    // cornice above with dentils, ledge below
    float cor = sdBox(vec3(q.x, p.y - 2.05, p.z - 0.30), vec3(W, 0.18, 0.62), 0.03);
    cor = min(cor, sdBox(vec3(q.x, p.y - 1.80, p.z - 0.20), vec3(W, 0.07, 0.44), 0.03));
    float dx = p.x - 0.26 * floor(p.x / 0.26 + 0.5);
    cor = min(cor, sdBox(vec3(dx, p.y - 1.66, p.z - 0.22), vec3(0.075, 0.08, 0.30), 0.012));
    d = min(d, cor);
    float led = sdBox(vec3(q.x, p.y + 0.52, p.z - 0.25), vec3(W, 0.10, 0.60), 0.03);
    led = min(led, sdBox(vec3(q.x, p.y + 0.36, p.z - 0.15), vec3(W, 0.06, 0.36), 0.03));
    d = min(d, led);

    // egg band between the corbels
    float ex = p.x - 0.30 * floor(p.x / 0.30 + 0.5);
    float egg = sdEll(vec3(ex, p.y + 0.12, p.z - 0.06), vec3(0.115, 0.17, 0.11));
    d = smin(d, egg, 0.02);

    // scrolled corbel under each head
    vec3 c = q - vec3(0.0, 0.25, 0.0);
    float body = sdBox(c - vec3(0.0, 0.05, 0.22), vec3(0.24, 0.34, 0.24), 0.04);
    float up = max(length(c.yz - vec2(0.20, 0.46)) - 0.23, abs(c.x) - 0.27);
    vec2 sv = c.yz - vec2(0.20, 0.46);
    up += 0.02 * sin(atan(sv.y, sv.x) - 7.0 * log(max(length(sv), 0.02))) * smoothstep(0.26, 0.2, abs(c.x)) * smoothstep(0.19, 0.24, abs(c.x));
    float lo = max(length(c.yz - vec2(-0.26, 0.26)) - 0.15, abs(c.x) - 0.25);
    float corb = smin(body, smin(up, lo, 0.10), 0.06);
    corb += 0.012 * cos(c.x * 52.0) * smoothstep(0.3, 0.45, c.z + 0.2 * c.y);      // reeding down the face
    d = smin(d, corb * 0.9, 0.03);

    // the head
    float sc = headSize * (1.0 + 0.16 * (hash11(id + 7.0) - 0.5) * variety);
    vec3 h = (q - vec3(0.0, 1.02, 0.42)) / sc;
    float bound = length(h) - 0.95;
    float hd = bound > 0.25 ? bound * sc : head(h, id) * sc * 0.8;
    d = smin(d, hd, 0.05);
    return d * 0.85;
}
vec3 calcNormal(vec3 p, float e) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 k = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += k * map(p + k * e);
    }
    return normalize(n);
}
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.04;
    for (int i = ZERO; i < 22; i++) { float h = map(ro + rd * t); res = min(res, 7.0 * h / t); t += clamp(h, 0.03, 0.3); if (res < 0.01 || t > 5.0) break; }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, s = 1.0;
    for (int i = ZERO; i < 5; i++) { float h = 0.02 + 0.08 * float(i); o += (h - map(p + n * h)) * s; s *= 0.75; }
    return clamp(1.0 - 1.9 * o, 0.0, 1.0);
}

vec3 sky(vec3 rd) {
    float up = clamp(rd.y * 0.5 + 0.5, 0.0, 1.0);
    vec3 dusk = mix(horizonCol.rgb, skyCol.rgb, smoothstep(0.40, 0.66, up));
    vec3 blue = mix(skyCol.rgb * vec3(2.4, 1.4444, 1.1667), skyCol.rgb * vec3(0.2, 0.2222, 0.3333), smoothstep(0.42, 0.85, up));   // blue hour keeps the sky input's hue
    vec3 c = mix(dusk, blue, hour);
    float cl = fbm3(vec3(rd.x * 3.0 + ACC_sunSpeed * 0.01, rd.y * 9.0, rd.z * 3.0));
    c += mix(vec3(0.3, 0.12, 0.05), vec3(0.04, 0.05, 0.10), hour) * smoothstep(0.5, 0.8, cl) * smoothstep(0.45, 0.7, up);
    return c;
}

vec3 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    float tg = ACC_glideSpeed;
    float bass = audioReact * audioBass, lvl = audioReact * audioLevel;

    float yaw = mix(0.0, 1.2, camYaw) + 0.03 * sin(tg * 0.19);
    vec3 ro = vec3(tg * 0.28, 0.72 + 0.05 * sin(tg * 0.11), camDist);
    vec3 fw = normalize(vec3(sin(yaw), 0.10, -cos(yaw)));
    vec3 rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    vec3 rd = normalize(fw * 1.7 + rt * uv.x + up * uv.y);

    // touch: a lamp held against the clay where the finger is
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 mrd = normalize(fw * 1.7 + rt * mp.x + up * mp.y);
    vec3 lamp = ro + mrd * ((1.35 - ro.z) / min(mrd.z, -0.05));
    vec2 dmx = uv - mp;
    gTouchJaw = press * 0.8 * exp(-dmx.x * dmx.x * 3.0);

    float t = 0.0, d = 0.0; bool hit = false;
    int steps = int(120.0 * quality);
    if (rd.z < 0.0) t = max(0.0, (1.6 - ro.z) / rd.z);               // nothing stands further out than this
    for (int i = ZERO; i < steps; i++) { d = map(ro + rd * t); if (d < 0.0012 * t) { hit = true; break; } t += d; if (t > 34.0) break; }

    vec3 skyC = sky(rd);
    vec3 col = skyC;
    if (hit) {
        vec3 p = ro + rd * t;
        vec3 n = calcNormal(p, 0.0015 + 0.0006 * t);
        // sun low along the wall, swinging slowly so the shadows crawl across the faces
        float sw = ACC_sunSpeed * 0.12;
        float ra = mix(0.12, 0.75, rake) + 0.10 * sin(sw) ;
        vec3 l = normalize(vec3(-cos(ra) * cos(0.35 + 0.25 * sin(sw * 0.7)), sin(0.35 + 0.25 * sin(sw * 0.7)) + 0.15, sin(ra)));

        // erosion: pitting, hairline cracks, a coarser weathering, all as bump that fades with distance
        float lod = smoothstep(16.0, 4.0, t) * erosion;
        if (lod > 0.0) {
            float eb = 0.004 + 0.001 * t;
            vec3 g = vec3(0.0);
            for (int i = ZERO; i < 4; i++) {
                vec3 k = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
                vec3 s = p + k * eb;
                float b = fbm3(s * 9.0) + 0.5 * vnoise(s * 38.0) - 0.7 * smoothstep(0.05, 0.0, abs(vnoise(s * 3.5) - 0.5));
                g += k * b;
            }
            g -= n * dot(g, n);
            n = normalize(n - g * 1.1 * lod);
        }

        float ao = calcAO(p, n);
        float sh = softShadow(p + n * 0.012, l);
        // fired clay: uneven firing, soot settled in the hollows, pale bloom where rain dries on top faces
        float f1 = fbm3(p * 2.3), f2 = fbm3(p * 7.0 + 9.0);
        vec3 alb = clayCol.rgb * mix(0.5, 1.4, f1) * (0.8 + 0.4 * vnoise(p * 30.0));
        alb = mix(alb, alb * vec3(1.25, 0.80, 0.55), smoothstep(0.4, 0.8, f2) * 0.6);
        alb = mix(alb, vec3(0.62, 0.50, 0.40), 0.35 * smoothstep(0.3, 0.9, n.y) * smoothstep(0.35, 0.7, f2));
        alb = mix(alb, vec3(0.035, 0.028, 0.026), soot * clamp((1.0 - ao) * 1.0 + 0.5 * smoothstep(0.55, 0.85, fbm3(p * vec3(3.0, 0.8, 3.0) + 3.0)) * max(-n.y + 0.4, 0.0), 0.0, 0.92));

        float dif = max(dot(n, l), 0.0) * sh;
        vec3 key = tint.rgb * mix(3.4, 0.5, hour) * (1.0 + 0.15 * lvl);
        vec3 fill = mix(vec3(0.17, 0.15, 0.20), vec3(0.10, 0.17, 0.42), hour) * mix(0.9, 1.5, hour);
        vec3 lit = alb * (dif * key
                        + ao * (0.45 + 0.55 * n.y) * fill
                        + ao * max(dot(n, normalize(vec3(-l.x, -0.3, l.z))), 0.0) * key * vec3(0.9, 0.5, 0.3) * 0.22);   // clay bouncing onto clay
        vec3 hv = normalize(l - rd);
        float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        lit += pow(max(dot(n, hv), 0.0), 18.0) * dif * key * 0.05 * (0.5 + f2);
        lit += fre * ao * fill * 0.25;
        // the lamp
        vec3 lv = lamp - p; float ld = dot(lv, lv);
        lit += alb * press * vec3(1.0, 0.62, 0.30) * 5.0 * max(dot(n, normalize(lv)), 0.0) / (1.0 + ld * 3.0) * ao;
        float fog = 1.0 - exp(-t * t * 0.0028);
        col = mix(lit, skyC * 0.9, fog);
    }
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        vec2 c = uv - 0.5;
        col *= 1.0 - 0.5 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
