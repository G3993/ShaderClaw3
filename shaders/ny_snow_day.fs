/*{
  "DESCRIPTION": "Snow Day: clean-cut snowbanks sweep in long nested curves, crumbled chunks along their rims, dark plowed lanes between them pressed with tyre tread. Snow keeps settling into the lanes until a plow front travels through and cuts them black again; flakes drift across the lens. Bass lifts the banks, highs glitter the crust, a touch presses a soft hollow into the snow.",
  "CREDIT": "shader-line / Shades of New York (card 079B Snow Day): ray-marched heightfield of plateau banks, voronoi chunk rims, chevron tread lanes, travelling plow-front snowfall cycle, cell snowflakes, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "Pattern", "Weather"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "drift",       "LABEL": "Glide Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.14, "GROUP": "Scene" },
    { "NAME": "morphSpeed",  "LABEL": "Re-curve Speed",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.18, "GROUP": "Scene" },
    { "NAME": "plowSpeed",   "LABEL": "Snowfall / Plow Cycle", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3, "GROUP": "Scene" },
    { "NAME": "bankHeight",  "LABEL": "Bank Height",      "TYPE": "float", "MIN": 0.15, "MAX": 1.2, "DEFAULT": 0.62, "GROUP": "Banks" },
    { "NAME": "bankWidth",   "LABEL": "Bank Width",       "TYPE": "float", "MIN": 0.15, "MAX": 0.7, "DEFAULT": 0.33, "GROUP": "Banks" },
    { "NAME": "curl",        "LABEL": "Curve",            "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Banks" },
    { "NAME": "spacing",     "LABEL": "Lane Spacing",     "TYPE": "float", "MIN": 1.0, "MAX": 3.0, "DEFAULT": 1.7,  "GROUP": "Banks" },
    { "NAME": "chunks",      "LABEL": "Rim Chunks",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Banks" },
    { "NAME": "snowColor",   "LABEL": "Snow Colour",      "TYPE": "color", "DEFAULT": [0.74, 0.80, 0.90, 1.0],      "GROUP": "Banks" },
    { "NAME": "tread",       "LABEL": "Tyre Tread",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Lanes" },
    { "NAME": "freshSnow",   "LABEL": "Fresh Snow In Lanes", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8, "GROUP": "Lanes" },
    { "NAME": "flakes",      "LABEL": "Falling Flakes",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Lanes" },
    { "NAME": "roadColor",   "LABEL": "Road Colour",      "TYPE": "color", "DEFAULT": [0.030, 0.036, 0.048, 1.0],   "GROUP": "Lanes" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.88, 1.0],       "GROUP": "Light" },
    { "NAME": "skyColor",    "LABEL": "Sky / Shade Colour", "TYPE": "color", "DEFAULT": [0.060, 0.115, 0.26, 1.0],  "GROUP": "Light" },
    { "NAME": "lightAngle",  "LABEL": "Light Angle",      "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.5, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camHeight",   "LABEL": "Camera Height",    "TYPE": "float", "MIN": 1.2, "MAX": 4.0, "DEFAULT": 2.1,  "GROUP": "Camera" },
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
#define ACC_plowSpeed (TIME * plowSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
vec2 hash22(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.xx + q.yz) * q.zy); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gMorph, gSwell, gTouch, gFade, gCycle;
vec2 gTouchXZ;

// lane space: x = across the lanes (1 unit per lane), y = along them
vec2 laneSpace(vec2 p) {
    vec2 q = vec2(0.42 * p.x + 0.91 * p.y, -0.91 * p.x + 0.42 * p.y);
    float w = curl * (0.85 * sin(q.y * 0.48 + gMorph) + 0.22 * sin(q.y * 1.15 - gMorph * 0.6 + 1.7));
    return vec2((q.x + w) / spacing, q.y);
}
float dent(vec2 p) { vec2 d = p - gTouchXZ; return gTouch * exp(-dot(d, d) * 1.6); }
float bank01(float f) { return smoothstep(bankWidth + 0.15, bankWidth - 0.03, f); }
float baseH(vec2 p) {
    vec2 ls = laneSpace(p);
    float f = abs(fract(ls.x) - 0.5) * 2.0;
    return bank01(f) * bankHeight * gSwell * (1.0 - 0.7 * dent(p));
}
float chunkField(vec2 p, out vec2 id) {
    vec2 ip = floor(p), fp = fract(p);
    float best = 0.0; id = ip;
    for (int j = ZERO - 1; j <= 1; j++) for (int i = ZERO - 1; i <= 1; i++) {
        vec2 g = vec2(float(i), float(j));
        vec2 o = hash22(ip + g);
        float size = 0.25 + 0.5 * o.x;
        vec2 d = g + o - fp;
        // blocky lumps: a rounded box rather than a ball
        float dd = length(vec2(d.x * (0.8 + 0.5 * o.y) + d.y * 0.25, d.y * (1.3 - 0.5 * o.y))) / size;
        float b = clamp(1.0 - dd * dd, 0.0, 1.0);
        b = sqrt(b) * (0.55 + 0.45 * o.y);                       // rounded lumps of different heights
        if (b > best) { best = b; id = ip + g; }
    }
    return best;
}
// how much new snow lies in the lane here, and the plow pile at the travelling front
void snowCover(vec2 ls, out float cover, out float pile) {
    float lane = floor(ls.x + 0.5);
    float c = fract(gCycle - ls.y * 0.035 * (mod(lane, 2.0) * 2.0 - 1.0) - hash11(lane + 4.0));
    cover = smoothstep(0.02, 0.7, c) * (1.0 - smoothstep(0.90, 0.99, c)) * freshSnow;
    pile = smoothstep(0.86, 0.93, c) * (1.0 - smoothstep(0.95, 1.0, c)) * freshSnow;
}
// detail height. mat.x = bank 0..1, mat.y = fresh cover, mat.z = tread relief, mat.w = chunk
float detailH(vec2 p, out vec4 mat) {
    vec2 ls = laneSpace(p);
    float f = abs(fract(ls.x) - 0.5) * 2.0;
    float scrape = (vnoise(vec2(ls.y * 9.0, f * 3.0)) - 0.5) * 0.035 + (vnoise(vec2(ls.y * 34.0, 2.0)) - 0.5) * 0.012 * gFade;
    float hn = bank01(f + scrape);
    float dn = dent(p);
    float H = bankHeight * gSwell;
    float h = hn * H * (1.0 - 0.7 * dn);
    // soft rise in the middle of the plateau, crumbled lumps along its rims
    float top = smoothstep(0.85, 1.0, hn);
    float rimM = top * smoothstep(bankWidth - 0.34, bankWidth - 0.08, f) * chunks * (1.0 - dn);
    vec2 id;
    float c1 = chunkField(p * 7.0, id);
    float pick = smoothstep(0.30, 0.55, hash21(id + 2.0));
    h += top * 0.03 * H * (1.0 - smoothstep(0.0, bankWidth, f));
    h += rimM * 0.15 * c1 * pick + top * 0.03 * vnoise(p * 9.0) + top * 0.012 * vnoise(p * 27.0) * gFade;
    // lane floor
    float floorM = 1.0 - smoothstep(0.0, 0.25, hn);
    float cover, pile;
    snowCover(ls, cover, pile);
    float lf = (f - bankWidth - 0.15) / max(1.0 - bankWidth - 0.15, 0.05);      // 0 at the bank foot, 1 lane centre
    float rut = 0.5 + 0.5 * cos(lf * PI * 5.0);
    float lug = 0.5 + 0.5 * sin(ls.y * 26.0 + (fract(ls.x) - 0.5) * 34.0 * sign(sin(lf * PI * 5.0)));
    float tr = rut * smoothstep(0.25, 0.75, lug) * tread * gFade;
    float relief = tr * (1.0 - 0.85 * cover);
    h += floorM * (0.035 * relief + 0.05 * cover * (0.6 + 0.4 * vnoise(p * 3.0)) + 0.14 * pile * (0.6 + 0.4 * vnoise(p * 8.0)));
    // touch: a pressed hollow with a small pushed-up lip
    vec2 td = p - gTouchXZ;
    h += gTouch * 0.07 * exp(-pow(length(td) * 1.25 - 1.0, 2.0) * 6.0) * (1.0 - floorM);
    mat = vec4(hn, max(cover, pile), relief, rimM * c1 * pick);
    return h;
}

float flakeLayer(vec2 uv, float scale, float t, float seed) {
    vec2 g = uv * scale + vec2(0.35 * t + 0.3 * sin(t * 0.37 + seed), t);
    vec2 ip = floor(g), fp = fract(g);
    vec2 h = hash22(ip + seed);
    vec2 c = 0.25 + 0.5 * h + 0.12 * vec2(sin(t * 1.3 + h.x * 20.0), 0.0);
    float r = 0.05 + 0.10 * h.y;
    return smoothstep(r, r * 0.25, length(fp - c)) * step(0.45, hash21(ip + seed + 3.0));
}

vec3 renderScene(vec2 fragCoord) {
    vec2 res = RENDERSIZE;
    vec2 uv = (2.0 * fragCoord - res) / res.y;
    gMorph = ACC_morphSpeed * 0.45;
    gSwell = 1.0 + 0.08 * audioReact * audioBass;
    gCycle = ACC_plowSpeed * 0.07;
    float travel = ACC_drift;
    vec3 ro = vec3(0.0, camHeight, 0.0);
    ro.xz += vec2(0.42, 0.91) * travel * 0.6 + vec2(0.91, -0.42) * (travel * 0.25 + 0.4 * sin(travel * 0.19));
    vec3 fw = normalize(vec3(0.10 + 0.05 * sin(travel * 0.11), -0.78, 1.0));
    vec3 rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw)), up = cross(fw, rt);
    vec3 rd = normalize(fw * 1.8 + rt * uv.x + up * uv.y);

    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 m = (2.0 * mousePos - 1.0) * vec2(res.x / res.y, 1.0);
    vec3 md = normalize(fw * 1.8 + rt * m.x + up * m.y);
    float mt = (ro.y - 0.6 * bankHeight) / max(-md.y, 0.05);
    gTouchXZ = ro.xz + md.xz * mt + mouseDelta * 6.0;
    gTouch = clamp(press, 0.0, 1.6) * 0.85;

    float topY = bankHeight * 1.35 + 0.15;
    float t = max((ro.y - topY) / max(-rd.y, 0.02), 0.0);
    float tMax = 28.0, tPrev = t; bool hit = false;
    for (int i = ZERO; i < 52; i++) {
        vec3 p = ro + rd * t;
        float d = p.y - baseH(p.xz);
        if (d < 0.002 * t) { hit = true; break; }
        tPrev = t;
        t += d * 0.42 + 0.005 * t;
        if (t > tMax) break;
    }
    vec3 skyRel = skyColor.rgb / vec3(0.060, 0.115, 0.26);     // both 1 at the defaults
    vec3 snowRel = snowColor.rgb / vec3(0.74, 0.80, 0.90);
    vec3 fogCol = vec3(0.020, 0.035, 0.065) * skyRel;
    if (!hit) return fogCol;
    float a = tPrev, b = t;
    for (int i = ZERO; i < 5; i++) {
        float mid = 0.5 * (a + b); vec3 p = ro + rd * mid;
        if (p.y - baseH(p.xz) < 0.0) b = mid; else a = mid;
    }
    t = 0.5 * (a + b);

    vec3 p = ro + rd * t;
    float e = 0.004 + 0.0018 * t;
    gFade = 1.0 / (1.0 + 0.012 * t * t);
    vec4 mat, mm;
    float h0 = detailH(p.xz, mat);
    float hx = detailH(p.xz + vec2(e, 0.0), mm);
    float hz = detailH(p.xz + vec2(0.0, e), mm);
    vec3 n = normalize(vec3(h0 - hx, e, h0 - hz));

    vec3 l = normalize(vec3(sin(lightAngle * 1.6), 0.40, cos(lightAngle * 1.6) * 0.8 - 0.1));
    float sh = 1.0, st = 0.05;
    vec3 sp = vec3(p.x, h0 + 0.02, p.z);
    for (int i = ZERO; i < 10; i++) {
        vec3 q = sp + l * st;
        float d = q.y - baseH(q.xz);
        sh = min(sh, 6.0 * d / st);
        st += clamp(d, 0.06, 0.35);
        if (sh < 0.02 || q.y > topY) break;
    }
    sh = clamp(sh, 0.0, 1.0);

    float snowM = clamp(smoothstep(0.02, 0.22, mat.x) + mat.y, 0.0, 1.0);
    vec3 snow = snowColor.rgb;
    // the plowed lane stays darker than the snow whatever hues are chosen
    vec3 LUMA = vec3(0.3, 0.55, 0.15);
    vec3 roadD = roadColor.rgb * min(1.0, 0.30 * dot(snow, LUMA) / max(dot(roadColor.rgb, LUMA), 1e-3));
    vec3 road = mix(roadD, vec3(0.20, 0.23, 0.29) * snowRel, mat.z * 0.8);   // packed snow left in the lugs
    vec3 alb = mix(road, snow, snowM);
    alb *= 0.90 + 0.10 * vnoise(p.xz * 14.0);

    // occlusion: the foot of each bank and the lane sit in the banks' shade
    float ao = mix(0.22, 1.0, smoothstep(0.0, 0.95, mat.x));
    ao = mix(ao, 1.0, 0.0) * (0.75 + 0.25 * n.y);
    float dif = max(dot(n, l), 0.0);
    vec3 key = tint.rgb * 2.0;
    vec3 sky = skyColor.rgb;
    vec3 col = alb * (dif * sh * key + sky * ao * (0.45 + 0.55 * n.y));
    // snow carries light inside itself: shadowed snow glows blue, lit edges go soft
    float wrap = clamp(dot(n, l) * 0.5 + 0.5, 0.0, 1.0);
    col += snow * vec3(0.08, 0.17, 0.42) * skyRel * snowM * wrap * (0.10 + 0.22 * sh);
    // glitter on the crust
    vec3 v = -rd, hv = normalize(l + v);
    vec2 gid = floor(p.xz * 60.0);
    vec2 gr = hash22(gid) - 0.5;
    vec3 gn = normalize(n + vec3(gr.x, 0.0, gr.y) * 1.2);
    float glit = pow(max(dot(gn, hv), 0.0), 120.0) * step(0.80, hash21(gid + 9.0)) * snowM * gFade;
    col += key * sh * glit * 2.0 * (1.0 + 1.5 * audioReact * audioHigh);
    col += key * sh * pow(max(dot(n, hv), 0.0), 18.0) * 0.06 * snowM;
    // wet black lane: a faint cold sheen
    col += sky * (1.0 - snowM) * pow(clamp(1.0 - dot(n, v), 0.0, 1.0), 4.0) * 0.5;

    col = mix(fogCol, col, exp(-t * t * 0.0030));
    return col;
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = vec4(renderScene(gl_FragCoord.xy), 1.0);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec3 col = texture(sceneBuf, uv).rgb;
        // flakes close to the lens: big, soft, slow; drawn at full resolution so they stay round
        vec2 fuv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
        float ft = ACC_plowSpeed * 0.9 + ACC_drift * 0.6;
        float fl = flakeLayer(fuv, 3.0, ft * 0.55, 1.0) * 0.55 + flakeLayer(fuv, 6.0, ft * 0.8, 7.0) * 0.45 + flakeLayer(fuv, 11.0, ft, 13.0) * 0.30;
        col += vec3(0.55, 0.65, 0.85) * (snowColor.rgb / vec3(0.74, 0.80, 0.90)) * fl * flakes * (0.6 + 0.5 * audioReact * audioMid);
        col *= exposure;
        vec2 c = uv - 0.5;
        col *= 1.0 - 0.55 * dot(c, c);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
