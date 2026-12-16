# FitLife Digital - Taktisk domænemodel

**Gruppe:** HISE  



## Opgave A - Begreberne

**E** = entitet · **V** = værdiobjekt · **X** = hører til i en anden kontekst

| Nr. | Begreb                      | E/V/X | Begrundelse (kun hvis den ikke er indlysende)                  | Hvis X: hvilken kontekst, og hvad kender vi den ved? |
|---|-----------------------------|-------|----------------------------------------------------------------|---|
| 1 | Class                 | X     | Har sin egen identitet og indeholder værdiobjekter |Ejes af Holdadmninistration |
| 2 | ClassBooking                   | E     | Har sin egen identitet - hold er unikke                                         | |
| 3 | User | X     | User er en entitet - har egen identitet        |Ejes af Medlemsadministration |
| 4 | Capacity              | X     |   Værdiobjekt                                                             |Ejes af holdadministration |
| 5 | Participants                       | X     | Værdiojekt                                                           |Ejes af holdadministration |
| 6 | Start                       | X     | Værdiobjekt                                                             |Ejes af holdadministration |
| 7 | End                      | X     |  Værdiobjekt                                                           |Ejes af holdadministration |

---

## Opgave B - Aggregatet


| |             |
|---|-------------|
| **Rod** | Class |
| **Børn (entiteter der ikke findes uden roden)** | ClassBooking  |
| **Værdiobjekter** |  (kun på rod): Capacity, Participants, Start, End           |
| **Refereret ved Id (og hvorfor)** | ClassBooking har reference til Class - Det er en mellemtabel, som samler en booking med BookingId, UserId og ClassId           |

### Invarianter

Regler der **altid** skal være sande, når en ændring er færdig.

| # | Invariant | Involverer rod + barn? | Beskyttes af metoden |
|---|---|------------------------|---|
| 1 |Antallet af bookinger må aldrig overstige holdets kapacitet.| Ja                     | BookClass()|
| 2 |Et medlem må ikke have to tilmeldinger til samme hold. | Ja                     |BookClass() |
| 3 |Et medlem kan kun afmelde sig, hvis medlemmet allerede er tilmeldt. | Ja                     | CancelClass()|

### Metoder på roden

| Metode (forretningshandling) | Hvad den gør | Hvilken invariant den håndhæver |
|------------------------------|---|---------------------------------|
| BookClass()              |Tilmelder et medlem, hvis der er ledig kapacitet, og medlemmet ikke allerede er tilmeldt. | 1 og 2                          |
| CancelClass()               |Afmelder et medlem, hvis medlemmet har en tilmelding, og frigiver en plads på holdet. | 3                               |

**Hvad går i stykker, hvis to brugere ændrer aggregatet samtidigt?**

Hvis to medlemmer forsøger at tilmelde sig den sidste ledige plads samtidigt, kan begge tilmeldinger blive godkendt, fordi begge ser den samme ledige kapacitet. Dette kan medføre, at holdets kapacitet overskrides, og invariant 1 dermed brydes. 

## Opgave C - Hændelser og kommandoer

| Domænehændelse (datid) | Intern / Integration | Hvilken kontekst lytter? | Hvad gør den så? |
|---|---|---|---|
|ClassBooked |Intern |Holdbooking | Opdaterer ClassBookings med den nye tilmelding.|
| ClassCanceled|Intern |Holdbooking |Opdaterer booking-status til "Canceled"  og frigiver en plads. |
|ClassCreated |Integration | Holdadministration|Modtager oplysninger om det nye hold, så det kan bookes. |
| CapacityChanged| Integration|Holdadministration |Behandler ændringen af holdets maksimale kapacitet. |

**Kommandoer (bydeform):**

- `BookClass`
- `CancelClass`

**Forespørgsel:**

- `GetBookings`

**Et sted hvor eventuel konsistens gør en forretningsmæssig forskel:**

Hvis kapaciteten på et hold øges i Holdadministration, kan der gå kort tid, før ændringen registreres i Holdbooking. Medlemmer kan derfor midlertidigt blive afvist, selvom der er ledige pladser. Dette medføre dårligere udnyttelse af holdkapaciteten og pålideligheden af data. 
## Opgave D - Kollisionen

**1. Holdbooking og Holdadministration — ét aggregat eller to? Vores beslutning og begrundelse:**

Holdbooking og Holdadministration placeres i et' aggregat, hvor Holdadministration er Aggregate Root, og HoldBooking er en underliggende child-entitet. Dette gør det muligt at håndhæve invarianterne om kapacitet og dobbelttilmeldinger samlet, så vi sikrer datakonsistens. Hvis tilmeldingerne var selvstændige aggregater, ville det være vanskeligere at sikre konsistens mellem dem.

**2. Hændelsen der krydser grænsen:**

Hændelsen ClassBooked krydser grænsen mellem Holdadministration og Holdbooking. Når Holdadministration får besked om en ny booking fra HoldBooking med status "Booked", skal den ændre sin værdi for participants med +1. 


**Fælles skitse:** 

![Domæne-hændelse](Domæne-hændelse.png)


