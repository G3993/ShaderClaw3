/*{
  "DESCRIPTION": "Running-bond brick laid over swelling, pinching piers, every brick a flat facet turned out of the wall so the courses step and twist under a hard raking light. The swell travels slowly up the wall, single bricks ease out and back in passing waves, and scraps of old pale paint cling to some faces. Bass deepens the swell; a touch draws the bricks out toward the finger.",
  "CREDIT": "shader-line: ray-marched heightfield of per-brick tilted facets sampled from a pier field, bisection refine, marched soft shadows, mortar and facet occlusion, fired-brick material with flaking paint. After corbelled and twisted brickwork on New York fronts.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "waveSpeed",   "LABEL": "Swell Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "driftSpeed",  "LABEL": "Wall Drift",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",             "TYPE": "float", "MIN": 0.6, "MAX": 3.0, "DEFAULT": 1.15, "GROUP": "Scene" },
    { "NAME": "depth",       "LABEL": "Pier Depth",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.65, "GROUP": "Bond" },
    { "NAME": "pinch",       "LABEL": "Pinch and Swell",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Bond" },
    { "NAME": "twist",       "LABEL": "Serpentine",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "Bond" },
    { "NAME": "facet",       "LABEL": "Brick Facets",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Bond" },
    { "NAME": "ripple",      "LABEL": "Loose Bricks",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Bond" },
    { "NAME": "brickSize",   "LABEL": "Brick Size",       "TYPE": "float", "MIN": 0.5, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Bond" },
    { "NAME": "mortarDepth", "LABEL": "Mortar Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Bond" },
    { "NAME": "paint",       "LABEL": "Old Paint",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Brick" },
    { "NAME": "paintCol",    "LABEL": "Paint Colour",     "TYPE": "color", "DEFAULT": [0.40, 0.56, 0.50, 1.0],      "GROUP": "Brick" },
    { "NAME": "brickCol",    "LABEL": "Brick Colour",     "TYPE": "color", "DEFAULT": [0.36, 0.075, 0.04, 1.0],      "GROUP": "Brick" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lightAngle",  "LABEL": "Light Angle",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Light" },
    { "NAME": "lightHeight", "LABEL": "Light Height",     "TYPE": "float", "MIN": 0.1, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.70, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camTilt",     "LABEL": "Camera Tilt",      "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",     "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Performance" },
    { "NAME": "quality",     "LABEL": "Quality",          "TYPE": "float", "MIN": 0.4, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_waveSpeed (TIME * waveSpeed)
#define ACC_driftSpeed (TIME * driftSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float PX = 1.9;       // pier pitch
const float KY = 2.2;       // swell wavenumber up the wall
const float HMAX = 1.25;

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
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gPh, gAmp, gPress; vec2 gTouch;

// the pier field the bricks are laid over
float pier(vec2 q) {
    float xs = q.x + 0.42 * twist * sin(KY * 0.5 * q.y + gPh * 0.6);
    float k = floor(xs / PX + 0.5);
    float x = xs - k * PX;
    float alt = mod(k, 2.0) * 2.0 - 1.0;
    float w = 0.5 * PX * (0.66 + 0.30 * pinch * alt * sin(KY * q.y + gPh));
    float tn = clamp((w - abs(x)) / w, 0.0, 1.0);
    float h = gAmp * sqrt(1.0 - (1.0 - tn) * (1.0 - tn));
    // touch: the wall swells toward the finger
    vec2 d = q - gTouch;
    return h + gPress * 0.55 * exp(-dot(d, d) * 2.2);
}

// height of the brickwork; joint = distance to nearest mortar joint, id = brick
float brickH(vec2 p, out float joint, out vec2 id) {
    vec2 bs = vec2(0.60, 0.185) * brickSize;
    float row = floor(p.y / bs.y);
    float xo = p.x + 0.5 * bs.x * mod(row, 2.0);
    id = vec2(floor(xo / bs.x), row);
    vec2 f = fract(vec2(xo, p.y) / bs);
    joint = min(min(f.x, 1.0 - f.x) * bs.x, min(f.y, 1.0 - f.y) * bs.y);
    vec2 c = vec2((id.x + 0.5) * bs.x - 0.5 * bs.x * mod(row, 2.0), (row + 0.5) * bs.y);
    float e = 0.12 * bs.x;
    float hc = pier(c);
    float gx = clamp((pier(c + vec2(e, 0.0)) - pier(c - vec2(e, 0.0))) / (2.0 * e), -0.75, 0.75);
    float flatH = hc + gx * (p.x - c.x);                                // a flat brick turned about its vertical axis
    float h = mix(pier(p), flatH, facet);
    // loose bricks: slow waves pass through and single bricks ease out and back
    float hsh = hash21(id);
    float w = sin(c.y * 0.9 - gPh * 1.3 + c.x * 0.35 + hsh * 6.283);
    h += 0.06 * ripple * smoothstep(0.3, 1.0, w) * step(0.55, hsh);
    h += (hsh - 0.5) * 0.012;
    float m = smoothstep(0.0, 0.03, joint);
    return h * mix(0.985, 1.0, m) - (1.0 - m) * 0.05 * mortarDepth - (1.0 - smoothstep(0.0, 0.05, joint)) * 0.008;
}
float heightAt(vec2 p) { float j; vec2 id; return brickH(p, j, id); }

vec3 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    float tw = ACC_waveSpeed, td = ACC_driftSpeed;
    float bass = audioReact * audioBass, lvl = audioReact * audioLevel;
    gPh = tw * 0.42;
    gAmp = mix(0.0, 0.85, depth) * (1.0 + 0.07 * bass);

    // camera: in front of the wall, turned a little so the piers overlap
    float yaw = camTilt * 0.55 + 0.04 * sin(td * 0.13);
    float dist = 4.2 * zoom;
    vec3 ta = vec3(td * 0.10, 0.3 * sin(td * 0.045), 0.25);
    vec3 ro = ta + dist * vec3(sin(yaw), 0.16, cos(yaw));
    vec3 fw = normalize(ta - ro), rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0))), up = cross(rt, fw);
    vec3 rd = normalize(fw * 2.6 + rt * uv.x + up * uv.y);

    // touch point on the wall
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 mrd = normalize(fw * 2.6 + rt * mp.x + up * mp.y);
    gTouch = (ro + mrd * ((0.3 - ro.z) / mrd.z)).xy + mouseDelta * 0.8;
    gPress = touchReact * max(mouseDown, pinchHold);

    // march the slab 0..HMAX
    float t = (HMAX - ro.z) / rd.z;
    float tEnd = (-0.08 - ro.z) / rd.z;
    int steps = int(72.0 * quality);
    float tPrev = t, dz = 1.0;
    bool hit = false;
    for (int i = ZERO; i < steps; i++) {
        vec3 p = ro + rd * t;
        dz = p.z - heightAt(p.xy);
        if (dz < 0.0015) { hit = true; break; }
        tPrev = t;
        t += max(dz * 0.55, 0.006);
        if (t > tEnd) break;
    }
    if (!hit) { t = tEnd; }
    else {
        float a = tPrev, b = t;                                       // bisect onto the stepped edges
        for (int i = ZERO; i < 5; i++) { float m = 0.5 * (a + b); vec3 p = ro + rd * m; if (p.z - heightAt(p.xy) < 0.0) b = m; else a = m; }
        t = b;
    }
    vec3 p = ro + rd * t;
    float joint; vec2 id;
    float h0 = brickH(p.xy, joint, id);
    float e = 0.004 + 0.0012 * t;
    vec3 n = normalize(vec3(-(heightAt(p.xy + vec2(e, 0.0)) - h0), -(heightAt(p.xy + vec2(0.0, e)) - h0), e));

    float la = mix(0.25, PI - 0.25, lightAngle) + 0.14 * sin(tw * 0.05);
    vec3 L = normalize(vec3(cos(la), sin(la), lightHeight));

    // brick face: fired clay, grain, pits; mortar; scraps of paint
    float hsh = hash21(id + 3.0), hs2 = hash21(id + 11.0);
    float gr = fbm(p.xy * 26.0 + id * 3.1);
    float gr2 = fbm(p.xy * 26.0 + id * 3.1 + L.xy * 0.04);
    n = normalize(n + vec3(L.xy * (gr - gr2) * 2.6, 0.0));
    vec3 brick = brickCol.rgb * mix(0.55, 1.45, hsh);
    brick = mix(brick, brick * vec3(1.25, 0.72, 0.5), smoothstep(0.5, 0.9, hs2) * 0.7);
    brick = mix(brick, vec3(0.10, 0.045, 0.04), step(0.86, hsh) * 0.7);
    brick *= 0.7 + 0.6 * gr;
    brick = mix(brick, vec3(0.05, 0.03, 0.03), 0.5 * smoothstep(0.62, 0.8, fbm(p.xy * vec2(3.0, 0.7) + 5.0)));   // soot runs
    float flake = fbm(p.xy * 9.0 + 40.0) * 0.6 + hs2 * 0.4 + 0.15 * (vnoise(p.xy * 70.0) - 0.5);
    float patch_m = smoothstep(0.45, 0.7, vnoise(p.xy * 0.5 + 9.0));
    float pm = smoothstep(0.0, 0.04, mix(-0.75, 0.25, paint) * 1.0 + 0.55 * patch_m - flake + 0.35);
    vec3 pcol = paintCol.rgb * (0.65 + 0.5 * gr) * mix(0.8, 1.1, hsh);
    float mortarM = (1.0 - smoothstep(0.008, 0.03, joint)) * smoothstep(0.35, 0.8, n.z);   // the stepped sides of a brick are brick, not mortar
    vec3 alb = mix(brick, pcol, pm * (1.0 - mortarM));
    alb = mix(alb, vec3(0.36, 0.31, 0.26) * (0.6 + 0.6 * vnoise(p.xy * 45.0)), mortarM);

    // soft shadow marched over the brickwork
    float sh = 1.0, st = 0.02;
    for (int i = ZERO; i < 16; i++) {
        vec3 q = p + L * st;
        float d = q.z - heightAt(q.xy);
        sh = min(sh, clamp(0.5 + d * 9.0 / (0.25 + st * 1.5), 0.0, 1.0));
        st += 0.03 + 0.012 * float(i);
        if (q.z > HMAX || sh < 0.01) break;
    }
    // occlusion: joints, the feet of the piers, and how sunk this spot is against its surroundings
    float occ = mix(0.45, 1.0, smoothstep(0.0, 0.035, joint));
    float around = 0.25 * (pier(p.xy + vec2(0.22, 0.0)) + pier(p.xy - vec2(0.22, 0.0)) + pier(p.xy + vec2(0.0, 0.22)) + pier(p.xy - vec2(0.0, 0.22)));
    occ *= clamp(1.0 - 2.2 * (around - h0), 0.25, 1.0);

    float dif = max(dot(n, L), 0.0);
    vec3 key = tint.rgb * 2.5 * (1.0 + 0.10 * lvl);
    vec3 col = alb * (dif * sh * key
                    + occ * (0.5 + 0.5 * n.z) * vec3(0.09, 0.11, 0.17)
                    + occ * max(-dot(n.xy, L.xy), 0.0) * vec3(0.22, 0.07, 0.03));              // brick lighting brick
    vec3 hv = normalize(L - rd);
    col += pm * pow(max(dot(n, hv), 0.0), 30.0) * sh * key * 0.08;
    vec2 dt = p.xy - gTouch;
    col += alb * gPress * exp(-dot(dt, dt) * 2.2) * vec3(1.0, 0.75, 0.5) * 0.6;
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb * exposure;
        vec2 c = uv - 0.5;
        col *= 1.0 - 0.55 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
