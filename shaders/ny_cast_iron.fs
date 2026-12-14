/*{
  "DESCRIPTION": "An endless SoHo cast-iron colonnade seen close and at an angle: fluted shafts, scrolled capitals and arches in red paint that flakes back to cream primer and rust. The camera glides along the row while a wave of flaking and healing travels through the paint. Bass deepens the flaking and warms the light; a touch rubs the paint off where the finger is.",
  "CREDIT": "shader-line: domain-repeated SDF ray march (fluted shaft, bell capital, spiral volutes, arched entablature), layered 3D-noise paint / primer / rust with thickness bump, soft shadows and AO. After the cast-iron fronts of SoHo.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "glideSpeed",  "LABEL": "Glide Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "chipSpeed",   "LABEL": "Flaking Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "spacing",     "LABEL": "Column Spacing",   "TYPE": "float", "MIN": 1.7, "MAX": 3.6, "DEFAULT": 2.3,  "GROUP": "Scene" },
    { "NAME": "flutes",      "LABEL": "Flute Depth",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Iron" },
    { "NAME": "ornament",    "LABEL": "Ornament",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Iron" },
    { "NAME": "arches",      "LABEL": "Arch Depth",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Iron" },
    { "NAME": "chip",        "LABEL": "Chipped Paint",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5, "GROUP": "Paint" },
    { "NAME": "rust",        "LABEL": "Rust",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Paint" },
    { "NAME": "flakeSize",   "LABEL": "Flake Size",       "TYPE": "float", "MIN": 0.4, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Paint" },
    { "NAME": "verdigris",   "LABEL": "Verdigris",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Paint" },
    { "NAME": "paintCol",    "LABEL": "Paint Colour",     "TYPE": "color", "DEFAULT": [0.33, 0.028, 0.026, 1.0],      "GROUP": "Paint" },
    { "NAME": "primerCol",   "LABEL": "Primer Colour",    "TYPE": "color", "DEFAULT": [0.50, 0.45, 0.36, 1.0],        "GROUP": "Paint" },
    { "NAME": "rustCol",     "LABEL": "Rust Colour",      "TYPE": "color", "DEFAULT": [0.34, 0.12, 0.035, 1.0],       "GROUP": "Paint" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.68, 1.0],       "GROUP": "Light" },
    { "NAME": "lightSide",   "LABEL": "Light Side",       "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": -0.55, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camYaw",      "LABEL": "Camera Angle",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Camera" },
    { "NAME": "camHeight",   "LABEL": "Camera Height",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Camera" },
    { "NAME": "camDist",     "LABEL": "Camera Distance",  "TYPE": "float", "MIN": 1.6, "MAX": 5.0, "DEFAULT": 2.1,  "GROUP": "Camera" },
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
#define ACC_chipSpeed (TIME * chipSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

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
float sdBox(vec3 p, vec3 b, float r) { vec3 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r; }

float map(vec3 p) {
    float W = spacing;
    vec3 q = p;
    q.x = p.x - W * floor(p.x / W + 0.5);
    float r = length(q.xz);
    float th = atan(q.z, q.x);

    // fluted shaft
    float groove = 0.045 * flutes * smoothstep(0.30, 0.95, abs(sin(th * 9.0)));
    groove *= smoothstep(0.98, 0.86, q.y);                        // flutes die out in a round under the necking
    float d = max(r - (0.40 - groove), q.y - 1.06);
    // necking rings
    d = smin(d, length(vec2(r - 0.41, q.y - 1.07)) - 0.055, 0.03);
    d = min(d, length(vec2(r - 0.40, q.y - 0.93)) - 0.022);
    // bell of the capital with two tiers of leaves
    float yb = clamp((q.y - 1.12) / 0.70, 0.0, 1.0);
    float rb = mix(0.40, 0.60, yb * yb);
    float leaf1 = pow(abs(cos(th * 4.0)), 0.6) * sin(clamp((q.y - 1.12) / 0.34, 0.0, 1.0) * PI);
    float leaf2 = pow(abs(sin(th * 4.0)), 0.6) * sin(clamp((q.y - 1.36) / 0.36, 0.0, 1.0) * PI);
    float leaves = 0.075 * ornament * max(leaf1 * (0.4 + 0.6 * yb + 0.4), leaf2 * (0.6 + yb));
    float bell = max(r - rb - leaves, abs(q.y - 1.47) - 0.36);
    d = smin(d, bell * 0.8, 0.03);
    // volutes: a scrolled bolster through the capital, spiral cut into both faces
    vec2 qa = abs(q.xz);
    float du = (qa.x + qa.y) * 0.7071, dw = (qa.x - qa.y) * 0.7071;   // along and across the corner diagonal
    vec2 v = vec2(du - 0.66, q.y - 1.68);
    float lv = length(v);
    float spiral = sin(atan(v.y, v.x) - 6.0 * log(max(lv, 0.012)));
    float cut = 0.035 * ornament * (0.5 + 0.5 * spiral) * smoothstep(0.27, 0.20, lv);
    float vol = max(lv - 0.27, abs(dw) - 0.085 + cut);
    vol = min(vol, length(vec3(v, abs(dw) - 0.07)) - 0.055);        // the eye of the scroll
    // the stalk that carries the scroll out of the bell
    vol = smin(vol, max(length(vec2(dw, q.y - 1.74 - 0.5 * (du - 0.5))) - 0.07, abs(du - 0.45) - 0.2), 0.05);
    d = smin(d, vol * 0.85, 0.04);
    // abacus
    d = min(d, sdBox(q - vec3(0.0, 1.985, 0.0), vec3(0.80, 0.065, 0.62), 0.02));
    d = min(d, sdBox(q - vec3(0.0, 2.10, 0.0), vec3(0.66, 0.06, 0.55), 0.015));

    // the storey above: piers over the columns, arched recesses between them
    float xa = 0.5 * W - abs(q.x);
    float hw = 0.5 * W - 0.50;
    float arch2 = q.y < 2.45 ? xa - hw : length(vec2(xa, q.y - 2.45)) - hw;
    float wallD = max(max(2.16 - p.y, p.z - 0.50), -p.z - 1.4);
    float niche = max(-arch2, -(p.z + 0.5 - 0.95 * arches) );      // arches = 0: flush wall
    wallD = max(wallD, -max(arch2, -(p.z - 0.50 + 0.95 * arches)));
    // moulding that follows the arch
    float trim = max(abs(arch2 + 0.02) - 0.07, abs(p.z - 0.50) - 0.07);
    trim = max(trim, 2.16 - p.y);
    wallD = min(wallD, trim);
    // a string course along the bottom of the storey
    wallD = min(wallD, sdBox(vec3(q.x, p.y - 2.22, p.z), vec3(W, 0.05, 0.58), 0.02));
    d = min(d, wallD);

    // the dark wall behind the columns
    d = min(d, p.z + 1.25);
    return d * 0.82 + niche * 0.0;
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
    for (int i = ZERO; i < 22; i++) { float h = map(ro + rd * t); res = min(res, 9.0 * h / t); t += clamp(h, 0.03, 0.35); if (res < 0.01 || t > 6.0) break; }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, s = 1.0;
    for (int i = ZERO; i < 5; i++) { float h = 0.02 + 0.09 * float(i); o += (h - map(p + n * h)) * s; s *= 0.75; }
    return clamp(1.0 - 2.2 * o, 0.0, 1.0);
}

// paint state at a point: x = red paint on, y = primer on, z = raw noise
vec3 paintAt(vec3 p, float level) {
    vec3 s = p * vec3(4.6, 2.4, 4.6) / flakeSize;                  // flakes run long down the iron
    float n = fbm3(s + 0.8 * vnoise(s * 0.4 + 9.0));
    n = mix(n, vnoise(s * 0.33 + 20.0), 0.35);                      // whole areas go first
    n += 0.09 * (abs(vnoise(s * 7.0) - 0.5) * 2.0 - 0.5) + 0.05 * (vnoise(s * 19.0) - 0.5);   // crackle along the flake edges
    float red = smoothstep(level, level + 0.012, n);
    float primer = smoothstep(level - 0.075, level - 0.06, n);
    return vec3(red, primer, n);
}

vec3 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    float tg = ACC_glideSpeed;
    float bass = audioReact * audioBass, lvl = audioReact * audioLevel;

    float yaw = mix(0.0, 1.15, camYaw) + 0.03 * sin(tg * 0.21);
    float hgt = mix(0.6, 2.4, camHeight) + 0.05 * sin(tg * 0.13 + 1.0);
    vec3 ro = vec3(tg * 0.32, hgt, camDist);
    vec3 fw = normalize(vec3(sin(yaw), mix(0.20, -0.16, camHeight), -cos(yaw)));
    vec3 rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    vec3 rd = normalize(fw * 1.7 + rt * uv.x + up * uv.y);

    float t = 0.0, d = 0.0; bool hit = false;
    int steps = int(110.0 * quality);
    for (int i = ZERO; i < steps; i++) { d = map(ro + rd * t); if (d < 0.0012 * t) { hit = true; break; } t += d; if (t > 30.0) break; }

    vec3 fogCol = vec3(0.030, 0.012, 0.010);
    vec3 col = fogCol;
    if (hit) {
        vec3 p = ro + rd * t;
        vec3 n = calcNormal(p, 0.0015 + 0.0006 * t);
        vec3 l = normalize(vec3(lightSide, 0.85, 0.75));

        // where the paint is flaking now: a slow wave down the row, deeper on up-facing and exposed parts
        float tc = ACC_chipSpeed;
        float wave = 0.5 + 0.5 * sin(p.x * 0.42 - tc * 0.35 + 1.3 * sin(p.y * 0.8 + tc * 0.11));
        float level = mix(0.14, 0.80, chip) + 0.12 * (wave - 0.5) + 0.07 * n.y + 0.03 * bass;
        // touch: rubbing the paint away under the finger
        vec2 mp = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        vec2 dm = uv - mp - mouseDelta * 1.2;
        float touch = touchReact * max(mouseDown, pinchHold) * exp(-dot(dm, dm) * 5.0);
        level += 0.45 * touch;

        vec3 pc = paintAt(p, level);
        // thickness bump: the paint film stands proud of the primer, the primer of the iron
        float eb = 0.004 + 0.001 * t;
        vec3 g = vec3(0.0);
        float lod = smoothstep(14.0, 5.0, t);
        if (lod > 0.0) {
            for (int i = ZERO; i < 4; i++) {
                vec3 k = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
                vec3 s = paintAt(p + k * eb, level);
                g += k * (s.x * 1.0 + s.y * 0.7 + 0.5 * vnoise((p + k * eb) * 40.0) * (1.0 - s.y));
            }
            g -= n * dot(g, n);
            n = normalize(n - g * 0.55 * lod);
        }

        // materials
        float rn = fbm3(p * 5.0 + 3.0);
        vec3 rustC = mix(rustCol.rgb * vec3(0.2059, 0.2083, 0.3429), rustCol.rgb, rn * rn);   // deep rust derived from the input
        rustC = mix(vec3(0.07, 0.06, 0.06), rustC, mix(0.25, 1.0, rust));
        vec3 patina = mix(vec3(0.10, 0.30, 0.26), vec3(0.32, 0.55, 0.46), rn);
        rustC = mix(rustC, patina, verdigris * smoothstep(0.35, 0.7, fbm3(p * 1.7 - 4.0)));
        vec3 primerC = primerCol.rgb * (0.7 + 0.4 * vnoise(p * 14.0));
        primerC = mix(primerC, rustC * 1.3, rust * 0.8 * smoothstep(0.3, 0.75, vnoise(p * 7.0 + 2.0)));   // rust bleeding through
        vec3 redC = paintCol.rgb * (0.75 + 0.5 * vnoise(p * 3.0 + 7.0));
        redC = mix(redC, redC * vec3(0.55, 0.45, 0.45), 0.6 * smoothstep(0.3, 0.8, fbm3(p * vec3(6.0, 1.2, 6.0))));  // rain streaks
        redC = mix(redC, patina * 0.8, verdigris * 0.35);
        vec3 alb = mix(rustC, primerC, pc.y);
        alb = mix(alb, redC, pc.x);
        float gloss = pc.x * 0.55 + 0.05;
        if (p.z < -1.2) { alb = vec3(0.035, 0.02, 0.018); gloss = 0.0; }

        float sh = softShadow(p + n * 0.012, l);
        float ao = calcAO(p, n);
        float dif = max(dot(n, l), 0.0) * sh;
        vec3 key = tint.rgb * 2.2 * (1.0 + 0.12 * lvl);
        vec3 lit = alb * (dif * key
                        + ao * (0.5 + 0.5 * n.y) * vec3(0.10, 0.13, 0.20) * 0.55             // cool sky fill
                        + ao * max(-n.y, 0.0) * vec3(0.30, 0.10, 0.05) * 0.5                 // warm bounce off the pavement
                        + ao * max(dot(n, normalize(vec3(-l.x, 0.2, -0.4))), 0.0) * vec3(0.20, 0.07, 0.05) * 0.6);
        vec3 h = normalize(l - rd);
        float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        float spec = pow(max(dot(n, h), 0.0), mix(12.0, 70.0, gloss)) * (0.04 + 0.5 * gloss);
        lit += spec * dif * key * (0.3 + 0.7 * fre + 0.25);
        lit += fre * ao * gloss * vec3(0.06, 0.08, 0.12);
        // touch leaves a warm pool of light as well
        lit += alb * touch * vec3(1.0, 0.7, 0.45) * 0.35;
        col = mix(fogCol, lit, exp(-t * t * 0.0035));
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
        col *= 1.0 - 0.45 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
