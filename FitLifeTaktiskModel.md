# FitLife Digital - Taktisk domænemodel

**Gruppe:** HISE  



## Opgave A - Begreberne

**E** = entitet · **V** = værdiobjekt · **X** = hører til i en anden kontekst

| Nr. | Begreb                      | E/V/X | Begrundelse (kun hvis den ikke er indlysende)                  | Hvis X: hvilken kontekst, og hvad kender vi den ved? |
|---|-----------------------------|-------|----------------------------------------------------------------|---|
| 1 | Holdbooking                 | E     | Har sin egen identitet og håndterer reservationer til et hold. | |
| 2 | Tilmelding                   | E     | Har et unikt bookingId.                                        | |
| 3 | Hold                       | X     | Ejes af Holdadministration. Refereres ved classId.             | |
| 4 | Holdbeskrivelse                  | X     | Ejes af Holdadministration.                                    | |
| 5 | Kategori                        | X     | Ejes af Holdadministration.                                    | |
| 6 | Træner | X     | Trænerens oplysninger kommer fra Medlemsadministration.        | |
| 7 | Medlem                      | X     |   Ejes af Medlemsadministration. Refereres ved userId.                                                             | |
| 8 | Kapacitet              | V     |   Angiver det maksimale antal deltagere.                                                             | |
| 9 | Antal tilmeldte                       | V     |      Angiver antallet af aktuelle tilmeldinger.                                                          | |
| 10 | Tilmeldingsstatus                       | V     |     Beskriver tilmeldingens aktuelle status.                                                           | |
| 13 | Varighed               | X     |      Ejes af Holdadministration.                                                          | |

**Vi er uenige om:** _______________________________________

---

## Opgave B - Aggregatet


| |             |
|---|-------------|
| **Rod** | Holdbooking |
| **Børn (entiteter der ikke findes uden roden)** | Tilmelding  |
| **Værdiobjekter** |  Kapacitet, Tilmeldingsstatus           |
| **Refereret ved Id (og hvorfor)** |   ClassId og UserId, da de tilhører andre kontekster        |

### Invarianter

Regler der **altid** skal være sande, når en ændring er færdig. Skriv dem, som en købmand ville sige dem.

| # | Invariant | Involverer rod + barn? | Beskyttes af metoden |
|---|---|------------------------|---|
| 1 | Antallet af aktive tilmeldinger må aldrig overstige holdets kapacitet.| Ja                     | TilmeldMedlem()|
| 2 |Et medlem må ikke have to aktive tilmeldinger til samme hold. | Ja                     |TilmeldMedlem() |
| 3 |Et medlem kan kun afmelde sig, hvis medlemmet allerede er aktivt tilmeldt. | Ja                     | AfmeldMedlem()|

### Metoder på roden

| Metode (forretningshandling) | Hvad den gør | Hvilken invariant den håndhæver |
|------------------------------|---|---------------------------------|
| TilmeldMedlem()              |Tilmelder et medlem, hvis der er ledig kapacitet, og medlemmet ikke allerede er aktivt tilmeldt. | 1 og 2                          |
| AfmeldMedlem()               |Afmelder et medlem, hvis medlemmet har en aktiv tilmelding, og frigiver en plads på holdet. | 3                               |

**Hvad går i stykker, hvis to brugere ændrer aggregatet samtidigt?**

Hvis to medlemmer forsøger at tilmelde sig den sidste ledige plads samtidigt, kan begge tilmeldinger blive godkendt, fordi begge ser den samme ledige kapacitet. Dette kan medføre, at holdets kapacitet overskrides, og invariant 1 dermed brydes. Dette kan forhindres ved at anvende optimistic concurrency control, så en samtidig ændring opdages, og kapaciteten kontrolleres igen.

## Opgave C - Hændelser og kommandoer

| Domænehændelse (datid) | Intern / Integration | Hvilken kontekst lytter? | Hvad gør den så? |
|---|---|---|---|
|MedlemTilmeldt |Intern |Holdbooking | Opdaterer deltagerlisten med den nye tilmelding.|
| MedlemAfmeldt|Intern |Holdbooking |Opdaterer deltagerlisten og frigiver en plads. |
|HoldOprettet |Integration | Holdadministration|Modtager oplysninger om det nye hold, så det kan bookes. |
| KapacitetÆndret| Integration|Holdadministration |Behandler ændringen af holdets maksimale kapacitet. |

**Kommandoer (bydeform):**

- `TilmeldMedlem`
- `AfmeldMedlem`

**Forespørgsel:**

- `HentTilmeldte`

**Et sted hvor eventuel konsistens gør en forretningsmæssig forskel:**

Hvis kapaciteten på et hold øges i Holdadministration, kan der gå kort tid, før ændringen registreres i Holdbooking. Medlemmer kan derfor midlertidigt blive afvist, selvom der er ledige pladser. For FitLife kan dette medføre dårligere udnyttelse af holdkapaciteten og lavere medlemstilfredshed. Det er derfor vigtigt at vurdere, hvor stor en forsinkelse der er acceptabel for forretningen.
## Opgave D - Kollisionen

**1. Holdbooking og Tilmelding — ét aggregat eller to? Vores beslutning og begrundelse:**

Holdbooking og Tilmelding placeres i ét aggregat, hvor Holdbooking er Aggregate Root, og Tilmelding er en underliggende entitet. Dette gør det muligt at håndhæve invarianterne om kapacitet og dobbelttilmeldinger samlet. Hvis tilmeldingerne var selvstændige aggregater, ville det være vanskeligere at sikre konsistens mellem dem.

**2. Hændelsen der krydser grænsen:**

Hændelsen KapacitetÆndret krydser grænsen mellem Holdadministration og Holdbooking. Når kapaciteten på et hold ændres i Holdadministration, modtager Holdbooking hændelsen og behandler ændringen, så den opdaterede kapacitet kan anvendes ved fremtidige tilmeldinger.

**3. Hvor mange ledige pladser er der på et hold — og hvor i modellen bor svaret?**

Antallet af ledige pladser beregnes ud fra holdets kapacitet fratrukket antallet af aktive tilmeldinger. Ansvaret for denne beregning placeres i Holdbooking som Aggregate Root, da den har adgang til både kapaciteten og de aktive tilmeldinger.

**4. Validering af medlemskab – i Holdbooking eller i en domænetjeneste? Hvorfor?**

Valideringen af et aktivt medlemskab kan placeres i en domænetjeneste, da oplysningerne om medlemsstatus tilhører Medlemsadministration og ikke Holdbooking. Domænetjenesten kan anvende medlemsoplysningerne til at afgøre, om medlemmet er berettiget til at booke et hold. Holdbooking har fortsat ansvaret for at håndhæve sine egne invarianter omkring kapacitet og dobbelttilmeldinger.
Det betyder ikke, at domænetjenesten selv skal kommunikere direkte med en anden konteksts database. Medlemsoplysningerne skal indhentes gennem den aftalte integration.

**Bonus – To medlemmer forsøger at booke den sidste ledige plads. Hvilket aggregat, og i hvilken kontekst, beskytter den regel?**

Holdbooking-aggregatet i Holdbooking-konteksten beskytter reglen om, at antallet af aktive tilmeldinger aldrig må overstige holdets kapacitet. Hvis to medlemmer forsøger at booke den sidste ledige plads samtidigt, skal konsistensen sikres, så kun én tilmelding gennemføres.

**Fælles skitse:** indsæt foto eller diagram her.

![Fælles skitse](img2.png)


## Opgave E - Hjemme

### Klassediagram

<details>
<summary>PlantUML-skabelon</summary>

```plantuml
@startuml
skinparam classAttributeIconSize 0
hide empty members

package "Bounded Context: Holdbooking" {

    package "Aggregat: Holdbooking" {

        class Holdbooking <<Aggregate Root>> {
            - Id : Guid
            - ClassId : Guid
            - Kapacitet : Kapacitet
            --
            + TilmeldMedlem(userId : Guid)
            + AfmeldMedlem(userId : Guid)
            + BeregnLedigePladser() : int
            + ÆndrKapacitet(kapacitet : Kapacitet)
        }

        class Tilmelding <<Entity>> {
            - BookingId : Guid
            - UserId : Guid
            - Status : Tilmeldingsstatus
        }

        class Kapacitet <<Value Object>> {
            + MaksAntal : int
        }

        enum Tilmeldingsstatus <<Value Object>> {
            Aktiv
            Afmeldt
        }

      

        Holdbooking "1" *-- "0..*" Tilmelding : indeholder
        Holdbooking ..> Kapacitet
        Tilmelding ..> Tilmeldingsstatus
    }

    class Medlemsvalidering <<Domain Service>> {
+ ErBookingberettiget(aktivtMedlemskab : bool) : bool    }

    note right of Medlemsvalidering
        Medlemsoplysninger indhentes
        gennem Anti-corruption Layer.
    end note
}

note left of Holdbooking
    ClassId refererer til et hold
    i Holdadministration.
end note

note left of Tilmelding
    UserId refererer til et medlem
    i Medlemsadministration.
end note

@enduml
```

</details>

### C#-skelet

Skelet lavet 
### Unit test af en invariant

Testens navn: Tilmelding_MaaIkkeOverskrideKapacitet

**Fejler testen, hvis I fjerner reglen fra modellen?** ☐ Ja ☐ Nej — hvis nej: reglen bor ikke, hvor I tror.

Ja, testen undersøger, om antallet af aktive tilmeldinger kan overstige holdets kapacitet. Hvis reglen fjernes fra Holdbooking-aggregatet, fejler testen, da det bliver muligt at tilmelde flere medlemmer, end holdets kapacitet tillader. Dette viser, at invarianten håndhæves i selve domænemodellen.

### Repository-interface

```csharp
public interface IHoldbookingRepository
{
    Holdbooking? Hent(Guid id);

    void Gem(Holdbooking holdbooking);
}
```

**Hvorfor er `HentAlleTilmeldinger()` en dårlig idé her?**

Repository-interfacet skal kun håndtere aggregatets rod, da Holdbooking har ansvaret for sine underliggende entiteter og for at håndhæve aggregatets invarianter. Hvis tilmeldinger håndteres direkte gennem repository-interfacet, risikerer man at omgå aggregatgrænsen og forretningsreglerne.

### Valgfrit: BPMN

Indsæt diagram. Hvert trin annoteret med kommando og hændelse.
