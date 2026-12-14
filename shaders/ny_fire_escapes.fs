/*{
  "DESCRIPTION": "Fire Escapes: an endless brick facade hung with chrome fire-escape zig-zags, repeating up, down and away into gold haze. A low sunset sun rakes along the wall so every railing and tread throws a long lattice shadow; the camera climbs and drifts forever. Bass swells the sun and the haze, highs glint the chrome; a touch brings a warm light to the wall under the hand.",
  "CREDIT": "shader-line / Shades of New York swipe build (card V03). SDF ray march with domain repetition (slats, balusters, stringers, treads), marched soft shadows, procedural running-bond brick with relief, analytic sunset reflection.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Architecture"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "climbSpeed",  "LABEL": "Climb Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.18, "GROUP": "Scene" },
    { "NAME": "driftSpeed",  "LABEL": "Drift Along Wall",  "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.1, "GROUP": "Scene" },
    { "NAME": "chrome",      "LABEL": "Chrome (0 = black iron)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Metal" },
    { "NAME": "railings",    "LABEL": "Railings",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Metal" },
    { "NAME": "brickColor",  "LABEL": "Brick Colour",      "TYPE": "color", "DEFAULT": [0.50, 0.13, 0.07, 1.0],      "GROUP": "Wall" },
    { "NAME": "brickRelief", "LABEL": "Brick Relief",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "windows",     "LABEL": "Windows",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Wall" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "sunColor",    "LABEL": "Sun Colour",        "TYPE": "color", "DEFAULT": [1.0, 0.62, 0.28, 1.0],       "GROUP": "Light" },
    { "NAME": "sunRake",     "LABEL": "Sun Rake (low = long shadows)", "TYPE": "float", "MIN": 0.12, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Light" },
    { "NAME": "sunHeight",   "LABEL": "Sun Height",        "TYPE": "float", "MIN": 0.05, "MAX": 1.1, "DEFAULT": 0.5, "GROUP": "Light" },
    { "NAME": "sunSwing",    "LABEL": "Sun Swing Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Light" },
    { "NAME": "haze",        "LABEL": "Gold Haze",         "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camTurn",     "LABEL": "Look Along Wall",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "quality",     "LABEL": "Quality",           "TYPE": "float", "MIN": 0.4, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Performance" },
    { "NAME": "renderScale", "LABEL": "Render Scale",      "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_climbSpeed (TIME * climbSpeed)
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_sunSwing (TIME * sunSwing)


// Pass 0: facade and fire escapes in linear HDR. Last pass: small glint bloom, tone map.
// One fire-escape module (platform, railing, stair) repeats every 4 units along the wall and every 3 up it;
// the stair mirrors on alternate floors, which is what makes the zig-zag.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float FOCAL = 1.7;

float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float vnoise2(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sdBox2(vec2 p, vec2 b) { vec2 d = abs(p) - b; return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0); }
float sdSeg2(vec2 p, vec2 a, vec2 b) { vec2 pa = p - a, ba = b - a; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); return length(pa - ba * h); }

vec3 gRo;

// distance to the metalwork only (the wall is the plane z = 0)
float metal(vec3 p) {
    if (p.z > 1.3) return p.z - 1.05;
    float th = 0.0016 * length(p - gRo);                       // thin bars thicken with distance instead of aliasing
    float x = mod(p.x + 2.0, 4.0) - 2.0;
    float yq = mod(p.y + 1.0, 3.0) - 1.0;
    // platform: slats and a frame
    float ext = sdBox2(vec2(x, p.z - 0.5), vec2(1.55, 0.45));
    float xb = mod(x, 0.13) - 0.065;
    float d = max(sdBox2(vec2(xb, yq), vec2(0.034, 0.016 + th)), ext);
    d = min(d, max(abs(ext) - 0.03 - th, abs(yq) - 0.05));
    // railing on three sides: two rails and balusters
    float rim = abs(ext);
    float rails = min(length(vec2(rim, yq - 0.95)), length(vec2(rim, yq - 0.5))) - 0.022 - th;
    rails = max(rails, 0.12 - p.z);
    float xb2 = mod(x, 0.2) - 0.1, zb = mod(p.z, 0.2) - 0.1;
    float bal = min(max(length(vec2(xb2, p.z - 0.95)), abs(x) - 1.55), max(length(vec2(abs(x) - 1.55, zb)), abs(p.z - 0.5) - 0.45)) - 0.012 - th;
    bal = max(bal, abs(yq - 0.475) - 0.475);
    float rl = min(rails, bal);
    d = min(d, mix(rl + 0.6, rl, smoothstep(0.0, 0.25, railings)));
    // the stair: mirrored on alternate floors
    float fl = floor(p.y / 3.0);
    float yc = p.y - 3.0 * fl;
    float xs = x * (mod(fl, 2.0) * 2.0 - 1.0);
    vec2 A = vec2(-1.15, 0.0), B = vec2(1.15, 3.0);
    vec2 sp = vec2(xs, yc);
    float slope = 3.0 / 2.3;
    float dseg = sdSeg2(sp, A, B);
    float zpl = abs(abs(p.z - 0.5) - 0.22);
    d = min(d, max(dseg - 0.085, zpl - 0.014 - th));
    float xi = mod(xs - A.x, 0.2) - 0.1;
    float ty = yc - (xs - xi - A.x) * slope;
    float sg = xi > 0.0 ? 1.0 : -1.0;                             // also the next tread over, so the field stays continuous
    float tread = min(sdBox2(vec2(xi, ty), vec2(0.085, 0.012 + th)), sdBox2(vec2(xi - sg * 0.2, ty - sg * 0.2 * slope), vec2(0.085, 0.012 + th)));
    tread = max(tread, abs(p.z - 0.5) - 0.22);
    d = min(d, max(tread, abs(xs) - 1.15));
    float hr = length(vec2(sdSeg2(sp, A + vec2(0.0, 0.8), B + vec2(0.0, 0.8)), p.z - 0.72)) - 0.022 - th;
    float xi2 = mod(xs - A.x, 0.46) - 0.23;
    float cy = yc - (xs - A.x) * slope;
    float post = max(length(vec2(xi2, p.z - 0.72)) - 0.012 - th, abs(cy - 0.4) - 0.4);
    float hp = min(hr, max(post, abs(xs) - 1.15));
    d = min(d, mix(hp + 0.6, hp, smoothstep(0.0, 0.25, railings)));
    return d;
}
float map(vec3 p) { return min(p.z, metal(p)); }
vec3 calcNormal(vec3 p) {
    vec3 n = vec3(0.0);
    for (int i = ZERO; i < 4; i++) {
        vec3 e = 0.5773 * (2.0 * vec3(float(((i + 3) >> 1) & 1), float((i >> 1) & 1), float(i & 1)) - 1.0);
        n += e * metal(p + e * 0.002);
    }
    return normalize(n);
}
float softShadow(vec3 ro, vec3 rd) {
    float res = 1.0, t = 0.02;
    float tmax = min((1.06 - ro.z) / max(rd.z, 0.02), 14.0);
    int n = int(34.0 * quality);
    for (int i = ZERO; i < n; i++) {
        float h = metal(ro + rd * t);
        res = min(res, 44.0 * h / t);
        t += clamp(h, 0.012, 0.35);
        if (res < 0.01 || t > tmax) break;
    }
    return clamp(res, 0.0, 1.0);
}

// brick: height of the wall surface at a point (mortar grooves, chipped faces)
vec4 brick(vec2 w) {
    vec2 bs = vec2(0.30, 0.10);
    vec2 u = w / bs; float row = floor(u.y);
    u.x += 0.5 * mod(row, 2.0);
    vec2 id = vec2(floor(u.x), row), f = fract(u);
    vec2 e = min(f, 1.0 - f) * bs;
    float m = smoothstep(0.0, 0.012, min(e.x, e.y));
    return vec4(m, hash21(id), hash21(id + 7.7), vnoise2(w * 23.0));
}
float brickH(vec2 w) { vec4 b = brick(w); return b.x * (0.75 + 0.25 * b.y) + 0.05 * b.w * b.x; }

vec3 sunDir() {
    float az = sunRake + 0.10 * sin(ACC_sunSwing * 0.9);
    float el = sunHeight + 0.12 * sin(ACC_sunSwing * 0.63 + 1.0);
    return normalize(vec3(cos(az) * cos(el), sin(el), sin(az) * cos(el)));
}
vec3 skyEnv(vec3 d, vec3 L, vec3 sunC) {
    float s = max(dot(d, L), 0.0);
    vec3 sky = mix(vec3(0.95, 0.50, 0.20), vec3(0.16, 0.18, 0.36), smoothstep(-0.1, 0.75, d.y));
    sky = mix(vec3(0.035, 0.025, 0.03), sky, smoothstep(-0.12, 0.03, d.y));
    sky += sunC * (pow(s, 10.0) * 0.5 + pow(s, 64.0) * 6.0);
    vec3 wall = brickColor.rgb * (0.10 + 0.45 * smoothstep(-0.5, 0.6, d.x)) * (0.5 + 0.6 * sunC);
    return mix(wall, sky, smoothstep(-0.12, 0.18, d.z));
}

void camBasis(out vec3 ro, out vec3 f, out vec3 r, out vec3 u) {
    ro = vec3(ACC_driftSpeed * 0.9, ACC_climbSpeed * 0.9 + 0.5, 2.9);
    vec3 dir = normalize(vec3(mix(0.25, 1.25, camTurn), 0.10, -1.0));
    f = dir; r = normalize(cross(f, vec3(0.0, 1.0, 0.0))); u = cross(r, f);
}

vec4 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    vec3 ro, f, r, u; camBasis(ro, f, r, u);
    gRo = ro;
    vec3 rd = normalize(f * FOCAL + r * uv.x + u * uv.y);
    vec3 L = sunDir();
    float swell = 1.0 + 0.3 * audioReact * audioBass;
    vec3 sunC = sunColor.rgb * swell;

    float t = 0.0, d = 1.0; bool hit = false;
    int steps = int(110.0 * quality);
    for (int i = ZERO; i < steps; i++) {
        d = map(ro + rd * t);
        if (d < 0.0012 * t) { hit = true; break; }
        t += d * 0.85;
        if (t > 60.0) break;
    }
    float tWall = rd.z < 0.0 ? -ro.z / rd.z : 60.0;
    t = min(t, min(tWall, 60.0));
    vec3 p = ro + rd * t;
    bool isMetal = hit && p.z > 0.004 + 0.002 * t;

    // touch: a warm light held near the wall
    float touchAmt = touchReact * max(mouseDown, pinchHold);
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 md = normalize(f * FOCAL + r * muv.x + u * muv.y);
    vec3 tp = ro + md * (-(ro.z - 1.3) / min(md.z, -0.05));

    vec3 col;
    float fade = 1.0 / (1.0 + t * t * 0.004);
    if (isMetal) {
        vec3 n = calcNormal(p);
        float sh = softShadow(p + n * 0.01, L);
        float ao = clamp(0.5 + 0.5 * metal(p + n * 0.12) / 0.12, 0.0, 1.0) * clamp(0.35 + p.z * 1.2, 0.0, 1.0);
        // brushed, slightly worn metal: the normal is roughened a little by a static pattern
        float wear = vnoise2(p.xy * 40.0 + p.z * 17.0);
        n = normalize(n + (wear - 0.5) * 0.035 * fade);
        vec3 rf = reflect(rd, n);
        float fre = pow(clamp(1.0 - dot(n, -rd), 0.0, 1.0), 5.0);
        vec3 chromeCol = skyEnv(rf, L, sunC * mix(0.25, 1.0, sh)) * vec3(0.95, 0.90, 0.86) * (0.72 + 0.28 * fre);
        float nl = max(dot(n, L), 0.0);
        vec3 hv = normalize(L - rd);
        float glint = pow(max(dot(n, hv), 0.0), 90.0) * (1.0 + 2.0 * audioReact * audioHigh);
        chromeCol += sunC * glint * sh * 9.0;
        vec3 iron = vec3(0.03, 0.028, 0.03) * (0.3 + nl * sh * 3.0 * sunC) + sunC * glint * sh * 0.6 + skyEnv(rf, L, sunC * sh) * fre * 0.25;
        col = mix(iron, chromeCol, chrome) * ao;
        vec3 tl = tp - p; float td = dot(tl, tl);
        col += touchAmt * vec3(1.0, 0.75, 0.45) * (0.35 + 0.65 * max(dot(n, normalize(tl)), 0.0)) * 0.7 / (1.0 + td * td * 1.5) * mix(0.15, 0.8, chrome);
    } else {
        vec2 w = p.xy;
        vec4 b = brick(w);
        // relief normal from the brick height field: raking light makes every joint read
        vec2 e = vec2(0.006 + t * 0.0012, 0.0);
        float h0 = brickH(w);
        vec3 n = normalize(vec3((h0 - brickH(w + e.xy)) , (h0 - brickH(w + e.yx)), e.x * 2.2 / max(brickRelief * fade, 0.02)));
        vec3 alb = brickColor.rgb * (0.55 + 0.9 * b.y);
        alb = mix(alb, vec3(0.62, 0.24, 0.08), smoothstep(0.7, 1.0, b.z) * 0.6);   // the odd orange brick
        alb = mix(alb, alb * 0.45, smoothstep(0.85, 0.2, b.z + 0.3 * b.w) * 0.5);                                 // soot
        alb = mix(vec3(0.20, 0.17, 0.15), alb, mix(1.0, b.x, fade));                                             // mortar
        alb *= 0.8 + 0.4 * vnoise2(w * 3.1);
        // windows between the escapes: dusk glass in a stone surround
        float wx = abs(mod(p.x + 2.0, 4.0) - 2.0), wy = mod(p.y + 1.0, 3.0) - 1.0;
        float arch = max(sdBox2(vec2(wx - 2.0, wy - 0.95), vec2(0.30, 0.72)), length(vec2(wx - 2.0, max(wy - 1.1, 0.0)) * vec2(1.0, 1.0)) - 0.62);
        float glass = windows * (1.0 - smoothstep(0.0, 0.012 + t * 0.002, arch));
        float surround = windows * (1.0 - smoothstep(0.0, 0.012 + t * 0.002, arch - 0.075)) * (1.0 - glass);
        alb = mix(alb, vec3(0.34, 0.29, 0.25) * (0.8 + 0.4 * b.w), surround);
        float sh = softShadow(vec3(p.xy, 0.004) + n * 0.004, L);
        float nl = max(dot(n, L), 0.0);
        float bars = smoothstep(0.012, 0.03, abs(wx - 2.0)) * smoothstep(0.012, 0.03, abs(wy - 0.9));
        vec3 skyFill = vec3(0.10, 0.09, 0.16);
        col = alb * (sunC * nl * sh * 5.2 + skyFill * (0.55 + 0.45 * n.y) + brickColor.rgb * 0.10);
        vec3 gn = normalize(vec3(0.015 * sin(p.y * 9.0), 0.02 * sin(p.x * 7.0 + p.y * 3.0), 1.0));
        vec3 rg = reflect(rd, gn);
        vec3 gl = (mix(vec3(0.85, 0.36, 0.10), vec3(0.07, 0.08, 0.20), smoothstep(-0.35, 0.45, 0.4 * rg.y + 0.55 * (wy - 0.9))) * sunC.r
                   + sunC * 3.0 * pow(max(dot(rg, L), 0.0), 24.0)) * (0.45 + 0.55 * sh) * 0.5;
        col = mix(col, gl * mix(0.08, 1.0, bars), glass);
        // contact shadow where metal sits close to the wall
        col *= 0.55 + 0.45 * clamp(metal(vec3(p.xy, 0.16)) / 0.16, 0.0, 1.0);
        vec3 tl = tp - vec3(p.xy, 0.0); float td = dot(tl, tl);
        col += alb * touchAmt * vec3(1.0, 0.72, 0.4) * max(dot(n, normalize(tl)), 0.0) * 2.4 / (1.0 + td * td * 1.5);
    }

    // gold haze, thickest toward the sun
    float sd = max(dot(rd, L), 0.0);
    vec3 hazeCol = sunC * (0.30 + 1.0 * pow(sd, 3.0)) + vec3(0.06, 0.04, 0.05);
    float fog = 1.0 - exp(-t * 0.028 * haze * (0.6 + 0.9 * sd));
    col = mix(col, hazeCol, fog);
    col += sunC * haze * 0.10 * pow(sd, 5.0);
    return vec4(col, t);
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = renderScene(gl_FragCoord.xy);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 c0 = texture(sceneBuf, uv).rgb;
        // small bloom so the chrome glints flare a little
        vec3 bl = vec3(0.0);
        vec2 px = 1.0 / RENDERSIZE;
        for (int i = ZERO; i < 8; i++) {
            float an = (float(i) + 0.5 * ign(gl_FragCoord.xy)) * 0.7854;
            float rr = (i & 1) == 0 ? 5.0 : 11.0;
            vec3 s = texture(sceneBuf, uv + vec2(cos(an), sin(an)) * rr * px * (RENDERSIZE.y / 720.0)).rgb;
            bl += max(s - 1.4, 0.0);
        }
        vec3 col = (c0 + bl * 0.025) * exposure;
        vec2 vg = uv - 0.5;
        col *= 1.0 - 0.45 * dot(vg, vg);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
