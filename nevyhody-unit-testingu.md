# Nevýhody a obmedzenia unit testingu

Chcem, aby sme si na začiatku povedali na rovinu, do čoho ideme. Unit testovanie nie je zázračné riešenie a nechcem ho tak predávať. Je to prax, ktorá nás bude stáť čas a energiu, a nie je isté, že sa nám všade oplatí. Preto začíname nevýhodami. Ak ich budeme poznať dopredu, budeme vedieť, čo sledovať a kedy povedať, že to nefunguje.

Nejde o to, že ja už viem, ako to má byť, a vy to máte začať robiť. Chcem to vyskúšať spolu, na reálnom projekte, a pozrieť sa, čo nám to naozaj prinesie.

## Počiatočná cena

- viac kódu
- viac snahy (aby sme testy vytvorili)
- veľa učenia sa (aj keď sme celkom šikovní)
- krátkodobé spomalenie vývoja: testy sa musia napísať, resp. navrhnúť, a to chce viac času. Časom by nám mali pomáhať s menej zabugovaným vývojom, ale či sa to u nás naozaj stane, práve skúšame zistiť.

Tomuto sa nevyhneme. Za začiatok sa platí.

## Limity

- samy o sebe toho až tak moc nepokryjú. Dôležité je si to uvedomiť: dobré testovanie = viac vrstiev testovania.
- nehovoria nič o integračných problémoch (API, ktoré nám vracia zlé dáta, niekto rozbije procedúru, atď.)

Zelené unit testy neznamenajú, že všetko funguje. Sú jedna vrstva dôvery navyše, nie záruka.

## Cena, ak to urobíme zle

- ťažko sa píšu
- kazia sa z nesprávnych dôvodov

Toto je časť, kde sa vieme zlepšiť. Aj preto do toho ideme spolu a pomaly, nie od zajtra všade.

## A ďalšie nevýhody

- **falošné sebavedomie:** veľa prechádzajúcich testov, ktoré overujú nesprávnu vec, nám toho moc nepovedia
- **udržiavanie pri zmene požiadaviek:** testy je ťažké udržiavať pri nových, meniacich sa projektoch (skúsenosť z FROG)
- **nadmerná abstrakcia:** izolovanie závislostí znamená interfaces na miestach, kde by možno bolo jednoduchšie ich nemať
- **cena refaktoringu pri tvorbe testov:** pri existujúcich projektoch treba štruktúru kódu prispôsobiť pre testovanie (a to nesie riziko nových chýb)
- **pomalé alebo nestabilné testy:** ak trvajú dlho alebo zlyhávajú náhodne, prestaneme ich púšťať
- **udržanie praxe pod časovým tlakom:** testy odpadajú ako prvé, a to sa nám môže stať tiež

## Kedy to za námahu nestojí

Nie všade to dáva zmysel a nebudeme to predstierať:

- prototypy / throwaway kód
- jednoduché CRUD aplikácie / projekty s minimom komplexnej logiky
- kód, ktorý je len prepojenie (glue) s minimom vlastnej logiky
- staré projekty, kde by prispôsobenie kódu pre testovanie znamenalo veľký a rizikový refaktoring

## Prečo to chceme skúsiť aj tak

Viac učenia sa a snahy je cena, ale zároveň to veľa dáva:

- je to naša práca :)
- je to zdroj benefitov, ktoré z unit testov chceme vytiahnuť
- buduje to expertízu
- učí nás to premýšľať o dizajne kódu

Zatiaľ je to pokus. Ak sa po pilote ukáže, že sa nám to v niečom neoplatí, poviem to rovnako otvorene ako teraz nevýhody a spolu rozhodneme, čo ďalej.
