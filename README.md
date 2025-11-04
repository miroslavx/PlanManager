# PlanManager

## Rakenduse eesmärk

PlanManager on ülesannete haldamise rakendus, mis aitab kasutajatel hallata oma igapäevaseid tegemisi ja ülesandeid. Rakendus võimaldab luua, redigeerida ja kustutada ülesandeid, määrata nende tähtaegu ja prioriteete ning jälgida nende täitmist. Rakenduse eesmärk on pakkuda kasutajatele lihtsat ja intuitiivset viisi oma ajakava planeerimiseks ja ülesannete organiseerimiseks.

---

Rakendus pakub kasutajatele mitmeid funktsionaalseid võimalusi ülesannete haldamiseks. Põhilehel kuvatakse kõik kasutaja ülesanded nimekirja kujul, kus iga ülesanne sisaldab pealkirja, kirjeldust, tähtaega ja prioriteeti. Kasutaja saab ülesandeid lisada, redigeerida ja kustutada. Ülesannete kustutamiseks ja redigeerimiseks on rakendatud libistamisžestid - libistades ülesannet vasakule ilmub kustutamisnupp ja libistades paremale redigeerimise võimalus. See muudab rakenduse kasutamise kiiremaks ja mugavamaks.

<img width="388" height="784" alt="image" src="https://github.com/user-attachments/assets/2435165f-b76b-411c-953d-34b7838b8686" />



Iga ülesandel on prioriteet, mis on tähistatud värvilise ribaga - punane kõrge prioriteedi puhul, must normaalsete ülesannete puhul ja hall madalate prioriteetide jaoks. Ülesande staatust saab muuta klõpsates ringi ikoonil, mis märgib ülesande kas täidetuks või täitmata. Täidetud ülesanded on selgelt eristatavad visuaalselt.


<img width="389" height="796" alt="image" src="https://github.com/user-attachments/assets/b9cef414-dfa7-41ab-9300-a848a72d58bb" />

<img width="385" height="798" alt="image" src="https://github.com/user-attachments/assets/a60069f3-c5b9-4bea-b731-0bcabf40694b" />



Ülesande detailvaates saab kasutaja sisestada või muuta ülesande pealkirja, kirjeldust, määrata tähtaja kuupäeva ja valida prioriteedi taseme. Samuti on võimalik märkida ülesanne täidetuks otse redigeerimisvormil. Kõik väljad on selgelt struktureeritud ja lihtsasti kasutatavad.

<img width="385" height="792" alt="image" src="https://github.com/user-attachments/assets/bda1aa0f-1d24-4bb4-947b-e7758e2d2f08" />


Rakendus toetab kolme keelt - eesti, inglise ja vene keelt. Keele vahetamine toimub seadete lehel ja kehtib kohe, ilma rakenduse taaskäivitamiseta. See võimaldab rakendust kasutada erinevate keelteoskustega inimestel mugavalt.

Seadete lehel saab kasutaja valida ka rakenduse värviskeemi viie erineva teema vahel. Igal teemal on oma ainulaadne värvipalett, mis muudab rakenduse välimust ja kasutajakogemust. Saadaval on järgmised teemad:
- **Constructivism** - punane, must, valge
- **Bauhaus** - kollane, sinine, punane
- **De Stijl** - punane, sinine, kollane
- **Memphis** - roosa, tsüaan, kollane
- **Dark Mode** - tumedad toonid kõrge kontrastiga

Teemavahetus toimib dünaamiliselt kõigil rakenduse lehtedel ning värvimuudatused rakenduvad koheselt.

<img width="390" height="812" alt="image" src="https://github.com/user-attachments/assets/17f8c737-aa8f-47ec-828a-b1b8ca848999" />



Ülesandeid saab sorteerida kolme erineva kriteeriumi järgi - kuupäeva, prioriteedi või pealkirja järgi. Sortimise eelistus salvestatakse ja rakendub automaatselt järgmisel rakenduse käivitamisel.

Rakenduses on kasutusel heliefektid, mida saab seadetes sisse või välja lülitada. Helid esitatakse erinevate tegevuste korral nagu nuppude vajutamine või ülesannete täitmise märkimine, mis muudab kasutajakogemuse dünaamilisemaks ja interaktiivsemaks.

<img width="392" height="820" alt="image" src="https://github.com/user-attachments/assets/89c56846-41de-4230-800d-5deb924a6980" />

<img width="391" height="832" alt="image" src="https://github.com/user-attachments/assets/d5cc737f-dced-4bfe-ae51-f9eff6a4e693" />

<img width="387" height="829" alt="image" src="https://github.com/user-attachments/assets/86158716-c448-4225-9473-81606cb31911" />

<img width="393" height="692" alt="image" src="https://github.com/user-attachments/assets/e8ee5259-5510-4577-a0cb-c5e5b8472475" />


---

## Kasutatud tehnoloogiad

Rakendus on ehitatud kasutades järgmisi tehnoloogiaid ja tööriistu:

### Raamistik ja keel
- **.NET MAUI 9** - mitmete platvormide rakenduste raamistik
- **C#** - põhikeel kogu rakenduse loogika realiseerimiseks

### Andmebaas
- **SQLite** - lokaalne andmebaas ülesannete salvestamiseks
- **sqlite-net-pcl** (v1.9.172) - SQLite teek .NET jaoks
- **SQLitePCLRaw.bundle_green** (v2.1.10) - SQLite native teek

### Arhitektuur
- **MVVM** (Model-View-ViewModel) - arhitektuurimuster
  - **Models/** - andmemudelid (TodoTask, ThemeColors, AppSettings)
  - **ViewModels/** - äriloogika ja andmete sidumine
  - **Views/** - XAML lehed kasutajaliidesele

### Lokaliseerimine
- **.resx failid** - mitmekeelne tugi (eesti, inglise, vene)
- **LocalizationService** - keele dünaamiline vahetamine

### Heliefektid
- **Plugin.Maui.Audio** (v3.0.1) - helide esitamine

### Muud teenused
- **ThemeService** - teemade haldamine ja värviskeemide rakendamine
- **DatabaseService** - andmebaasi operatsioonid
- **AudioService** - helide haldamine
- **Preferences API** - kasutaja eelistuste salvestamine

### Dependency Injection
- **Microsoft.Extensions.DependencyInjection** - teenuste ja ViewModelite registreerimine

### Arendusriistad
- **Visual Studio 2022** - arenduskeskkond
- **Android Emulator** - testimine

---

## Mis töötab

### ✅ Ülesannete haldamine
- Uute ülesannete loomine
- Ülesannete redigeerimine
- Ülesannete kustutamine koos kinnitusdialoogi
- Ülesannete täitmise märkimine (○ → ✓)
- Andmete salvestamine SQLite andmebaasi

### ✅ Kasutajaliides ja navigatsioon
- Libistamisžestid (swipe) ülesannete redigeerimiseks ja kustutamiseks
  - Libistamine paremale → EDIT nupp (sinine)
  - Libistamine vasakule → DELETE nupp (punane)
- Sujuv navigatsioon lehtede vahel
- Dünaamiline CollectionView ülesannete nimekirja jaoks
- EmptyView kui ülesandeid pole

### ✅ Sortimine
- Sortimine kuupäeva järgi
- Sortimine prioriteedi järgi  
- Sortimine pealkirja järgi
- Sortimise eelistuse salvestamine

### ✅ Mitmekeelne tugi
- Eesti keel
- Inglise keel
- Vene keel
- Keele vahetus ilma rakenduse taaskäivitamiseta
- Kõik tekstid tõlgitakse dünaamiliselt

### ✅ Teemad
- 5 erinevat värviskeemi
- Dünaamiline teemavahetus
- Teema salvestamine ja taastamine
- Kohandatud värvid iga teema jaoks

### ✅ Heliefektid
- Nuppude vajutamise helid
- Heli sisse/välja lülitamine seadetes
- AudioService integratsioon

### ✅ Andmete püsivus
- SQLite andmebaas
- Preferences API seadete jaoks
- Andmed säilivad rakenduse taaskäivitamisel

---

## Mis jäi pooleli või vajab täiendamist

### ⚠️ Helifailid
Rakenduses on kasutusel üks peamine heliefekt (`click.mp3`), kuid planeeritud oli lisada rohkem erinevaid helisid:
- `task_complete.mp3` - ülesande täitmise heli
- `task_add.mp3` - uue ülesande lisamise heli
- `task_delete.mp3` - kustutamise heli
- `swipe.mp3` - libistamisžesti heli
- `page_transition.mp3` - lehekülgede vahetuse heli

Need failid on dokumenteeritud kuid ei ole veel rakenduses kasutusel.

### ⚠️ Drag & Drop
Ülesannete lohistamine ühest kohast teise (ümber järjestamiseks) ei ole veel realiseeritud. Libistamisžestid töötavad küll kustutamiseks ja redigeerimiseks, kuid käsitsi ümber järjestamine puudub.

### ⚠️ Täiendavad funktsioonid
Tulevikus võiks lisada:
- Ülesannete kategooriad või sildid
- Otsingu funktsioon
- Teatised ja meeldetuletused tähtaegade kohta
- Pilve sünkroniseerimine (Google Drive, OneDrive)
- Mitme kasutajaprofiili tugi
- Ülesannete eksportimine/importimine

### ⚠️ Testimine
- Unit testid ei ole loodud
- Integratsioonitestid puuduvad
- Testimine on tehtud ainult käsitsi Android emulaatoris

### ⚠️ Visuaalsed täiustused
Mõned visuaalsed detailid võivad vajada kohandamist erinevate ekraanisuuruste ja resolutsioonide jaoks.

---

## Paigaldamine ja käivitamine

### Nõuded
- Visual Studio 2022 või uuem
- .NET 9 SDK
- Android SDK (API level 21 või uuem)

Autor
Miroslav Burdyga
