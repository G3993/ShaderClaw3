/*{
  "DESCRIPTION": "The blue and white coffee cup as a pattern: overlapping scallops, each rimmed with a rolled paper lip and a crawling Greek key band, each holding a pleated fan (blue and white, grease gold or crinkled foil) that slowly folds shut and opens again to show the red hollow behind it. No lettering. Bass opens the fans, mids roll the rows, highs glint the foil; a touch folds the fans under the finger shut.",
  "CREDIT": "shader-line: front-to-back scallop lattice (seigaiha layout), box-SDF meander wrapped on arcs, accordion pleats in fan-angle space, analytic anti-aliasing. After Lu's swipe card 065B Greek Cup.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Deli"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "drift",      "LABEL": "Row Drift",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "rise",       "LABEL": "Rise",             "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.1, "GROUP": "Scene" },
    { "NAME": "scale",      "LABEL": "Scallops Across",  "TYPE": "float", "MIN": 1.0, "MAX": 7.0, "DEFAULT": 2.3,  "GROUP": "Scene" },
    { "NAME": "overlap",    "LABEL": "Row Spacing",      "TYPE": "float", "MIN": 0.35, "MAX": 0.95, "DEFAULT": 0.66, "GROUP": "Scene" },
    { "NAME": "flow",       "LABEL": "Wave Roll",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Scene" },
    { "NAME": "flowSpeed",  "LABEL": "Roll Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "keyCrawl",   "LABEL": "Key Crawl",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Cup" },
    { "NAME": "keyBand",    "LABEL": "Key Band Width",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Cup" },
    { "NAME": "fanSpeed",   "LABEL": "Fan Fold Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Cup" },
    { "NAME": "fanFold",    "LABEL": "Fan Fold Depth",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Cup" },
    { "NAME": "pleats",     "LABEL": "Pleats",           "TYPE": "float", "MIN": 6.0, "MAX": 30.0, "DEFAULT": 15.0, "GROUP": "Cup" },
    { "NAME": "goldAmount", "LABEL": "Grease Gold",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "Cup" },
    { "NAME": "foilAmount", "LABEL": "Foil Silver",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Cup" },
    { "NAME": "cupBlue",    "LABEL": "Cup Blue",         "TYPE": "color", "DEFAULT": [0.06, 0.12, 0.50, 1.0],      "GROUP": "Cup" },
    { "NAME": "paperColor", "LABEL": "Paper White",      "TYPE": "color", "DEFAULT": [0.93, 0.92, 0.87, 1.0],      "GROUP": "Cup" },
    { "NAME": "goldColor",  "LABEL": "Grease Gold Colour","TYPE": "color", "DEFAULT": [0.90, 0.60, 0.12, 1.0],     "GROUP": "Cup" },
    { "NAME": "hollowColor","LABEL": "Hollow Colour",    "TYPE": "color", "DEFAULT": [0.74, 0.03, 0.05, 1.0],      "GROUP": "Cup" },
    { "NAME": "redGlow",    "LABEL": "Red Hollow",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Cup" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",       "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.96, 0.90, 1.0],       "GROUP": "Light" },
    { "NAME": "shadowDepth","LABEL": "Shadow Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_drift (TIME * drift)
#define ACC_rise (TIME * rise)
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_keyCrawl (TIME * keyCrawl)
#define ACC_fanSpeed (TIME * fanSpeed)


// Stateless, single pass, 2D. Rows of overlapping discs; the lowest row whose disc holds the pixel is in front.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
#define BLUE  cupBlue.rgb
#define WHITE paperColor.rgb
#define GOLD  goldColor.rgb
#define RED   hollowColor.rgb

float h11(float n) { return fract(sin(n * 127.1 + 3.7) * 43758.5453); }
float h21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h21(i), h21(i + vec2(1.0, 0.0)), f.x), mix(h21(i + vec2(0.0, 1.0)), h21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
float seg(vec2 c, vec2 a, vec2 b) { vec2 q = abs(c - 0.5 * (a + b)) - 0.5 * abs(b - a) - 0.5; return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0); }

// Greek key, one hook per 8 units, 7 units tall (rows 0..6), stroke 1 unit; signed distance in units
float keySdf(vec2 c) {
    c.x = mod(c.x, 8.0);
    float d = seg(c, vec2(0.0, 0.0), vec2(0.0, 6.0));
    d = min(d, seg(c, vec2(8.0, 0.0), vec2(8.0, 6.0)));
    d = min(d, seg(c, vec2(0.0, 0.0), vec2(6.0, 0.0)));
    d = min(d, seg(c, vec2(6.0, 0.0), vec2(6.0, 4.0)));
    d = min(d, seg(c, vec2(2.0, 4.0), vec2(6.0, 4.0)));
    d = min(d, seg(c, vec2(2.0, 2.0), vec2(2.0, 4.0)));
    d = min(d, seg(c, vec2(2.0, 2.0), vec2(4.0, 2.0)));
    d = min(d, abs(c.y - 6.0) - 0.5);
    return d;
}

// one scallop: l = pixel relative to its centre, R radius, id hashes, px pixel size
vec3 scallop(vec2 l, float R, vec3 h, float dir, float px, float fold) {
    float rho = length(l) / R;
    float th = atan(l.y, l.x);
    float w = px / R;
    float bandIn = mix(0.90, 0.60, keyBand), rimIn = 0.925;
    float key = 0.72 + 0.34 * cos(th - 2.15);                 // key light from the upper left around the arc
    vec3 col;

    // pleated fan folding like a hand fan; outside its spread is the red hollow of the cup
    float spread = mix(1.0, 0.42, fold);
    float a = (th - 0.5 * PI) / (spread * 0.5 * PI);
    float np = pleats * spread * 0.5 + 2.0;                    // pleats stay the same paper: fewer show as it shuts
    float pa = a * np;
    float pw = w / max(rho, 0.05) / (spread * 0.5 * PI) * np;  // pixel footprint in pleat units
    float f = fract(pa);
    float pfade = smoothstep(0.7, 0.3, pw);
    float saw = mix(0.5, f, pfade);
    float flip = clamp(0.5 + 0.5 * sin(PI * pa) / max(pw * PI, 1e-4), 0.0, 1.0);   // alternate pleats, anti-aliased
    flip = mix(0.5, flip, pfade);
    float gW = smoothstep(h.x - 0.06, h.x + 0.06, goldAmount);
    float sW = smoothstep(h.y - 0.06, h.y + 0.06, foilAmount) * (1.0 - gW);
    vec3 stripe = mix(WHITE, BLUE, flip);
    float gn = vn(l / R * 5.0 + h.xy * 30.0);
    vec3 gold = mix(GOLD, GOLD * vec3(0.6889, 0.5, 0.3333), smoothstep(0.35, 0.8, gn)) * (0.9 + 0.5 * saw * saw);
    float cr = vn(vec2(pa * 1.6, rho * 15.0) + h.yz * 50.0) * 0.45 + vn(vec2(pa * 6.0, rho * 44.0) + 7.0) * 0.35 + 0.2 * saw;
    vec3 foil = vec3(0.80, 0.82, 0.86) * (0.16 + 1.3 * smoothstep(0.36, 0.62, cr)) * (1.0 + 0.5 * audioReact * audioHigh * smoothstep(0.6, 0.8, cr));
    vec3 fan = mix(mix(stripe, gold, gW), foil, sW);
    fan *= (0.50 + 0.62 * saw) * key;                          // each pleat runs from its shaded valley to its lit ridge
    fan *= 0.35 + 0.65 * smoothstep(0.05, 0.55, rho);          // the folds gather into shadow at the root
    vec3 hollow = RED * redGlow * (0.10 + 0.95 * smoothstep(0.05, 0.75, rho)) * (0.75 + 0.25 * key);
    float inFan = clamp(0.5 + (1.0 - abs(a)) * spread * 0.5 * PI * rho / w * 0.5, 0.0, 1.0);
    hollow *= 1.0 - 0.6 * smoothstep(1.35, 1.0, abs(a));       // the fan shades the hollow beside it
    col = mix(hollow, fan, inFan);

    // Greek key band along the arc
    float unit = (rimIn - bandIn) / 9.0;
    vec2 kc = vec2(-th * 0.5 * (rimIn + bandIn) / unit + dir * ACC_keyCrawl * 3.0 + h.z * 8.0, (rimIn - rho) / unit - 1.5);
    float kw = w / unit;
    float km = clamp(0.5 - keySdf(kc) / max(kw, 1e-4) * 0.5, 0.0, 1.0);
    km = mix(km, 0.42, smoothstep(0.5, 1.2, kw));
    vec3 band = mix(BLUE, WHITE, km) * key;
    band *= 0.80 + 0.20 * smoothstep(bandIn, bandIn + 0.06, rho);
    float inBand = clamp(0.5 + (rho - bandIn) / w * 0.5, 0.0, 1.0) * step(1e-3, keyBand);
    col *= 1.0 - 0.45 * (1.0 - inBand) * smoothstep(bandIn - 0.10, bandIn, rho);   // band lip shades the fan
    col = mix(col, band, inBand);

    // rolled paper lip
    float rt = clamp((rho - rimIn) / (1.0 - rimIn), 0.0, 1.0);
    vec3 rim = WHITE * (0.50 + 0.62 * sin(rt * PI * 0.85 + 0.25)) * key;
    rim += vec3(0.16) * smoothstep(0.25, 0.0, abs(rt - 0.42)) * smoothstep(0.2, 1.0, cos(th - 2.15));
    col = mix(col, rim, clamp(0.5 + (rho - rimIn) / w * 0.5, 0.0, 1.0));
    return col;
}

void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
    float px = 1.0 / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    float R = asp / (scale * 1.86) * 1.0;
    float sx = 1.86 * R, dy = overlap * R;

    float roll = flow * R * 0.42 * (1.0 + 0.2 * audioReact * audioMid);
    vec2 wp = p;
    wp.y += roll * sin(p.x * 1.15 / R + ACC_flowSpeed) + 0.4 * roll * sin(p.x * 0.47 / R - ACC_flowSpeed * 0.7 + 1.3) - ACC_rise * 0.06;
    vec2 m = (mousePos - 0.5) * vec2(asp, 1.0);
    vec2 mw = m;
    mw.y += roll * sin(m.x * 1.15 / R + ACC_flowSpeed) + 0.4 * roll * sin(m.x * 0.47 / R - ACC_flowSpeed * 0.7 + 1.3) - ACC_rise * 0.06;
    float press = touchReact * max(mouseDown, pinchHold);

    float jlo = ceil((wp.y - R) / dy);
    vec3 col = vec3(0.0);
    float shade = 1.0, hit = 0.0;
    for (int i = ZERO; i < 6; i++) {
        float j = jlo + float(i);
        float dir = mod(j, 2.0) * 2.0 - 1.0;
        float off = 0.5 * mod(j, 2.0) * sx + dir * ACC_drift * 0.05 * (0.6 + 0.8 * h11(j + 3.0));
        float ci = floor((wp.x - off) / sx + 0.5);
        vec2 c = vec2(ci * sx + off, j * dy);
        vec2 l = wp - c;
        float d = length(l) - R;
        if (d < 0.0) {
            vec3 h = vec3(h21(vec2(ci, j)), h21(vec2(ci + 17.0, j * 1.3 + 5.0)), h21(vec2(ci * 1.7, j + 41.0)));
            // each fan folds shut and opens on its own slow clock, a wave of it crossing the rows
            float ph = ACC_fanSpeed * (0.45 + 0.3 * h.z) + c.x * 0.9 + j * 1.7 + h.z * 3.0;
            float cyc = 0.5 + 0.5 * sin(ph + 0.6 * sin(ph));
            float fold = fanFold * cyc * cyc * (3.0 - 2.0 * cyc) * (1.0 - 0.6 * clamp(audioReact * audioBass, 0.0, 1.0));
            vec2 dmc = c - mw;
            fold = mix(fold, 1.0, clamp(press, 0.0, 1.0) * exp(-dot(dmc, dmc) / (1.3 * R * R)));
            col = scallop(l, R, h, dir, px, fold);
            hit = 1.0;
            break;
        }
        // contact shadow of the scallop in front
        shade *= 1.0 - shadowDepth * (1.0 - smoothstep(0.0, 0.17 * R, d));
    }
    col *= mix(1.0, shade, hit);

    col *= tint.rgb * 1.1;
    vec2 dm = p - m;
    col += press * exp(-dot(dm, dm) / 0.03) * 0.04 * tint.rgb;
    col *= exposure;
    col *= 1.0 - 0.28 * dot(p, p);
    col = mix(col, 0.72 + 0.28 * tanh((col - 0.72) / 0.28), step(0.72, col));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(max(col, 0.0), 1.0);
}
