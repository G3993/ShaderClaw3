/*{
  "DESCRIPTION": "Ring Body \u2014 a human figure built from cross-section rings of dots that vibrate and ripple from feet to head, on gray",
  "CATEGORIES": [
    "Generator",
    "Audio Reactive"
  ],
  "ISFVSN": "2",
  "INPUTS": [
    {
      "NAME": "vibration",
      "LABEL": "Vibration",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "speed",
      "LABEL": "Speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "harmonic",
      "LABEL": "Ring harmonic",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 14.0
    },
    {
      "NAME": "travel",
      "LABEL": "Wave up body",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "dotSize",
      "LABEL": "Dot size",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.8,
      "MAX": 4.0
    },
    {
      "NAME": "audioAmount",
      "LABEL": "Audio drive",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "bgColor",
      "LABEL": "Background",
      "TYPE": "color",
      "DEFAULT": [
        0.62,
        0.62,
        0.62,
        1.0
      ]
    },
    {
      "NAME": "inkColor",
      "LABEL": "Rings",
      "TYPE": "color",
      "DEFAULT": [
        0.06,
        0.06,
        0.06,
        1.0
      ]
    }
  ],
  "CREDIT": "Gelso / ShaderClaw"
}*/
#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
#endif


// p, e = (center, radii) are in pixels of the original 685x1200 scan
float ring(vec2 p, vec4 e, float tilt, float notch, float id, float aa) {
    float reach = max(e.z, e.w) + 30.0;
    if (abs(p.y - e.y) > reach || abs(p.x - e.x) > e.z + 30.0) return 0.0;

    float h = clamp((1140.0 - e.y) / 1065.0, 0.0, 1.0);     // 0 feet, 1 head
    float seed = fract(sin(id * 12.9898) * 43758.5453);
    float level = IMG_NORM_PIXEL(audioFFT, vec2(0.02 + h * 0.6, 0.5)).r * audioAmount;
    float amp = vibration * (1.0 + 3.0 * level);
    float t = TIME * speed;

    // a slow swell climbing from the feet, mixed with each ring's own phase
    float phase = mix(seed * 6.2831, -h * 16.0, travel);
    float swell = sin(t * 4.0 + phase);
    float env = 0.6 + 0.4 * swell;
    float shimmer = sin(t * (17.0 + 9.0 * seed) + seed * 40.0);
    float breathe = 1.0 + 0.09 * amp * swell;
    float lift = 2.5 * amp * shimmer;
    float modeN = floor(harmonic + 0.5);

    vec2 d = p - e.xy - vec2(0.0, lift);
    float c = cos(tilt), s = sin(tilt);
    vec2 q = vec2(c * d.x + s * d.y, -s * d.x + c * d.y);
    vec2 r = e.zw * breathe;

    float n = clamp(floor((e.z + e.w) * 0.55), 22.0, 90.0);
    float stepA = 6.2831853 / n;
    float t1 = atan(q.y / r.y, q.x / r.x);
    float t2 = acos(clamp(q.x / r.x, -1.0, 1.0)) * (q.y < 0.0 ? -1.0 : 1.0);

    float best = 1e5;
    for (int k = 0; k < 2; k++) {
        float base = floor((k == 0 ? t1 : t2) / stepA + 0.5);
        for (int j = -1; j <= 1; j++) {
            float a = (base + float(j)) * stepA;
            float wob = 1.0 + amp * env * 0.11 * sin(modeN * a + seed * 6.2831) * cos(t * 11.0 + phase);
            vec2 pt = vec2(cos(a), sin(a)) * r * wob;
            pt.y += amp * env * 3.0 * sin(modeN * a - t * 9.0 + phase);
            // the dip in the middle of the hip rings
            pt.y -= notch * r.y * exp(-pow(pt.x / 14.0, 2.0)) * sign(pt.y);
            // heavier stroke at the left and right ends, like the plot
            float w = dotSize * (0.72 + 0.75 * pow(abs(cos(a)), 10.0));
            best = min(best, length(q - pt) - w);
        }
    }
    return 1.0 - smoothstep(-aa, aa, best);
}

void main() {
    // fit the 420x1100 figure inside any aspect ratio
    float sc = max(1100.0 / RENDERSIZE.y, 420.0 / RENDERSIZE.x);
    vec2 f = (isf_FragNormCoord - 0.5) * RENDERSIZE;
    vec2 p = vec2(f.x, -f.y) * sc + vec2(342.0, 605.0);
    float aa = 0.75 * sc;
    float ink = 0.0;
    ink = max(ink, ring(p, vec4(343.0,79.0,45.0,7.0), 0.00, 0.00, 0.0, aa));
    ink = max(ink, ring(p, vec4(343.0,108.0,43.0,7.0), 0.00, 0.00, 1.0, aa));
    ink = max(ink, ring(p, vec4(343.0,138.0,42.0,6.0), 0.00, 0.00, 2.0, aa));
    ink = max(ink, ring(p, vec4(343.0,168.0,39.0,5.0), 0.00, 0.00, 3.0, aa));
    ink = max(ink, ring(p, vec4(343.0,199.0,36.0,4.5), 0.00, 0.00, 4.0, aa));
    ink = max(ink, ring(p, vec4(350.0,214.0,47.0,2.6), 0.00, 0.00, 5.0, aa));
    ink = max(ink, ring(p, vec4(352.0,229.0,72.0,2.6), 0.00, 0.00, 6.0, aa));
    ink = max(ink, ring(p, vec4(350.0,244.0,103.0,2.4), 0.00, 0.00, 7.0, aa));
    ink = max(ink, ring(p, vec4(351.0,258.0,124.0,3.0), 0.00, 0.00, 8.0, aa));
    ink = max(ink, ring(p, vec4(352.0,287.0,140.0,3.0), 0.00, 0.00, 9.0, aa));
    ink = max(ink, ring(p, vec4(352.0,316.0,146.0,2.6), 0.00, 0.00, 10.0, aa));
    ink = max(ink, ring(p, vec4(351.0,345.0,152.0,4.0), 0.00, 0.00, 11.0, aa));
    ink = max(ink, ring(p, vec4(346.0,374.0,92.0,5.0), 0.00, 0.00, 12.0, aa));
    ink = max(ink, ring(p, vec4(347.0,404.0,89.0,7.0), 0.00, 0.00, 13.0, aa));
    ink = max(ink, ring(p, vec4(348.0,434.0,82.0,8.0), 0.00, 0.00, 14.0, aa));
    ink = max(ink, ring(p, vec4(346.0,463.0,85.0,9.0), 0.00, 0.00, 15.0, aa));
    ink = max(ink, ring(p, vec4(343.0,493.0,87.0,9.0), 0.00, 0.00, 16.0, aa));
    ink = max(ink, ring(p, vec4(340.0,523.0,91.0,11.0), 0.00, 0.00, 17.0, aa));
    ink = max(ink, ring(p, vec4(339.0,552.0,96.0,13.0), 0.00, 0.00, 18.0, aa));
    ink = max(ink, ring(p, vec4(338.0,582.0,100.0,16.0), 0.00, 0.25, 19.0, aa));
    ink = max(ink, ring(p, vec4(338.0,613.0,104.0,19.0), 0.00, 0.60, 20.0, aa));
    ink = max(ink, ring(p, vec4(338.0,642.0,106.0,19.0), 0.00, 0.90, 21.0, aa));
    ink = max(ink, ring(p, vec4(222.0,374.0,27.0,3.5), 0.00, 0.00, 22.0, aa));
    ink = max(ink, ring(p, vec4(216.0,403.0,28.0,4.0), 0.00, 0.00, 23.0, aa));
    ink = max(ink, ring(p, vec4(210.0,433.0,27.0,4.0), 0.00, 0.00, 24.0, aa));
    ink = max(ink, ring(p, vec4(204.0,461.0,27.0,5.0), 0.00, 0.00, 25.0, aa));
    ink = max(ink, ring(p, vec4(197.0,489.0,26.0,5.0), 0.00, 0.00, 26.0, aa));
    ink = max(ink, ring(p, vec4(193.0,518.0,23.0,5.0), 0.00, 0.00, 27.0, aa));
    ink = max(ink, ring(p, vec4(186.0,549.0,20.0,5.0), 0.00, 0.00, 28.0, aa));
    ink = max(ink, ring(p, vec4(178.0,579.0,20.0,5.0), 0.00, 0.00, 29.0, aa));
    ink = max(ink, ring(p, vec4(179.0,593.0,21.0,4.0), 0.00, 0.00, 30.0, aa));
    ink = max(ink, ring(p, vec4(182.0,607.0,28.0,6.0), 0.00, 0.00, 31.0, aa));
    ink = max(ink, ring(p, vec4(182.0,622.0,33.0,6.0), 0.00, 0.00, 32.0, aa));
    ink = max(ink, ring(p, vec4(180.0,638.0,32.0,5.0), 0.00, 0.00, 33.0, aa));
    ink = max(ink, ring(p, vec4(178.0,653.0,31.0,4.0), 0.00, 0.00, 34.0, aa));
    ink = max(ink, ring(p, vec4(175.0,668.0,26.0,3.0), 0.00, 0.00, 35.0, aa));
    ink = max(ink, ring(p, vec4(174.0,683.0,22.0,2.5), 0.00, 0.00, 36.0, aa));
    ink = max(ink, ring(p, vec4(176.0,698.0,18.0,2.2), 0.00, 0.00, 37.0, aa));
    ink = max(ink, ring(p, vec4(481.0,375.0,29.0,3.5), 0.00, 0.00, 38.0, aa));
    ink = max(ink, ring(p, vec4(486.0,404.0,27.0,4.0), 0.00, 0.00, 39.0, aa));
    ink = max(ink, ring(p, vec4(495.0,432.0,24.0,5.0), 0.00, 0.00, 40.0, aa));
    ink = max(ink, ring(p, vec4(498.0,461.0,24.0,5.0), 0.00, 0.00, 41.0, aa));
    ink = max(ink, ring(p, vec4(498.0,491.0,25.0,5.0), 0.00, 0.00, 42.0, aa));
    ink = max(ink, ring(p, vec4(499.0,521.0,23.0,5.0), 0.00, 0.00, 43.0, aa));
    ink = max(ink, ring(p, vec4(498.0,553.0,20.0,5.0), 0.00, 0.00, 44.0, aa));
    ink = max(ink, ring(p, vec4(497.0,584.0,20.0,4.0), 0.00, 0.00, 45.0, aa));
    ink = max(ink, ring(p, vec4(496.0,599.0,20.0,4.0), 0.00, 0.00, 46.0, aa));
    ink = max(ink, ring(p, vec4(492.0,614.0,28.0,5.0), 0.00, 0.00, 47.0, aa));
    ink = max(ink, ring(p, vec4(490.0,630.0,34.0,6.0), 0.00, 0.00, 48.0, aa));
    ink = max(ink, ring(p, vec4(491.0,645.0,34.0,5.0), 0.00, 0.00, 49.0, aa));
    ink = max(ink, ring(p, vec4(495.0,661.0,27.0,3.0), 0.00, 0.00, 50.0, aa));
    ink = max(ink, ring(p, vec4(496.0,675.0,25.0,2.5), 0.00, 0.00, 51.0, aa));
    ink = max(ink, ring(p, vec4(496.0,690.0,23.0,2.0), 0.00, 0.00, 52.0, aa));
    ink = max(ink, ring(p, vec4(495.0,705.0,17.0,1.8), 0.00, 0.00, 53.0, aa));
    ink = max(ink, ring(p, vec4(288.0,670.0,53.0,13.0), 0.00, 0.00, 54.0, aa));
    ink = max(ink, ring(p, vec4(393.0,670.0,52.0,13.0), 0.00, 0.00, 55.0, aa));
    ink = max(ink, ring(p, vec4(287.0,698.0,52.0,14.0), 0.00, 0.00, 56.0, aa));
    ink = max(ink, ring(p, vec4(393.0,699.0,50.0,14.0), 0.00, 0.00, 57.0, aa));
    ink = max(ink, ring(p, vec4(285.0,727.0,46.0,13.0), 0.00, 0.00, 58.0, aa));
    ink = max(ink, ring(p, vec4(394.0,727.0,46.0,13.0), 0.00, 0.00, 59.0, aa));
    ink = max(ink, ring(p, vec4(286.0,755.0,40.0,13.0), 0.00, 0.00, 60.0, aa));
    ink = max(ink, ring(p, vec4(394.0,755.0,38.0,13.0), 0.00, 0.00, 61.0, aa));
    ink = max(ink, ring(p, vec4(286.0,782.0,36.0,12.0), 0.00, 0.00, 62.0, aa));
    ink = max(ink, ring(p, vec4(393.0,783.0,36.0,12.0), 0.00, 0.00, 63.0, aa));
    ink = max(ink, ring(p, vec4(286.0,809.0,36.0,12.0), 0.08, 0.00, 64.0, aa));
    ink = max(ink, ring(p, vec4(393.0,809.0,34.0,12.0), -0.08, 0.00, 65.0, aa));
    ink = max(ink, ring(p, vec4(283.0,835.0,33.0,12.0), -0.06, 0.00, 66.0, aa));
    ink = max(ink, ring(p, vec4(396.0,834.0,32.0,12.0), 0.10, 0.00, 67.0, aa));
    ink = max(ink, ring(p, vec4(279.0,859.0,31.0,12.0), 0.00, 0.00, 68.0, aa));
    ink = max(ink, ring(p, vec4(399.0,858.0,30.0,12.0), 0.00, 0.00, 69.0, aa));
    ink = max(ink, ring(p, vec4(277.0,884.0,33.0,12.0), -0.05, 0.00, 70.0, aa));
    ink = max(ink, ring(p, vec4(402.0,883.0,32.0,11.0), 0.05, 0.00, 71.0, aa));
    ink = max(ink, ring(p, vec4(277.0,910.0,32.0,11.0), 0.00, 0.00, 72.0, aa));
    ink = max(ink, ring(p, vec4(402.0,909.0,31.0,11.0), 0.00, 0.00, 73.0, aa));
    ink = max(ink, ring(p, vec4(277.0,937.0,29.0,11.0), 0.00, 0.00, 74.0, aa));
    ink = max(ink, ring(p, vec4(402.0,937.0,29.0,10.0), 0.00, 0.00, 75.0, aa));
    ink = max(ink, ring(p, vec4(278.0,965.0,24.0,10.0), 0.00, 0.00, 76.0, aa));
    ink = max(ink, ring(p, vec4(401.0,965.0,24.0,9.0), 0.00, 0.00, 77.0, aa));
    ink = max(ink, ring(p, vec4(279.0,992.0,20.0,10.0), 0.00, 0.00, 78.0, aa));
    ink = max(ink, ring(p, vec4(401.0,992.0,21.0,10.0), 0.00, 0.00, 79.0, aa));
    ink = max(ink, ring(p, vec4(281.0,1016.0,17.0,4.0), 0.00, 0.00, 80.0, aa));
    ink = max(ink, ring(p, vec4(402.0,1017.0,16.0,4.0), 0.00, 0.00, 81.0, aa));
    ink = max(ink, ring(p, vec4(282.0,1029.0,16.0,5.0), 0.10, 0.00, 82.0, aa));
    ink = max(ink, ring(p, vec4(403.0,1030.0,17.0,5.0), -0.10, 0.00, 83.0, aa));
    ink = max(ink, ring(p, vec4(281.0,1042.0,18.0,6.0), -0.25, 0.00, 84.0, aa));
    ink = max(ink, ring(p, vec4(405.0,1043.0,19.0,6.0), 0.25, 0.00, 85.0, aa));
    ink = max(ink, ring(p, vec4(279.0,1055.0,21.0,7.0), -0.40, 0.00, 86.0, aa));
    ink = max(ink, ring(p, vec4(408.0,1056.0,22.0,7.0), 0.40, 0.00, 87.0, aa));
    ink = max(ink, ring(p, vec4(272.0,1070.0,28.0,9.0), -0.65, 0.00, 88.0, aa));
    ink = max(ink, ring(p, vec4(266.0,1089.0,36.0,16.0), -0.80, 0.00, 89.0, aa));
    ink = max(ink, ring(p, vec4(261.0,1112.0,36.0,23.0), -0.30, 0.00, 90.0, aa));
    ink = max(ink, ring(p, vec4(414.0,1072.0,28.0,9.0), 0.65, 0.00, 91.0, aa));
    ink = max(ink, ring(p, vec4(424.0,1091.0,35.0,16.0), 0.75, 0.00, 92.0, aa));
    ink = max(ink, ring(p, vec4(436.0,1117.0,35.0,22.0), 0.35, 0.00, 93.0, aa));
    gl_FragColor = vec4(mix(bgColor.rgb, inkColor.rgb, ink), 1.0);
}
