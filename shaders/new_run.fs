/*{
  "DESCRIPTION": "New Run — a 3D speed runner in a hyper-maximalist virtual Times Square. A chunky chrome robot with a glowing visor sprints down the middle of the street like a retro platformer: it weaves lanes, jumps the yellow cabs in its way, grabs spinning gold coins, and every so often fires its jetpack and tries to fly up through the city before dropping back to the asphalt. The city is a Matrix parallel world: every facade is stacked with LED billboards (scrolling ticker text, pixel invaders, equalizers, pulsing rings, sale stripes, green code rain), and the whole world bends and folds like Inception, so the street ahead curls up into the sky, twists around the runner, and an upside-down city hangs overhead. Floating glyph cubes, a synthwave sun, code rain in the sky, beat glitches, an arcade score HUD and optional retro pixels and scanlines. Laid out for the Launch Control XL: knob row 1 = the world (speed, bend, twist, fold, morph, matrix, billboards, glitch), row 2 = the runner (jump, fly, lanes, coins, cabs, cubes, robot glow, jet flame), row 3 = the look (palette, sun, fog, pixels, scanlines, HUD, trail, sky rain), faders = audio, exposure and the chase camera. Bass pumps the billboards and building heights, beats glitch the world and flash the cubes, highs drive the code rain.",
  "CREDIT": "Easel / ShaderClaw house shader, 2026-12-05 — original.",
  "CATEGORIES": ["Generator", "3D", "Game", "City", "Audio Reactive"],
  "INPUTS": [
    { "NAME": "runSpeed",   "LABEL": "Run Speed",     "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.0, "GROUP": "World" },
    { "NAME": "bend",       "LABEL": "Inception Bend","TYPE": "float", "MIN": -1.0, "MAX": 2.0, "DEFAULT": 0.8, "GROUP": "World" },
    { "NAME": "twist",      "LABEL": "Twist",         "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.35, "GROUP": "World" },
    { "NAME": "ceiling",    "LABEL": "Upside-Down City","TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "World" },
    { "NAME": "morph",      "LABEL": "Morph",         "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.7, "GROUP": "World" },
    { "NAME": "matrixAmt",  "LABEL": "Matrix",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6, "GROUP": "World" },
    { "NAME": "billboards", "LABEL": "Neon / Billboards","TYPE": "float", "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.3, "GROUP": "World" },
    { "NAME": "glitch",     "LABEL": "Glitch",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "World" },

    { "NAME": "flyCtl",     "LABEL": "FLY (0 run / 1 fly)", "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Runner" },
    { "NAME": "flyHeight",  "LABEL": "Fly Height",    "TYPE": "float", "AUDIO": false, "MIN": 0.8, "MAX": 6.0, "DEFAULT": 2.8, "GROUP": "Runner" },
    { "NAME": "eyeLaser",   "LABEL": "EYE LASERS",    "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.0, "GROUP": "Runner" },
    { "NAME": "laneSwing",  "LABEL": "Lane Weave",    "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0, "GROUP": "Runner" },
    { "NAME": "jumpHeight", "LABEL": "Jump Height",   "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.4, "GROUP": "Runner" },
    { "NAME": "coinAmt",    "LABEL": "Coins & Cash",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Runner" },
    { "NAME": "taxiAmt",    "LABEL": "Traffic",       "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.9, "GROUP": "Runner" },
    { "NAME": "walkers",    "LABEL": "Robot Crowd",   "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8, "GROUP": "Runner" },

    { "NAME": "palette",    "LABEL": "Palette", "TYPE": "long", "DEFAULT": 0, "VALUES": [0,1,2,3,4,5], "LABELS": ["Neo Tokyo (Akira)","Times Square","Matrix Green","Vaporwave","Inferno","Arcade"], "GROUP": "Look" },
    { "NAME": "palms",      "LABEL": "Palm Trees",    "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8, "GROUP": "Look" },
    { "NAME": "cubesAmt",   "LABEL": "Glyph Cubes",   "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6, "GROUP": "Look" },
    { "NAME": "robotGlow",  "LABEL": "Robot Neon",    "TYPE": "float", "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.2, "GROUP": "Look" },
    { "NAME": "jetFlame",   "LABEL": "Jet Flame",     "TYPE": "float", "MIN": 0.0, "MAX": 3.0, "DEFAULT": 1.0, "GROUP": "Look" },
    { "NAME": "synthSun",   "LABEL": "Sun",           "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8, "GROUP": "Look" },
    { "NAME": "fogAmt",     "LABEL": "Fog",           "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.7, "GROUP": "Look" },
    { "NAME": "trailAmt",   "LABEL": "Light Trails",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "Look" },

    { "NAME": "audioReact", "LABEL": "Audio React",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.85, "GROUP": "Faders" },
    { "NAME": "exposure",   "LABEL": "Exposure",      "TYPE": "float", "MIN": 0.3, "MAX": 2.5, "DEFAULT": 1.0, "GROUP": "Faders" },
    { "NAME": "camDist",    "LABEL": "Chase Distance","TYPE": "float", "AUDIO": false, "MIN": 1.5, "MAX": 8.0, "DEFAULT": 3.6, "GROUP": "Faders" },
    { "NAME": "camHeight",  "LABEL": "Chase Height",  "TYPE": "float", "AUDIO": false, "MIN": -0.5, "MAX": 4.0, "DEFAULT": 0.9, "GROUP": "Faders" },
    { "NAME": "camSide",    "LABEL": "Chase Side",    "TYPE": "float", "AUDIO": false, "MIN": -2.5, "MAX": 2.5, "DEFAULT": 0.6, "GROUP": "Faders" },
    { "NAME": "fov",        "LABEL": "Lens (wide-tele)","TYPE": "float", "AUDIO": false, "MIN": 0.5, "MAX": 2.0, "DEFAULT": 0.9, "GROUP": "Faders" },
    { "NAME": "camShake",   "LABEL": "Shake",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3, "GROUP": "Faders" },
    { "NAME": "camRoll",    "LABEL": "Roll",          "TYPE": "float", "AUDIO": false, "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Faders" },

    { "NAME": "flyMode",    "LABEL": "Fly Mode", "TYPE": "long", "DEFAULT": 0, "VALUES": [0,1], "LABELS": ["Knob, auto flights when knob is at 0","Knob only"], "GROUP": "More" },
    { "NAME": "celShade",   "LABEL": "Anime Cel Shading","TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6, "GROUP": "More" },
    { "NAME": "pixelSize",  "LABEL": "Retro Pixels",  "TYPE": "float", "AUDIO": false, "MIN": 1.0, "MAX": 10.0, "DEFAULT": 1.0, "GROUP": "More" },
    { "NAME": "scanlines",  "LABEL": "Scanlines",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.2, "GROUP": "More" },
    { "NAME": "hudAmt",     "LABEL": "Score HUD",     "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "More" },
    { "NAME": "skyRain",    "LABEL": "Sky Code Rain", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.6, "GROUP": "More" },
    { "NAME": "warpZones",  "LABEL": "Inception Warp Zones", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0, "GROUP": "More" },
    { "NAME": "transparentBg","LABEL": "Transparent BG","TYPE": "bool", "DEFAULT": false, "GROUP": "More" },
    { "NAME": "flyBots",    "LABEL": "Flying Robots", "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7, "GROUP": "Sky" },
    { "NAME": "clearCity",  "LABEL": "Clear City (robots only)", "TYPE": "float", "AUDIO": false, "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Sky" },
    { "NAME": "autoClear",  "LABEL": "Clear City at Full Fly Height", "TYPE": "bool", "DEFAULT": true, "GROUP": "Sky" }
  ],
  "PASSES": [
    { "TARGET": "stateBuf", "PERSISTENT": true, "FLOAT": true },
    { }
  ]
}*/

// ─────────────────────────────────────────────────────────────────────────
// New Run — single pass. The world is raymarched in a BENT space: every
// point is mapped by bendP() (curl up ahead, twist around the street,
// wobble, fold into a ceiling city) before the city SDF is evaluated, so
// the street really does roll up into the sky. Steps are shortened to
// keep the warped field safe. Robot + cabs + coins live in the same bent
// space; the chase camera sits where the bend is zero.
// ─────────────────────────────────────────────────────────────────────────

#define PI  3.14159265359
#define TAU 6.28318530718
#define CELL 2.2

float h11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float h21(vec2 p)  { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float sdBox(vec3 p, vec3 b) { vec3 q = abs(p) - b; return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0); }
float sdRBox(vec3 p, vec3 b, float r) { return sdBox(p, b - r) - r; }
float sdCap(vec3 p, vec3 a, vec3 b, float r) { vec3 pa = p - a, ba = b - a; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); return length(pa - ba * h) - r; }

// ── audio ────────────────────────────────────────────────────────────────
float gBass, gMid, gHigh, gBeat, gEnergy;
void readAudio() {
    float k = audioReact;
    gBass = smoothstep(0.04, 0.85, audioBass) * k;
    gMid  = smoothstep(0.06, 0.85, audioMid) * k;
    gHigh = smoothstep(0.06, 0.9, audioHigh) * k;
    gBeat = clamp(audioBeatPulse, 0.0, 1.0) * k;
    gEnergy = clamp(gBass + 0.5 * gMid + 0.7 * gBeat, 0.0, 1.0);
}

vec3 pal(float i) {
    float P = floor(palette + 0.5) - 1.0;
    if (P < -0.5) {  // Neo Tokyo
        float jj = mod(floor(i + 0.5), 4.0);
        if (jj < 0.5) return vec3(1.0, 0.06, 0.08);
        if (jj < 1.5) return vec3(0.1, 0.8, 1.0);
        if (jj < 2.5) return vec3(1.0, 0.88, 0.7);
        return vec3(1.0, 0.5, 0.04);
    }
    float j = mod(floor(i + 0.5), 4.0);
    if (P < 0.5) {   // Times Square
        if (j < 0.5) return vec3(1.0, 0.05, 0.5);
        if (j < 1.5) return vec3(0.0, 0.8, 1.0);
        if (j < 2.5) return vec3(1.0, 0.85, 0.05);
        return vec3(1.0, 0.25, 0.05);
    }
    if (P < 1.5) {   // Matrix
        if (j < 0.5) return vec3(0.1, 1.0, 0.3);
        if (j < 1.5) return vec3(0.0, 0.6, 0.15);
        if (j < 2.5) return vec3(0.6, 1.0, 0.6);
        return vec3(0.05, 0.85, 0.45);
    }
    if (P < 2.5) {   // Vaporwave
        if (j < 0.5) return vec3(1.0, 0.35, 0.8);
        if (j < 1.5) return vec3(0.35, 0.95, 0.95);
        if (j < 2.5) return vec3(0.6, 0.3, 1.0);
        return vec3(1.0, 0.7, 0.5);
    }
    if (P < 3.5) {   // Inferno
        if (j < 0.5) return vec3(1.0, 0.25, 0.02);
        if (j < 1.5) return vec3(1.0, 0.7, 0.1);
        if (j < 2.5) return vec3(0.9, 0.05, 0.15);
        return vec3(1.0, 0.95, 0.6);
    }
    // Arcade primaries
    if (j < 0.5) return vec3(1.0, 0.1, 0.1);
    if (j < 1.5) return vec3(0.1, 0.4, 1.0);
    if (j < 2.5) return vec3(1.0, 0.9, 0.1);
    return vec3(0.2, 1.0, 0.3);
}

// ── runner path / timeline ──────────────────────────────────────────────
float gZ, gCamZ, gFly, gJumpK;
vec3 gR;            // robot root (feet) in bent space
float robotX(float z) { return laneSwing * 1.3 * sin(z * 0.33) * (0.6 + 0.4 * sin(z * 0.071)); }
float obsZ(float z) { return (floor(z / 7.0) + 0.5) * 7.0; }
float jumpY(float z) {
    float dz = (z - obsZ(z)) / 1.9;
    float on = step(h11(floor(z / 7.0) * 3.7), taxiAmt);
    return jumpHeight * max(1.0 - dz * dz, 0.0) * on;
}
float gAlt, gVel, gLand, gTake, gRollA, gBat;
float flyTarget() {
    if (flyCtl > 0.02 || flyMode > 0.5) return flyCtl;
    float fp = fract(TIME / 16.0);
    return step(0.5, fp) * step(fp, 0.85);
}
void runner() {
    gZ = TIME * (2.0 + 5.0 * runSpeed);
    gCamZ = gZ - camDist;
    vec4 st = texture2D(stateBuf, vec2(0.5) / RENDERSIZE.xy);
    gAlt = max(st.x, 0.0); gVel = st.y; gLand = clamp(st.z, 0.0, 1.0); gBat = FRAMEINDEX < 2 ? 1.0 : clamp(st.w, 0.0, 1.0);
    gFly = smoothstep(0.35, 1.4, gAlt);
    gTake = clamp(gVel * 0.5, 0.0, 1.0) * (1.0 - gFly);
    float onGround = 1.0 - smoothstep(0.05, 0.35, gAlt);
    float jy = jumpY(gZ) * onGround;
    gJumpK = jumpHeight > 0.0 ? clamp(jy / jumpHeight, 0.0, 1.0) : 0.0;
    float hover = gFly * (0.09 * sin(TIME * 2.3) + 0.04 * sin(TIME * 5.1));
    gR = vec3(robotX(gZ), jy + gAlt + hover - 0.08 * gLand, gZ);
    float dx = robotX(gZ + 0.5) - robotX(gZ - 0.5);
    gRollA = -dx * (0.35 + 0.9 * gFly);
}

// ── the bend ─────────────────────────────────────────────────────────────
float gCeil;
vec3 bendP(vec3 p) {
    float d = p.z - gCamZ;
    float dd = max(d - 1.5, 0.0);
    float b = bend * (0.75 + 0.25 * sin(TIME * 0.17));
    p.y -= b * dd * dd * 0.011;                                  // street curls up ahead
    float tw = twist * (d * 0.022 + 0.12 * sin(TIME * 0.21)) * smoothstep(0.0, 6.0, d);
    p.xy = rot(tw) * (p.xy - vec2(0.0, 2.0)) + vec2(0.0, 2.0);  // roll around the street
    p.x += morph * 0.35 * sin(d * 0.21 + TIME * 0.7) * smoothstep(2.0, 10.0, d);
    float zone = smoothstep(0.0, 0.15, fract(p.z / 140.0)) * smoothstep(0.55, 0.4, fract(p.z / 140.0)) * warpZones * smoothstep(5.0, 16.0, p.z - gCamZ);
    if (zone > 0.0) {
        float sideF = smoothstep(-4.0, 4.0, p.x) * 2.0 - 1.0;
        p.y += zone * (1.6 * sin(p.z * 0.18 - TIME * 1.3) + 1.5 * sideF * sin(TIME * 0.7 + p.z * 0.05));
    }
    if (p.y > gCeil) p.y = 2.0 * gCeil - p.y;                    // fold into the upside-down city
    return p;
}

// ── scene ────────────────────────────────────────────────────────────────
// mats: 0 road, 1 sidewalk, 2 building, 3 cab, 4 robot shell, 5 robot light, 6 coin, 7 robot joints, 8 glyph cube
float bHeight(float cz, float side) {
    float hs = h11(cz * 1.7 + side * 13.1);
    return 3.0 + 10.0 * hs * hs + morph * gBass * 2.5 * h11(cz * 9.1 + side * 2.0);
}
float bFront(float cz, float side) { return 3.4 + 0.5 * h11(cz * 3.1 + side * 5.0); }
float gSignD, gSignId; vec3 gSignL;
float buildings(vec3 q) {
    float side = q.x < 0.0 ? -1.0 : 1.0;
    float ax = abs(q.x);
    float cz = floor(q.z / CELL), lz = q.z - (cz + 0.5) * CELL;
    float fr = bFront(cz, side), h = bHeight(cz, side);
    float d = sdBox(vec3(ax - fr - 3.0, q.y - h * 0.5, lz), vec3(3.0, h * 0.5, CELL * 0.5 - 0.06));
    float h2 = h + 1.0 + 4.0 * h11(cz * 4.3 + side);
    d = min(d, sdBox(vec3(ax - fr - 2.2, q.y - h2 * 0.5, lz), vec3(1.2, h2 * 0.5, CELL * 0.32)));
    if (h11(cz * 7.7 + side) > 0.6) d = min(d, sdCap(vec3(ax, q.y, lz), vec3(fr + 2.2, h2, 0.0), vec3(fr + 2.2, h2 + 2.5, 0.0), 0.04));
    // neon blade signs sticking out over the sidewalk
    gSignD = 1e3;
    if (h11(cz * 12.7 + side * 3.0) < 0.75) {
        float sh = 1.1 + 0.9 * h11(cz * 5.3 + side);
        float sz = (h11(cz * 2.9 + side * 7.0) - 0.5) * 1.1;
        vec3 sl = vec3(ax - fr + 0.42, q.y - (2.4 + sh + 1.5 * h11(cz * 8.8 + side)), lz - sz);
        gSignD = sdBox(sl, vec3(0.4, sh, 0.035));
        gSignId = cz * 2.0 + side;
        gSignL = vec3(sl.x / 0.4, sl.y / sh, sh);
        d = min(d, gSignD);
    }
    if (ax > 3.2) d = min(d, CELL * 0.5 - abs(lz) + 0.1);
    return d;
}
// oriented box along a segment: w = (side half-width, front-back half-depth)
float segBox(vec3 p, vec3 a, vec3 b, vec2 w) {
    vec3 ba = b - a; float L = max(length(ba), 1e-4); vec3 z = ba / L;
    vec3 u = normalize(cross(z, vec3(1.0, 0.0, 0.0)) + vec3(0.0, 1e-4, 0.0));
    vec3 v = cross(z, u);
    vec3 pa = p - a;
    return sdBox(vec3(dot(pa, v), dot(pa, u), dot(pa, z) - 0.5 * L), vec3(w, 0.5 * L));
}
float carSDF(vec3 l) {
    float d = sdRBox(l - vec3(0.0, 0.26, 0.0), vec3(0.42, 0.13, 0.9), 0.04);
    float cab = sdRBox(l - vec3(0.0, 0.47, -0.1), vec3(0.34, 0.11, 0.45), 0.03);
    cab = max(cab, dot(l.yz - vec2(0.47, 0.28), normalize(vec2(1.0, 0.75))) - 0.05);   // raked windshield
    return min(d, cab);
}
float gCarId; vec3 gCarL;
vec2 crashK(float c) {   // x: crashed?, y: time since impact (0..~3s cycle)
    float ct = fract(TIME * 0.08 + h11(c * 9.9));
    return vec2(step(h11(c * 11.3 + floor(TIME * 0.08 + h11(c * 9.9))), 0.3 * taxiAmt) * step(ct, 0.35), ct * 12.5);
}
float cars(vec3 q) {
    float c = floor(q.z / 7.0);
    float oz = (c + 0.5) * 7.0;
    float d = 1e3;
    if (h11(c * 3.7) < taxiAmt) {
        vec3 l = q - vec3(robotX(oz), 0.0, oz);
        float e = carSDF(l); if (e < d) { d = e; gCarId = c * 3.0; gCarL = l; }
    }
    float x1 = clamp(robotX(oz + 3.5) + (h11(c * 5.1) > 0.5 ? 1.8 : -1.8), -2.4, 2.4);
    if (h11(c * 8.3) < taxiAmt * 0.9) {
        vec3 l = q - vec3(x1, 0.0, oz + 3.5 + 1.3 * sin(TIME * 0.3 + c));
        vec2 ck = crashK(c);
        if (ck.x > 0.0) {
            float k = smoothstep(0.0, 0.06, ck.y);
            l.y -= 0.7 * sin(clamp(ck.y / 0.06, 0.0, 1.0) * PI) * (1.0 - k * 0.0);
            l.xz = rot(k * (1.2 + 2.0 * h11(c * 1.7))) * l.xz;
            l.xy = rot(k * (h11(c * 4.4) > 0.5 ? PI : 0.5)) * (l.xy - vec2(0.0, 0.3)) + vec2(0.0, 0.3);
        }
        float e = carSDF(l); if (e < d) { d = e; gCarId = c * 3.0 + 1.0; gCarL = l; }
    }
    float x2 = clamp(-x1 * 0.9 + (h11(c * 2.2) - 0.5), -2.3, 2.3);
    if (h11(c * 6.6) < taxiAmt * 0.8) {
        vec3 l = q - vec3(x2, 0.0, oz - 2.0 + 1.2 * sin(TIME * 0.45 + c * 2.0));
        float e = carSDF(l); if (e < d) { d = e; gCarId = c * 3.0 + 2.0; gCarL = l; }
    }
    return min(d, 3.5 - abs(q.z - oz) + 0.2);
}
vec3 carCol(float id) {
    float k = floor(h11(id * 4.7) * 7.0);
    if (k < 0.5) return vec3(0.75, 0.02, 0.03);   // akira red
    if (k < 1.5) return vec3(0.85, 0.85, 0.88);   // white
    if (k < 2.5) return vec3(0.015);              // black
    if (k < 3.5) return vec3(0.03, 0.15, 0.7);    // blue
    if (k < 4.5) return vec3(1.0, 0.7, 0.02);     // cab yellow
    if (k < 5.5) return vec3(0.5, 0.52, 0.56);    // silver
    return vec3(0.0, 0.55, 0.35);                 // teal
}
vec3 carPos(float id) {   // raw-ish centre of a car (bent space) for the trails
    float c = floor(id / 3.0), k = id - c * 3.0;
    float oz = (c + 0.5) * 7.0;
    float x1 = clamp(robotX(oz + 3.5) + (h11(c * 5.1) > 0.5 ? 1.8 : -1.8), -2.4, 2.4);
    if (k < 0.5) return vec3(robotX(oz), h11(c * 3.7) < taxiAmt ? 1.0 : -50.0, oz);
    if (k < 1.5) return vec3(x1, h11(c * 8.3) < taxiAmt * 0.9 ? 1.0 : -50.0, oz + 3.5 + 1.3 * sin(TIME * 0.3 + c));
    return vec3(clamp(-x1 * 0.9 + (h11(c * 2.2) - 0.5), -2.3, 2.3), h11(c * 6.6) < taxiAmt * 0.8 ? 1.0 : -50.0, oz - 2.0 + 1.2 * sin(TIME * 0.45 + c * 2.0));
}
float gCash;
float coins(vec3 q) {
    gCash = 0.0;
    if (coinAmt <= 0.0) return 1e3;
    float cz = floor(q.z / 0.9 + 0.5) * 0.9;
    if (cz < gZ + 0.3 || h11(floor(cz / 7.0) * 2.3) > coinAmt) return max(abs(q.z - cz) - 0.45, 0.2);
    vec3 l = q - vec3(robotX(cz), 0.75 + jumpY(cz), cz);
    float d;
    if (h11(cz * 1.9) < 0.45) {        // fluttering cash
        gCash = 1.0;
        l.xz = rot(TIME * 2.0 + cz * 3.0) * l.xz;
        l.yz = rot(0.6 * sin(TIME * 5.0 + cz)) * l.yz;
        l.xy = rot(0.4 * sin(TIME * 3.0 + cz * 2.0)) * l.xy;
        d = sdBox(l, vec3(0.17, 0.075, 0.005)) - 0.002;
    } else {
        l.xz = rot(TIME * 4.0 + cz) * l.xz;
        d = length(vec2(length(l.xy) - 0.13, l.z)) - 0.03;
    }
    return min(d, 0.45 - abs(q.z - cz) + 0.05);
}
float palmTrees(vec3 q) {
    if (palms <= 0.0) return 1e3;
    float side = q.x < 0.0 ? -1.0 : 1.0;
    float zz = q.z + side * 1.1;
    float cz = floor(zz / 4.4);
    float lz = zz - (cz + 0.5) * 4.4;
    float bound = 2.2 - abs(lz) + 0.1;
    if (h11(cz * 3.3 + side) > palms) return max(bound, 0.3);
    float hgt = 3.0 + 1.2 * h11(cz * 7.1 + side);
    float lean = (h11(cz * 2.7 + side) - 0.5) * 0.6;
    vec3 l = vec3(abs(q.x) - 2.95, q.y - 0.12, lz);
    vec3 top = vec3(lean - 0.25, hgt, 0.2 * lean);
    float tr = sdCap(l, vec3(0.0), top, 0.07) + 0.012 * sin(l.y * 28.0);
    vec3 c = l - top;
    float a = atan(c.z, c.x) + 0.12 * sin(TIME * 1.3 + cz);
    float sec = TAU / 7.0;
    float am = mod(a + sec * 0.5, sec) - sec * 0.5;
    float r = length(c.xz);
    float leaf = length(vec2((c.y + 0.55 * r * r) * 0.9, r * sin(am))) - 0.07 * (1.0 - r / 1.1);
    leaf = max(leaf, r - 1.05);
    return min(min(tr, leaf * 0.8), bound);
}
float gWalkGlow;
float walkersSDF(vec3 q) {
    gWalkGlow = 0.0;
    if (walkers <= 0.0) return 1e3;
    float side = q.x < 0.0 ? -1.0 : 1.0;
    float zz = q.z + side * 0.7;
    float cz = floor(zz / 2.6);
    float h = h11(cz * 5.7 + side * 3.0);
    float lz0 = zz - (cz + 0.5) * 2.6;
    float bound = 1.3 - abs(lz0) + 0.1;
    if (h > walkers || abs(abs(q.x) - 3.2) > 0.9) return max(bound, abs(abs(q.x) - 3.2) - 0.5);
    float dir = h11(cz * 9.1 + side) > 0.5 ? 1.0 : -1.0;
    float lz = lz0 - dir * (fract(TIME * 0.22 + h) - 0.5) * 1.6;
    vec3 l = vec3((abs(q.x) - 3.2 - 0.25 * (h - 0.5)) * side, q.y - 0.12, lz * dir);
    l /= 0.85;
    float bb = length(l - vec3(0.0, 0.7, 0.0)) - 0.75;
    if (bb > 0.2) return min(bb * 0.85, bound);
    float ph = TIME * 5.5 + h * 20.0;
    float d = sdBox(l - vec3(0.0, 0.74, 0.0), vec3(0.14, 0.16, 0.09));
    d = min(d, sdBox(l - vec3(0.0, 1.0, 0.0), vec3(0.075, 0.07, 0.075)));
    d = min(d, sdBox(abs(l) - vec3(0.2, 0.86, 0.0) * vec3(1.0, 1.0, 0.0) - vec3(0.0, 0.0, 0.0), vec3(0.06, 0.04, 0.07)));
    for (int s = 0; s < 2; s++) {
        float sd = s == 0 ? -1.0 : 1.0;
        float a = sin(ph + (s == 0 ? 0.0 : PI)) * 0.5;
        vec3 hip = vec3(sd * 0.07, 0.55, 0.0);
        d = min(d, segBox(l, hip, hip + 0.5 * vec3(0.0, -cos(a), sin(a)), vec2(0.05, 0.06)));
        vec3 sh = vec3(sd * 0.19, 0.84, 0.0);
        d = min(d, segBox(l, sh, sh + 0.36 * vec3(0.0, -cos(-a), sin(-a)), vec2(0.035, 0.04)));
    }
    float vis = sdBox(l - vec3(0.0, 1.01, 0.075), vec3(0.06, 0.015, 0.01));
    if (vis < d) { d = vis; gWalkGlow = 1.0; }
    return min(d * 0.85, bound);
}
// ── flying robot squadron ────────────────────────────────────────────────
// Jetpack robots in superman pose. Each side of the street is its own
// stream moving slightly faster / slower than the runner, so robots
// overtake you on the right and drift back past you on the left.
// gClear (full fly height / Clear City) fills every slot and pulls the
// squadron up around the hero's altitude.
float gClear;
float gFlyFlame, gFlyId;
float gFlyMat;   // 0 shell, 1 visor/glow
float flyersSDF(vec3 q) {
    float amt = max(flyBots, gClear);
    if (amt <= 0.0) return 1e3;
    float side = q.x < 0.0 ? -1.0 : 1.0;
    float spd = side > 0.0 ? 1.1 : 0.9;
    float L = mix(4.2, 3.0, gClear);
    float zm = q.z - TIME * (2.0 + 5.0 * runSpeed) * spd + side * 1.7;
    float cz = floor(zm / L);
    float lz = zm - (cz + 0.5) * L;
    float bound = L * 0.5 - abs(lz) + 0.1;
    float id = cz * 2.0 + side;
    float h = h11(cz * 6.3 + side * 4.1);
    if (h > amt) return max(bound, 0.4);
    float hx = h11(cz * 2.3 + side * 7.0), hy = h11(cz * 3.9 + side * 1.3);
    vec3 c = vec3(side * mix(0.5 + 1.7 * hx, 0.9 + 2.3 * hx, gClear),
                  mix(1.8 + 2.5 * hy, gR.y + 0.6 + (hy - 0.5) * 3.6, gClear) + 0.35 * sin(TIME * 1.3 + cz * 2.1),
                  q.z - lz);
    c.x += 0.4 * sin(TIME * 0.8 + cz * 1.7);
    vec3 dh = c - gR - vec3(0.0, 0.7, 0.0);                       // keep clear of the hero
    float dl = length(dh);
    if (dl < 1.5) c += dh / max(dl, 1e-3) * (1.5 - dl);
    vec3 l = q - c;
    float s = mix(1.15, 0.85, gClear) + 0.45 * h11(cz * 8.7 + side);
    l /= s;
    float bb = length(l) - 0.95;
    if (bb > 0.35) return min(bb * s * 0.9, bound);
    l.xy = rot(0.35 * sin(TIME * 0.9 + cz) + 0.25 * side) * l.xy;  // bank
    l.yz = rot(0.12 * sin(TIME * 1.4 + cz * 3.0)) * l.yz;          // pitch bob
    vec3 al = vec3(abs(l.x), l.yz);
    float d = sdRBox(l - vec3(0.0, 0.0, 0.05), vec3(0.19, 0.11, 0.25), 0.04);           // torso
    d = min(d, sdRBox(l - vec3(0.0, 0.05, 0.37), vec3(0.075, 0.075, 0.085), 0.02));    // head
    d = min(d, sdBox(l - vec3(0.0, 0.13, 0.4), vec3(0.012, 0.03, 0.06)));               // crest
    d = min(d, sdRBox(l - vec3(0.0, 0.15, -0.02), vec3(0.14, 0.06, 0.17), 0.02));      // jetpack
    d = min(d, sdRBox(al - vec3(0.24, 0.05, 0.12), vec3(0.07, 0.06, 0.09), 0.02));     // pauldrons
    float ph = TIME * 5.0 + id;
    for (int k = 0; k < 2; k++) {
        float sd = k == 0 ? -1.0 : 1.0;
        d = min(d, segBox(l, vec3(sd * 0.09, -0.02, -0.18), vec3(sd * 0.12, -0.04 + 0.05 * sin(ph + sd * 1.5), -0.72), vec2(0.06, 0.07)));
        vec3 arm = k == 0 ? vec3(-0.12, 0.03, 0.78) : vec3(0.3, -0.05, -0.18);       // one fist forward, one back
        d = min(d, segBox(l, vec3(sd * 0.24, 0.03, 0.12), arm, vec2(0.045, 0.045)));
    }
    float vis = sdBox(l - vec3(0.0, 0.06, 0.455), vec3(0.06, 0.016, 0.012));
    float noz = length(vec2(al.x - 0.07, l.y - 0.15)) - 0.04;
    noz = max(noz, abs(l.z + 0.21) - 0.03);
    gFlyMat = 0.0;
    if (vis < d) { d = vis; gFlyMat = 1.0; }
    if (noz < d) { d = noz; gFlyMat = 2.0; }
    gFlyId = id;
    // exhaust plume: a soft line behind each nozzle (not geometry, used as a glow)
    float plume = 1.6 * (0.8 + 0.6 * gBass);
    gFlyFlame = min(gFlyFlame, sdCap(al, vec3(0.07, 0.15, -0.24), vec3(0.07, 0.12 - 0.15 * plume * 0.3, -0.24 - plume), 0.0) * s);
    return min(d * s * 0.85, bound);
}

float cubes(vec3 q, out float id) {
    id = 0.0;
    if (cubesAmt <= 0.0) return 1e3;
    float cz = floor(q.z / 6.0);
    id = cz;
    if (h11(cz * 4.9) > cubesAmt) return 3.0 - abs(q.z - (cz + 0.5) * 6.0) + 0.3;
    vec3 c = vec3((h11(cz * 1.3) - 0.5) * 4.5, 4.5 + 2.5 * h11(cz * 2.9) + 0.4 * sin(TIME + cz), (cz + 0.5) * 6.0);
    vec3 l = q - c;
    l.xz = rot(TIME * 0.7 + cz) * l.xz;
    l.xy = rot(TIME * 0.5 + cz * 1.3) * l.xy;
    float s = 0.45 + 0.25 * h11(cz * 6.1) + 0.15 * gBeat;
    return min(sdRBox(l, vec3(s), 0.05), 3.0 - abs(q.z - (cz + 0.5) * 6.0) + 0.3);
}

// robot: limbs animated from the run phase
vec3 gLeg[4]; vec3 gArm[4]; mat2 gTilt; mat2 gRoll;
void setupRobot() {
    float ph = gZ * 2.1;
    float run = 1.0 - gFly;
    float tuck = gJumpK * run;
    tuck = max(tuck, gLand * 0.9);
    gTilt = rot(-(0.18 * run + 1.25 * gFly - 0.1 * tuck - 0.15 * clamp(gVel, -1.5, 1.5) * gFly + 0.15 * gTake));
    gRoll = rot(gRollA);
    for (int s = 0; s < 2; s++) {
        float sd = s == 0 ? -1.0 : 1.0;
        float a = sin(ph + (s == 0 ? 0.0 : PI));
        float th = mix(mix(a * 0.85 * run, 0.9, tuck), -0.25, gTake) + gFly * (-0.35 + 0.12 * sin(TIME * 2.0 + sd * 1.3));
        float kn = mix(max(sin(ph + (s == 0 ? 0.0 : PI) + 1.3), 0.0) * 1.3 * run, 1.8, tuck) + gFly * 0.4;
        vec3 hip = vec3(sd * 0.1, 0.47, 0.0);
        vec3 knee = hip + 0.23 * vec3(0.0, -cos(th), sin(th));
        vec3 foot = knee + 0.24 * vec3(0.0, -cos(th - kn), sin(th - kn));
        gLeg[s * 2] = knee; gLeg[s * 2 + 1] = foot;
        float b = mix(mix(-a * 0.9 * run, -0.6, tuck), 2.6, gTake * 0.7);
        b = mix(b, 2.9 - 0.25 * sd * sin(TIME * 3.0), gFly * (s == 0 ? 1.0 : 0.55));   // superman arm forward
        vec3 sh = vec3(sd * 0.25, 0.86, 0.0);
        vec3 el = sh + 0.18 * vec3(sd * 0.05, -cos(b), sin(b));
        float eb = b + 1.0 * run + 0.2;
        vec3 hd = el + 0.17 * vec3(0.0, -cos(eb), sin(eb));
        gArm[s * 2] = el; gArm[s * 2 + 1] = hd;
    }
}
vec3 robotFrame(vec3 lp) {
    lp.y -= abs(sin(gZ * 2.1)) * 0.05 * (1.0 - gFly) * (1.0 - gLand);
    lp.xy = (lp.xy - vec2(0.0, 0.6)) * gRoll + vec2(0.0, 0.6);
    lp.yz = (lp.yz - vec2(0.45, 0.0)) * gTilt + vec2(0.45, 0.0);
    return lp;
}
float robot(vec3 q, out float mat) {
    vec3 lp = q - gR;
    mat = 4.0;
    float bb = length(lp - vec3(0.0, 0.7, 0.0)) - 1.05;
    if (bb > 0.3) return bb;
    lp = robotFrame(lp);
    vec3 ap = vec3(abs(lp.x), lp.yz);
    // armour (paint)
    float chest = sdBox(lp - vec3(0.0, 0.78, 0.0), vec3(0.25, 0.13, 0.15));
    chest = max(chest, dot(vec2(ap.x, lp.y - 0.78), normalize(vec2(1.0, -0.55))) - 0.19);  // V-taper
    chest = max(chest, dot(vec2(lp.y - 0.78, lp.z), normalize(vec2(1.0, 1.0))) - 0.17);    // sloped top front
    float abs_ = sdBox(lp - vec3(0.0, 0.6, 0.02), vec3(0.11, 0.06, 0.1));
    float skirt = sdBox(ap - vec3(0.1, 0.46, 0.0), vec3(0.08, 0.06, 0.12));
    float pads = sdBox(ap - vec3(0.32, 0.93, 0.0), vec3(0.09, 0.075, 0.12));
    pads = max(pads, dot(vec2(ap.x - 0.32, lp.y - 0.93), normalize(vec2(-0.5, 1.0))) - 0.06);
    float head = sdBox(lp - vec3(0.0, 1.09, 0.0), vec3(0.085, 0.09, 0.085));
    float crest = sdBox(lp - vec3(0.0, 1.19, 0.01), vec3(0.014, 0.05, 0.075));
    float fins = sdBox(ap - vec3(0.1, 1.15, -0.01), vec3(0.014, 0.08, 0.025));
    float armor = min(min(min(chest, abs_), min(skirt, pads)), min(min(head, crest), fins));
    // dark mechanics
    float waist = sdBox(lp - vec3(0.0, 0.53, 0.0), vec3(0.09, 0.05, 0.08));
    float stacks = sdCap(ap, vec3(0.21, 0.8, -0.12), vec3(0.21, 1.36, -0.12), 0.03);
    float grille = max(sdBox(lp - vec3(0.0, 0.62, 0.11), vec3(0.1, 0.07, 0.015)), -sdBox(vec3(fract(lp.x * 30.0) / 30.0 - 0.0167, lp.y - 0.62, lp.z - 0.125), vec3(0.008, 0.06, 0.01)));
    float bumper = sdBox(lp - vec3(0.0, 0.53, 0.1), vec3(0.17, 0.025, 0.03));
    stacks = min(stacks, min(grille, bumper));
    float boost = sdBox(ap - vec3(0.08, 0.74, -0.18), vec3(0.06, 0.1, 0.05));
    float face = min(sdBox(lp - vec3(0.0, 1.04, 0.085), vec3(0.065, 0.04, 0.02)), sdBox(ap - vec3(0.03, 1.04, 0.1), vec3(0.008, 0.035, 0.008)));
    float noz = max(length(vec2(ap.x - 0.08, lp.z + 0.18)) - 0.045, abs(lp.y - 0.6) - 0.05);
    boost = max(boost, -sdBox(vec3(ap.x - 0.08, fract(lp.y * 40.0) / 40.0 - 0.0125, lp.z + 0.235), vec3(0.04, 0.006, 0.02)));  // vents
    float spikes = sdBox(ap - vec3(0.36, 1.02, -0.02), vec3(0.02, 0.05, 0.08));
    float mech = min(min(min(waist, stacks), min(boost, face)), min(noz, spikes));
    armor = min(armor, sdBox(ap - vec3(0.33, 0.86, 0.0), vec3(0.1, 0.03, 0.13)));     // layered pauldron
    // glow: windshield chest glass + eyes
    float glass = sdBox(ap - vec3(0.11, 0.81, 0.15), vec3(0.085, 0.06, 0.008));
    float eyes = sdBox(ap - vec3(0.035, 1.105, 0.088), vec3(0.028, 0.009, 0.006));
    float glow = min(glass, eyes);
    for (int s = 0; s < 2; s++) {
        float sd = s == 0 ? -1.0 : 1.0;
        vec3 hip = vec3(sd * 0.11, 0.47, 0.0), sh = vec3(sd * 0.3, 0.88, 0.0);
        vec3 kn = gLeg[s * 2], ft = gLeg[s * 2 + 1];
        armor = min(armor, segBox(lp, hip, kn, vec2(0.065, 0.075)));
        armor = min(armor, segBox(lp, kn, ft, vec2(0.085, 0.1)));
        armor = min(armor, segBox(lp, gArm[s * 2], gArm[s * 2 + 1], vec2(0.07, 0.07)));
        mech = min(mech, segBox(lp, sh, gArm[s * 2], vec2(0.045, 0.045)));
        mech = min(mech, sdBox(lp - ft - vec3(0.0, -0.025, 0.04), vec3(0.08, 0.035, 0.12)));
        mech = min(mech, sdBox(lp - gArm[s * 2 + 1], vec3(0.05)));
        mech = min(mech, length(lp - kn) - 0.06);
        // wheel on the outside of each shin
        vec3 wc = mix(kn, ft, 0.45) + vec3(sd * 0.1, 0.0, -0.02);
        vec3 wq = lp - wc;
        mech = min(mech, max(length(wq.yz) - 0.08, abs(wq.x) - 0.03));
    }
    float d = armor;
    if (mech < d) { d = mech; mat = 7.0; }
    if (glow < d) { d = glow; mat = 5.0; }
    return d;
}

vec3 unbend(vec3 q) {
    float d = q.z - gCamZ;
    float dd = max(d - 1.5, 0.0);
    float b = bend * (0.75 + 0.25 * sin(TIME * 0.17));
    float tw = twist * (d * 0.022 + 0.12 * sin(TIME * 0.21)) * smoothstep(0.0, 6.0, d);
    vec3 p = q;
    p.x -= morph * 0.35 * sin(d * 0.21 + TIME * 0.7) * smoothstep(2.0, 10.0, d);
    p.xy = rot(-tw) * (p.xy - vec2(0.0, 2.0)) + vec2(0.0, 2.0);
    p.y += b * dd * dd * 0.011;
    return p;
}
vec3 bodyW(vec3 e) {
    e.yz = gTilt * (e.yz - vec2(0.45, 0.0)) + vec2(0.45, 0.0);
    e.xy = gRoll * (e.xy - vec2(0.0, 0.6)) + vec2(0.0, 0.6);
    return gR + e;
}
vec3 gEyeT, gEyeTR, gEyeA, gEyeB; float gEyePow;
void setupEyes() {
    gEyePow = step(0.01, gBat) * (1.0 - gClear) * eyeLaser * (0.75 + 0.5 * gBeat) * (0.85 + 0.15 * sin(TIME * 60.0));
    float k = floor(TIME / 1.6);
    float side = h11(k * 1.3) > 0.5 ? 1.0 : -1.0;
    float tz = gZ + 6.5 + 2.5 * h11(k * 3.1) + 0.6 * sin(TIME * 1.7);
    float fr = bFront(floor(tz / CELL), side);
    gEyeT = vec3(side * (fr - 0.01), 2.0 + 3.5 * h11(k * 5.3) + 0.6 * sin(TIME * 2.3), tz);
    gEyeTR = unbend(gEyeT);
    for (int s = 0; s < 2; s++) {
        vec3 e = vec3(s == 0 ? -0.035 : 0.035, 1.105, 0.095);
        e.yz = gTilt * (e.yz - vec2(0.45, 0.0)) + vec2(0.45, 0.0);
        e.xy = gRoll * (e.xy - vec2(0.0, 0.6)) + vec2(0.0, 0.6);
        if (s == 0) gEyeA = gR + e; else gEyeB = gR + e;
    }
}
vec3 signCol(float id, float k) { return pal(floor(h11(id * 3.1) * 4.0) + k); }
vec2 map(vec3 p) {
    gFlyFlame = 1e3;
    vec3 q = bendP(p);
    vec2 res = vec2(1e3, 0.0);
    gSignD = 1e3;
    if (gClear < 0.995) {
        // the whole city sinks away as the scene clears (robots stay put)
        vec3 qc = q; qc.y += 70.0 * gClear * gClear;
        float sw = qc.y - 0.12 * smoothstep(2.75, 2.8, abs(qc.x));
        res = vec2(sw, abs(qc.x) > 2.78 ? 1.0 : 0.0);
        float b = buildings(qc);
        if (b < res.x) res = vec2(b, gSignD <= b + 1e-5 ? 9.0 : 2.0);
        float c = cars(qc);
        if (c < res.x) res = vec2(c, 3.0);
        float k = coins(qc);
        if (k < res.x) res = vec2(k, gCash > 0.5 ? 12.0 : 6.0);
        float pt = palmTrees(qc);
        if (pt < res.x) res = vec2(pt, 10.0);
        float wk = walkersSDF(qc);
        if (wk < res.x) res = vec2(wk, gWalkGlow > 0.5 ? 13.0 : 11.0);
        float cid;
        float cu = cubes(qc, cid);
        if (cu < res.x) res = vec2(cu, 8.0);
    }
    float fb = flyersSDF(q);
    if (fb < res.x) res = vec2(fb, 14.0 + gFlyMat);
    float rm;
    float r = robot(q, rm);
    if (r < res.x) res = vec2(r, rm);
    return res;
}
vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.002, -0.002);
    return normalize(e.xyy * map(p + e.xyy).x + e.yyx * map(p + e.yyx).x + e.yxy * map(p + e.yxy).x + e.xxx * map(p + e.xxx).x);
}

// ── billboard art ────────────────────────────────────────────────────────
float glyph(vec2 c, float seed) { return step(0.45, h21(c + seed)); }
vec3 billboard(vec2 uv, float id) {
    float ty = floor(h11(id * 3.3) * 6.0);
    vec3 c1 = pal(floor(h11(id * 5.7) * 4.0)), c2 = pal(floor(h11(id * 8.1) * 4.0) + 1.0);
    float t = TIME;
    vec3 col;
    if (ty < 0.5) {                     // ticker text
        vec2 g = vec2(uv.x * 26.0 + t * 9.0 * (h11(id) > 0.5 ? 1.0 : -1.0), uv.y * 5.0);
        vec2 cell = floor(g);
        vec2 f = fract(g * vec2(1.0, 1.0)) * vec2(3.0, 5.0);
        float on = glyph(cell * 7.0 + floor(f), id) * step(0.15, fract(g.x)) * step(fract(g.y), 0.85);
        on *= step(1.0, mod(cell.y, 2.0) + 0.5);
        col = mix(c2 * 0.15, c1 * 1.6, on);
    } else if (ty < 1.5) {              // pulsing rings
        float r = length((uv - 0.5) * vec2(2.0, 1.2));
        col = mix(c1, c2, step(0.5, fract(r * 6.0 - t * 1.5 - gBass * 2.0))) * (0.6 + 0.8 * gBass);
    } else if (ty < 2.5) {              // code rain
        vec2 g = uv * vec2(18.0, 12.0);
        float colm = floor(g.x);
        float head = fract(-t * (0.3 + 0.5 * h11(colm + id)) + h11(colm * 3.0 + id));
        float y = fract(g.y / 12.0);
        float tail = smoothstep(0.0, 0.5, fract(y - head)) * step(fract(y - head), 0.5);
        tail = 1.0 - fract(y - head) * 2.0; tail = max(tail, 0.0);
        float on = glyph(floor(g) + floor(t * 6.0 * h11(colm)), id) * step(0.2, fract(g.x)) * step(0.15, fract(g.y));
        col = vec3(0.15, 1.0, 0.35) * on * pow(tail, 2.0) * (1.0 + gHigh) + vec3(0.8, 1.0, 0.8) * on * step(0.97, tail);
    } else if (ty < 3.5) {              // sale stripes
        float s = step(0.5, fract((uv.x + uv.y) * 5.0 - t * 1.2));
        col = mix(c1, c2 * 0.3, s) + vec3(1.0) * step(0.92, fract(uv.x * 2.0 - t * 0.6)) * 0.4;
    } else if (ty < 4.5) {              // pixel invader (frame flips on beats)
        vec2 g = floor((uv - vec2(0.25, 0.1)) * vec2(16.0, 9.0) * vec2(1.0, 1.0));
        float in8 = step(0.0, g.x) * step(g.x, 7.0) * step(0.0, g.y) * step(g.y, 7.0);
        float mx = g.x < 4.0 ? g.x : 7.0 - g.x;
        float fr = floor(t * 2.0 + gBeat);
        float on = step(0.5, h21(vec2(mx, g.y) + id * 13.0 + mod(fr, 2.0) * step(g.y, 2.0) * 7.0)) * in8;
        col = mix(c2 * 0.08, c1 * 1.5, on);
    } else {                            // equalizer
        float bx = floor(uv.x * 14.0);
        float lvl = 0.15 + 0.6 * h11(bx + floor(t * 8.0)) * (0.4 + gEnergy) + 0.3 * (bx < 4.0 ? gBass : (bx < 9.0 ? gMid : gHigh));
        float on = step(uv.y, lvl) * step(0.15, fract(uv.x * 14.0)) * step(0.3, fract(uv.y * 16.0));
        col = mix(vec3(0.02), mix(c1, c2, uv.y) * 1.5, on);
    }
    // frame + scan sweep
    vec2 e = min(uv, 1.0 - uv);
    col += c1 * smoothstep(0.03, 0.0, min(e.x, e.y)) * 1.2;
    return col;
}
vec3 facade(vec3 q, vec3 n, out float emis) {
    float side = q.x < 0.0 ? -1.0 : 1.0;
    float cz = floor(q.z / CELL);
    float h = bHeight(cz, side);
    float u = q.z / CELL - cz;
    float v = q.y;
    vec3 col = vec3(0.012, 0.012, 0.018);
    emis = 0.0;
    if (abs(n.x) > 0.6) {
        // windows
        vec2 w = vec2(fract(u * 9.0), fract(v * 3.0));
        float lit = step(0.55, h21(vec2(floor(u * 9.0) + cz * 9.0, floor(v * 3.0) + side * 50.0)));
        col += vec3(1.0, 0.8, 0.5) * lit * step(0.25, w.x) * step(w.x, 0.75) * step(0.3, w.y) * step(w.y, 0.8) * 0.25;
        // billboard stack: panels up the facade
        float py = v - 1.0;
        float band = floor(py / 2.2);
        float bh = 2.2;
        if (py > 0.0 && v < h - 0.4 && band < 4.0) {
            float id = cz * 17.0 + band * 5.0 + side * 101.0;
            vec2 buv = vec2(u, fract(py / bh));
            float half_ = h11(id * 2.2) > 0.6 ? 1.0 : 0.0;
            if (half_ > 0.5) { buv.x = fract(u * 2.0); id += floor(u * 2.0) * 3.0; }
            buv.y = (buv.y - 0.06) / 0.88;
            if (buv.y > 0.0 && buv.y < 1.0 && h11(id * 9.3) < 0.85) {
                col = billboard(vec2(side > 0.0 ? 1.0 - buv.x : buv.x, buv.y), id) * billboards * (0.7 + 0.6 * gBass);
                emis = 1.0;
            }
        }
    }
    if (gEyePow > 0.0 && gBat > 0.01) {
        float de = length(q - gEyeT);
        col += (vec3(1.0, 0.95, 0.8) * exp(-de / 0.07) * 3.0 + pal(0.0) * exp(-de / 0.45) * 1.2 + vec3(1.0, 0.4, 0.05) * exp(-de / 0.18)) * gEyePow;
    }
    // neon tubes outlining every building edge
    float lz = (u - 0.5) * CELL;
    float edge = min(CELL * 0.5 - 0.06 - abs(lz), abs(v - h));
    if (abs(n.x) > 0.6) {
        float tube = smoothstep(0.05, 0.015, edge);
        col += pal(floor(h11(cz * 3.7 + side) * 4.0)) * tube * 2.2 * billboards * (0.7 + 0.5 * gBass);
        col += pal(2.0) * smoothstep(0.03, 0.0, abs(v - 1.0)) * 1.5 * billboards;   // street-level marquee line
    }
    // matrix code crawls over the bare concrete
    if (matrixAmt > 0.0 && emis < 0.5) {
        vec2 g = vec2(u * 12.0, v * 4.0);
        float colm = floor(g.x) + cz * 12.0 + side * 999.0;
        float y = fract(v * 0.08 + TIME * (0.25 + 0.4 * h11(colm)) + h11(colm * 3.1));
        float on = glyph(floor(g) + floor(TIME * 5.0 * h11(colm)), colm) * step(0.2, fract(g.x)) * step(0.2, fract(g.y));
        col += vec3(0.1, 1.0, 0.3) * on * pow(y, 6.0) * matrixAmt * (0.5 + gHigh);
    }
    return col;
}

// ── sky ──────────────────────────────────────────────────────────────────
vec3 sky(vec3 rd, vec2 uv) {
    float e = rd.y;
    vec3 col = mix(vec3(0.03, 0.0, 0.06), vec3(0.0, 0.0, 0.01), clamp(e * 1.5, 0.0, 1.0));
    col += pal(0.0) * 0.12 * exp(-abs(e) * 6.0);
    // synth sun
    if (synthSun > 0.0) {
        vec2 s = vec2(rd.x / max(rd.z, 0.1), e - 0.12);
        float r = length(s);
        float stripes = step(0.0, sin((e - 0.12) * 160.0 + TIME * 3.0) + (e - 0.12) * 40.0 + 0.6);
        float sun = smoothstep(0.17, 0.165, r) * (e > 0.12 ? 1.0 : stripes);
        col += mix(pal(2.0), pal(0.0), clamp(0.5 - s.y * 3.0, 0.0, 1.0)) * sun * 1.4 * synthSun;
        col += pal(0.0) * exp(-r * 5.0) * 0.3 * synthSun * (0.7 + gBass);
    }
    // code rain on the sky dome
    if (skyRain > 0.0) {
        float a = atan(rd.x, rd.z);
        vec2 g = vec2(a * 40.0, e * 40.0);
        float colm = floor(g.x);
        float head = fract(-TIME * (0.15 + 0.3 * h11(colm)) + h11(colm * 7.0));
        float y = fract(e * 0.8 + 0.5 - head);
        float on = glyph(floor(g) + floor(TIME * 4.0 * h11(colm)), colm) * step(0.25, fract(g.x)) * step(0.2, fract(g.y));
        col += vec3(0.1, 1.0, 0.35) * on * pow(1.0 - y, 5.0) * skyRain * 0.6 * (0.6 + gHigh) * step(0.3, h11(colm * 1.9));
    }
    return col;
}

// ── HUD digits (3x5) ─────────────────────────────────────────────────────
float dbits(float n) {
    if (n < 0.5) return 31599.0; if (n < 1.5) return 9362.0; if (n < 2.5) return 29671.0; if (n < 3.5) return 29391.0;
    if (n < 4.5) return 23497.0; if (n < 5.5) return 31183.0; if (n < 6.5) return 31215.0; if (n < 7.5) return 29330.0;
    if (n < 8.5) return 31727.0; return 31695.0;
}
float digitPx(float n, vec2 p) {
    if (p.x < 0.0 || p.y < 0.0 || p.x >= 3.0 || p.y >= 5.0) return 0.0;
    float bit = 2.0 + 3.0 * floor(p.y) - floor(p.x);
    return mod(floor(dbits(n) / exp2(bit)), 2.0);
}
float number(float v, vec2 p, int nd) {
    float o = 0.0;
    for (int k = 0; k < 7; k++) {
        if (k >= nd) break;
        float dg = mod(floor(v / pow(10.0, float(nd - 1 - k)) + 0.001), 10.0);
        o = max(o, digitPx(dg, p - vec2(float(k) * 4.0, 0.0)));
    }
    return o;
}

vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    float px = max(floor(pixelSize + 0.5), 1.0);
    vec2 fc = px > 1.0 ? (floor(gl_FragCoord.xy / px) + 0.5) * px : gl_FragCoord.xy;
    vec2 uv = (fc - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    readAudio();
    if (PASSINDEX == 0) {
        // flight physics: spring toward the target altitude, landing detection
        vec4 st = FRAMEINDEX < 2 ? vec4(0.0) : texture2D(stateBuf, vec2(0.5) / RENDERSIZE.xy);
        float dt = clamp(TIMEDELTA, 0.0, 0.05);
        float alt = st.x, vel = st.y, land = st.z, bat = FRAMEINDEX < 2 ? 1.0 : st.w;
        float fl = smoothstep(0.35, 1.4, alt);
        bat = clamp(bat - dt * (0.035 * fl + 0.09 * eyeLaser) + dt * 0.05 * (1.0 - fl) * step(eyeLaser, 0.01), 0.0, 1.0);
        float T = flyTarget() * flyHeight * step(0.02, bat);
        float k = 6.0, c = 2.0 * sqrt(k) * 0.8;
        if (T > alt + 0.3 && alt < 0.2) vel = max(vel, 2.2);        // jump off the ground on take-off
        vel += (k * (T - alt) - c * vel) * dt;
        alt += vel * dt;
        if (alt < 0.0) { if (vel < -0.5) land = 1.0; alt = 0.0; vel = max(vel, 0.0); }
        land = max(land - dt * 2.2, 0.0);
        gl_FragColor = vec4(alt, vel, land, bat);
        return;
    }
    // beat glitch: horizontal slices jump sideways
    float gband = floor(uv.y * 18.0 + floor(TIME * 9.0) * 3.1);
    float gl = step(h11(gband + floor(TIME * 9.0)), glitch * (0.15 + 0.85 * gBeat) * 0.45);
    uv.x += gl * (h11(gband * 3.3) - 0.5) * 0.25;

    runner();
    gClear = clamp(max(clearCity, autoClear ? smoothstep(4.3, 5.7, gAlt) : 0.0), 0.0, 1.0);
    gCeil = mix(mix(45.0, 7.5, ceiling), 400.0, gClear);
    setupRobot();
    setupEyes();

    vec3 ta = vec3(gR.x * 0.7, mix(gR.y * 0.75 + 0.75, gR.y + 0.5, gClear), gZ + 2.5);
    vec3 ro = vec3(gR.x * 0.6 + camSide, mix(gR.y * 0.6 + camHeight + 0.6, gR.y + 0.45 + 0.4 * camHeight, gClear), gCamZ);
    float sh = camShake * (0.3 + gBeat);
    ro += vec3(sin(TIME * 31.0), cos(TIME * 27.0), 0.0) * 0.02 * sh;
    vec3 fw = normalize(ta - ro);
    vec3 rt = normalize(cross(fw, vec3(0.0, 1.0, 0.0)));
    vec3 up = cross(rt, fw);
    float roll = camRoll * 0.6 + twist * 0.08 * sin(TIME * 0.21) - (gR.x - robotX(gZ - 1.0)) * 0.3;
    vec2 ruv = rot(roll) * uv;
    vec3 rd = normalize(fw * (1.3 * fov) + ruv.x * rt + ruv.y * up);

    float t = 0.05, m = -1.0;
    vec3 halo = vec3(0.0);
    for (int i = 0; i < 150; i++) {
        vec2 h = map(ro + rd * t);
        if (gFlyFlame < 0.6) halo += mix(vec3(1.0, 0.9, 0.7), mix(pal(0.0), vec3(1.0, 0.45, 0.05), 0.6), 0.6) * jetFlame * 0.03 / (1.0 + gFlyFlame * gFlyFlame * 1200.0) * min(h.x * 0.6 / 0.05, 1.0);
        if (gSignD < 0.6) halo += signCol(gSignId, 0.0) * 0.006 / (1.0 + gSignD * gSignD * 900.0) * min(h.x * 0.6 / 0.05, 1.0);
        if (abs(h.x) < 0.0015 * (1.0 + t * 0.5)) { m = h.y; break; }
        t += h.x * 0.6;
        if (t > 90.0) break;
    }
    vec3 bg = sky(rd, uv);
    vec3 col = bg;
    float alpha = 0.0;
    if (m >= 0.0) {
        vec3 p = ro + rd * t;
        vec3 n = calcNormal(p);
        vec3 q = bendP(p);
        bool heroOrFlyer = (m > 3.5 && m < 5.5) || (m > 6.5 && m < 7.5) || m > 13.5;
        if (!heroOrFlyer) q.y += 70.0 * gClear * gClear;
        vec3 lA = pal(0.0), lB = pal(1.0);
        float diff = 0.5 + 0.5 * n.y;
        float sideL = max(-n.x, 0.0), sideR = max(n.x, 0.0);
        vec3 amb = lA * sideL * 0.45 + lB * sideR * 0.45 + vec3(0.2, 0.18, 0.3) * diff * 0.15;
        float rim = smoothstep(0.62, 0.78, 1.0 - max(dot(n, -rd), 0.0));
        float fre = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
        if (m < 0.5) {                               // road
            col = vec3(0.004) + amb * 0.03;
            float lane = abs(fract((q.x + 0.65) / 1.3) - 0.5) * 1.3;
            float dash = step(0.5, fract(q.z * 0.4));
            col += vec3(1.0, 0.85, 0.3) * smoothstep(0.035, 0.02, lane) * dash * 0.6 * step(abs(q.x), 2.6);
            // neon grid + wet reflection of the billboards
            vec2 gg = abs(fract(q.xz * vec2(0.5, 0.5)) - 0.5);
            col += mix(pal(1.0), vec3(0.1, 1.0, 0.3), clamp(matrixAmt * 0.5, 0.0, 1.0)) * exp(-min(gg.x, gg.y) * 60.0) * 0.25 * (0.4 + gBass);
            vec3 rr = reflect(rd, n);
            col += (lA * smoothstep(0.0, -1.0, rr.x) + lB * smoothstep(0.0, 1.0, rr.x)) * 0.25 * billboards * (0.4 + 0.6 * fre) * (0.6 + 0.6 * gBass);
            // robot shadow blob
            vec2 dsh = q.xz - gR.xz;
            col *= 1.0 - 0.7 * exp(-dot(dsh, dsh) * 8.0) / (1.0 + gR.y);
        } else if (m < 1.5) {
            col = vec3(0.03) + amb * 0.1;
            col += pal(2.0) * exp(-abs(abs(q.x) - 2.8) * 40.0) * 0.6 * (0.5 + gBass);
        } else if (m < 2.5) {
            float em;
            col = facade(q, n, em) + amb * 0.04;
            if (em < 0.5) col += amb * 0.05;
        } else if (m < 3.5) {                        // cars, many colours
            cars(q);
            vec3 cc = carCol(gCarId);
            vec3 rr = reflect(rd, n);
            float kd = max(dot(n, normalize(vec3(-0.5, 0.8, -0.2))), 0.0);
            kd = mix(kd, floor(kd * 3.0 + 0.5) / 3.0, celShade);
            col = cc * (0.06 + kd * 0.7 + amb * 0.4) + (lA * pow(max(-rr.x, 0.0), 8.0) + lB * pow(max(rr.x, 0.0), 8.0) + vec3(1.0) * pow(max(rr.y, 0.0), 16.0)) * 0.9;
            if (gCarL.y > 0.36 && n.y < 0.9) col = vec3(0.01) + (lA * pow(max(-rr.x, 0.0), 4.0) + lB * pow(max(rr.x, 0.0), 4.0)) * 0.7;   // glass
            col += vec3(1.0, 0.03, 0.05) * 3.0 * step(gCarL.z, -0.86) * step(0.2, gCarL.y) * step(gCarL.y, 0.34) * step(0.18, abs(gCarL.x));  // tail lights
            col += vec3(1.0, 0.95, 0.85) * 3.0 * step(0.86, gCarL.z) * step(0.18, gCarL.y) * step(gCarL.y, 0.3) * step(0.22, abs(gCarL.x));     // headlights
            col += pal(1.0) * smoothstep(0.015, 0.0, abs(gCarL.y - 0.14)) * 1.5;   // underglow strip
            col += cc * rim * 1.2 + pal(0.0) * rim * 0.4;
        } else if (m < 4.5) {                        // robot armour: black gloss, neon seams
            vec3 rr = reflect(rd, n);
            vec3 lp = robotFrame(q - gR);
            vec3 ap = vec3(abs(lp.x), lp.yz);
            float kd = max(dot(n, normalize(vec3(-0.6, 0.7, -0.3))), 0.0);
            kd = mix(kd, floor(kd * 3.0 + 0.5) / 3.0, celShade);
            float coat = 0.06 + 0.94 * fre;
            col = vec3(0.012) * (1.0 + kd * 3.0);
            col += (lA * pow(max(-rr.x, 0.0), 14.0) + lB * pow(max(rr.x, 0.0), 14.0)) * 1.6;
            col += vec3(1.0) * pow(max(rr.y, 0.0), 40.0) * 2.0 * (0.6 + celShade * 0.4);
            col += min(sky(rr, uv), vec3(0.6)) * 0.14 * coat;
            vec3 acc = mix(pal(0.0), pal(1.0), step(0.62, lp.y));
            float seam = 0.0;
            seam += smoothstep(0.012, 0.0, abs(lp.x)) * step(lp.z, -0.05) * step(0.55, lp.y) * step(lp.y, 0.95);           // spine
            seam += smoothstep(0.01, 0.0, abs(ap.x * 0.55 - (lp.y - 0.67))) * step(0.1, lp.z);                             // chest V
            seam += smoothstep(0.01, 0.0, abs(fract(lp.y * 9.0) - 0.5) - 0.46) * step(lp.y, 0.45);                         // leg bands
            seam += smoothstep(0.012, 0.0, abs(lp.y - 0.9)) * step(0.24, ap.x);                                            // pauldron edge
            seam += smoothstep(0.01, 0.0, abs(lp.y - 1.19)) ;                                                              // crest
            col += acc * min(seam, 1.0) * (2.2 + 1.5 * gBass) * robotGlow;
            col += acc * rim * 1.4 * robotGlow;
        } else if (m < 5.5) {                        // visor / chest light
            col = vec3(0.3, 0.85, 1.0) * (2.5 + 2.0 * gBass) * robotGlow;                      // eyes
            if (q.y - gR.y < 0.98) {                                                           // windshield chest
                vec3 rr = reflect(rd, n);
                col = mix(vec3(0.05, 0.25, 0.6), pal(1.0), 0.4) * (0.8 + 1.5 * gBass) * robotGlow + vec3(1.0) * pow(max(rr.y, 0.0), 8.0);
            }
        } else if (m < 6.5) {                        // coin
            col = vec3(1.0, 0.75, 0.15) * (0.6 + amb) + vec3(1.0, 0.9, 0.5) * fre * 1.5;
        } else if (m < 7.5) {                        // joints
            vec3 rr = reflect(rd, n);
            col = vec3(0.03) + amb * 0.08 + (lA * pow(max(-rr.x, 0.0), 10.0) + lB * pow(max(rr.x, 0.0), 10.0)) * 0.9 + pal(0.0) * rim * 0.8 * robotGlow;
        } else if (m > 9.5) {
            if (m < 10.5) {                          // palm tree
                bool frond = q.y > 2.9;
                col = frond ? vec3(0.0, 0.05, 0.02) : vec3(0.05, 0.025, 0.02);
                col += amb * 0.12 + pal(frond ? 1.0 : 0.0) * rim * 1.6;
            } else if (m < 11.5) {                   // walking robots
                vec3 rr = reflect(rd, n);
                col = vec3(0.02) + (lA * pow(max(-rr.x, 0.0), 10.0) + lB * pow(max(rr.x, 0.0), 10.0)) * 1.0 + pal(floor(h11(floor(q.z / 2.6)) * 4.0)) * rim * 1.2;
            } else if (m < 12.5) {                   // cash
                col = mix(vec3(0.1, 0.45, 0.15), vec3(0.55, 0.85, 0.5), step(0.5, fract(q.y * 40.0))) * (0.5 + amb) + vec3(0.8, 1.0, 0.7) * fre;
            } else if (m < 13.5) {                   // walker visor
                col = pal(floor(h11(floor(q.z / 2.6) * 2.0) * 4.0)) * 3.0;
            } else {                                 // flying robots
                flyersSDF(q);
                vec3 fc = pal(floor(h11(gFlyId * 1.7) * 4.0));
                if (m < 14.5) {
                    vec3 rr = reflect(rd, n);
                    float kd = max(dot(n, normalize(vec3(-0.6, 0.7, -0.3))), 0.0);
                    kd = mix(kd, floor(kd * 3.0 + 0.5) / 3.0, celShade);
                    col = vec3(0.014) * (1.0 + kd * 3.0);
                    col += (lA * pow(max(-rr.x, 0.0), 12.0) + lB * pow(max(rr.x, 0.0), 12.0)) * 1.3;
                    col += vec3(1.0) * pow(max(rr.y, 0.0), 30.0) * 1.5;
                    col += min(sky(rr, uv), vec3(0.6)) * 0.12 * (0.06 + 0.94 * fre);
                    col += fc * rim * 1.6 * robotGlow * (0.8 + 0.6 * gBass);
                } else if (m < 15.5) {
                    col = fc * (2.5 + 2.0 * gBass) * robotGlow + vec3(0.6);       // visor
                } else {
                    col = vec3(1.0, 0.55, 0.15) * (1.5 + 1.5 * gBass) * jetFlame + vec3(0.4, 0.3, 0.2);   // hot nozzle
                }
            }
        } else if (m > 8.5) {                        // neon blade sign
            buildings(q);
            float id = gSignId;
            vec3 c1 = signCol(id, 0.0), c2 = signCol(id, 1.0 + floor(h11(id * 7.0) * 2.0));
            float sh = gSignL.z;
            vec2 w = vec2(gSignL.x * 0.4, gSignL.y * sh);
            float e = min(0.4 - abs(w.x), sh - abs(w.y));
            float tube = smoothstep(0.022, 0.006, abs(e - 0.05)) + smoothstep(0.012, 0.0, e) ;
            float k = floor((w.y + sh) / 0.3);
            float fy = fract((w.y + sh) / 0.3);
            vec2 g = vec2(floor((w.x + 0.12) / 0.08), floor(fy * 6.0));
            float letter = (g.x >= 0.0 && g.x < 3.0 && g.y < 5.0 && abs(w.y) < sh - 0.1) ? glyph(g + k * 7.0, id) : 0.0;
            float fl = 1.0 - step(0.93, h11(id + floor(TIME * 12.0))) * step(0.6, h11(id * 4.0));
            float pulse = 0.8 + 0.7 * gBass + 0.6 * step(0.5, fract(TIME * 2.0 + h11(id))) * step(0.7, h11(id * 9.0));
            col = vec3(0.01) + (c1 * tube * 3.5 + c2 * letter * 2.8) * pulse * fl * billboards;
            if (abs(n.z) < 0.5) col = c1 * 2.5 * fl * billboards;
        } else {                                     // glyph cube
            float cid; cubes(q, cid);
            vec3 c = pal(floor(h11(cid * 2.1) * 4.0));
            vec2 fuv = fract((abs(n.x) > 0.5 ? q.zy : (abs(n.y) > 0.5 ? q.xz : q.xy)) * 3.0);
            float g = glyph(floor((abs(n.x) > 0.5 ? q.zy : (abs(n.y) > 0.5 ? q.xz : q.xy)) * 3.0) + floor(TIME * 3.0), cid);
            col = c * (0.25 + g * step(0.15, fuv.x) * step(0.15, fuv.y) * (1.2 + 2.0 * gBeat));
        }
        float fog = 1.0 - exp(-t * t * 0.00022 * fogAmt - t * 0.0025 * fogAmt);
        col = mix(col, vec3(0.035, 0.01, 0.06) + pal(0.0) * 0.05 + bg * 0.25, fog);
        alpha = 1.0;
    } else t = 200.0;

    // ── glow passes: jet flames, speed trail, coin + cube halos ──
    vec3 fx = vec3(0.0);
    {
        // approximate the robot's screen-space neighbourhood with raw-space positions (bend is ~0 there)
        vec3 R = gR;
        float jet = jetFlame * (0.25 + 1.2 * gFly + 0.8 * gJumpK + 1.5 * gTake + 0.6 * clamp(-gVel, 0.0, 1.0) * gFly) * (0.8 + 0.4 * gBass);
        for (int s = 0; s < 2; s++) {
            vec3 nz = bodyW(vec3(s == 0 ? -0.08 : 0.08, 0.6, -0.2));
            vec3 tail = nz + (bodyW(vec3(0.0, -0.4, -0.25)) - bodyW(vec3(0.0))) * (0.6 + 0.4 * min(jet, 2.0)) * (1.0 + gFly);
            vec3 ba = tail - nz, oa = ro - nz;
            // closest approach ray-segment
            float bard = dot(ba, rd), baba = dot(ba, ba);
            float sP = clamp((dot(ba, oa) - bard * dot(rd, oa)) / max(baba - bard * bard, 1e-5), 0.0, 1.0);
            vec3 pt = nz + ba * sP;
            float tp = dot(pt - ro, rd);
            if (tp > 0.0 && tp < t + 0.2) {
                float d = length(ro + rd * tp - pt);
                float w = 0.018 + 0.03 * sP;
                fx += mix(vec3(1.0, 0.95, 0.8), mix(pal(0.0), vec3(1.0, 0.4, 0.05), 0.5), sP) * exp(-d * d / (w * w)) * (1.0 - sP) * 1.4 * min(jet, 2.5);
            }
        }
        // speed trail behind the visor + feet
        if (trailAmt > 0.0) {
            for (int k = 0; k < 2; k++) {
                vec3 a = R + (k == 0 ? vec3(0.0, 1.08, 0.0) : vec3(0.0, 0.25, 0.0));
                vec3 b = a + vec3(robotX(gZ - 3.0) - R.x, 0.0, -3.0) - vec3(0.0, k == 0 ? 0.0 : 0.0, 0.0);
                vec3 ba = b - a, oa = ro - a;
                float bard = dot(ba, rd), baba = dot(ba, ba);
                float sP = clamp((dot(ba, oa) - bard * dot(rd, oa)) / max(baba - bard * bard, 1e-5), 0.0, 1.0);
                vec3 pt = a + ba * sP;
                float tp = dot(pt - ro, rd);
                if (tp > 0.0 && tp < t + 0.1) {
                    float d = length(ro + rd * tp - pt);
                    fx += (k == 0 ? pal(0.0) : vec3(1.0, 0.05, 0.08)) * exp(-d / 0.02) * pow(1.0 - sP, 2.0) * 0.5 * trailAmt * (0.5 + gEnergy);
                }
            }
        }
    }
    // eye lasers
    if (gEyePow > 0.01) {
        for (int s = 0; s < 2; s++) {
            vec3 a = s == 0 ? gEyeA : gEyeB;
            vec3 ba = gEyeTR - a, oa = ro - a;
            float bard = dot(ba, rd), baba = dot(ba, ba);
            float sP = clamp((dot(ba, oa) - bard * dot(rd, oa)) / max(baba - bard * bard, 1e-5), 0.0, 1.0);
            vec3 pt = a + ba * sP; float tp = dot(pt - ro, rd);
            if (tp > 0.0 && tp < t + 0.3) {
                float d = length(ro + rd * tp - pt);
                fx += (vec3(1.0, 0.9, 0.9) * exp(-d * d / 0.00003) * 2.0 + pal(0.0) * exp(-d / 0.02) * 0.6) * gEyePow;
            }
        }
        vec3 rel = gEyeTR - ro; float tp = dot(rel, rd);
        if (tp > 0.0) {
            float d = length(rel - rd * tp);
            float boom = 0.7 + 0.5 * sin(TIME * 37.0) + gBeat;
            fx += (vec3(1.0, 0.85, 0.6) * exp(-d / 0.06) * 1.5 + vec3(1.0, 0.35, 0.05) * exp(-d / 0.35) * 0.5 + pal(0.0) * exp(-d / 0.9) * 0.15) * gEyePow * boom;
        }
    }
    // red tail-light streaks (Akira bike trails)
    if (trailAmt > 0.0) {
        float c0 = floor(gZ / 7.0) - 1.0;
        for (int ci = 0; ci < 4; ci++) {
            for (int k = 0; k < 3; k++) {
                float id = (c0 + float(ci)) * 3.0 + float(k);
                vec3 cp = carPos(id);
                if (cp.y < 0.0) continue;
                for (int sd = 0; sd < 2; sd++) {
                    vec3 a = unbend(vec3(cp.x + (sd == 0 ? -0.3 : 0.3), 0.27, cp.z - 0.9));
                    vec3 b = unbend(vec3(cp.x + (sd == 0 ? -0.3 : 0.3), 0.27, cp.z - 0.9 - 4.0 * trailAmt));
                    vec3 ba = b - a, oa = ro - a;
                    float bard = dot(ba, rd), baba = dot(ba, ba);
                    float sP = clamp((dot(ba, oa) - bard * dot(rd, oa)) / max(baba - bard * bard, 1e-5), 0.0, 1.0);
                    vec3 pt = a + ba * sP; float tp = dot(pt - ro, rd);
                    if (tp > 0.0 && tp < t + 0.05) {
                        float d = length(ro + rd * tp - pt);
                        fx += vec3(1.0, 0.04, 0.06) * exp(-d / 0.012) * pow(1.0 - sP, 1.5) * 0.8;
                    }
                }
            }
        }
    }
    // crash fireballs + smoke
    {
        float c0 = floor(gZ / 7.0) - 1.0;
        for (int ci = 0; ci < 4; ci++) {
            float c = c0 + float(ci);
            vec2 ck = crashK(c);
            vec3 cp = carPos(c * 3.0 + 1.0);
            if (ck.x < 0.5 || cp.y < 0.0) continue;
            vec3 P = unbend(vec3(cp.x, 0.5, cp.z));
            vec3 rel = P - ro; float tp = dot(rel, rd);
            if (tp < 0.0 || tp > t + 0.5) continue;
            float d = length(rel - rd * tp);
            float boom = exp(-ck.y * 1.2);
            float fire = 0.6 + 0.4 * sin(TIME * 23.0 + c) ;
            fx += (vec3(1.0, 0.9, 0.6) * exp(-d / (0.15 + 0.6 * (1.0 - boom))) * boom * 3.0 + vec3(1.0, 0.35, 0.05) * exp(-d / 0.3) * fire * 0.8 + pal(0.0) * exp(-d / 1.2) * 0.12) ;
        }
    }
    // landing dust ring
    if (gLand > 0.02 && abs(rd.y) > 1e-3) {
        float tp = (gR.y + 0.08 * gLand - 0.0 - ro.y) / rd.y;
        tp = (0.0 - ro.y) / rd.y;
        if (tp > 0.0 && tp < t + 0.1) {
            vec3 P = ro + rd * tp;
            float rad = 0.25 + (1.0 - gLand) * 1.3;
            fx += mix(vec3(0.8, 0.75, 0.7), pal(1.0), 0.4) * exp(-abs(length(P.xz - gR.xz) - rad) / 0.06) * gLand * 0.8;
        }
    }
    col += fx + halo * billboards * (0.7 + 0.6 * gBass);
    alpha = max(alpha, clamp(dot(fx, vec3(0.33)), 0.0, 1.0));
    if (gl > 0.5) col = col.brg * vec3(1.2, 0.9, 1.3);

    col *= exposure;
    col = aces(col);
    col = pow(col, vec3(1.0 / 2.2));
    col = mix(col, col * col * (3.0 - 2.0 * col), 0.75);                 // contrast S-curve
    col = max(mix(vec3(dot(col, vec3(0.299, 0.587, 0.114))), col, 1.3), 0.0); // saturation
    col *= 1.0 + (0.18 * audioBass + 0.1 * audioBeatPulse) * audioReact;
    col *= 1.0 - scanlines * 0.35 * step(0.5, fract(fc.y / max(2.0, px * 2.0)));
    col *= 1.0 - 0.25 * dot(uv, uv);

    // arcade HUD
    if (hudAmt > 0.0) {
        float s = floor(RENDERSIZE.y / 110.0);
        vec2 hp = (gl_FragCoord.xy - vec2(s * 4.0, RENDERSIZE.y - s * 9.0)) / s;
        float score = mod(floor(gZ * 10.0) + floor(gZ / 0.9) * 50.0 * coinAmt, 1e6);
        float on = number(mod(score, 1e6), floor(hp), 6);
        vec2 cp = (gl_FragCoord.xy - vec2(RENDERSIZE.x - s * 22.0, RENDERSIZE.y - s * 9.0)) / s;
        float coinIcon = step(length(cp - vec2(-3.0, 2.5)), 2.4);
        float cn = number(mod(floor(gZ / 0.9 * coinAmt), 1000.0), floor(cp), 3);
        vec3 hud = vec3(1.0) * on + vec3(1.0, 0.8, 0.2) * (cn + coinIcon * 0.9);
        col = mix(col, hud, clamp(on + cn + coinIcon, 0.0, 1.0) * hudAmt);
        // lives: pixel hearts under the score
        float lives = 3.0 - mod(floor(TIME / 25.0), 3.0);
        vec2 hq = (gl_FragCoord.xy - vec2(s * 4.0, RENDERSIZE.y - s * 17.0)) / s;
        for (int i = 0; i < 3; i++) {
            vec2 p = floor(hq - vec2(float(i) * 7.0, 0.0));
            if (p.x < 0.0 || p.x > 4.0 || p.y < 0.0 || p.y > 4.0) continue;
            float row = 4.0 - p.y;
            float bits = row < 0.5 ? 10.0 : (row < 2.5 ? 31.0 : (row < 3.5 ? 14.0 : 4.0));
            float px = mod(floor(bits / exp2(4.0 - p.x)), 2.0);
            bool alive = float(i) < lives;
            vec3 hc = alive ? vec3(1.0, 0.1, 0.2) : vec3(0.25) * step(0.5, fract(TIME * 2.0));
            col = mix(col, hc, px * hudAmt);
        }
        // battery: outline + segments (green -> red), bolt flash when charging
        vec2 bq = (gl_FragCoord.xy - vec2(s * 26.0, RENDERSIZE.y - s * 17.0)) / s;
        if (bq.x > -0.5 && bq.x < 17.5 && bq.y > -0.5 && bq.y < 5.5) {
            float outline = step(bq.x, 0.5) + step(16.5, bq.x) * step(bq.x, 17.5) * step(1.5, bq.y) * step(bq.y, 3.5) + step(15.5, bq.x) * step(bq.x, 16.5) + step(bq.y, 0.5) + step(4.5, bq.y);
            outline *= step(bq.x, 16.5) + step(1.5, bq.y) * step(bq.y, 3.5);
            float seg = floor((bq.x - 1.5) / 3.0);
            float fill = step(1.5, bq.x) * step(bq.x, 14.5) * step(1.5, bq.y) * step(bq.y, 3.5) * step(seg + 0.5, gBat * 5.0) * step(0.5, fract((bq.x - 1.5) / 3.0) * 3.0);
            vec3 bc = mix(vec3(1.0, 0.1, 0.1), vec3(0.2, 1.0, 0.3), smoothstep(0.15, 0.6, gBat));
            if (gBat < 0.2) bc *= step(0.5, fract(TIME * 3.0));
            col = mix(col, vec3(1.0), clamp(outline, 0.0, 1.0) * hudAmt);
            col = mix(col, bc, fill * hudAmt);
        }
    }
    col += (h21(gl_FragCoord.xy + fract(TIME) * 100.0) - 0.5) * 0.015;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), transparentBg ? alpha : 1.0);
}
