/*{
  "DESCRIPTION": "Turnstile: an endless row of brushed-steel gates under tunnel tube lights. The camera trucks slowly along the row while each three-armed rotor swings a third of a turn on its own clock, with a small wind-up and settle. Bass nudges the arms; a finger pushes the rotor it is nearest to.",
  "CREDIT": "shader-line / Shades of New York: SDF ray march with 1D domain repetition, folded three-arm rotor on a 45 degree axis, anisotropic brushed-metal reflection (multi-tap analytic environment), one mirror bounce on polished granite. After swipe card 023A.",
  "CATEGORIES": ["Generator", "Shades of New York", "Underground", "3D"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "travel",     "LABEL": "Travel Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "spinSpeed",  "LABEL": "Rotor Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6,  "GROUP": "Scene" },
    { "NAME": "armLen",     "LABEL": "Arm Length",        "TYPE": "float", "MIN": 0.5, "MAX": 1.25,"DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "brushed",    "LABEL": "Brushed Grain",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Steel" },
    { "NAME": "streak",     "LABEL": "Highlight Stretch", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Steel" },
    { "NAME": "signal",     "LABEL": "Green Signal",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Steel" },
    { "NAME": "steelColor", "LABEL": "Steel Colour",      "TYPE": "color", "DEFAULT": [0.60, 0.59, 0.57, 1.0],      "GROUP": "Steel" },
    { "NAME": "signalColor","LABEL": "Signal Colour",     "TYPE": "color", "DEFAULT": [0.08, 1.0, 0.32, 1.0],       "GROUP": "Steel" },
    { "NAME": "floorGloss", "LABEL": "Floor Gloss",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Floor" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tubes",      "LABEL": "Tube Lights",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "ambient",    "LABEL": "Room Light",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Light" },
    { "NAME": "tint",       "LABEL": "Warm Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.66, 0.34, 1.0],       "GROUP": "Light" },
    { "NAME": "tubeColor",  "LABEL": "Tube Light Colour", "TYPE": "color", "DEFAULT": [0.95, 0.98, 1.0, 1.0],       "GROUP": "Light" },
    { "NAME": "fillColor",  "LABEL": "Cool Fill Colour",  "TYPE": "color", "DEFAULT": [0.55, 0.68, 0.85, 1.0],      "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camYaw",     "LABEL": "Look Along Row",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.22, "GROUP": "Camera" },
    { "NAME": "camHeight",  "LABEL": "Camera Height",     "TYPE": "float", "MIN": 0.3, "MAX": 2.6, "DEFAULT": 1.05, "GROUP": "Camera" },
    { "NAME": "camDist",    "LABEL": "Camera Distance",   "TYPE": "float", "MIN": 2.2, "MAX": 8.0, "DEFAULT": 3.6,  "GROUP": "Camera" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale","LABEL": "Render Scale",      "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_travel (TIME * travel)
#define ACC_spinSpeed (TIME * spinSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float GATE = 2.6;        // spacing of the gates along x
const float CEIL_H = 3.4;
const float C45 = 0.70710678;

float gMat;                    // 0 floor, 1 housing, 2 arm, 3 collar
float gMouseX, gPress, gBass;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// each rotor waits, winds up a little, swings a third of a turn and settles; 0..1 over the swing
float swingEase(float id) {
    float h = hash11(id * 7.13 + 1.7);
    float x = fract(ACC_spinSpeed * (0.10 + 0.08 * h) + h * 13.0);
    float e = smoothstep(0.50, 0.82, x);
    return e - 0.04 * sin(2.0 * PI * e);
}
float rotorAngle(float id) {
    float a = swingEase(id) * 2.0 * PI / 3.0;
    a += 0.10 * gBass * sin(id * 2.4 + 1.0);                       // bass leans the arms, never spins them
    float hx = id * GATE + 0.44;
    float dx = gMouseX - hx;
    a += gPress * exp(-dx * dx * 0.7) * dx * 1.6;                  // a finger pushes the nearest rotor
    return a;
}

float map(vec3 p) {
    float d = p.y; gMat = 0.0;
    float id = floor((p.x + 0.6) / GATE);
    vec3 q = vec3(p.x - id * GATE, p.y, p.z);                     // q.x in [-0.6, 2.0]
    float guard = min(q.x + 0.6, 2.0 - q.x) + 0.15;
    // housing: a rounded steel box with the front top corner cut to a sloped panel
    vec3 b = abs(q - vec3(0.0, 0.93, 0.0)) - vec3(0.36, 0.90, 0.80);
    float box = length(max(b, 0.0)) + min(max(b.x, max(b.y, b.z)), 0.0) - 0.035;
    box = max(box, dot(q - vec3(0.0, 1.60, -0.84), vec3(0.0, 0.6, -0.8)));
    if (box < d) { d = box; gMat = 1.0; }
    // rotor: axis tilted 45 degrees out of the housing side, three arms folded into one
    vec3 h = q - vec3(0.42, 1.20, -0.30);
    h.xy = vec2(C45 * (h.x - h.y), C45 * (h.x + h.y));
    if (length(h) < 1.6) {
        float collar = max(length(h.yz) - 0.115, abs(h.x - 0.03) - 0.075);
        if (collar < d) { d = collar; gMat = 3.0; }
        float sector = 2.0 * PI / 3.0;
        float ang = atan(h.z, h.y) + rotorAngle(id);
        ang = mod(ang + sector * 0.5, sector) - sector * 0.5;
        float r = length(h.yz);
        vec3 f = vec3(h.x, r * cos(ang), r * sin(ang));
        float tt = clamp(dot(f, vec3(C45, C45, 0.0)), 0.06, armLen);
        float arm = length(f - vec3(C45, C45, 0.0) * tt) - 0.06;
        if (arm < d) { d = arm; gMat = 2.0; }
    } else {
        d = min(d, length(h) - 1.35);
    }
    return min(d, guard);
}

vec3 calcNormal(vec3 p) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 e = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += e * map(p + e * 0.0025);
    }
    return normalize(n);
}
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.04;
    for (int i = ZERO; i < 14; i++) { float h = map(ro + rd * t); res = min(res, 9.0 * h / t); t += clamp(h, 0.04, 0.35); if (res < 0.01 || t > 3.5) break; }
    return clamp(res, 0.0, 1.0);
}
float calcAO(vec3 p, vec3 n) {
    float o = 0.0, s = 1.0;
    for (int i = ZERO; i < 4; i++) { float h = 0.03 + 0.11 * float(i); o += (h - map(p + n * h)) * s; s *= 0.7; }
    return clamp(1.0 - 1.6 * o, 0.0, 1.0);
}

// the station as light: ceiling tubes running into the dark, warm lamps down the hall, two big soft sources
vec3 envLight(vec3 pos, vec3 d, float soft) {
    vec3 col = vec3(0.006, 0.007, 0.009);
    col += ambient * mix(0.10, 1.0, soft) * (tint.rgb * 1.5 * pow(max(dot(d, normalize(vec3(-0.8, 0.25, -0.55))), 0.0), 2.5)
                    + fillColor.rgb * 1.7 * pow(max(dot(d, normalize(vec3(0.85, 0.35, -0.3))), 0.0), 3.0)
                    + vec3(0.80, 0.86, 0.95) * 1.3 * soft * pow(max(dot(d, normalize(vec3(0.1, 0.25, -1.0))), 0.0), 2.0)
                    + vec3(0.55, 0.58, 0.64) * soft * smoothstep(-0.3, 0.7, d.y));
    col += tint.rgb * 0.22 * exp(-abs(d.y - 0.03) * 9.0) * smoothstep(0.0, 0.6, d.z);          // far hall glow
    if (d.y > 0.02) {
        float tt = (CEIL_H - pos.y) / d.y;
        vec2 q = pos.xz + d.xz * tt;
        float fade = exp(-tt * 0.12);
        float cx = abs(fract(q.x / 2.6 + 0.5) - 0.5) * 2.6;
        float seg = mix(smoothstep(0.48, 0.40, abs(fract(q.y / 4.2) - 0.5)), 0.7, smoothstep(12.0, 30.0, tt));
        float idz = floor(q.y / 4.2), idx = floor(q.x / 2.6 + 0.5);
        float breathe = 0.85 + 0.15 * sin(TIME * 0.6 + idz * 1.9 + idx * 2.7);
        col += tubeColor.rgb * smoothstep(0.11 + 0.5 * soft, 0.05, cx) * mix(seg, 1.0, soft) * mix(11.0, 5.0, soft) * fade * breathe * tubes;
        // small warm lamps between the tubes
        vec2 lp = vec2(abs(fract(q.x / 5.2) - 0.5) * 5.2, abs(fract(q.y / 8.4) - 0.5) * 8.4);
        col += tint.rgb * smoothstep(0.30 + soft, 0.08, length(lp)) * 6.0 * fade * tubes * (1.0 - 0.6 * soft);
        col += vec3(0.02, 0.022, 0.026) * ambient * fade;
    }
    return col;
}

vec3 shadeMetal(vec3 p, vec3 n, vec3 rd, float mat, float lodFade) {
    float id = floor((p.x + 0.6) / GATE);
    vec3 q = vec3(p.x - id * GATE, p.y, p.z);
    if (mat > 2.5) {  // rubber collar
        vec3 R0 = reflect(rd, n);
        return vec3(0.012) + envLight(p, R0, 1.0) * 0.035;
    }
    // brushing: fine lines across the panels (so highlights stretch up and down), around the arms
    vec3 axis = (mat < 1.5) ? vec3(0.0, 1.0, 0.0) : normalize(cross(n, vec3(0.37, 0.91, 0.19)));
    float line = (mat < 1.5) ? vn(vec2((q.x + q.z) * 5.0, q.y * 300.0)) : vn(vec2(dot(q, vec3(40.0, 31.0, 23.0)), dot(q, vec3(190.0, -170.0, 110.0))));
    float coarse = vn(vec2((q.x + q.z) * 2.0, q.y * 34.0));
    float g = (line - 0.5) * brushed * lodFade;
        vec3 R = reflect(rd, n);
    vec3 acc = vec3(0.0); float wsum = 0.0;
    float spread = 0.06 + 0.42 * streak;
    for (int i = ZERO; i < 5; i++) {
        float k = float(i) - 2.0;
        float w = exp(-k * k * 0.45);
        acc += envLight(p, normalize(R + axis * k * spread * 0.5), 1.0) * w; wsum += w;
    }
    acc /= wsum;
    float cosv = clamp(dot(n, -rd), 0.0, 1.0);
    vec3 F0 = clamp(steelColor.rgb, 0.0, 1.0);
    vec3 F = F0 + (1.0 - F0) * pow(1.0 - cosv, 5.0);
    vec3 col = acc * F * (0.9 + 0.35 * (coarse - 0.5) * brushed + 0.45 * g);
    // panel seams and the plinth line on the housing
    if (mat < 1.5) {
        float seam = smoothstep(0.012, 0.004, abs(q.y - 0.30)) + smoothstep(0.010, 0.003, abs(q.y - 1.40)) * step(q.z, 0.0);
        col *= 1.0 - 0.75 * seam * lodFade;
        // abstract green signal on the sloped top panel: a bar and a dot, no glyph
        float onPanel = smoothstep(0.35, 0.6, dot(n, vec3(0.0, 0.6, -0.8)));
        vec2 s = vec2(q.x, q.y - 1.74);
        float bar = smoothstep(0.012, 0.0, max(abs(s.x) - 0.15, abs(s.y) - 0.012));
        float dotm = smoothstep(0.03, 0.015, length(s - vec2(0.0, 0.085)));
        float sw = swingEase(id); float bell = 4.0 * sw * (1.0 - sw);
        float glow = signal * (0.35 + 0.65 * clamp(bell, 0.0, 1.0)) * (1.0 + 0.5 * audioReact * audioMid);
        col = mix(col, vec3(0.01), onPanel * 0.85);
        col += signalColor.rgb * (bar + dotm) * onPanel * 5.0 * glow;
        col += signalColor.rgb * onPanel * 0.25 * glow * exp(-dot(s, s) * 30.0);
    }
    return col;
}

vec3 renderScene(vec2 fragCoord, vec2 res) {
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    float bass = audioReact * audioBass;
    gBass = bass;
    gPress = touchReact * max(mouseDown, pinchHold);

    float cx = ACC_travel * 0.9;
    vec3 ro = vec3(cx + 1.25 - camYaw * 2.5, camHeight, -camDist);
    vec3 ta = vec3(cx + 1.25 + camYaw * 9.0, 0.95, 0.0);
    vec3 fw = normalize(ta - ro), rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw)), up = cross(fw, rt);
    vec3 rd = normalize(uv.x * rt + uv.y * up + 1.7 * fw);
    // finger: where its ray meets the plane of the rotors
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 mrd = normalize(muv.x * rt + muv.y * up + 1.7 * fw);
    gMouseX = ro.x + mrd.x * ((-0.3 - ro.z) / max(mrd.z, 0.05));

    float t = 0.0, d = 0.0; bool hit = false;
    for (int i = ZERO; i < 90; i++) { d = map(ro + rd * t); if (d < 0.0012 * t) { hit = true; break; } t += d; if (t > 42.0) break; }
    vec3 bg = envLight(ro, rd, 0.0) * 0.6;
    vec3 col = bg;
    if (hit) {
        float mat = gMat;
        vec3 p = ro + rd * t, n = calcNormal(p);
        vec3 L = normalize(vec3(0.22, 1.0, -0.42));
        float lodFade = exp(-t * 0.09);
        float ao = calcAO(p, n);
        float sh = softShadow(p + n * 0.02, L);
        vec3 keyC = tubeColor.rgb * vec3(0.968421, 0.979592, 1.0) * 1.3 * tubes * (1.0 + 0.15 * audioReact * audioLevel);
        if (mat < 0.5) {
            // polished granite: dark speckle, tile joints, one mirror bounce
            vec2 tp = p.xz / 0.9;
            vec2 tf = abs(fract(tp) - 0.5);
            float joint = smoothstep(0.492, 0.498, max(tf.x, tf.y)) * lodFade;
            float sp = vn(p.xz * 60.0) * 0.6 + vn(p.xz * 17.0) * 0.4;
            float tone = hash21(floor(tp));
            vec3 alb = vec3(0.035, 0.035, 0.038) * (0.6 + 0.8 * sp * lodFade + 0.5 * tone);
            n = normalize(n + vec3(vn(p.xz * 9.0) - 0.5, 0.0, vn(p.xz * 9.0 + 5.0) - 0.5) * 0.012 * (1.0 - 0.6 * floorGloss));
            vec3 R = reflect(rd, n);
            float cosv = clamp(dot(n, -rd), 0.0, 1.0);
            float F = mix(0.04, 0.22, floorGloss) + 0.8 * pow(1.0 - cosv, 5.0);
            float rt2 = 0.05, rdist = 0.0; bool rhit = false;
            for (int i = ZERO; i < 34; i++) { rdist = map(p + R * rt2); if (rdist < 0.004) { rhit = true; break; } rt2 += rdist; if (rt2 > 9.0) break; }
            vec3 rc;
            if (rhit) { float m2 = gMat; vec3 p2 = p + R * rt2; rc = shadeMetal(p2, calcNormal(p2), R, max(m2, 1.0), lodFade) * exp(-rt2 * 0.12); }
            else rc = envLight(p, R, 0.6) * 0.55;
            col = alb * (keyC * max(dot(n, L), 0.0) * sh + ambient * vec3(0.5, 0.55, 0.65)) * ao * (1.0 - 0.7 * joint);
            col += rc * F * (0.35 + 0.65 * ao) * (1.0 - 0.5 * joint);
        } else {
            col = shadeMetal(p, n, rd, mat, lodFade) * (0.25 + 0.75 * ao) * (0.55 + 0.45 * sh);
            col += vec3(0.25, 0.25, 0.26) * keyC * max(dot(n, L), 0.0) * sh * 0.10 * step(mat, 2.5);
            // the floor bounces a little light up into the undersides
            col += vec3(0.02, 0.02, 0.022) * ambient * max(-n.y, 0.0);
        }
        col = mix(col, bg * 0.5 + vec3(0.004), 1.0 - exp(-max(t - 4.0, 0.0) * 0.075));
    }
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy, RENDERSIZE), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        vec2 c = uv - 0.5;
        col *= 1.0 - 0.9 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
