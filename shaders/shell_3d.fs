/*{
  "DESCRIPTION": "Shell 3D - a raymarched spiral shell built from tiled, studded whorls, hollow with an open mouth, drawn in graphite tones or a pearl gradient",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "spin",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": -3.0, "MAX": 3.0 },
    { "NAME": "turns",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "detail", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "studs",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "color",  "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "grain",  "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

float gT;

float hash(float n) { return fract(sin(n * 127.1) * 43758.5453); }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

// the shell: a tapering cone whose radius is modulated along a helix into whorls,
// then cut into tiles and studs, hollowed, and opened at the top
float map(vec3 p) {
    p.xy *= rot(0.35);
    p.xz *= rot(gT * 0.3 * spin);
    float y = p.y;
    float s = clamp((y + 1.6) / 2.9, 0.0, 1.2);
    float r = length(p.xz);
    float th = atan(p.z, p.x);
    float R = 0.04 + 0.85 * pow(s, 1.4);

    float h = log(s * 8.0 + 0.35) * 2.2 * turns + th / 6.2832;
    float w = fract(h);
    float b = 0.5 - 0.5 * cos(6.2832 * w);
    float rad = R * (0.78 + 0.25 * pow(b, 0.6)) * (1.0 + 0.03 * energy * sin(gT * 1.5 + h * 2.0));

    float ta = fract(h * 28.0);
    float g = smoothstep(0.0, 0.1, ta) * smoothstep(1.0, 0.9, ta);
    float wb = fract(w * 2.0);
    float g2 = smoothstep(0.0, 0.12, wb) * smoothstep(1.0, 0.88, wb);
    rad += detail * R * 0.035 * g * g2;

    float st = smoothstep(0.28, 0.16, length(vec2(ta - 0.5, wb - 0.5))) * step(0.4, hash(floor(h * 2.0) + seed));
    rad += studs * R * 0.04 * st;

    float d = abs(r - rad) - 0.015 - 0.01 * s;
    d = max(d, y - 1.3 + 0.25 * sin(th + 1.0));
    d = max(d, -(y + 1.62));
    return d * 0.45;
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uvc = (gl_FragCoord.xy - 0.5 * R) / R.y;
    gT = TIME * speed;

    vec3 ro = vec3(0.0, 0.0, 5.5);
    vec3 rd = normalize(vec3(uvc, -1.5));

    // paper ground
    vec3 bg = vec3(0.93, 0.92, 0.90) * (1.0 - 0.25 * smoothstep(0.3, 1.0, length(uvc)));
    vec3 c = bg;

    float tt = 3.0, d = 1.0;
    for (int i = 0; i < 96; i++) {
        d = map(ro + rd * tt);
        if (d < 0.0015 || tt > 9.0) break;
        tt += d;
    }

    if (d < 0.01) {
        vec3 pos = ro + rd * tt;
        vec2 e = vec2(0.003, -0.003);
        vec3 n = normalize(e.xyy * map(pos + e.xyy) + e.yyx * map(pos + e.yyx) +
                           e.yxy * map(pos + e.yxy) + e.xxx * map(pos + e.xxx));
        float diff = max(dot(n, normalize(vec3(-0.5, 0.7, 0.6))), 0.0);
        float ao = clamp(0.3 + 0.7 * map(pos + n * 0.08) / (0.08 * 0.45), 0.0, 1.0);
        float fres = pow(1.0 - max(dot(n, -rd), 0.0), 2.0);
        // graphite wash, or a pearl gradient that shifts with height and view angle
        vec3 graphite = mix(vec3(0.10, 0.10, 0.12), vec3(0.96, 0.95, 0.93), (0.18 + 0.82 * diff) * ao);
        vec3 pearl = (0.62 + 0.38 * cos(6.2832 * (pos.y * 0.35 + fres * 0.6 + vec3(0.0, 0.33, 0.67))))
                   * (0.35 + 0.75 * diff) * ao;
        c = mix(graphite, pearl, color);
        c = mix(c, vec3(0.08), 0.5 * fres);
    }

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
