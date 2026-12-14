/*{
  "DESCRIPTION": "Curtain Wall: a pattern of twisting glass towers. Bulging panes of blue glass, gridded with mullions, each carry their own small reflected skyline and drifting cloud; between them weave ribbons of gold-lit floors. Everything rises slowly and the reflections slide across the glass. Bass swells the bulge and the gold, highs switch on windows; a touch dents the glass under the hand.",
  "CREDIT": "shader-line / Shades of New York swipe build (card 048B). 2D ogee tiling from paired sine boundaries, bulge normals with an analytic reflected sky and block skyline, lit ribbon shading.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "riseSpeed",   "LABEL": "Rise Speed",         "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "twist",       "LABEL": "Twist (0 = flat wall)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Scene" },
    { "NAME": "breathe",     "LABEL": "Breathing Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",               "TYPE": "float", "MIN": 0.4, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "lean",        "LABEL": "Lean",               "TYPE": "float", "MIN": -0.6, "MAX": 0.6, "DEFAULT": 0.14, "GROUP": "Scene" },
    { "NAME": "skyline",     "LABEL": "Reflected Skyline",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Glass" },
    { "NAME": "slideSpeed",  "LABEL": "Reflection Slide",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Glass" },
    { "NAME": "mullions",    "LABEL": "Mullion Grid",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Glass" },
    { "NAME": "bulge",       "LABEL": "Glass Bulge",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Glass" },
    { "NAME": "glassColor",  "LABEL": "Glass Blue",         "TYPE": "color", "DEFAULT": [0.10, 0.34, 0.85, 1.0],      "GROUP": "Glass" },
    { "NAME": "goldBand",    "LABEL": "Gold Ribbons",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Gold" },
    { "NAME": "goldGlow",    "LABEL": "Gold Glow",          "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Gold" },
    { "NAME": "goldColor",   "LABEL": "Window Gold",        "TYPE": "color", "DEFAULT": [1.0, 0.48, 0.05, 1.0],       "GROUP": "Gold" },
    { "NAME": "lightSpeed",  "LABEL": "Windows On And Off", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Gold" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "dusk",        "LABEL": "Day To Dusk",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Light" },
    { "NAME": "skyColor",    "LABEL": "Reflected Sky",      "TYPE": "color", "DEFAULT": [0.13, 0.36, 0.85, 1.0],      "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_riseSpeed (TIME * riseSpeed)
#define ACC_breathe (TIME * breathe)
#define ACC_slideSpeed (TIME * slideSpeed)
#define ACC_lightSpeed (TIME * lightSpeed)


// One flat pass. Column boundaries are sine curves with alternating phase, so the space between two neighbours
// swells and pinches: each swelling is a pane of bulged glass, each boundary carries a ribbon of gold floors.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float KY = 2.3;      // how fast the boundaries wave along the tower

float hash11(float x) { return fract(sin(x * 127.1 + 3.7) * 43758.5453); }
float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float vnoise2(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm2(vec2 p) { return 0.5 * vnoise2(p) + 0.3 * vnoise2(p * 2.1 + 5.0) + 0.2 * vnoise2(p * 4.3 + 11.0); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gAmp;
float bound(float i, float y) { return i + gAmp * sin(KY * y + i * PI); }

// what the glass reflects: sky, cloud, and a small block skyline with lit windows. e is roughly -1..1.
vec3 reflected(vec2 e, float seed, float blur) {
    // the day sky is one input colour: the zenith is the same hue, deeper (no fixed blue)
    vec3 zen = mix(0.43 * pow(skyColor.rgb, vec3(2.2)), vec3(0.05, 0.03, 0.18), dusk);
    vec3 hor = mix(skyColor.rgb, vec3(1.0, 0.42, 0.12), dusk);
    vec3 sky = mix(hor, zen, smoothstep(-0.45, 0.55, e.y));
    float cl = fbm2(e * vec2(1.6, 4.2) + vec2(ACC_slideSpeed * 0.12 + seed * 9.0, seed * 3.0));
    sky = mix(sky, mix(vec3(1.0), vec3(1.0, 0.72, 0.55), dusk), smoothstep(0.58, 0.85, cl) * 0.4 * smoothstep(-0.5, 0.2, e.y));
    // skyline: blocks of hashed height, one tall spire per pane
    float bx = e.x * 4.2 + seed * 31.0;
    float ci = floor(bx), cf = fract(bx);
    float hh = hash11(ci * 1.37 + 5.0);
    float tall = smoothstep(0.80, 0.95, hash11(ci * 0.71 + seed));
    float top = -0.40 + 0.45 * hh + 0.65 * tall;
    float halfw = mix(0.46, 0.5, hh) - 0.30 * tall * smoothstep(top - 0.5, top, e.y);     // spires taper
    float inB = (1.0 - smoothstep(halfw - blur * 3.0, halfw + blur * 3.0, abs(cf - 0.5))) * (1.0 - smoothstep(top - blur, top + blur, e.y));
    vec2 wc = vec2(cf * 4.0, e.y * 16.0);
    vec2 wid = floor(wc) + ci * 7.0;
    float wh = hash21(wid);
    float on = smoothstep(0.35, 0.65, 0.5 + 0.5 * sin(ACC_lightSpeed * (0.3 + 0.9 * wh) + wh * 50.0)) * step(0.45, wh);
    on = max(on, 0.5 * audioReact * audioHigh * smoothstep(0.7, 0.95, hash21(wid + 3.3)));
    vec2 wf = abs(fract(wc) - 0.5);
    float win = (1.0 - smoothstep(0.26, 0.36, wf.x)) * (1.0 - smoothstep(0.24, 0.36, wf.y)) / (1.0 + blur * 30.0);
    vec3 bcol = skyColor.rgb * mix(vec3(0.046, 0.042, 0.059), vec3(0.154, 0.167, 0.188), hh) * mix(1.0, 0.6, dusk);   // towers: the sky's hue in shade
    bcol = mix(bcol, bcol + sky * 0.35, smoothstep(top - 0.6, top, e.y) * 0.6);          // tops catch the sky
    bcol += goldColor.rgb * win * on * (1.6 + 1.2 * dusk) * goldGlow;
    return mix(sky, bcol, inB * skyline);
}

void main() {
    vec2 res = RENDERSIZE;
    float scale = 2.1 / zoom;
    vec2 uv = (2.0 * gl_FragCoord.xy - res) / res.y;
    float px = scale * 2.0 / res.y;
    float cl = cos(lean), sl = sin(lean);
    vec2 p = vec2(cl * uv.x - sl * uv.y, sl * uv.x + cl * uv.y) * scale;
    p.y += ACC_riseSpeed * 0.25;
    p.x += 0.5;

    float swell = audioReact * audioBass;
    gAmp = twist * (0.37 + 0.035 * sin(ACC_breathe * 0.8) + 0.01 * swell);

    // touch
    float touchAmt = touchReact * max(mouseDown, pinchHold);
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec2 tp = vec2(cl * muv.x - sl * muv.y, sl * muv.x + cl * muv.y) * scale + vec2(0.5, ACC_riseSpeed * 0.25);
    vec2 dt = p - tp; float td = dot(dt, dt);
    float tfall = touchAmt * exp(-td * 5.0);

    // which pane: between boundary i and i + 1
    float i0 = floor(p.x);
    float i = i0 - step(p.x, bound(i0, p.y)) + step(bound(i0 + 1.0, p.y), p.x);
    float Lb = bound(i, p.y), Rb = bound(i + 1.0, p.y);
    float wd = Rb - Lb;
    float dL = p.x - Lb, dR = Rb - p.x;
    float d = min(dL, dR);
    float side = dL < dR ? -1.0 : 1.0;
    // slope of the nearer boundary, to turn horizontal distance into true distance
    float bi = dL < dR ? i : i + 1.0;
    float slope = gAmp * KY * cos(KY * p.y + bi * PI);
    float cs = 1.0 / sqrt(1.0 + slope * slope);
    float dTrue = d * cs;

    float bw = goldBand * 0.115 * (1.0 + 0.10 * swell);                       // half width of the gold ribbon
    float phi = KY * p.y + i * PI + 0.5 * PI;
    float j = floor((phi + PI) / (2.0 * PI));
    float t = (phi - 2.0 * PI * j) / PI;                                      // -1..1 along the pane, 0 at its widest
    float seed = hash21(vec2(i, j));

    // --- glass pane
    float inner = max(wd - 2.0 * bw / cs, 0.02);
    float s = clamp(((dL - bw / cs) / inner) * 2.0 - 1.0, -1.0, 1.0);
    float tt = t * mix(0.0, 1.0, smoothstep(0.0, 0.3, twist));
    vec2 nxy = vec2(s * 0.88, tt * 0.62) * bulge;
    nxy += tfall * dt * 5.0;                                                  // the hand dents the glass
    float nz = sqrt(max(1.0 - dot(nxy, nxy), 0.04));
    vec3 n = normalize(vec3(nxy, nz));
    float fre = pow(clamp(1.0 - n.z, 0.0, 1.0), 2.5);
    vec2 e = nxy * 1.15 + vec2(0.0, 0.12) + 0.10 * vec2(sin(ACC_slideSpeed * 0.31 + seed * 6.0), sin(ACC_slideSpeed * 0.23 + seed * 4.0))
             + vec2(ACC_slideSpeed * 0.05, 0.0) + mouseDelta * tfall * 4.0;
    float blur = px / max(inner, 0.05) * 1.3;
    vec3 glass = reflected(e, seed, blur);
    glass = mix(glass, glass * glassColor.rgb * 2.6, 0.5) * 0.85;
    glass *= 1.0 - 0.55 * smoothstep(0.35, 1.0, length(nxy));          // panes darken toward their rims
    glass += mix(vec3(1.0), skyColor.rgb / max(max(skyColor.r, skyColor.g), max(skyColor.b, 0.05)), 0.5) * pow(fre, 3.0) * 0.5;
    // sun glint riding the curve of each pane
    vec3 hv = normalize(vec3(-0.35, 0.55, 0.76));
    glass += mix(vec3(1.0, 0.96, 0.9), vec3(1.0, 0.7, 0.4), dusk) * pow(max(dot(n, hv), 0.0), 70.0) * 1.6;
    // mullions follow the bulge: evenly spaced on the curved surface, crowding toward the edges
    float sg = asin(clamp(s * 0.94, -1.0, 1.0)) / 1.25 * 3.5;
    float vy = (p.y + 0.10 * s * s) * 6.5;
    float lw = 0.035;
    float mv = 1.0 - smoothstep(lw, lw + px * 5.0 / max(inner, 0.08), 0.5 - abs(fract(sg) - 0.5));
    float mh = 1.0 - smoothstep(lw, lw + px * 9.0, 0.5 - abs(fract(vy) - 0.5));
    float mull = max(mv * (1.0 - 0.5 * smoothstep(0.7, 1.0, abs(s))), mh) * mullions;
    glass = mix(glass, glass * 0.22 + vec3(0.02, 0.03, 0.06), mull * 0.85);
    // panes of slightly different tint
    float paneH = hash21(vec2(floor(sg) + i * 13.0, floor(vy)));
    glass *= 0.86 + 0.28 * paneH;
    glass *= 0.45 + 0.55 * smoothstep(0.0, 0.10, (dTrue - bw));            // shade into the frame
    glass = mix(glass, vec3(0.02, 0.03, 0.06), smoothstep(0.90, 0.97, abs(t)) * 0.85);   // a dark joint where one pane ends and the next begins
    glass *= 1.0 + 0.5 * tfall;

    // --- gold ribbon, centred on the boundary curve
    float sb = side * dTrue / max(bw, 1e-3);                                   // -1..1 across the ribbon (two panes share it)
    float across = clamp(dTrue / max(bw, 1e-3), 0.0, 1.0);
    float tube = sqrt(max(1.0 - across * across, 0.0));
    float along = p.y + 0.06 * sb;
    vec2 gc = vec2(sb * 1.5 + 0.5 * bi, along * 9.0);
    vec2 gid = floor(gc) + vec2(bi * 9.0, 0.0);
    float gh = hash21(gid);
    float lit = 0.35 + 0.95 * smoothstep(0.2, 0.9, 0.5 + 0.5 * sin(ACC_lightSpeed * (0.25 + 0.6 * gh) + gh * 40.0));
    vec2 gf = abs(fract(gc) - 0.5);
    float slab = smoothstep(0.38, 0.47, gf.y);
    float post = smoothstep(0.42, 0.48, gf.x);
    vec3 gold = goldColor.rgb * goldGlow * (1.0 + 0.35 * swell) * lit * (0.12 + 0.75 * tube * tube) * (1.0 - 0.85 * max(slab, post * 0.25)) * 1.1;
    gold += vec3(1.0, 0.85, 0.55) * goldGlow * pow(tube, 8.0) * 0.12 * lit;
    gold *= 1.0 + 1.2 * tfall;
    // bright metal lip where ribbon meets glass
    float lip = (1.0 - smoothstep(0.0, px * 1.5 + 0.006, abs(dTrue - bw))) * step(0.01, goldBand);
    vec3 lipCol = mix(vec3(0.9, 0.75, 0.5), goldColor.rgb, 0.8) * (0.5 + 0.8 * goldGlow);

    float inBand = 1.0 - smoothstep(bw - px, bw + px, dTrue);
    vec3 col = mix(glass, gold, inBand);
    col = mix(col, lipCol, lip * 0.45);
    // gold light spilling onto the edge of the glass
    col += goldColor.rgb * goldGlow * goldBand * 0.22 * exp(-max(dTrue - bw, 0.0) * 16.0) * (1.0 - inBand) * (1.0 + swell);

    col *= exposure;
    vec2 vg = isf_FragNormCoord - 0.5;
    col *= 1.0 - 0.45 * dot(vg, vg);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
