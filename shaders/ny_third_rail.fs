/*{
  "DESCRIPTION": "Third Rail: a field of steel rails that rise and fall in slow travelling waves over concrete ties and dark gravel, each hump carried on a white and signal-green tiled arch. The camera glides along the track bed while a green charge runs down the rails. Bass lifts the waves, a touch raises the rails under the finger and draws the charge there.",
  "CREDIT": "shader-line, Shades of New York swipe build (card 017B). SDF ray march with per-row domain repetition, swept rail profile on a sine, procedural tile, concrete and gravel, soft shadow and AO.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "glideSpeed",  "LABEL": "Glide Speed",      "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.18, "GROUP": "Scene" },
    { "NAME": "waveSpeed",   "LABEL": "Wave Travel",      "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.22, "GROUP": "Scene" },
    { "NAME": "waveHeight",  "LABEL": "Wave Height",      "TYPE": "float", "MIN": 0.0, "MAX": 1.3, "DEFAULT": 0.8, "GROUP": "Scene" },
    { "NAME": "waveLength",  "LABEL": "Wave Length",      "TYPE": "float", "MIN": 1.8, "MAX": 6.0, "DEFAULT": 2.7,  "GROUP": "Scene" },
    { "NAME": "archAmount",  "LABEL": "Tiled Arches",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Track" },
    { "NAME": "tileGreen",   "LABEL": "Signal Green",     "TYPE": "color", "DEFAULT": [0.02, 0.30, 0.07, 1.0],      "GROUP": "Track" },
    { "NAME": "tileWhite",   "LABEL": "Tile White",       "TYPE": "color", "DEFAULT": [0.86, 0.86, 0.83, 1.0],      "GROUP": "Track" },
    { "NAME": "liveRail",    "LABEL": "Live Rail Charge", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.7,  "GROUP": "Track" },
    { "NAME": "chargeSpeed", "LABEL": "Charge Speed",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.35, "GROUP": "Track" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.88, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camYaw",      "LABEL": "Camera Turn",      "TYPE": "float", "MIN": 0.0, "MAX": 1.57, "DEFAULT": 0.62, "GROUP": "Camera" },
    { "NAME": "camPitch",    "LABEL": "Camera Tilt",      "TYPE": "float", "MIN": 0.3, "MAX": 1.5, "DEFAULT": 0.72, "GROUP": "Camera" },
    { "NAME": "camZoom",     "LABEL": "Zoom",             "TYPE": "float", "MIN": 1.0, "MAX": 4.0, "DEFAULT": 3.0,  "GROUP": "Camera" },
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
#define ACC_chargeSpeed (TIME * chargeSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float ROWP = 1.05;     // spacing between rails
const float TIEP = 0.56;     // spacing between ties
const float H0 = 0.172;      // rail centre height where it sits on a tie
const float TILE = 0.085;

float gA, gK, gTravel;
float gGuard;                // 1 while the camera ray marches, 0 for shading rays
vec3 gTouch;                 // xy = world xz under the finger, z = strength

float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
vec2 hash22(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.xx + p3.yz) * p3.zy); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sdBox2(vec2 p, vec2 b) { vec2 d = abs(p) - b; return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0); }
float sdBox3(vec3 p, vec3 b) { vec3 d = abs(p) - b; return length(max(d, 0.0)) + min(max(d.x, max(d.y, d.z)), 0.0); }

// height of a rail's centre line and its slope; each row runs on its own slightly different clock
float railH(float x, float row, out float dfdx) {
    float ph = gK * x + row * PI + gTravel * (1.0 + 0.22 * sin(row * 2.3)) + 0.7 * sin(row * 1.7);
    vec2 dt = vec2(x, row * ROWP) - gTouch.xy;
    float amp = gA * (1.0 + 0.8 * gTouch.z * exp(-dot(dt, dt) * 0.45));
    dfdx = 0.5 * amp * gK * sin(ph);
    return H0 + amp * (0.5 - 0.5 * cos(ph));
}

// x = distance, y = material: 0 gravel, 1 tie, 2 rail, 3 arch, 4 clip plate
vec2 mapM(vec3 p) {
    vec2 res = vec2(p.y - 0.035, 0.0);
    float xt = mod(p.x, TIEP) - 0.5 * TIEP;
    float dT = sdBox2(vec2(xt, p.y - 0.03), vec2(0.125, 0.045)) - 0.008;
    if (dT < res.x) res = vec2(dT, 1.0);

    float row = floor(p.z / ROWP + 0.5);
    float dz = p.z - row * ROWP;
    float dfdx; float h = railH(p.x, row, dfdx);
    float inv = inversesqrt(1.0 + dfdx * dfdx);
    float dy = (p.y - h) * inv;
    float dR = sdBox2(vec2(dz, dy - 0.046), vec2(0.046, 0.026)) - 0.010;
    dR = min(dR, sdBox2(vec2(dz, dy), vec2(0.014, 0.07)));
    dR = min(dR, sdBox2(vec2(dz, dy + 0.064), vec2(0.072, 0.008)) - 0.004);
    if (dR < res.x) res = vec2(dR, 2.0);

    float lift = smoothstep(0.0, 0.35, h - H0);
    float top = h - 0.082 - 0.14 * (1.0 - lift) - (1.0 - archAmount) * 1.6;
    float s = top - p.y;
    float thick = TILE * 4.0;
    float dA = max(max(-s * inv, (s - thick) * inv), abs(dz) - 0.175);
    if (dA < res.x) res = vec2(dA, 3.0);

    float xc = (floor(p.x / TIEP) + 0.5) * TIEP;
    float d2; float hc = railH(xc, row, d2);
    float py = 0.088 - 0.09 * smoothstep(0.02, 0.22, hc - H0);
    float dP = sdBox3(vec3(p.x - xc, p.y - py, dz), vec3(0.085, 0.010, 0.135)) - 0.003;
    dP = min(dP, length(vec3(p.x - xc, p.y - py - 0.014, abs(dz) - 0.105)) - 0.022);
    if (dP < res.x) res = vec2(dP, 4.0);

    // the neighbouring row's pieces start at least this far past the row boundary
    res.x = min(res.x, 0.5 * ROWP - abs(dz) + 0.30 + (1.0 - gGuard) * 10.0);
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
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.04;
    for (int i = ZERO; i < 18; i++) { float h = map(ro + rd * t); res = min(res, 9.0 * h / t); t += clamp(h, 0.03, 0.25); if (res < 0.01 || t > 3.5) break; }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, sca = 1.0;
    for (int i = ZERO; i < 4; i++) { float h = 0.02 + 0.07 * float(i); o += (h - map(p + n * h)) * sca; sca *= 0.75; }
    return clamp(1.0 - 3.2 * o, 0.0, 1.0);
}
vec3 studio(vec3 r) {
    float up = smoothstep(-0.15, 0.9, r.y);
    float strip = smoothstep(0.55, 0.9, r.y) * (0.6 + 0.4 * smoothstep(0.2, 0.0, abs(fract(r.x * 1.5 + r.z * 0.7) - 0.5)));
    return vec3(0.03, 0.033, 0.04) + vec3(0.75, 0.80, 0.86) * up + vec3(1.0, 0.97, 0.92) * strip * 1.4;
}
// soft groove mask for a tile grid: 1 on the tile face, 0 in the joint
float tileFace(vec2 c, float aa) {
    vec2 f = abs(fract(c) - 0.5);
    float e = 0.5 - max(f.x, f.y);
    return smoothstep(0.03, 0.03 + 0.05 + aa, e);
}
// the charge: a few soft packets running along each rail
float charge(float x, float row) {
    float u = x * 0.16 - ACC_chargeSpeed * (0.8 + 0.3 * sin(row * 3.1)) + row * 0.37;
    float f = fract(u) - 0.5;
    return exp(-f * f * 420.0);
}

vec3 renderScene(vec2 fragCoord, vec2 res) {
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    float bass = audioReact * audioBass;
    gA = waveHeight * (1.0 + 0.12 * bass);
    gK = 2.0 * PI / waveLength;
    gTravel = ACC_waveSpeed;

    // camera: a long lens looking down across the rails, gliding along the track
    vec3 fw = vec3(cos(camPitch) * cos(camYaw), -sin(camPitch), -cos(camPitch) * sin(camYaw));
    vec3 tgt = vec3(ACC_glideSpeed, 0.35, 0.25 * sin(ACC_glideSpeed * 0.21));
    vec3 ro = tgt - fw * 6.0;
    vec3 rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    vec3 rd = normalize(fw * camZoom + rt * uv.x + up * uv.y);

    // where the finger lands on the track
    float present = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 md = normalize(fw * camZoom + rt * mu.x + up * mu.y);
    float tm = (0.45 - ro.y) / min(md.y, -0.05);
    gTouch = vec3((ro + md * tm).xz, present);

    gGuard = 1.0;
    int steps = int(40.0 + 70.0 * quality);
    float t = max((1.6 - ro.y) / min(rd.y, -0.05), 0.0), d = 0.0; bool hit = false;   // nothing lives above y = 1.6
    for (int i = ZERO; i < steps; i++) {
        d = map(ro + rd * t);
        if (d < 0.0012 * t) { hit = true; break; }
        t += d * 0.9; if (t > 16.0) break;
    }
    gGuard = 0.0;
    vec3 col = vec3(0.004, 0.005, 0.006);
    if (hit) {
        vec3 p = ro + rd * t;
        float id = mapM(p).y;
        vec3 n = calcNormal(p, 0.0025);
        float row = floor(p.z / ROWP + 0.5), dz = p.z - row * ROWP;
        float dfdx; float h = railH(p.x, row, dfdx);
        float fade = exp(-t * 0.10);                       // fine detail rests with distance
        float aa = 0.012 * t;

        vec3 alb = vec3(0.5); float rough = 0.7, metal = 0.0, gl = 0.0;
        if (id < 0.5) {            // gravel: dark broken stone
            vec2 g = p.xz * 13.0, ip = floor(g), fp = fract(g);
            float md1 = 8.0, md2 = 8.0; vec2 mo = vec2(0.0); float hsh = 0.0;
            for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
                vec2 c = vec2(float(i), float(j)); vec2 o = hash22(ip + c); vec2 r = c + o - fp; float dd = dot(r, r);
                if (dd < md1) { md2 = md1; md1 = dd; mo = r; hsh = o.x; } else if (dd < md2) md2 = dd;
            }
            float edge = sqrt(md2) - sqrt(md1);
            alb = mix(vec3(0.02), vec3(0.11, 0.115, 0.13), hsh) * (0.35 + 0.65 * smoothstep(0.0, 0.25, edge));
            n = normalize(n + vec3(-mo.x, 0.0, -mo.y) * 1.1 * fade);
            rough = 0.85;
        } else if (id < 1.5) {     // tie: cast concrete
            float sp = vnoise(p.xz * 60.0) * 0.5 + vnoise(p.xz * 14.0) * 0.5;
            alb = vec3(0.40, 0.385, 0.36) * (0.70 + 0.45 * sp * fade);
            rough = 0.9;
        } else if (id < 2.5) {     // rail: brushed steel, polished on top where wheels run
            float br = vnoise(vec2(p.x * 3.0, dz * 260.0 + p.y * 180.0));
            alb = vec3(0.58, 0.60, 0.63) * (0.8 + 0.3 * br * fade);
            metal = 1.0; rough = 0.32 + 0.2 * br;
        } else if (id < 3.5) {     // arch: glazed tile, white with a green course on the face
            float s = (h - 0.082) - p.y;
            float side = smoothstep(0.55, 0.8, abs(n.z));
            vec2 cTop = vec2(p.x / TILE, dz / TILE + 0.5);
            vec2 cSide = vec2(p.x / TILE + 0.5 * floor(s / TILE), s / TILE);
            float rowI = s / TILE;
            float green = side * smoothstep(0.9, 1.1, rowI) * smoothstep(3.1, 2.9, rowI);
            vec2 cc = mix(cTop, cSide, side);
            float face = mix(1.0, tileFace(cc, aa), fade);
            float v = hash21(floor(cc)) - 0.5;
            alb = mix(tileWhite.rgb, tileGreen.rgb, green) * (1.0 + 0.10 * v * fade);
            alb *= 0.35 + 0.65 * face;
            rough = mix(0.6, 0.12, face); gl = face;
        } else {                   // clip plates and bolts
            alb = vec3(0.36, 0.37, 0.39); metal = 1.0; rough = 0.5;
        }

        vec3 L = normalize(vec3(-0.35, 0.80, 0.50));
        float sh = softShadow(p + n * 0.012, L);
        float ao = calcAO(p, n);
        float dif = max(dot(n, L), 0.0) * sh;
        vec3 hv = normalize(L - rd);
        float nh = max(dot(n, hv), 0.0);
        float a2 = rough * rough; a2 *= a2;
        float ggx = a2 / (PI * pow(nh * nh * (a2 - 1.0) + 1.0, 2.0) + 1e-4);
        float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        vec3 refl = studio(reflect(rd, n));
        vec3 key = tint.rgb * 1.7;
        vec3 fill = vec3(0.055, 0.07, 0.10);

        vec3 diffuse = alb * (key * dif + fill * ao * (0.5 + 0.5 * n.y));
        vec3 spec = key * dif * min(ggx, 8.0) * 0.25;
        col = mix(diffuse + spec * 0.3 + refl * (0.04 + 0.5 * fre) * gl * ao, alb * (refl * ao * 1.1 + spec), metal);

        // the live charge: emissive along the rail head, spilling green onto whatever is near
        float ch = charge(p.x, row) * liveRail * (1.0 + 0.9 * bass);
        vec2 dtc = p.xz - gTouch.xy;
        ch += 0.9 * gTouch.z * exp(-dot(dtc, dtc) * 0.8);
        vec3 chargeCol = mix(tileGreen.rgb, vec3(0.55, 1.0, 0.65), 0.6);
        float near = exp(-dz * dz * 9.0) * exp(-max(h - p.y, 0.0) * 3.0);
        col += alb * chargeCol * ch * near * 0.4;
        if (id > 1.5 && id < 2.5) col += chargeCol * ch * 1.6 * smoothstep(0.2, 0.9, n.y);
        col += chargeCol * audioReact * audioHigh * 0.15 * near * step(1.5, id) * step(id, 2.5);

        col = mix(vec3(0.004, 0.005, 0.006), col, exp(-max(t - 5.5, 0.0) * 0.30));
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
        col *= 1.0 - 0.9 * dot(q, q);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
