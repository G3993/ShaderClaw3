/*{
  "DESCRIPTION": "Slush: a macro field of sinuous grey snow ridges crusted with road salt, terraced flanks falling into cold blue melt. The camera glides along the ridges while their S-curves slowly re-bend; a Thaw knob floods the troughs with meltwater. Bass breathes the ridge height, highs glint the salt crystals, a touch melts a pool where the finger is.",
  "CREDIT": "shader-line / Shades of New York (card 073B Slush): ray-marched heightfield, voronoi salt crystals with faceted glints, contour strata, heightfield soft shadow, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Weather"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "drift",       "LABEL": "Glide Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "morphSpeed",  "LABEL": "Re-bend Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "ridgeHeight", "LABEL": "Ridge Height",     "TYPE": "float", "MIN": 0.2, "MAX": 1.4, "DEFAULT": 0.85, "GROUP": "Scene" },
    { "NAME": "curl",        "LABEL": "S-Curve",          "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "spacing",     "LABEL": "Ridge Spacing",    "TYPE": "float", "MIN": 0.7, "MAX": 2.6, "DEFAULT": 1.15,  "GROUP": "Scene" },
    { "NAME": "crust",       "LABEL": "Salt Crust",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Slush" },
    { "NAME": "strata",      "LABEL": "Flank Strata",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Slush" },
    { "NAME": "thaw",        "LABEL": "Thaw (Meltwater)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.12, "GROUP": "Slush" },
    { "NAME": "blueDepth",   "LABEL": "Blue In The Deep", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Slush" },
    { "NAME": "slushColor",  "LABEL": "Slush Colour",     "TYPE": "color", "DEFAULT": [0.105, 0.125, 0.165, 1.0],   "GROUP": "Slush" },
    { "NAME": "saltColor",   "LABEL": "Salt Colour",      "TYPE": "color", "DEFAULT": [0.62, 0.66, 0.72, 1.0],      "GROUP": "Slush" },
    { "NAME": "meltColor",   "LABEL": "Melt Colour",      "TYPE": "color", "DEFAULT": [0.010, 0.060, 0.26, 1.0],    "GROUP": "Slush" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [0.86, 0.92, 1.0, 1.0],       "GROUP": "Light" },
    { "NAME": "skyColor",    "LABEL": "Sky Colour",       "TYPE": "color", "DEFAULT": [0.10, 0.15, 0.25, 1.0],      "GROUP": "Light" },
    { "NAME": "lightAngle",  "LABEL": "Light Angle",      "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": -0.45, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camHeight",   "LABEL": "Camera Height",    "TYPE": "float", "MIN": 1.2, "MAX": 4.0, "DEFAULT": 1.9,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale", "LABEL": "Render Scale",     "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_drift (TIME * drift)
#define ACC_morphSpeed (TIME * morphSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
vec2 hash22(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.xx + q.yz) * q.zy); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// per-frame globals
float gMorph, gSwell, gTouch, gFade;
vec2 gTouchXZ;

// 0 in the trough, 1 on the crest
float ridge01(vec2 p) {
    vec2 q = vec2(0.80 * p.x - 0.60 * p.y, 0.60 * p.x + 0.80 * p.y);
    float w = curl * (0.52 * sin(q.y * 0.80 + gMorph) + 0.17 * sin(q.y * 1.9 - gMorph * 0.7 + q.x * 0.35));
    float r = (q.x + w) / spacing;
    float f = abs(fract(r) - 0.5) * 2.0;           // 0 at crest line, 1 at trough
    f = sqrt(f * f + 0.006);
    float hn = pow(clamp(1.0 - f, 0.0, 1.0), 1.25);
    hn *= 0.80 + 0.26 * vnoise(q * vec2(0.9, 0.55) + 3.0);
    return hn;
}
float meltDent(vec2 p) { vec2 d = p - gTouchXZ; return gTouch * exp(-dot(d, d) * 0.55); }
float baseH(vec2 p) {
    float hn = ridge01(p);
    return hn * ridgeHeight * gSwell * (1.0 - 0.75 * meltDent(p));
}
// voronoi salt crystals: returns bump 0..1, writes the cell id
float crystals(vec2 p, out vec2 id) {
    vec2 ip = floor(p), fp = fract(p);
    float best = 0.0; id = ip;
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 g = vec2(float(i), float(j));
        vec2 o = hash22(ip + g);
        float size = 0.22 + 0.5 * o.x * o.y;
        float d = length(g + o - fp) / size;
        float b = clamp(1.0 - d, 0.0, 1.0);
        b = min(b * 1.8, 0.75 + 0.25 * b);         // flat-topped facet
        if (b > best) { best = b; id = ip + g; }
    }
    return best;
}
float detailH(vec2 p, out float hn, out float cr, out vec2 id) {
    hn = ridge01(p);
    float dent = meltDent(p);
    float h = hn * ridgeHeight * gSwell * (1.0 - 0.75 * dent);
    float crest = smoothstep(0.34, 0.80, hn) * crust * (1.0 - dent);
    // strata: contour terraces on the flanks, fading under the crust and in the deep
    float flank = smoothstep(0.03, 0.25, hn) * (1.0 - 0.8 * smoothstep(0.5, 0.95, hn));
    h += strata * flank * 0.024 * sin(hn * 46.0 + 2.0 * vnoise(p * 2.0));
    h += 0.03 * (vnoise(p * 6.0) - 0.5);
    float c1 = crystals(p * 8.0, id);
    float big = smoothstep(0.25, 0.45, hash21(id + 3.1));
    float gr = vnoise(p * 46.0) * vnoise(p * 19.0 + 5.0);      // packed granules
    cr = crest * c1 * big;
    h += crest * (0.075 * c1 * big + 0.05 * gr * gFade);
    // granular snow all the way down the flank, thinning into the deep
    h += smoothstep(0.05, 0.5, hn) * 0.022 * gr * gFade;
    return h;
}

vec3 renderScene(vec2 fragCoord) {
    vec2 res = RENDERSIZE;
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    gMorph = ACC_morphSpeed * 0.5;
    gSwell = 1.0 + 0.07 * audioReact * audioBass;
    float travel = ACC_drift;
    // camera glides along the ridge direction, with a slow sideways arc
    vec3 ro = vec3(0.0, camHeight, 0.0);
    ro.xz += vec2(0.60, 0.80) * travel + vec2(0.80, -0.60) * 0.5 * sin(travel * 0.21);
    vec3 fw = normalize(vec3(0.25 + 0.06 * sin(travel * 0.13), -0.80, 1.0));
    vec3 rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw)), up = cross(fw, rt);
    vec3 rd = normalize(fw * 1.9 + rt * uv.x + up * uv.y);

    // touch: where the finger's ray meets the snow
    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 m = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 md = normalize(fw * 1.9 + rt * m.x + up * m.y);
    float mt = (ro.y - 0.4 * ridgeHeight) / max(-md.y, 0.05);
    gTouchXZ = ro.xz + md.xz * mt + mouseDelta * 6.0;
    gTouch = clamp(press, 0.0, 1.6) * 0.85;

    float topY = ridgeHeight * 1.2 + 0.12;
    float t = max((ro.y - topY) / max(-rd.y, 0.02), 0.0);
    float tMax = 26.0; bool hit = false;
    float tPrev = t;
    for (int i = ZERO; i < 40; i++) {
        vec3 p = ro + rd * t;
        float d = p.y - baseH(p.xz);
        if (d < 0.003 * t) { hit = true; break; }
        tPrev = t;
        t += d * 0.62 + 0.006 * t;
        if (t > tMax) break;
    }
    if (hit) {   // refine between the last two samples
        float a = tPrev, b = t;
        for (int i = ZERO; i < 4; i++) {
            float mid = 0.5 * (a + b); vec3 p = ro + rd * mid;
            if (p.y - baseH(p.xz) < 0.0) b = mid; else a = mid;
        }
        t = 0.5 * (a + b);
    }
    vec3 skyRel = skyColor.rgb / vec3(0.10, 0.15, 0.25);   // 1 at the default: fog, fill, rim and the sky in the water all follow it
    vec3 fogCol = vec3(0.012, 0.022, 0.045) * skyRel;
    if (!hit) return fogCol;

    vec3 p = ro + rd * t;
    float hn, cr; vec2 id;
    float e = 0.004 + 0.0016 * t;
    gFade = 1.0 / (1.0 + 0.02 * t * t);   // fine granules fade with distance instead of aliasing
    float h0 = detailH(p.xz, hn, cr, id);
    float hnx, crx; vec2 idx;
    float hx = detailH(p.xz + vec2(e, 0.0), hnx, crx, idx);
    float hz = detailH(p.xz + vec2(0.0, e), hnx, crx, idx);
    vec3 n = normalize(vec3(h0 - hx, e, h0 - hz));

    // meltwater level: thaw knob plus a pool under the finger
    float dent = meltDent(p.xz);
    float level = ridgeHeight * (0.42 * thaw + 0.45 * dent) - 0.02;
    float wet = smoothstep(level + 0.03, level - 0.01, h0);

    vec3 l = normalize(vec3(sin(lightAngle * 1.5), 0.42, cos(lightAngle * 1.5) * 0.7 - 0.1));
    // soft shadow along the heightfield
    float sh = 1.0; float st = 0.05;
    vec3 sp = vec3(p.x, h0 + 0.02, p.z);
    for (int i = ZERO; i < 9; i++) {
        vec3 q = sp + l * st;
        float d = q.y - baseH(q.xz);
        sh = min(sh, 7.0 * d / st);
        st += clamp(d, 0.07, 0.4);
        if (sh < 0.02 || q.y > topY) break;
    }
    sh = clamp(sh, 0.0, 1.0);

    float crest = smoothstep(0.34, 0.80, hn) * clamp(crust, 0.0, 1.0);
    vec3 LUMA = vec3(0.3, 0.55, 0.15);
    vec3 salt = saltColor.rgb;
    // the slush body stays darker than its salt crust whatever hues are chosen
    vec3 slate = slushColor.rgb * min(1.0, 0.45 * dot(salt, LUMA) / max(dot(slushColor.rgb, LUMA), 1e-3));
    vec3 deep = meltColor.rgb;
    float deepM = pow(clamp(1.0 - hn * 1.7, 0.0, 1.0), 1.5) * clamp(blueDepth, 0.0, 2.0);
    vec3 alb = mix(slate, salt, crest * (0.55 + 0.45 * cr));
    alb = mix(alb, deep * 1.3, clamp(deepM * 0.8, 0.0, 1.0));
    // strata bands darken slightly
    alb *= 0.86 + 0.14 * sin(hn * 46.0 + 2.0 * vnoise(p.xz * 2.0)) * strata * (1.0 - crest);

    float ao = 0.10 + 0.90 * smoothstep(0.0, 0.85, hn);
    float dif = max(dot(n, l), 0.0);
    float wrap = max(dot(n, l) * 0.5 + 0.5, 0.0);
    vec3 key = tint.rgb * 2.1;
    vec3 col = alb * (dif * sh * key + skyColor.rgb * ao * (0.35 + 0.65 * n.y));
    // light carried through the packed snow into the troughs: the blue glow of the reference
    col += deep * deepM * (0.45 + 0.8 * wrap * (0.35 + 0.65 * sh)) * (1.0 + 0.5 * audioReact * audioMid);
    // back rim from the opposite side
    col += alb * vec3(0.20, 0.30, 0.48) * skyRel * pow(max(dot(n, normalize(vec3(-l.x, 0.25, -l.z))), 0.0), 2.0) * 0.35 * ao;

    // salt glints: each crystal has its own facet tilt
    vec3 v = -rd;
    vec2 fr = hash22(id + 11.7) - 0.5;
    vec3 fn = normalize(n + vec3(fr.x, 0.0, fr.y) * 1.3 * step(0.02, cr));
    vec3 hv = normalize(l + v);
    float spec = pow(max(dot(fn, hv), 0.0), 90.0) * cr;
    float spec2 = pow(max(dot(n, hv), 0.0), 24.0) * 0.10 * (0.3 + crest);
    float fade = 1.0 / (1.0 + 0.02 * t * t);
    col += key * sh * (spec * 2.2 * fade * (1.0 + 1.2 * audioReact * audioHigh) + spec2);

    // meltwater: flat, dark, glossy, with slow ripples (wider and livelier around a touch)
    if (wet > 0.001) {
        vec2 tp = p.xz - gTouchXZ;
        float ring = sin(length(tp) * 14.0 - ACC_drift * 9.0 - TIME * 1.5) * exp(-length(tp) * 1.6) * gTouch;
        vec2 rp = p.xz * 5.0;
        vec3 wn = normalize(vec3((vnoise(rp + gMorph * 1.3) - 0.5) * 0.10 + ring * 0.25 * tp.x, 1.0,
                                 (vnoise(rp.yx - gMorph * 1.1 + 9.0) - 0.5) * 0.10 + ring * 0.25 * tp.y));
        float fre = 0.04 + 0.96 * pow(clamp(1.0 - dot(wn, v), 0.0, 1.0), 5.0);
        vec3 refl = reflect(rd, wn);
        vec3 sky = mix(vec3(0.02, 0.05, 0.10), vec3(0.30, 0.42, 0.62), smoothstep(0.0, 0.9, refl.y)) * skyRel * 0.8;
        float wspec = pow(max(dot(wn, hv), 0.0), 260.0) * 3.0;
        float depth = clamp((level - h0) / (0.25 * ridgeHeight + 0.01), 0.0, 1.0);
        vec3 water = mix(col * 0.55, deep * 0.5, depth * 0.8) + sky * fre + key * wspec * sh;
        col = mix(col, water, wet);
    }

    col = mix(fogCol, col, exp(-t * t * 0.0042));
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
