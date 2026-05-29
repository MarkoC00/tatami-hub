# Spec: Štampaj raspored — PDF export za bracket

**Datum:** 2026-05-28

## Context

Organizatori turnira trebaju mogućnost da odštampaju raspored mečeva za izabranu kategoriju. Trenutno ne postoji ni print ni PDF funkcionalnost u aplikaciji. Dugme "Štampaj raspored" dodaje se u Borbe/Kate traku kako bi korisnik mogao jednim klikom preuzeti PDF izabrane kategorije.

## Odluke dizajna

| Pitanje | Odluka |
|---|---|
| Pozicija dugmeta | Ghost dugme na far-right u `.tip-selector` traci |
| PDF biblioteka | `html2pdf.js` (npm paket) |
| PDF sadržaj | Zaglavlje (naziv turnira, datum, lokacija, datum štampe) + kategorija badge + bracket |
| PDF orijentacija | Landscape, A4 |

## Arhitektura

### Novi fajl: `StampanjeServis`

`diplomski-frontend/src/app/core/services/stampanje.servis.ts`

- Injekcija: `providedIn: 'root'`
- Metod: `async stampaj(element: HTMLElement, meta: StampanjeMeta): Promise<void>`
  - Kreira off-screen wrapper div sa HTML zaglavljem (naziv turnira, datum, lokacija, badge kategorije, broj takmičara, datum štampe)
  - Klonira prosleđeni `element` i dodaje ga u wrapper
  - Poziva `html2pdf()` na wrapperu sa landscape A4 opcijama
  - Čisti privremeni DOM element nakon generisanja

```typescript
interface StampanjeMeta {
  nazivTurnira: string;
  datum?: string;
  lokacija?: string;
  tipKategorije: string;       // "Borbe" | "Kate"
  nazivKategorije: string;
  brojTakmicara: number;
}
```

### Izmene: `turnir-detail.component.html`

1. Dodati `#bracketZona` template referentu na `.kategorija-blok` div (linija ~211)
2. U `.tip-selector` div (linija ~184) dodati spacer i dugme desno:
   ```html
   <div class="tip-spacer"></div>
   <button class="stampaj-btn"
     [disabled]="!mozeDaStampa()"
     (click)="stampajRaspored()">
     🖨 Štampaj raspored
   </button>
   ```

### Izmene: `turnir-detail.component.ts`

1. `@ViewChild('bracketZona', { read: ElementRef }) bracketZona!: ElementRef`
2. Injektovati `StampanjeServis`
3. Dodati:
   - `mozeDaStampa(): boolean` — vraća `true` kad `izabranaKategorija` postoji i ima `mecevi`
   - `async stampajRaspored()` — gradi `StampanjeMeta` iz `turnir` i `izabranaKategorija`, poziva `stampanjeServis.stampaj(bracketZona.nativeElement, meta)`

### Izmene: `turnir-detail.component.css`

Dodati stilove:
- `.tip-spacer` — `flex: 1`
- `.stampaj-btn` — ghost stil (transparent background, border, siva boja), hover efekat, `disabled` opacity

### Paket

```bash
cd diplomski-frontend && npm install html2pdf.js
```

Tip deklaracija (`@types/html2pdf.js`) nije dostupan — koristiti `declare module 'html2pdf.js'` u `src/app/core/services/stampanje.servis.ts` ili kreirati `src/typings.d.ts`.

## Provera (end-to-end)

1. `cd diplomski-frontend && npm install html2pdf.js`
2. `ng serve` — proveriti da nema kompilacijskih grešaka
3. Navigirati na detalj turnira sa izvlačenjem
4. Proveriti da dugme "🖨 Štampaj raspored" stoji desno u Borbe/Kate traci
5. Proveriti da je dugme disabled kad nema izabrane kategorije s bracketom
6. Kliknuti dugme — browser treba da preuzme `.pdf` fajl
7. Otvoriti PDF — proveriti: naziv turnira, datum, lokacija, kategorija badge, bracket mečevi
8. Testirati s single-bracket kategorijom (≤16) i two-leg (17-32)
