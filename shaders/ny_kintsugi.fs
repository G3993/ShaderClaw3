/*{
  "DESCRIPTION": "Kintsugi: cracked subway tile as an endless well of glossy white ceramic pillows, every seam filled with molten gold. The cells breathe, drift outward as you sink in, and break away to black at the rim. Bass heats the gold, a touch presses the glaze and warms the seams under the finger.",
  "CREDIT": "shader-line, Shades of New York swipe build (card N11). Log-polar Voronoi with smooth-min edge distance and analytic normals, fake studio softbox reflections, emissive seams.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "cellsAround", "LABEL": "Cells Around",     "TYPE": "long",  "VALUES": [7, 9, 12, 16], "LABELS": ["7", "9", "12", "16"], "DEFAULT": 9, "GROUP": "Scene" },
    { "NAME": "zoomSpeed",   "LABEL": "Sink Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Scene" },
    { "NAME": "spinSpeed",   "LABEL": "Spin Speed",       "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.04, "GROUP": "Scene" },
    { "NAME": "twist",       "LABEL": "Spiral Twist",     "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "breathe",     "LABEL": "Breathing Speed",  "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "bulge",       "LABEL": "Tile Bulge",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.1,  "GROUP": "Tile" },
    { "NAME": "seamWidth",   "LABEL": "Gold Seam Width",  "TYPE": "float", "MIN": 0.0, "MAX": 0.25, "DEFAULT": 0.034, "GROUP": "Tile" },
    { "NAME": "voidAmount",  "LABEL": "Broken Away",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Tile" },
    { "NAME": "underLayer",  "LABEL": "Layer Beneath",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "Tile" },
    { "NAME": "glaze",       "LABEL": "Glaze Colour",     "TYPE": "color", "DEFAULT": [0.93, 0.91, 0.87, 1.0],      "GROUP": "Tile" },
    { "NAME": "gold",        "LABEL": "Gold Colour",      "TYPE": "color", "DEFAULT": [1.0, 0.66, 0.16, 1.0],       "GROUP": "Tile" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "heat",        "LABEL": "Molten Glow",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.9,  "GROUP": "Light" },
    { "NAME": "gloss",       "LABEL": "Gloss",            "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "lightDrift",  "LABEL": "Light Drift",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_zoomSpeed (TIME * zoomSpeed)
#define ACC_spinSpeed (TIME * spinSpeed)
#define ACC_breathe (TIME * breathe)
#define ACC_lightDrift (TIME * lightDrift)


// One stateless 2D pass. The picture lives in log-polar space: u = log(radius), v = angle, so a plain Voronoi
// there becomes cells that shrink toward the centre, and scrolling u is an endless sink into the well.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

vec2 hash22(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.xx + p3.yz) * p3.zy); }
float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

vec2 site(vec2 c, float N, float tB) {
    c.y = mod(c.y, N);
    vec2 h = hash22(c);
    return 0.5 + 0.34 * sin(6.2831 * h + tB * (0.5 + h.yx));
}

float softBox(vec2 r, vec2 c, vec2 hs, float ang, float soft) {
    float ca = cos(ang), sa = sin(ang);
    vec2 q = r - c; q = vec2(ca * q.x + sa * q.y, -sa * q.x + ca * q.y);
    vec2 e = smoothstep(hs + soft, hs - soft, abs(q));
    return e.x * e.y;
}
// studio softboxes seen in the glaze; rxy is the xy of the reflected view vector
float studio(vec2 rxy, float t) {
    float e = 0.0;
    e += 1.00 * softBox(rxy, vec2(-0.30 + 0.10 * sin(t * 0.7), 0.42 + 0.08 * cos(t * 0.5)), vec2(0.36, 0.10), 0.45, 0.04);
    e += 0.70 * softBox(rxy, vec2(0.46 + 0.08 * cos(t * 0.6), 0.12 + 0.10 * sin(t * 0.4)), vec2(0.09, 0.26), -0.30, 0.05);
    e += 0.35 * softBox(rxy, vec2(-0.10, -0.55 + 0.06 * sin(t * 0.3)), vec2(0.40, 0.05), 0.10, 0.08);
    return e;
}

// returns colour in rgb, coverage (1 = tile or seam, 0 = broken away) in a
vec4 tileLayer(vec2 uv, float N, float zoomOff, float spin, float dim, float seed, vec3 touch) {
    float r = max(length(uv), 1e-4);
    float s = N / (2.0 * PI);
    vec2 er = uv / r, et = vec2(-er.y, er.x);
    vec2 lp = vec2(log(r) * s, atan(uv.y, uv.x) * s);
    vec2 q = vec2(lp.x - zoomOff + seed, lp.y + twist * lp.x + spin * s);
    float tB = ACC_breathe;

    vec2 ip = floor(q), fp = fract(q);
    vec2 mg = vec2(0.0), mr = vec2(0.0); float md = 8.0;
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 g = vec2(float(i), float(j));
        vec2 rr = g + site(ip + g, N, tB) - fp;
        float d = dot(rr, rr);
        if (d < md) { md = d; mr = rr; mg = g; }
    }
    // smooth-min over the bisectors: a rounded pillow with an analytic gradient
    float k = 24.0, sw = 0.0; vec2 sg = vec2(0.0); float sw2 = 0.0; vec2 sg2 = vec2(0.0);
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 g = mg + vec2(float(i), float(j));
        vec2 rr = g + site(ip + g, N, tB) - fp;
        vec2 dv = rr - mr; float l2 = dot(dv, dv);
        if (l2 > 1e-5) {
            vec2 nrm = dv * inversesqrt(l2);
            float w = exp(-k * dot(0.5 * (mr + rr), nrm));
            sw += w; sg += w * nrm;
            float w2 = exp(-7.0 * dot(0.5 * (mr + rr), nrm)); sw2 += w2; sg2 += w2 * nrm;   // a softer field for the pillow's shape
        }
    }
    float d = max(-log(max(sw, 1e-6)) / k, 0.0);
    vec2 gq = -sg2 / max(sw2, 1e-6);                            // toward the cell centre, in q space
    vec2 gl = vec2(gq.x + twist * gq.y, gq.y);                  // back through the spiral shear
    vec2 gs = er * gl.x + et * gl.y;                            // on screen
    vec2 gqe = -sg / max(sw, 1e-6);
    vec2 gle = vec2(gqe.x + twist * gqe.y, gqe.y);
    vec2 gse = er * gle.x + et * gle.y;                         // the sharp field, for the seam itself

    vec2 cid = ip + mg; cid.y = mod(cid.y, N);
    float hc = hash21(cid + 7.31);
    float hv = hash21(cid + 91.7);

    float bass = audioReact * audioBass;
    float press = touch.z * exp(-dot(uv - touch.xy, uv - touch.xy) * 3.0);
    float sW = seamWidth * (1.0 + 0.25 * bass + 1.4 * press) * (0.8 + 0.4 * hc);
    float px = s / (r * RENDERSIZE.y * 0.5);                    // one pixel in cell units
    float aa = px * 1.2 + 0.004;
    float inTile = smoothstep(sW - aa, sW + aa, d);

    // broken-away cells: more of them toward the rim
    float rc = exp((ip.x + mg.x + 0.5 + zoomOff - seed) / s);   // radius of the whole cell, so it leaves as one piece
    float rim = smoothstep(0.45, 1.6, rc);
    float gone = smoothstep(0.0, 0.035, hv - (1.0 - voidAmount * rim * 1.15));
    float cover = mix(1.0, 1.0 - gone, inTile);

    // ceramic
    float swell = 0.78 + 0.30 * sin(tB * 1.3 + 6.2831 * hc);    // each cell breathes on its own clock
    float dt = max(d - sW, 0.0);
    float slope = bulge * swell * (1.0 - 0.55 * press) * (exp(-dt * 7.0) * 1.2 + 1.0);
    vec3 n = normalize(vec3(-gs * slope, 1.0));
    float lt = ACC_lightDrift;
    vec3 L = normalize(vec3(-0.45 + 0.2 * sin(lt * 0.5), 0.6, 0.75));
    float dif = max(dot(n, L), 0.0);
    float ao = 0.62 + 0.38 * smoothstep(0.0, 0.12, dt);
    vec2 rxy = 2.0 * n.z * n.xy + uv * 0.18 + 0.03 * (hash22(cid) - 0.5);
    float fres = 0.10 + 0.90 * pow(clamp(1.0 - n.z, 0.0, 1.0), 3.0);
    float env = studio(rxy, lt);
    vec3 cer = glaze.rgb * (0.20 + 0.95 * dif) * mix(vec3(0.95, 0.74, 0.50), vec3(1.0), ao) * ao;
    cer += gloss * env * (0.55 + fres) * vec3(1.0, 0.98, 0.95);

    cer += glaze.rgb * gold.rgb * 0.30 * press;                 // the glaze warms under a finger
    // gold
    float molten = heat * (1.0 + 0.9 * bass + 3.0 * press);
    float flow = vnoise(q * 3.0 + vec2(tB * 0.4, -tB * 0.25));
    cer += gold.rgb * vec3(1.0, 0.70, 0.40) * molten * (0.40 * exp(-dt * 22.0) + 0.07 * exp(-dt * 5.0)) * (0.7 + 0.6 * flow);

    float c01 = clamp(d / max(sW, 1e-3), 0.0, 1.0);
    vec3 ng = normalize(vec3(-gse * c01 * 1.6, 1.0));
    vec2 rg = 2.0 * ng.z * ng.xy + uv * 0.18;
    vec3 gdeep = gold.rgb * gold.rgb * vec3(1.0, 0.72, 0.5);
    vec3 gcol = gdeep * (0.10 + 0.30 * max(dot(ng, L), 0.0)) + gold.rgb * 1.5 * studio(rg, lt) * gloss;
    gcol += gold.rgb * vec3(1.0, 0.62, 0.28) * molten * (0.25 + 0.85 * flow * flow) * (1.0 - 0.75 * c01 * c01);
    gcol += vec3(1.0, 0.9, 0.7) * audioReact * audioHigh * 0.5 * smoothstep(0.75, 1.0, flow);

    vec3 col = mix(gcol, cer * (1.0 - gone), inTile);

    // the well: darker, warmer and finally a soft gold core where cells drop below a few pixels
    float cellPx = 1.0 / px;
    float fine = smoothstep(2.5, 9.0, cellPx);
    float deep = smoothstep(0.0, 0.55, r);
    col *= mix(vec3(0.75, 0.62, 0.45), vec3(1.0), deep);
    vec3 core = gold.rgb * vec3(1.0, 0.8, 0.5) * (0.35 + 0.5 * molten);
    col = mix(core, col, fine);
    cover = mix(1.0, cover, fine);
    return vec4(col * dim, cover);
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float N = float(cellsAround);
    float present = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 m = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 touch = vec3(m + mouseDelta * 0.5, present);

    float z = ACC_zoomSpeed, sp = ACC_spinSpeed;
    vec4 top = tileLayer(uv, N, z, sp, 1.0, 0.0, touch);
    vec3 col = top.rgb;
    // a second, deeper sheet shows through the broken cells: slower, smaller, dimmer
    vec4 under = tileLayer(uv * 1.9 + vec2(0.07, -0.05), N, z * 0.55, -sp * 0.6 + 1.7, 1.0, 13.0, touch);
    vec3 below = under.rgb * under.a * underLayer * 0.30 * vec3(0.95, 0.74, 0.5);
    col += (1.0 - top.a) * below;

    col *= exposure;
    col *= 1.0 - 0.22 * dot(uv * 0.55, uv * 0.55);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
