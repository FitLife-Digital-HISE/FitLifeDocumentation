# Frontend-guide

Guide til at bruge FitLife-frontenden (Blazor) med testdata fra seed-scriptet.

## Indsæt testdata

Scriptet ligger i repoet **Production**: `seed/seed-data.js`. Når containerne kører, køres det fra mappen `Production` (kræver Node.js 18+):

```bash
# Lokalt
node seed/seed-data.js http://localhost:4000

# Azure
node seed/seed-data.js http://<publicIp>
```

**Azure:** Scriptet er allerede kørt mod den deployede løsning, så dataen burde ligge der i forvejen. Det skal kun køres igen, hvis databasen er tom.

> Brugerne genbruges, hvis de allerede findes, men hold, bookinger og personlig træning oprettes igen ved hver kørsel. Kør det derfor kun én gang på en tom database.

## 1. Start løsningen lokalt eller hvis azure køre kan du finde det der

**Lokalt** (fra mappen med alle repos):

```bash
cd Docker-compose-common && docker compose up -d
cd ../Docker-compose-services && docker compose up -d
```

| Hvad | Adresse |
|---|---|
| Frontend | http://localhost:5005 |
| Gateway (API) | http://localhost:4000 |

**Produktion (Azure):** frontenden ligger på `http://<publicIp>` //sættes ind i forbindelse med deployment inden eksamen.

## 3. Hvad scriptet opretter

### Brugere

| Rolle | Navn | Email | Password |
|---|---|---|---|
| Admin | Admin | admin@fitlife.dk | `Admin1234!` |
| Coach | Carl Coach | coach@fitlife.dk | `Coach1234!` |
| Coach | Sofie Hansen | sofie.coach@fitlife.dk | `Coach1234!` |
| Coach | Mikkel Jensen | mikkel.coach@fitlife.dk | `Coach1234!` |
| Member | Maja Medlem | member@fitlife.dk | `Member1234!` |
| Member | Emma Nielsen | emma@fitlife.dk | `Member1234!` |
| Member | Lucas Pedersen | lucas@fitlife.dk | `Member1234!` |
| Member | Ida Larsen | ida@fitlife.dk | `Member1234!` |
| Member | Noah Andersen | noah@fitlife.dk | `Member1234!` |
| Member | Freja Christensen | freja@fitlife.dk | `Member1234!` |

### Hold
12 hold fordelt over de næste 6 dage (to om dagen) i FitLife Aarhus, Odense og Svendborg, fx Morgenspinning, Styrketræning, Yoga Flow, Crossfit, Pilates, HIIT, Boksefitness og Senior styrke. Holdene er fordelt på skift mellem de tre coaches.

### Bookinger
30 bookinger fordelt på medlemmerne, så hvert hold har 1–4 deltagere.

### Personlig træning

| Medlem | Coach | Status | Sessioner |
|---|---|---|---|
| Maja Medlem | Carl Coach | Accepted | 3 med træningsdata |
| Emma Nielsen | Sofie Hansen | Accepted | 3 med træningsdata |
| Lucas Pedersen | Mikkel Jensen | Accepted | 3 med træningsdata |
| Ida Larsen | Carl Coach | Accepted | 3 med træningsdata |
| Noah Andersen | Sofie Hansen | Pending | – |
| Freja Christensen | Mikkel Jensen | Pending | – |

## 4. Brug af frontenden

Klik **Login** øverst til højre og log ind med en bruger fra tabellen. Navn og rolle vises derefter øverst til højre, hvor man også logger ud. Menuen til venstre viser **Group Classes** og **Personal Training**, når man er logget ind.

Hvad man kan, afhænger af rollen, som læses fra JWT-tokenet.

### Member – fx `member@fitlife.dk`

**Group Classes**
- Se alle hold og ledige pladser.
- **Book Class** / **Cancel Booking** på et hold. Er holdet fyldt, står der **Fully Booked**.
- **View Details** viser tid, sted og deltagerliste.

**Personal Training**
- Ser kun sine egne forløb. Maja har et accepteret forløb med Carl med 3 sessioner.
- **+ Request Personal Training**: vælg coach, dage om ugen, sted og periode. Forløbet oprettes som *Pending*.
- Kan tilføje sessioner (**+ Add Session**) og træningsdata (**+ Add Data**) og rette/slette egne data.

### Coach – fx `coach@fitlife.dk`

**Group Classes**
- **+ Create Class**: opretter et hold med sig selv som coach.
- **Edit** / **Delete** kun på egne hold.
- **View Details** på egne hold viser deltagerlisten med status og aflyste deltagere.

**Personal Training**
- Ser kun forløb, hvor man er coach. Carl har Maja og Ida.
- **Change Status** for at acceptere eller afvise en anmodning. Log ind som Sofie (`sofie.coach@fitlife.dk`) for at se Noahs *Pending*-anmodning.
- Kan oprette, rette og slette sessioner og træningsdata.

### Admin – `admin@fitlife.dk`

- Ser og kan rette alle hold og alle forløb.
- Ved **+ Create Class** vælges, hvilken coach holdet tilhører.
- Ved **+ Request Personal Training** vælges både medlem og coach.

## 5. Forslag til hvad du kan prøve :D

1. Log ind som **Maja** (member) → book et hold under **Group Classes**, og se din træningsdata under **Personal Training**.
2. Log ind som **Freja** (member) → se, at forløbet med Mikkel stadig er *Pending*.
3. Log ind som **Mikkel** (coach) → **Change Status** på Frejas anmodning til *Accepted*.
4. Log ind som **Carl** (coach) → åbn **View Details** på et af dine hold, og se Majas booking i deltagerlisten.
5. Log ind som **Admin** → opret et hold og tildel det en coach.
