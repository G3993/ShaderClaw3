/*{
  "DESCRIPTION": "Grid Canyon: an endless aerial glide over a field of matte-black monolith blocks on a perfect grid. Every street is a thin sodium-orange line of light, one red diagonal avenue cuts across, towers slowly rise and sink, fog drifts between them. Bass swells the street light, highs sparkle the crossings; a touch raises the towers under the hand.",
  "CREDIT": "shader-line / Shades of New York swipe build (card V01). Grid DDA ray traversal of extruded boxes, analytic height fog, analytic line glow.",
  "CATEGORIES": ["Generator", "Shades of New York", "3D", "City"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "glideSpeed",   "LABEL": "Glide Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "towerHeight",  "LABEL": "Tower Height",      "TYPE": "float", "MIN": 0.0, "MAX": 1.6, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "growSpeed",    "LABEL": "Rise And Sink",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "streetWidth",  "LABEL": "Street Width",      "TYPE": "float", "MIN": 0.1, "MAX": 0.9, "DEFAULT": 0.6, "GROUP": "Scene" },
    { "NAME": "lineGlow",     "LABEL": "Street Lines",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Streets" },
    { "NAME": "avenueGlow",   "LABEL": "Diagonal Avenue",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Streets" },
    { "NAME": "trafficSpeed", "LABEL": "Traffic Pulses",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Streets" },
    { "NAME": "sodium",       "LABEL": "Street Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.52, 0.10, 1.0],       "GROUP": "Streets" },
    { "NAME": "avenueColor",  "LABEL": "Avenue Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.10, 0.06, 1.0],       "GROUP": "Streets" },
    { "NAME": "fogAmount",    "LABEL": "Fog",               "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Fog" },
    { "NAME": "fogDrift",     "LABEL": "Fog Drift",         "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Fog" },
    { "NAME": "touchReact",   "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "skyLight",     "LABEL": "Roof Light",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",     "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "camHeight",    "LABEL": "Camera Height",     "TYPE": "float", "MIN": 8.0, "MAX": 18.0, "DEFAULT": 11.0, "GROUP": "Camera" },
    { "NAME": "swaySpeed",    "LABEL": "Camera Sway",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.08, "GROUP": "Camera" },
    { "NAME": "dof",          "LABEL": "Depth Of Field",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3, "GROUP": "Camera" },
    { "NAME": "audioReact",   "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" },
    { "NAME": "renderScale",  "LABEL": "Render Scale",      "TYPE": "float", "MIN": 0.3, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Performance" }
  ],
  "PASSES": [
    { "TARGET": "sceneBuf", "WIDTH": "$WIDTH*$renderScale", "HEIGHT": "$HEIGHT*$renderScale", "FLOAT": true },
    { }
  ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_glideSpeed (TIME * glideSpeed)
#define ACC_growSpeed (TIME * growSpeed)
#define ACC_trafficSpeed (TIME * trafficSpeed)
#define ACC_fogDrift (TIME * fogDrift)
#define ACC_swaySpeed (TIME * swaySpeed)


// Pass 0: the city in linear HDR (alpha = distance). Last pass: depth of field, tone map.
// The city is a grid of boxes walked cell by cell (a 2D DDA), so the hit is exact and cheap.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const vec2 AVE_DIR = vec2(0.8480, 0.5300);      // the diagonal avenue, through the world origin
const vec2 AVE_N   = vec2(-0.5300, 0.8480);

float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float vnoise2(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
vec2 rot2(vec2 v, float a) { float c = cos(a), s = sin(a); return vec2(c * v.x - s * v.y, s * v.x + c * v.y); }

vec3 camRay(vec2 uv, out vec3 ro) {
    float sway = ACC_swaySpeed;
    vec2 tg = AVE_DIR * ACC_glideSpeed * 2.0 + AVE_N * (1.5 * sin(sway * 0.7) - 1.0);
    vec2 fw = rot2(AVE_DIR, -0.60 + 0.14 * sin(sway));
    ro = vec3(tg.x, 0.0, tg.y) - vec3(fw.x, 0.0, fw.y) * camHeight * 1.0 + vec3(0.0, camHeight, 0.0);
    vec3 f = normalize(vec3(tg.x, 1.2, tg.y) - ro);
    vec3 r = normalize(cross(f, vec3(0.0, 1.0, 0.0)));
    vec3 u = cross(r, f);
    return normalize(f * 2.3 + r * uv.x + u * uv.y);
}

vec2 gTouch;     // touched point on the ground
float gTouchAmt; // 0 when nobody touches

float cellH(vec2 c) {
    float r = hash21(c);
    float cl = 0.5 + 0.25 * (sin(c.x * 0.23 + 1.3 + 0.6 * sin(c.y * 0.11)) + sin(c.y * 0.19 + c.x * 0.07 + 4.0));                                  // districts: where the tall ones gather
    float ph = 0.5 + 0.5 * sin(6.2831 * r * 7.0 + ACC_growSpeed * (0.25 + 0.5 * fract(r * 57.31)));
    float rr = mix(r, ph, 0.45);                                           // each tower rises and sinks on its own clock
    float h = 0.18 + towerHeight * pow(rr, 2.2) * 8.5 * (0.12 + 1.0 * cl * cl);
    h *= 1.0 + 0.10 * audioReact * audioBass * cl;
    vec2 d = c + 0.5 - gTouch;
    h += gTouchAmt * 5.0 * exp(-dot(d, d) * 0.07) * (0.4 + 0.6 * r);
    float da = abs(dot(c + 0.5, AVE_N));
    h *= smoothstep(0.75, 1.5, da);                                        // the avenue is cut clear
    return min(h, camHeight - 1.5);
}

float trafficPulse(float s, float id) {
    float h = hash21(vec2(id, 3.7));
    float dirn = h > 0.5 ? 1.0 : -1.0;
    float ph = s * 0.42 * dirn + ACC_trafficSpeed * (1.2 + 1.6 * h) + h * 40.0;
    float comet = pow(0.5 + 0.5 * sin(ph), 6.0);
    return 0.6 + 0.25 * sin(ph * 0.37 + h * 9.0) + 1.3 * comet;
}

// light from the streets at a point: rgb glow of the orange grid and the red avenue
vec3 streetLight(vec3 p, float fp, float coreOn) {
    vec2 q = mod(p.xz + 1.5, 3.0) - 1.5;
    vec2 id = floor((p.xz + 1.5) / 3.0);
    float dx = length(vec2(q.x, p.y)), dz = length(vec2(q.y, p.y));
    float px = trafficPulse(p.z, id.x), pz = trafficPulse(p.x, id.y + 57.0);
    float w = max(0.03, fp);
    float core = ((1.0 - smoothstep(0.0, w, dx)) * px + (1.0 - smoothstep(0.0, w, dz)) * pz) * (0.03 / w) * coreOn;
    float halo = exp(-dx * 3.2) * px + exp(-dz * 3.2) * pz;
    float cross2 = exp(-length(vec3(q, p.y)) * 5.0) * (1.0 + 2.5 * audioReact * audioHigh);
    vec2 td = p.xz - gTouch;
    float boost = (1.0 + 0.6 * audioReact * audioBass) * (1.0 + 1.5 * gTouchAmt * exp(-dot(td, td) * 0.05));
    vec3 col = sodium.rgb * lineGlow * boost * (core * 9.0 + halo * 0.5 + cross2 * 2.0);

    float da = dot(p.xz, AVE_N), al = dot(p.xz, AVE_DIR);
    float d3 = length(vec2(da, p.y));
    float ap = 0.75 + 0.25 * sin(al * 0.3 - ACC_trafficSpeed * 2.0) + 0.9 * pow(0.5 + 0.5 * sin(al * 0.17 - ACC_trafficSpeed * 3.1), 8.0);
    float wa = max(0.06, fp);
    float acore = (1.0 - smoothstep(0.0, wa, abs(da))) * (0.06 / wa) * coreOn;
    col += avenueColor.rgb * avenueGlow * ap * (1.0 + 0.6 * audioReact * audioBass) * (acore * 16.0 + exp(-d3 * 1.1) * 1.1 + exp(-d3 * 0.35) * 0.18);
    return col;
}

vec4 renderScene(vec2 fragCoord) {
    vec2 uv = (2.0 * fragCoord - RENDERSIZE) / RENDERSIZE.y;
    vec3 ro; vec3 rd = camRay(uv, ro);

    // touch: where the finger's ray meets the ground
    gTouchAmt = touchReact * max(mouseDown, pinchHold);
    vec3 mo; vec3 md = camRay((2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0), mo);
    gTouch = (mo + md * (-mo.y / min(md.y, -0.05))).xz;

    float sw = streetWidth * 0.5, gap = 0.035;
    vec2 cell = floor(ro.xz), rdi = 1.0 / (abs(rd.xz) + 1e-5) * sign(rd.xz + 1e-6), stp = sign(rd.xz + 1e-6);
    vec2 tMaxv = (cell + 0.5 + 0.5 * stp - ro.xz) * rdi, tDelta = abs(rdi);
    float t0 = 0.0, tHit = 120.0; int kind = 0; vec3 n = vec3(0.0, 1.0, 0.0); float hh = 0.0; vec2 hc = cell; vec2 bmn = cell, bmx = cell;
    float tG = rd.y < 0.0 ? -ro.y / rd.y : 1e5;
    for (int i = ZERO; i < 80; i++) {
        float tExit = min(tMaxv.x, tMaxv.y);
        float h = cellH(cell);
        vec2 m = mod(cell, 3.0);
        vec2 lo = cell + mix(vec2(gap), vec2(sw), step(m, vec2(0.5)));
        vec2 hi = cell + 1.0 - mix(vec2(gap), vec2(sw), step(vec2(1.5), m));
        vec2 ta = (lo - ro.xz) * rdi, tb = (hi - ro.xz) * rdi;
        vec2 tn2 = min(ta, tb), tf2 = max(ta, tb);
        float tn = max(max(tn2.x, tn2.y), t0), tf = min(min(tf2.x, tf2.y), tExit);
        if (tn < tf && h > 0.03) {
            float yn = ro.y + rd.y * tn;
            if (yn <= h) {
                tHit = tn; kind = 1; hh = h; hc = cell; bmn = lo; bmx = hi;
                n = tn2.x > tn2.y ? vec3(-stp.x, 0.0, 0.0) : vec3(0.0, 0.0, -stp.y);
                break;
            }
            float tTop = (h - ro.y) / min(rd.y, -1e-4);
            if (tTop <= tf) { tHit = tTop; kind = 2; hh = h; hc = cell; bmn = lo; bmx = hi; n = vec3(0.0, 1.0, 0.0); break; }
        }
        if (tG <= tExit) { tHit = tG; kind = 3; break; }
        t0 = tExit;
        if (tMaxv.x < tMaxv.y) { tMaxv.x += tDelta.x; cell.x += stp.x; } else { tMaxv.y += tDelta.y; cell.y += stp.y; }
    }
    if (kind == 0) tHit = min(tG, 120.0);

    vec3 p = ro + rd * tHit;
    float fp = tHit * 1.1 / (RENDERSIZE.y * 2.3);          // pixel footprint in world units
    vec3 keyDir = normalize(vec3(0.55, 0.62, -0.35));
    vec3 keyCol = vec3(1.0, 0.72, 0.5) * skyLight;
    vec3 col;
    if (kind == 3 || kind == 0) {
        float gfp = fp / max(-rd.y, 0.15);
        float asph = 0.6 + 0.4 * vnoise2(p.xz * 9.0);
        col = vec3(0.010, 0.009, 0.008) * asph + streetLight(vec3(p.x, 0.0, p.z), gfp, 1.0) * (0.5 + 0.5 * asph);
    } else {
        float rnd = hash21(hc + 3.1);
        vec2 e2 = min(p.xz - bmn, bmx - p.xz);
        float fade = exp(-tHit * 0.04);
        float grain = vnoise2(p.xz * 14.0) * 0.6 + vnoise2(p.xz * 47.0) * 0.4;
        vec3 base = vec3(0.020, 0.019, 0.020) * (0.7 + 0.6 * rnd);
        if (kind == 2) {
            float edge = 1.0 - smoothstep(0.0, 0.05 + fp, min(e2.x, e2.y));
            float lit = max(dot(n, keyDir), 0.0);
            col = base * (0.6 + 0.8 * grain * fade) * (keyCol * lit * 2.2 + vec3(0.25, 0.28, 0.34) * skyLight);
            col += base * edge * keyCol * 1.2;
            col += streetLight(p, fp, 0.0) * 0.05;
        } else {
            float lit = max(dot(n, keyDir), 0.0);
            float along = abs(n.x) > 0.5 ? p.z : p.x;
            float streak = 0.75 + 0.5 * vnoise2(vec2(along * 26.0, p.y * 1.3)) * fade;
            float eTop = 1.0 - smoothstep(0.0, 0.06 + fp, hh - p.y);
            col = base * streak * (keyCol * lit * 1.6 + vec3(0.10, 0.11, 0.14) * skyLight * (0.4 + 0.6 * p.y / (hh + 0.01)));
            col += base * eTop * keyCol * 0.8;
            // the streets light the walls from below
            vec3 pl = p + n * 0.12;
            col += streetLight(pl, fp, 0.0) * (0.42 * streak) * vec3(0.9, 0.8, 0.75);
            col *= 0.55 + 0.45 * smoothstep(0.0, 0.6, p.y);   // contact darkening at the foot
        }
    }

    // fog: exponential in height, patchy, lit orange from the streets below
    float b = 0.32;
    float od = 0.055 * fogAmount * exp(-b * ro.y) * (1.0 - exp(-b * rd.y * tHit)) / (b * rd.y - 1e-4) * 1.5;
    vec2 drift = vec2(ACC_fogDrift * 0.6, ACC_fogDrift * 0.25);
    float tA = clamp((2.2 - ro.y) / min(rd.y, -1e-3), 0.0, tHit), tB = clamp((5.0 - ro.y) / min(rd.y, -1e-3), 0.0, tHit);
    vec2 pa = (ro + rd * tA).xz, pb = (ro + rd * tB).xz;
    float patchA = vnoise2(pa * 0.14 + drift) * 0.65 + vnoise2(pa * 0.37 - drift * 1.7) * 0.35;
    float patchB = vnoise2(pb * 0.09 - drift * 0.8 + 31.0);
    float cover = smoothstep(0.25, 0.8, patchA) * smoothstep(0.0, 1.5, tHit - tA) + 0.6 * smoothstep(0.35, 0.85, patchB) * smoothstep(0.0, 2.0, tHit - tB);
    od *= 0.35 + 1.6 * cover;
    od += 0.003 * fogAmount * tHit;
    float trans = exp(-od);
    float low = exp(-max(p.y, 0.0) * 0.25);
    vec3 fogCol = mix(vec3(0.075, 0.058, 0.05), sodium.rgb * 0.10 * (0.4 + 0.6 * lineGlow) + vec3(0.04, 0.03, 0.026), 0.55 * low)
                  * (1.0 + 0.25 * audioReact * audioBass);
    col = col * trans + fogCol * (1.0 - trans);

    // the red avenue as a beam of light in the haze (closest approach of the view ray to the avenue line)
    vec3 A = vec3(AVE_DIR.x, 0.0, AVE_DIR.y);
    vec3 nn = cross(rd, A);
    float dl = abs(dot(ro, nn)) / max(length(nn), 1e-4);
    float tc = dot(cross(-ro, A), nn) / max(dot(nn, nn), 1e-6);
    float vis = smoothstep(-1.5, 0.5, tHit - tc);
    col += avenueColor.rgb * avenueGlow * vis * (0.012 / (dl * dl + 0.02) + 0.05 * exp(-dl * 1.2)) * (0.35 + 0.65 * min(fogAmount, 1.5))
           * (1.0 + 0.5 * audioReact * audioBass);
    return vec4(col, tHit);
}

void main() {
    if (PASSINDEX == 0) {
        gl_FragColor = renderScene(gl_FragCoord.xy);
    } else {
        vec2 uv = isf_FragNormCoord;
        vec4 c0 = texture(sceneBuf, uv);
        float focusT = texture(sceneBuf, vec2(0.5, 0.45)).a;
        float coc = clamp(abs(c0.a - focusT) / max(focusT, 1.0) - 0.12, 0.0, 1.0) * dof * 7.0;
        vec3 acc = c0.rgb; float wsum = 1.0;
        vec2 px = 1.0 / RENDERSIZE;
        float a0 = ign(gl_FragCoord.xy) * 6.2831;
        for (int i = ZERO; i < 10; i++) {
            float fi = float(i) + 0.5;
            float rr = sqrt(fi / 10.0) * coc, an = a0 + fi * 2.39996;
            vec4 s = texture(sceneBuf, uv + vec2(cos(an), sin(an)) * rr * px);
            float w = smoothstep(0.0, 1.0, coc);
            acc += s.rgb * w; wsum += w;
        }
        vec3 col = acc / wsum * exposure * 1.25;
        vec2 v = uv - 0.5;
        col *= 1.0 - 0.45 * dot(v, v);
        col = pow(aces(col), vec3(1.0 / 2.2));
        col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
        gl_FragColor = vec4(col, 1.0);
    }
}
