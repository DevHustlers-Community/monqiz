export function HeroIllustration() {
  return (
    <div className="hero-ref-wrapper" aria-hidden="true">
      <svg
        className="hero-ref-svg"
        viewBox="0 0 880 540"
        preserveAspectRatio="xMinYMid slice"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        focusable="false"
      >
        <defs>
          {/* Soft atmospheric blush background curtains */}
          <linearGradient id="bg-curtain-top" x1="0" y1="0" x2="540" y2="340" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FAD9DF" stopOpacity="0.95" />
            <stop offset="52%" stopColor="#FCE9EC" stopOpacity="0.6" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="bg-curtain-mid" x1="0" y1="160" x2="740" y2="490" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#F6C5CE" stopOpacity="0.72" />
            <stop offset="45%" stopColor="#FBE0E5" stopOpacity="0.48" />
            <stop offset="82%" stopColor="#FFF4F6" stopOpacity="0.2" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="bg-curtain-bottom" x1="0" y1="340" x2="800" y2="540" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#F6C2CC" stopOpacity="0.58" />
            <stop offset="52%" stopColor="#FDEAEF" stopOpacity="0.35" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          {/* Silk Ribbon Layer Gradients — rich overlapping translucent reds */}
          <linearGradient id="silk-wash-core" x1="0" y1="150" x2="585" y2="290" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#D6363E" stopOpacity="0.78" />
            <stop offset="28%" stopColor="#B91C1C" stopOpacity="0.88" />
            <stop offset="60%" stopColor="#E14B50" stopOpacity="0.68" />
            <stop offset="88%" stopColor="#F48D92" stopOpacity="0.36" />
            <stop offset="100%" stopColor="#FEE2E2" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="silk-sheet-a" x1="0" y1="145" x2="585" y2="282" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#DC444C" stopOpacity="0.86" />
            <stop offset="26%" stopColor="#B91C1C" stopOpacity="0.94" />
            <stop offset="62%" stopColor="#DC2626" stopOpacity="0.82" />
            <stop offset="90%" stopColor="#F2767A" stopOpacity="0.42" />
            <stop offset="100%" stopColor="#FEE2E2" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="silk-sheet-b" x1="0" y1="245" x2="585" y2="300" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#D42F37" stopOpacity="0.9" />
            <stop offset="30%" stopColor="#A6141C" stopOpacity="0.82" />
            <stop offset="60%" stopColor="#E54D52" stopOpacity="0.58" />
            <stop offset="86%" stopColor="#F6A2A7" stopOpacity="0.32" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="silk-sheet-c" x1="0" y1="168" x2="578" y2="286" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#B71C24" stopOpacity="0.92" />
            <stop offset="22%" stopColor="#7C0D14" stopOpacity="0.98" />
            <stop offset="50%" stopColor="#C62828" stopOpacity="0.94" />
            <stop offset="76%" stopColor="#D93030" stopOpacity="0.8" />
            <stop offset="93%" stopColor="#EA676B" stopOpacity="0.36" />
            <stop offset="100%" stopColor="#FEE2E2" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="silk-sheet-d" x1="0" y1="265" x2="460" y2="275" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#8A0E16" stopOpacity="0.95" />
            <stop offset="36%" stopColor="#5D080E" stopOpacity="0.88" />
            <stop offset="72%" stopColor="#B91C1C" stopOpacity="0.68" />
            <stop offset="100%" stopColor="#EF4444" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="silk-veil-front" x1="18" y1="175" x2="540" y2="300" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.1" />
            <stop offset="24%" stopColor="#FFFFFF" stopOpacity="0.34" />
            <stop offset="52%" stopColor="#FFE4E6" stopOpacity="0.26" />
            <stop offset="80%" stopColor="#FFFFFF" stopOpacity="0.2" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          {/* Crisp luminous edge-line gradients */}
          <linearGradient id="rim-light-1" x1="0" y1="168" x2="570" y2="282" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.3" />
            <stop offset="20%" stopColor="#FFFFFF" stopOpacity="0.94" />
            <stop offset="52%" stopColor="#FFE4E6" stopOpacity="0.85" />
            <stop offset="84%" stopColor="#FFFFFF" stopOpacity="0.78" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="rim-light-2" x1="0" y1="260" x2="560" y2="288" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.15" />
            <stop offset="30%" stopColor="#FECDD3" stopOpacity="0.88" />
            <stop offset="68%" stopColor="#FFFFFF" stopOpacity="0.74" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          <linearGradient id="rim-light-pulse" x1="0" y1="176" x2="555" y2="280" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0" />
            <stop offset="32%" stopColor="#FFFFFF" stopOpacity="0.98" />
            <stop offset="72%" stopColor="#FFE4E6" stopOpacity="0.92" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>

          {/* Hospital 3D facade shading */}
          <linearGradient id="hosp-center-front" x1="454" y1="158" x2="454" y2="290" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" />
            <stop offset="70%" stopColor="#FDF0F2" />
            <stop offset="100%" stopColor="#F5CFD6" />
          </linearGradient>

          <linearGradient id="hosp-side-shade" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="#FADCE1" />
            <stop offset="100%" stopColor="#ECB6C0" />
          </linearGradient>

          <linearGradient id="hosp-far-shade" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="#F4C4CD" />
            <stop offset="100%" stopColor="#E4A9B4" />
          </linearGradient>

          <linearGradient id="hosp-base-fade" x1="440" y1="246" x2="440" y2="302" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFF5F6" stopOpacity="0" />
            <stop offset="68%" stopColor="#FCE7EB" stopOpacity="0.78" />
            <stop offset="100%" stopColor="#FFF5F6" stopOpacity="0.94" />
          </linearGradient>

          {/* Biconcave 3D Red Blood Cell shading */}
          <radialGradient id="rbc-outer" cx="38%" cy="32%" r="65%">
            <stop offset="0%" stopColor="#F05252" />
            <stop offset="50%" stopColor="#C62828" />
            <stop offset="86%" stopColor="#8E1717" />
            <stop offset="100%" stopColor="#660D12" />
          </radialGradient>

          <radialGradient id="rbc-dimple" cx="56%" cy="56%" r="58%">
            <stop offset="0%" stopColor="#620A10" stopOpacity="0.94" />
            <stop offset="60%" stopColor="#991B1B" stopOpacity="0.74" />
            <stop offset="100%" stopColor="#C62828" stopOpacity="0" />
          </radialGradient>

          <radialGradient id="rbc-specular" cx="30%" cy="28%" r="48%">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.62" />
            <stop offset="60%" stopColor="#FECACA" stopOpacity="0.18" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </radialGradient>

          <radialGradient id="medallion-glow" cx="50%" cy="50%" r="50%">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.52" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </radialGradient>

          <radialGradient id="flare-glow" cx="50%" cy="50%" r="50%">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="1" />
            <stop offset="40%" stopColor="#FFE4E6" stopOpacity="0.7" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </radialGradient>

          <filter id="soft-rbc-shadow" x="-35%" y="-35%" width="170%" height="185%">
            <feDropShadow dx="0" dy="9" stdDeviation="9" floodColor="#8E1717" floodOpacity="0.24" />
          </filter>

          <filter id="silk-depth-shadow" x="-5%" y="-18%" width="112%" height="145%">
            <feDropShadow dx="0" dy="12" stdDeviation="12" floodColor="#7F1218" floodOpacity="0.22" />
          </filter>
        </defs>

        {/* === 1. Seamless Atmospheric Blush Background Waves === */}
        <path
          d="M -20 0 L 440 0 C 392 84, 412 164, 348 228 C 276 300, 174 264, -20 302 Z"
          fill="url(#bg-curtain-top)"
        />
        <path
          className="ref-bg-wave"
          d="M -20 106 C 142 74, 258 130, 354 206 C 450 282, 534 248, 636 250 C 718 252, 788 298, 840 392 C 722 426, 572 446, 418 440 C 246 432, 96 474, -20 512 Z"
          fill="url(#bg-curtain-mid)"
        />
        <path
          d="M -20 416 C 122 392, 238 456, 404 450 C 568 444, 696 478, 814 540 L -20 540 Z"
          fill="url(#bg-curtain-bottom)"
        />

        {/* Delicate soft blush veil sweeping beneath the hospital */}
        <path
          d="M 118 378 C 234 442, 366 408, 450 326 C 508 268, 568 258, 622 272 C 560 288, 498 316, 438 376 C 348 464, 212 474, 98 398 Z"
          fill="#F9CFD6"
          fillOpacity="0.5"
        />

        {/* === 2. Minimalist 3D Hospital Complex emerging from the ribbon's tail === */}
        <g className="ref-hospital" transform="translate(8, -14)">
          {/* Far-left softer annex */}
          <rect x="380" y="222" width="42" height="68" rx="1.5" fill="url(#hosp-far-shade)" stroke="#E4A9B4" strokeWidth="0.6" />
          <g fill="#C98893" fillOpacity="0.68">
            <rect x="388" y="233" width="4.5" height="8" rx="0.8" />
            <rect x="398" y="233" width="4.5" height="8" rx="0.8" />
            <rect x="408" y="233" width="4.5" height="8" rx="0.8" />
            <rect x="388" y="246" width="4.5" height="8" rx="0.8" />
            <rect x="398" y="246" width="4.5" height="8" rx="0.8" />
            <rect x="408" y="246" width="4.5" height="8" rx="0.8" />
          </g>

          {/* Mid-left wing */}
          <rect x="410" y="196" width="46" height="96" rx="1.5" fill="url(#hosp-side-shade)" stroke="#E9B8C1" strokeWidth="0.6" />
          <g fill="#C07C88" fillOpacity="0.62">
            <rect x="419" y="209" width="5" height="9.5" rx="0.8" />
            <rect x="429" y="209" width="5" height="9.5" rx="0.8" />
            <rect x="439" y="209" width="5" height="9.5" rx="0.8" />
            <rect x="419" y="225" width="5" height="9.5" rx="0.8" />
            <rect x="429" y="225" width="5" height="9.5" rx="0.8" />
            <rect x="439" y="225" width="5" height="9.5" rx="0.8" />
            <rect x="419" y="241" width="5" height="9.5" rx="0.8" />
            <rect x="429" y="241" width="5" height="9.5" rx="0.8" />
            <rect x="439" y="241" width="5" height="9.5" rx="0.8" />
          </g>

          {/* Right annex wing */}
          <rect x="510" y="208" width="35" height="82" rx="1.5" fill="url(#hosp-side-shade)" stroke="#E9B8C1" strokeWidth="0.6" />
          <g fill="#C98893" fillOpacity="0.6">
            <rect x="519" y="221" width="4.5" height="9" rx="0.8" />
            <rect x="529" y="221" width="4.5" height="9" rx="0.8" />
            <rect x="519" y="236" width="4.5" height="9" rx="0.8" />
            <rect x="529" y="236" width="4.5" height="9" rx="0.8" />
          </g>

          {/* Central Main White Tower */}
          <rect x="450" y="166" width="64" height="126" rx="2" fill="url(#hosp-center-front)" stroke="#EFCAD1" strokeWidth="0.8" />
          <rect x="448" y="163" width="68" height="5.5" rx="1" fill="#F0BFC7" />
          <rect x="507" y="168.5" width="7" height="123" fill="#F2C4CC" fillOpacity="0.6" />

          {/* Crisp Crimson Medical Cross */}
          <rect x="476.5" y="182" width="11" height="33" rx="1.5" fill="#C62828" />
          <rect x="465.5" y="193" width="33" height="11" rx="1.5" fill="#C62828" />

          {/* Central tower lower windows */}
          <g fill="#CE8E99" fillOpacity="0.55">
            <rect x="462" y="229" width="5.5" height="9" rx="0.8" />
            <rect x="473" y="229" width="5.5" height="9" rx="0.8" />
            <rect x="485" y="229" width="5.5" height="9" rx="0.8" />
            <rect x="496" y="229" width="5.5" height="9" rx="0.8" />
          </g>

          {/* Soft blush mist fading the bottom of the hospital into the silk flow */}
          <rect x="372" y="252" width="180" height="46" fill="url(#hosp-base-fade)" />
        </g>

        {/* === 3. Unified Multi-Layered Translucent Crimson Silk Wave === */}
        {/* Core unifying blush-crimson wash bridging all folds seamlessly (no white gap) */}
        <path
          className="ref-silk ref-silk--lower"
          d="M -18 148 C 86 130, 148 188, 224 260 C 296 328, 366 332, 448 286 C 496 260, 536 254, 588 276 C 534 268, 494 288, 446 328 C 362 400, 272 426, 188 360 C 110 298, 58 292, -18 338 Z"
          fill="url(#silk-wash-core)"
        />

        {/* Sheet B: Deep sweeping translucent under-fold hugging the core wave */}
        <path
          className="ref-silk ref-silk--lower"
          d="M -18 226 C 72 222, 134 294, 218 358 C 288 412, 360 384, 444 312 C 488 274, 530 262, 582 276 C 530 274, 490 292, 446 332 C 364 406, 276 436, 198 378 C 118 318, 66 266, -18 294 Z"
          fill="url(#silk-sheet-b)"
        />

        {/* Sheet A: High back sweeping translucent crimson ribbon */}
        <g filter="url(#silk-depth-shadow)">
          <path
            className="ref-silk ref-silk--back"
            d="M -18 144 C 84 122, 148 176, 222 246 C 292 312, 358 314, 438 274 C 488 250, 528 250, 582 276 C 528 260, 484 266, 428 298 C 346 346, 272 342, 196 266 C 122 192, 68 182, -18 220 Z"
            fill="url(#silk-sheet-a)"
          />
        </g>

        {/* Sheet D: Deep wine-crimson overlapping fold creating rich woven depth */}
        <path
          className="ref-silk ref-silk--deep"
          d="M -18 242 C 62 218, 124 206, 196 264 C 260 314, 312 332, 386 294 C 420 276, 450 262, 484 264 C 440 278, 404 302, 360 326 C 286 364, 230 332, 170 288 C 102 238, 52 278, -18 314 Z"
          fill="url(#silk-sheet-d)"
        />

        {/* Sheet C: Main sweeping glossy crimson silk sheet connecting Donor -> Drop -> Hospital */}
        <path
          className="ref-silk ref-silk--main"
          d="M -18 164 C 66 138, 134 158, 206 226 C 276 290, 338 334, 428 292 C 480 266, 522 256, 578 278 C 522 266, 476 282, 418 316 C 326 368, 248 314, 178 250 C 108 186, 50 198, -18 246 Z"
          fill="url(#silk-sheet-c)"
        />

        {/* Sheet E: Front sheer glass-like highlight veil across the curve */}
        <path
          className="ref-silk ref-silk--veil"
          d="M 10 172 C 94 156, 150 198, 220 272 C 278 334, 346 352, 438 298 C 480 272, 518 262, 558 272 C 512 270, 470 290, 420 320 C 330 374, 258 344, 198 278 C 130 202, 82 178, 10 194 Z"
          fill="url(#silk-veil-front)"
        />

        {/* === 4. Razor-Fine Luminous Silk Rim-Light Threads === */}
        <path
          d="M -18 164 C 66 138, 134 158, 206 226 C 276 290, 338 334, 428 292 C 480 266, 522 256, 578 278"
          stroke="url(#rim-light-1)"
          strokeWidth="2.3"
          strokeLinecap="round"
        />
        <path
          d="M -18 246 C 50 198, 108 186, 178 250 C 248 314, 326 368, 418 316 C 476 282, 522 266, 578 278"
          stroke="url(#rim-light-2)"
          strokeWidth="1.65"
          strokeLinecap="round"
        />
        <path
          d="M -18 226 C 72 222, 134 294, 218 358 C 288 412, 360 384, 444 312 C 488 274, 530 262, 582 276"
          stroke="#FFE4E6"
          strokeOpacity="0.68"
          strokeWidth="1.25"
          strokeLinecap="round"
        />

        {/* Continuous subtle flowing light shimmer along the main rim edge */}
        <path
          className="ref-rim-flow"
          d="M -18 164 C 66 138, 134 158, 206 226 C 276 290, 338 334, 428 292 C 480 266, 522 256, 578 278"
          stroke="url(#rim-light-pulse)"
          strokeWidth="2.8"
          strokeLinecap="round"
          strokeDasharray="92 240"
        />
        <path
          className="ref-rim-flow ref-rim-flow--slow"
          d="M -18 246 C 50 198, 108 186, 178 250 C 248 314, 326 368, 418 316 C 476 282, 522 266, 578 278"
          stroke="#FFFFFF"
          strokeOpacity="0.88"
          strokeWidth="1.8"
          strokeLinecap="round"
          strokeDasharray="58 260"
        />

        {/* Subtle glowing flare where the ribbon wraps the front base of the hospital */}
        <g transform="translate(502, 268)">
          <g className="ref-flare">
            <circle r="18" fill="url(#flare-glow)" />
            <path d="M 0 -10 L 1.7 -1.7 L 10 0 L 1.7 1.7 L 0 10 L -1.7 1.7 L -10 0 L -1.7 -1.7 Z" fill="#FFFFFF" fillOpacity="0.94" />
          </g>
        </g>

        {/* === 5. Integrated Minimal Medallions Centered INSIDE the Silk Wave === */}
        {/* Donor user silhouette medallion seated inside the high left crimson crest */}
        <g transform="translate(94, 200)">
          <circle r="32" fill="url(#medallion-glow)" />
          <circle r="24" fill="#8C1018" fillOpacity="0.48" stroke="#FFFFFF" strokeOpacity="0.94" strokeWidth="1.75" />
          <circle r="19" fill="#B91C1C" fillOpacity="0.72" />
          <circle cx="0" cy="-4.5" r="5.2" fill="#FFFFFF" />
          <path
            d="M -9.5 10.5 C -9.5 5.2, -5.2 2.5, 0 2.5 C 5.2 2.5, 9.5 5.2, 9.5 10.5 Z"
            fill="#FFFFFF"
          />
        </g>

        {/* Blood drop medallion seated squarely in the converging middle valley */}
        <g transform="translate(274, 294)">
          <circle r="29" fill="url(#medallion-glow)" />
          <circle r="21.5" fill="#9E141C" fillOpacity="0.54" stroke="#FFFFFF" strokeOpacity="0.95" strokeWidth="1.75" />
          <circle r="17" fill="#C62828" fillOpacity="0.82" />
          <path
            d="M 0 -10.2 C 0 -10.2 -7.2 -0.6 -7.2 4.4 C -7.2 8.4 -3.98 11.4 0 11.4 C 3.98 11.4 7.2 8.4 7.2 4.4 C 7.2 -0.6 0 -10.2 0 -10.2 Z"
            fill="#FFFFFF"
          />
        </g>

        {/* === 6. Sculpted 3D Biconcave Red Blood Cells (floating gently) === */}
        <g transform="translate(88, 362) rotate(18)">
          <g className="ref-rbc ref-rbc--a" filter="url(#soft-rbc-shadow)">
            <ellipse rx="28" ry="18" fill="url(#rbc-outer)" />
            <ellipse rx="15" ry="9" fill="url(#rbc-dimple)" />
            <ellipse cx="-5" cy="-5" rx="18" ry="8" fill="url(#rbc-specular)" />
            <path
              d="M -21 -6 C -13 -14, 4 -15, 16 -9"
              stroke="#FFFFFF"
              strokeOpacity="0.48"
              strokeWidth="2"
              strokeLinecap="round"
            />
          </g>
        </g>

        <g transform="translate(202, 146) rotate(-24)">
          <g className="ref-rbc ref-rbc--b" filter="url(#soft-rbc-shadow)">
            <ellipse rx="13.5" ry="9.5" fill="url(#rbc-outer)" />
            <ellipse rx="6.8" ry="4.6" fill="url(#rbc-dimple)" />
            <ellipse cx="-2.5" cy="-2.5" rx="8" ry="4" fill="url(#rbc-specular)" />
          </g>
        </g>

        <g transform="translate(418, 388) rotate(-14)">
          <g className="ref-rbc ref-rbc--c" filter="url(#soft-rbc-shadow)">
            <ellipse rx="20.5" ry="13.8" fill="url(#rbc-outer)" />
            <ellipse rx="10.5" ry="6.5" fill="url(#rbc-dimple)" />
            <ellipse cx="-3.5" cy="-3.5" rx="13" ry="5.5" fill="url(#rbc-specular)" />
            <path
              d="M -14 -4 C -8 -10, 4 -10, 12 -6"
              stroke="#FFFFFF"
              strokeOpacity="0.42"
              strokeWidth="1.5"
              strokeLinecap="round"
            />
          </g>
        </g>

        {/* === 7. Delicate Scattered Crimson Micro-Droplets === */}
        <g className="ref-specks" fill="#C62828">
          <circle cx="48" cy="112" r="2.8" fillOpacity="0.72" />
          <circle cx="176" cy="196" r="2" fillOpacity="0.58" />
          <circle cx="242" cy="206" r="1.6" fillOpacity="0.45" />
          <circle cx="122" cy="406" r="2" fillOpacity="0.5" />
          <circle cx="152" cy="394" r="1.4" fillOpacity="0.42" />
          <circle cx="198" cy="404" r="2.4" fillOpacity="0.55" />
          <circle cx="216" cy="424" r="1.5" fillOpacity="0.38" />
          <circle cx="76" cy="426" r="1.8" fillOpacity="0.4" />
          <circle cx="352" cy="342" r="1.8" fillOpacity="0.48" />
          <circle cx="534" cy="246" r="1.4" fillOpacity="0.45" />
        </g>
      </svg>
    </div>
  );
}
