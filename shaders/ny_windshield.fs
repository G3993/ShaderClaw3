/*{
  "DESCRIPTION": "Windshield: rain on taxi glass with the avenue's lights melted into bokeh behind it. Beads sit and slide in stick-slip runs, each one a tiny lens holding the street upside down; a wiper sweeps through and the rain grows back; a Flute knob bends the glass into slow sinuous ribs that repeat the lights like poured glass. Bass swells the bokeh, highs glint the beads, a finger wipes the glass clear.",
  "CREDIT": "shader-line / Shades of New York (cards 075A + 075B Windshield): cell bokeh field, lens-drop refraction, analytic wiper with time-since-wiped regrowth, fluted-glass refraction ribs, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Weather", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "rainSpeed",   "LABEL": "Rain Run Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "rainAmount",  "LABEL": "Rain Amount",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Scene" },
    { "NAME": "dropSize",    "LABEL": "Bead Size",        "TYPE": "float", "MIN": 0.5, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "trafficSpeed","LABEL": "Traffic Crawl",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "City" },
    { "NAME": "mood",        "LABEL": "Warm Night / Cold Blue", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.22, "GROUP": "City" },
    { "NAME": "defocus",     "LABEL": "Defocus",          "TYPE": "float", "MIN": 0.2, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "City" },
    { "NAME": "lightDensity","LABEL": "Lights",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "City" },
    { "NAME": "flute",       "LABEL": "Fluted Glass",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Glass" },
    { "NAME": "fluteFlow",   "LABEL": "Flute Flow Speed", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Glass" },
    { "NAME": "ribs",        "LABEL": "Rib Count",        "TYPE": "float", "MIN": 2.0, "MAX": 12.0, "DEFAULT": 7.0,  "GROUP": "Glass" },
    { "NAME": "wiperAmount", "LABEL": "Wiper",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Glass" },
    { "NAME": "wiperSpeed",  "LABEL": "Wiper Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Glass" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tailColor",   "LABEL": "Tail Light Colour","TYPE": "color", "DEFAULT": [1.0, 0.07, 0.03, 1.0],        "GROUP": "Light" },
    { "NAME": "lampColor",   "LABEL": "Street Lamp Colour","TYPE": "color", "DEFAULT": [1.0, 0.42, 0.06, 1.0],       "GROUP": "Light" },
    { "NAME": "headColor",   "LABEL": "Headlight Colour", "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.46, 1.0],        "GROUP": "Light" },
    { "NAME": "coldColor",   "LABEL": "Cold Light Colour","TYPE": "color", "DEFAULT": [0.16, 0.42, 1.0, 1.0],        "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_rainSpeed (TIME * rainSpeed)
#define ACC_trafficSpeed (TIME * trafficSpeed)
#define ACC_fluteFlow (TIME * fluteFlow)
#define ACC_wiperSpeed (TIME * wiperSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
vec2 hash22(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.xx + q.yz) * q.zy); }
float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// colour of one light: every light crosses from the warm night to the cold-blue palette at its own point of the Mood knob
vec3 lightColour(float h, float kind) {
    vec3 red = tailColor.rgb, amber = lampColor.rgb, cream = headColor.rgb;
    vec3 warm = mix(amber, cream, smoothstep(0.35, 0.8, h));
    warm = mix(warm, red, max(kind, smoothstep(0.45, 0.25, h)));
    // ice is the cold light paled toward white, the cab roof light sits between lamp and headlight
    vec3 steel = coldColor.rgb, ice = mix(steel, vec3(1.0), vec3(0.524, 0.759, 0.6)), cab = mix(amber, cream, vec3(0.5, 0.632, 0.05));
    vec3 cold = mix(steel, ice, smoothstep(0.3, 0.75, h));
    cold = mix(cold, cab, max(kind * 0.85, smoothstep(0.80, 0.92, h)));
    float k = smoothstep(-0.2, 0.2, mood * 1.4 - 0.2 - fract(h * 7.31));
    return mix(warm, cold, k);
}

// the air, the mist and the glints take their colour from the lights (dim and pale versions of the inputs)
vec3 hazeWarm() { return 0.2 * mix(tailColor.rgb, lampColor.rgb, vec3(0.0, 0.3, 1.0)); }
vec3 hazeCold() { return coldColor.rgb * vec3(0.075, 0.107, 0.12); }
vec3 paleCold(vec3 k) { return mix(coldColor.rgb, vec3(1.0), k); }

// one layer of out-of-focus lights. p: picture coords, cell: grid size, rad: disc radius, band: (centre y, half height)
vec3 bokehLayer(vec2 p, float cell, float rad, vec2 band, float seed, float kind, vec2 stretch, float swell) {
    vec2 g = p / (cell * stretch);
    vec2 ip = floor(g), fp = fract(g);
    vec3 acc = vec3(0.0);
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 o = vec2(float(i), float(j));
        vec2 id = ip + o;
        vec2 h = hash22(id + seed);
        float hh = hash21(id * 1.7 + seed + 4.1);
        vec2 c = o + 0.5 + (h - 0.5) * 0.62;
        float cy = (id.y + c.y - o.y) * cell * stretch.y;
        float inBand = exp(-pow((cy - band.x) / band.y, 2.0));
        float on = smoothstep(1.0 - lightDensity * inBand, 1.0 - lightDensity * inBand + 0.12, hh + 0.05);
        if (on < 0.002) continue;
        vec2 d = (fp - c) * cell * stretch;
        d /= stretch;                                   // streaks: long discs
        float r = rad * (0.65 + 0.7 * h.x) * swell;
        float dist = length(d);
        float disc = smoothstep(r, r * 0.72, dist);
        float rim = 0.8 + 0.4 * smoothstep(r * 0.45, r * 0.9, dist);     // brighter edge of a bokeh disc
        float halo = 0.22 * exp(-dist * dist / (r * r * 5.0));
        float bright = (0.30 + 0.7 * hh) * 0.0034 / (r * r + 0.0022);
        acc += lightColour(fract(hh * 13.7 + h.y), kind) * (disc * rim + halo) * bright * on;
    }
    return acc;
}

// the avenue: lamps above, a band of tail-lights, and their long reflections on the wet road
vec3 city(vec2 p, float blur) {
    float tr = ACC_trafficSpeed;
    float swell = 1.0 + 0.10 * audioReact * audioBass;
    vec3 col = vec3(0.0);
    col += bokehLayer(p + vec2(tr * 0.020, 0.0), 0.36, 0.075 * blur, vec2(0.38, 0.55), 11.0, 0.0, vec2(1.0), swell) * 0.80;
    col += bokehLayer(p + vec2(-tr * 0.045, 0.0), 0.25, 0.050 * blur, vec2(-0.16, 0.20), 37.0, 0.75, vec2(1.0), swell) * 1.15;
    col += bokehLayer(p + vec2(tr * 0.075, 0.0), 0.21, 0.034 * blur, vec2(-0.22, 0.13), 59.0, 0.2, vec2(1.0), swell) * 1.0;
    col += bokehLayer(p + vec2(-tr * 0.045, 0.0), 0.25, 0.040 * blur, vec2(-0.66, 0.30), 37.0, 0.75, vec2(1.0, 2.6), swell) * 0.42;
    // night air: a low warm/cool haze around the tail-light band, near black above
    vec3 hazeC = mix(hazeWarm(), hazeCold(), smoothstep(0.1, 0.9, mood));
    col += hazeC * (0.16 * exp(-pow((p.y + 0.2) / 0.4, 2.0)) + 0.012);
    return col;
}

// round beads on a grid: returns xy = lens offset (towards centre), z = coverage, w = glint
vec4 beads(vec2 p, float scale, float seed, float amount, float sizeMul) {
    vec2 g = p * scale;
    vec2 ip = floor(g), fp = fract(g);
    vec2 h = hash22(ip + seed);
    float hh = hash21(ip + seed * 1.3 + 9.0);
    float grow = smoothstep(hh * 0.85, hh * 0.85 + 0.25, amount);     // each bead arrives at its own moment
    float r = (0.13 + 0.25 * h.x * h.y) * sizeMul * (0.35 + 0.65 * grow);
    r = min(r, 0.46);
    vec2 c = 0.5 + (h - 0.5) * (1.0 - 2.0 * r);
    vec2 d = fp - c; d.y *= 0.9;
    float dist = length(d);
    float m = smoothstep(r, r * 0.78, dist) * grow;
    vec2 gl = d - vec2(-0.32, 0.36) * r;
    float glint = smoothstep(r * 0.24, 0.0, length(gl)) * m;
    return vec4(d / max(r, 0.001) * m, m, glint);
}

// sliding runs: a fat bead creeping down each column in stick-slip, leaving a wet track above it
vec4 runs(vec2 p, float t, float amount, out float track) {
    float cols = 3.2;
    vec2 g = vec2(p.x * cols, p.y);
    float ci = floor(g.x);
    float h = hash11(ci + 3.7), h2 = hash11(ci * 1.9 + 21.0);
    float rate = 0.10 + 0.22 * h;
    float ph = t * rate + h2 * 13.0;
    float slide = ph + 0.145 * sin(2.0 * PI * ph);                    // slow in, slip, slow out
    float period = 2.6 + 1.6 * h2;
    float yy = (p.y + slide * period * 0.55) / period;
    float k = floor(yy);
    float fy = fract(yy);                                             // 0 at the bead, increasing upward
    float hk = hash21(vec2(ci, k));
    float present = smoothstep(1.0 - amount * 0.75, 1.0 - amount * 0.75 + 0.15, hk + 0.1);
    float cx = 0.5 + (hash21(vec2(ci, k) + 5.5) - 0.5) * 0.5 + 0.03 * sin(fy * period * 9.0 + h * 40.0);
    float r = (0.045 + 0.03 * hk) * dropSize;
    vec2 d = vec2((fract(g.x) - cx) / cols * 2.0, (fy - 0.06) * period);
    d.y *= mix(1.0, 0.72, smoothstep(0.0, -r, -d.y));                 // teardrop: longer above
    float dist = length(d);
    float m = smoothstep(r, r * 0.80, dist) * present;
    float w = r * (0.55 - 0.45 * smoothstep(0.0, 0.8, fy));
    track = smoothstep(w, w * 0.4, abs(d.x)) * smoothstep(0.0, 0.03, d.y) * (1.0 - smoothstep(0.25, 0.95, fy)) * present;
    vec2 gl = d - vec2(-0.3, 0.38) * r;
    float glint = smoothstep(r * 0.22, 0.0, length(gl)) * m;
    return vec4(d / max(r, 0.001) * m, m, glint);
}

void main() {
    vec2 res = RENDERSIZE;
    float asp = res.x / res.y;
    vec2 p = (2.0 * gl_FragCoord.xy - res) / res.y;                    // y -1..1
    float bassSw = audioReact * audioBass, highSw = audioReact * audioHigh;

    // ---- fluted glass: slow sinuous ribs, narrowing toward the right like glass seen at an angle ----
    float fl = flute;
    float px = p.x / asp;
    float rc = ribs * (px * (1.0 + 0.22 * px)) * 0.5
             + (0.20 + 0.25 * fl) * sin(p.y * 2.3 + ACC_fluteFlow * 0.6 + px * 1.7)
             + 0.07 * sin(p.y * 5.1 - ACC_fluteFlow * 0.41 + 1.3);
    float rs = sin(2.0 * PI * rc), rcs = cos(2.0 * PI * rc);
    vec2 ribOff = vec2(-rs * 0.09, rcs * 0.035 * sin(p.y * 2.3 + ACC_fluteFlow * 0.6)) * fl;
    float ribFold = smoothstep(0.55, 1.0, rcs);                        // the creased side of each rib
    float ribEdge = pow(clamp(0.5 - 0.5 * rcs, 0.0, 1.0), 700.0) + 0.5 * pow(clamp(0.5 + 0.5 * sin(2.0 * PI * rc + 0.9), 0.0, 1.0), 1200.0) + 0.05 * pow(clamp(0.5 - 0.5 * rcs, 0.0, 1.0), 12.0);   // thin bright lips

    // ---- wiper: an eased arc from the lower left; glass behind it is clear and the rain grows back ----
    vec2 piv = vec2(-0.78 * asp, -1.22);
    vec2 wv = p - piv;
    float wr = length(wv), wa = atan(wv.y, wv.x);
    float a0 = 0.16, a1 = 1.34;
    float u = clamp((wa - a0) / (a1 - a0), 0.0, 1.0);
    float sInv = acos(1.0 - 2.0 * u) / PI;                             // inverse of the cosine ease
    float cyc = fract(ACC_wiperSpeed * 0.40);
    float up = 0.20, down = 0.40;
    float tu = up * sInv, td = up + (down - up) * (1.0 - sInv);
    float sinceU = fract(cyc - tu), sinceD = fract(cyc - td);
    float since = min(sinceU, sinceD) / (0.40 * max(wiperSpeed, 0.03)); // seconds since the blade passed here
    float reach = smoothstep(0.42, 0.52, wr) * smoothstep(2.05 * asp * 0.62 + 0.9, 2.05 * asp * 0.62 + 0.8, wr)
                * smoothstep(0.0, 0.03, u) * smoothstep(1.0, 0.97, u);
    reach *= wiperAmount;
    float regrow = 1.0 - exp(-since / 5.0);
    float wet = mix(1.0, regrow, reach);
    float smear = reach * exp(-since / 0.9);                           // fresh streaks right behind the blade
    // blade position now
    float sw = cyc < up ? cyc / up : (cyc < down ? 1.0 - (cyc - up) / (down - up) : 0.0);
    float ang = a0 + (a1 - a0) * (0.5 - 0.5 * cos(PI * sw));
    vec2 bd = vec2(cos(ang), sin(ang));
    float along = dot(wv, bd), across = dot(wv, vec2(-bd.y, bd.x));
    float bladeLen = smoothstep(0.30, 0.42, along) * smoothstep(2.05 * asp * 0.62 + 0.92, 2.05 * asp * 0.62 + 0.86, along);
    float blade = smoothstep(0.13, 0.06, abs(across) + 0.03 * along / (1.0 + along)) * bladeLen * wiperAmount;
    float arm = smoothstep(0.016, 0.006, abs(across + 0.03)) * smoothstep(0.0, 0.1, along) * smoothstep(1.3, 1.2, along) * wiperAmount;

    // ---- touch: the finger demists a patch; beads there shrink away and the street sharpens ----
    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec2 md = p - mp - mouseDelta * 2.0;
    float wipe = clamp(press, 0.0, 2.0) * exp(-dot(md, md) * 5.0);
    wet *= 1.0 - clamp(wipe, 0.0, 1.0) * 0.96;
    float amount = rainAmount * wet;

    // ---- rain ----
    float t = ACC_rainSpeed * 3.0;
    float track;
    vec4 run = runs(vec2(px * asp * 0.5 + 0.5, p.y), t, amount, track);
    float keep = 1.0 - clamp(track * 1.5 + run.z, 0.0, 1.0);           // tracks sweep the small beads away
    vec4 b1 = beads(p, 4.6 / dropSize, 1.0, amount * keep, 1.25);
    vec4 b2 = beads(p + 3.1, 15.0 / dropSize, 17.0, amount * keep, 1.0);
    vec4 b3 = beads(p + 7.7, 47.0 / dropSize, 31.0, amount * keep * 0.9, 0.8);
    float cover = clamp(run.z + b1.z + b2.z, 0.0, 1.0);
    float small = b3.z * (1.0 - cover);
    vec2 lens = run.xy + b1.xy * (1.0 - run.z) + b2.xy * (1.0 - run.z) * (1.0 - b1.z);
    vec2 lensS = b3.xy * 0.02 * (1.0 - cover);
    float glint = run.w + b1.w + b2.w * 0.8 + b3.w * 0.6;

    // ---- look through the glass ----
    float mist = wet * (0.5 + 0.5 * rainAmount);
    float blur = defocus * (1.0 + 0.35 * mist) * (1.0 - 0.45 * clamp(wipe, 0.0, 1.0));
    vec2 q = p + ribOff + vec2(0.0, track * 0.03);
    // inside a bead the street is a small, sharp, upside-down picture
    // a bead is a wide-angle lens: the whole avenue, small and upside down
    vec2 qd = mix(q - lensS, vec2(-lens.x * 1.1, -lens.y * 0.75 - 0.12) + q * vec2(0.35, 0.12), cover);
    vec3 col = city(qd, mix(blur, 1.5 * defocus, cover)) * (1.0 + 1.6 * cover);
    // bead body: darker rim, brighter belly
    float rimD = dot(lens, lens);
    col *= mix(1.0, 0.25 + 1.2 * (1.0 - clamp(rimD, 0.0, 1.0)), cover);
    col *= 1.0 + small * (0.5 - 1.1 * dot(lensS, lensS) * 600.0 * 0.5);
    col *= 1.0 - 0.35 * track * (1.0 - cover);
    // mist veil on unwiped glass
    vec3 veil = mix(hazeWarm() * vec3(0.225, 0.343, 0.5), hazeCold() * vec3(0.667, 0.4, 0.333), smoothstep(0.1, 0.9, mood));
    col = col * (1.0 - 0.15 * mist) + veil * mist * 0.25;
    // glints: the street's lights caught on each bead
    vec3 glintC = mix(headColor.rgb * vec3(1.0, 0.975, 1.196), paleCold(vec3(0.702, 0.828, 0.0)), smoothstep(0.1, 0.9, mood));
    col += glintC * glint * (0.55 + 1.4 * highSw) * (0.5 + 0.5 * vnoise(p * 3.0 + 4.0));

    // fluted glass shading: creases darken, lips catch a cold highlight
    vec3 lipC = mix(paleCold(vec3(0.398, 0.391, 0.0)) * 0.85, paleCold(vec3(0.286, 0.569, 0.0)), smoothstep(0.0, 1.0, mood));
    col *= 1.0 - fl * 0.62 * ribFold;
    col += lipC * fl * ribEdge * (0.25 + 0.75 * (0.5 + 0.5 * sin(p.y * 3.0 + rc * 2.0))) * (1.0 + 0.6 * bassSw);

    // wiper smear: fine arcs left in the film right behind the blade
    float arcs = 0.5 + 0.5 * sin(wr * 55.0 + 3.0 * vnoise(vec2(wr * 20.0, 1.0)));
    col *= 1.0 + smear * (0.14 * arcs - 0.04);
    col += veil * smear * arcs * 0.5;
    // blade and arm
    col = mix(col, vec3(0.006, 0.006, 0.008), clamp(blade * 0.96 + arm * 0.9, 0.0, 1.0));
    col += lipC * 0.10 * smoothstep(0.012, 0.0, abs(across - 0.03)) * bladeLen * wiperAmount;

    // dashboard shadow along the bottom, soft vignette
    col *= smoothstep(-1.02, -0.80, p.y - 0.03 * sin(p.x * 1.3));
    vec2 vc = gl_FragCoord.xy / res - 0.5;
    col *= 1.0 - 0.7 * dot(vc, vc);

    col *= exposure * (1.0 + 0.10 * bassSw);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
