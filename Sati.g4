grammar Sati;

/* ==========================================
   Parser Rules (구문 분석 규칙)
   ========================================== */

practiceSession : practice+ EOF ;

practice
    : anapanasatiStmt   // 호흡 관찰
    | vipassanaStmt     // 위빳사나 관찰
    | hindranceControl  // 장애 및 유혹 제어
    | bojjhangaStmt     // 칠각지(깨달음의 요소) 전이 및 활성화 문장
    ;

// 1. 호흡 관찰 (Anapanasati)
anapanasatiStmt
    : BREATH_ACTION breathLength
    ;

breathLength
    : LONG | SHORT | REFINED
    ;

// 2. 위빳사나 (Vipassana)
vipassanaStmt
    : OBSERVE domain objectState
    ;

domain
    : BODY | FEELING | MIND | DHAMMA | COGNITION
    ;

objectState
    : IDENTIFIER | HINDRANCE_TYPE
    ;

// 3. 장애 및 유혹 제어 (Hindrance Control)
hindranceControl
    : ARISE HINDRANCE_TYPE ARROW APPLY_SATI ARROW RESULT controlResult
    ;

controlResult
    : EXTINGUISHED | CALM | DROP
    ;

// 4. ★ 새롭게 추가된 칠각지 규칙 (Bojjhanga Statements)
// 칠각지는 고정된 상태가 아니라 흐름입니다.
// 예: "arise sati -> awaken dhamma_vicaya -> awaken viriya"
bojjhangaStmt
    : ARISE bojjhangaFactor (ARROW AWAKEN bojjhangaFactor)*
    ;

bojjhangaFactor
    : SATI             // 1. 염각지 (알아차림)
    | DHAMMA_VICAYA    // 2. 택법각지 (진리 간택/조사)
    | VIRIYA           // 3. 정진각지 (에너지/노력)
    | PITI             // 4. 희각지 (기쁨/희열)
    | PASSADDHI        // 5. 경안각지 (평온/몸과 마음의 가벼움)
    | SAMADHI          // 6. 정각지 (삼매/집중)
    | UPEKKHA          // 7. 사각지 (평정/바라봄)
    ;


/* ==========================================
   Lexer Rules (어휘 분석 규칙)
   ========================================== */

// Keywords & Operators
OBSERVE    : 'observe' | '관찰' ;
ARISE      : 'arise' | '일어남' | '발현' ;
APPLY_SATI : 'apply sati' | '알아차림' ;
RESULT     : 'result' | '결과' ;
AWAKEN     : 'awaken' | '깨움' | '이끎' | '➔' ; // 다음 각지를 깨우는 연산자
ARROW      : '->' | '→' ;

// Breath & Domains
BREATH_ACTION : 'inhale' | 'exhale' | '숨을들이쉼' | '숨을내쉼' ;
LONG          : 'long' | '길게' ;
SHORT         : 'short' | '짧게' ;
REFINED       : 'refined' | '미세하게' ;

BODY      : 'body' | '신' | '몸' ;
FEELING   : 'feeling' | '수' | '느낌' ;
MIND      : 'mind' | '심' | '마음' ;
DHAMMA    : 'dhamma' | '법' ;
COGNITION : 'cognition' | '상' | '인식' ;

// Hindrances & Results
HINDRANCE_TYPE : 'craving' | 'anger' | 'sloth' | 'restlessness' | 'doubt' | 'boredom' ;
EXTINGUISHED   : 'extinguish' | '소멸' ;
CALM           : 'calm' | '평온' ;
DROP           : 'drop' | '소멸됨' | '흘려보냄' ;

// ★ 칠각지 토큰 정의 (한글/영어 동시 지원)
SATI          : 'sati' | '염각지' | '알아차림' ;
DHAMMA_VICAYA : 'dhamma_vicaya' | '택법각지' | '가려냄' ;
VIRIYA        : 'viriya' | '정진각지' | '에너지' ;
PITI          : 'piti' | '희각지' | '희열' ;
PASSADDHI     : 'passaddhi' | '경안각지' | '편안함' ;
SAMADHI       : 'samadhi' | '정각지' | '삼매' ;
UPEKKHA       : 'upekkha' | '사각지' | '평정' ;

// Common
IDENTIFIER : [a-zA-Z가-힣_][a-zA-Z0-9가-힣_]* ;
WS         : [ \t\r\n]+ -> skip ;