# FitLife - Strategisk domænemodel

**Gruppe:** HISE  **Dato:** 24-11-2026

---

## Tabel 1 - Forretningskompetencer

| Kompetence                             | "Evnen til at ..."                                               | Begrundelse                                                                          | Core / Supporting / Generic |
|----------------------------------------|------------------------------------------------------------------|--------------------------------------------------------------------------------------|----------------------------|
| Holdtræning                            | Oprette, Tilmelde og se Hold                                     | Understøtter ditekte virksomhedens værdiskabelse                                     | Core                       |
| Personlig træning                      | Anmod, Godkend og Registre, samt Udførsel af Træningsplan        | Skaber direkte værdi for medlemmerne igennem individualiseret træning                | Core                       |
| Medlemsadministration                  | Betaling, Oprettelse, Adgang og Kundeservice                     | Understøtter daglig drift som kræves af alle fitnesscentre                           | Generic                    |
| Digital Kommunikation og Markedsføring | Reklamer, informationer, arrangementer og video træningssesioner | Bidrager indirekte til værdiskabelsen ved at understøtte salget og anvendelsen af træningstilbud | Supporting                 |

### Verifikation af de fastlagte kernekompetencer

> **Holdtræning** — evnen til at Oprette, Tilmelde og se Hold.

| Kriterium | Opfyldt? | Begrundelse                                                                                                               |
|---|----------|---------------------------------------------------------------------------------------------------------------------------|
| Skaber reel konkurrencefordel | x        | FitLife tilbyder mulighed for at træne i fællesskab, hvilket skaber social værdi, motivation og øget medlemstilfredsheds. |
| Svær at kopiere |          | Holdtræning i sig selv er let kopirere, men ikke det sociale fælleskab                                                    |
| Understøtter strategien direkte | x        | Understøtter FitLifes formål om at tilbyde varierede træningsmuligheder                                                   |

**Stærkeste anden core-kandidat, og hvorfor den ikke blev valgt:**
 Personlig træning er også en core kompetance, men det sociale aspekt og fællesskabet i fitnescenteret som holdtræning i højere grad tilfører skaber større værdi. 
---

## Tabel 2 - Forretningsfunktioner i vores kernekompetence

**Kernekompetence (fastlagt):** Holdtræning

| Forretningsfunktion | Beskrivelse                                                     |
|--------------------|-----------------------------------------------------------------|
| Oprette nyt hold   | Trænere opretter et ny hold til holdtræning på webappen         |
| Tilmeld Hold       | Medlemmer kan tilmelde sig et ledigt hold                       |
| Se Tilmeldte       | Trænere og medlemmer kan se hvem der er tilmeldt holdet         |
| Holdbeskrivelse    | Træneren kan oprette og ændre i holdtræningsplanen og medlemmer kan se det |

---

## Tabel 3 - DDD-underdomæner

| Underdomæne        | Ansvarsområde                             | Funktioner fra Tabel 2 | Type | Konsekvens (byg / køb / integrér) |
|--------------------|-------------------------------------------|-----------------------|------|-----------------------------------|
| Holdadministration | Opretellese og vedligeholdelse            | Oprette nyt hold      | Core | Byg selv                          |
| Holdadministration | Information om hold og træningsindhold    | Holdbeskrivelse       | Core | Byg selv                          |
| Holdbokking        | Håndterings af tilmeldinger og afmeldinger | Tilmeld hold          | Core | Byg selv                          |
| Holdbooking        | Administration af deltagerlister          | Se Tilmeldte          | Core | Byg selv                          |

**Generiske underdomæner vi får brug for, men ikke bygger selv:**

| Underdomæne | Hvorfor generic?                                             | Hvad gør vi i stedet? |
|-------------|--------------------------------------------------------------|-----------------------|
| Betaling    | Der findes gode løsninger og det skaber ikke koncurancefordel | Køber det             |
| CRM         | ingen koncurancefordel heller                                | Køber det             |

---

## Tabel 4 - Afgrænsede kontekster / Bounded Contexts
Vi har ikke delt det mere op fordi, vores underdomæner har kun én bounded context og derfor kun ét regelsæt.
### Kontekst 1: Holdadministration

| |                                                                                                                                                                                                                    |
|---|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Underdomæner** | Holdadministration                                                                                                                                                                                                 |
| **Nøglebegreber (og betydning *her*)** | **Hold:** Planlagt aktivitet, med tidspunkt og instruktør<br/>**Kategori:** fx Yoga, Hiit træning osv.<br/>**Træner:** den ansvarlige for holdet<br/>**Holdbeskrivelse:** information om holdets indhold og formål |
| **Ejer data om** | classId, Title, category, describtion, participants, userId(fk), date, duration, capacity                                                                                                                          |

### Kontekst 2: Holdbooking

| |                                                                                                            |
|---|------------------------------------------------------------------------------------------------------------|
| **Underdomæner** | Holdbooking                                                                                                |
| **Nøglebegreber (og betydning *her*)** | **Tilmelding:** medlems reservation af en plads på et hold<br/>**Afmelding:** Annulering af sin tilmelding |
| **Ejer data om** | bookingId, classId(fk), userId(fk).                                                                        |

### Kontekst 3: Medlemsadmnistration

| |                                                                                                         |
|---|---------------------------------------------------------------------------------------------------------|
| **Underdomæner** | Medlemsadmnistration                                                                                    |
| **Nøglebegreber (og betydning *her*)** | **Medlem** Aktivt medlemsskab i FitLife Fitness<br/>**Adgangsbrik:** giver medlemmer adgang til fitnesscenteret |
| **Ejer data om** | userId, Name, e-mail, phone                                                                             |

### Kontekst 4: Personlig træning

| |                                                                                                                                                                                                                                                                         |
|---|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Underdomæner** | Personlig træning                                                                                                                                                                                                                                                       |
| **Nøglebegreber (og betydning *her*)** | **Personlig træner** ansvarlig for et eller flere medlemmers personlige træningsforløb<br/>**Trænings anmodning:** medlem anmoder om træning<br/> **Træningsdata:** Data om medlemets udførte træning<br/>**Hjemmetræning:** Træning som medlemmet udføre uden træneren |
| **Ejer data om** | PTId(personal training), userid(fk), status                                                                                                                                                                                                                             |

---

## Context map (Trin 4c)

![img.png](img.png)

| Fra (upstream)        | Til (downstream)   | Mønster               | Hvorfor dette mønster?                                                                                                                                                                                                 |
|-----------------------|--------------------|-----------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Medlemsadministration | Holdadministration | Anti-corruption Layer | Holdadministration skal kunne anvende eksisterende træneroplysninger til at tilknytte den ansvarlige træner til et hold uden at overtage det eksisterende systems domænemodel.                                         |
| Medlemsadministration | Holdbooking        | Anti-corruption Layer | Holdbooking skal kunne identificere medlemmer og validere deres medlemsstatus uden at være bundet til det eksisterende systems datamodel                                                                               |
| Medlemsadministration | Personlig træning  | Anti-corruption Layer | Personlig træning skal kunne anvende eksisterende medlemsoplysninger til at knytte træningsforløb og træningsdata til det rette medlem uden, at være bundet til det eksisterende systems datamodel.                    |
| Holdadministration    | Holdbooking        | Customer/Supplier     | Holdbooking er afhængig af oplysninger om oprettede hold, tidspunkter og kapacitet. De to Bounded Contexts aftaler derfor en integrationskontrakt, som understøtter korrekt håndtering af tilmeldinger og afmeldinger. |

<details>
<summary>Valgfrit: PlantUML-skabelon (diagram-as-code, kan versionsstyres)</summary>

```plantuml
@startuml
skinparam componentStyle rectangle
skinparam shadowing false

package "FitLife" {
  [Kontekst A] as A
  [Kontekst B] as B
  [Kontekst C] as C
}

[Eksternt system] as EXT

A --> B : Customer/Supplier
A --> C : Open Host Service
EXT --> C : Anti-corruption Layer
@enduml
```

</details>

---

## Trin 5 - Konklusion

**1. Kontekst vi vælger til næste lektion (taktisk DDD) — og hvorfor:**
Vi vælger at arbejde videre med Holdbooking i taktisk DDD, da konteksten er en del af FitLifes kernedomæne og indeholder konkrete forretningsregler omkring tilmeldinger, afmeldinger og kapacitet, som vi ønsker at modellere mere detaljeret.

**2. Hvor hører vores `CatalogService` fra M3.03 til? Én kontekst, eller flere?**

**3. Hvem er "`User`" i vores `UserService`? Passer navnet med sproget i domænet?**
En User kan i FitLife både være et medlem og en træner. Begrebet er derfor for generelt i domænesproget, da medlemmer og trænere har forskellige roller og ansvarsområder. Det vil være mere præcist at anvende Member og Trainer i de relevante Bounded Contexts.
