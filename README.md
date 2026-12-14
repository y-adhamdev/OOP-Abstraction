### 1. MEDIA ASSET — ABSTRACT CLASS VA ABSTRACT METHOD

`MediaAsset` abstract classini yarating. Unda `Title` property, abstract
`Play()` metodi, abstract `GetFormat()` metodi va concrete `ShowTitle()`
metodi bo‘lsin.

`AudioAsset` va `VideoAsset` classlarini yarating. Ikkala derived class ham
`Play()` va `GetFormat()` metodlarini override qilsin.

Yangi `PodcastAsset` classini qo‘shing. U ham `MediaAsset`dan meros olib,
podkast uchun `Play()` va `GetFormat()` metodlarini implementatsiya qilsin.
Ikkala mavjud classni ham ishlatgan holda, audio, video va podkast ma’lumotlarini
alohida ko‘rsating.

Ikkala objectni `MediaAsset[]` massiviga qo‘ying. `foreach` orqali avval
`ShowTitle()`, keyin `GetFormat()` va `Play()` metodini chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Audio | `Media: Podcast`, keyin `Audio ijro etildi: Podcast` |
| Video | `Media: Videodars`, keyin `Video ijro etildi: Videodars` |
| Podcast | `Podcast format: MP3`, keyin `Podkast tinglandi: C# yangiliklari` |
| Direct abstract class | `new MediaAsset(...)` kodi kompilyatsiyadan o‘tmasligi |

### 2. APPLIANCE — ABSTRACT PROPERTY VA METHOD

`Appliance` abstract classini yarating. Unda abstract `Name` property va
abstract `CalculatePowerConsumption(int hours)` methodi bo‘lsin.

`WashingMachine` classi soatiga 1 kVt quvvat sarflasin.
`AirHeater` classi soatiga 2 kVt quvvat sarflasin.

Yangi `ElectricKettle` classini qo‘shing. U abstract classdan meros olib,
soatiga 1.5 kVt quvvat sarflasin.

Abstract classga concrete `ShowName()` va abstract methoddan foydalangan
holda `CalculateWeeklyConsumption(int hoursPerDay)` methodini qo‘shing.

Objectlarni `Appliance[]` massiviga qo‘shing. Har bir qurilma uchun 3 soatlik
quvvat sarfini va 3 kunlik haftalik sarfni chiqaring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| WashingMachine | `Kir yuvish mashinasi: 3 kVt` |
| AirHeater | `Isitgich: 6 kVt` |
| ElectricKettle | `Choynak: 4.5 kVt` |
| Chaqiruv kodi | `Appliance[]` va bitta `foreach` orqali property va method chaqiriladi |


### 3. ISTORAGE — BIR NECHTA IMPLEMENTATION

`IStorage` interfeysini yarating. Unda `Upload(string fileName)` va
`Download(string fileName)` metodlari bo‘lsin. Yangi abstract `StorageInfo`
contract deb hisoblanadigan interface’ga `GetAvailableSpace()` metodini ham
qo‘shing.

`CloudStorage` va `UsbStorage` classlari shu interfeysni implement qilsin.
Har bir class yuklash va yuklab olish amallarini o‘z nomi bilan chiqarsin.

Yangi `MemoryCardStorage` classini qo‘shing. U `IStorage`ni implement qilib,
faylni xotira kartasiga yuklash va kartadan olish amallarini chiqarsin.

Har bir classda `GetAvailableSpace()` uchun o‘zining bo‘sh joyini qaytaradigan
`long` qiymat qo‘shing.

`IStorage[]` massiviga ikkala objectni qo‘shing va `"course.zip"` fayli uchun
ikkala metodni hamda yangi bo‘sh joy qiymatini chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| CloudStorage | `Cloudga course.zip yuklandi`, keyin `Clouddan course.zip olindi` |
| UsbStorage | `USBga course.zip yuklandi`, keyin `USBdan course.zip olindi` |
| MemoryCardStorage | `Xotira kartasiga course.zip yuklandi`, keyin `Xotira kartasidan course.zip olindi` |
| Massiv | Ikkala object ham `IStorage[]` ichida saqlanadi |
| Chaqiruv | `foreach` ichida `Upload()`, `Download()` va `GetAvailableSpace()` chaqiriladi |

Saqlash turi uchun alohida `if` yoki `switch` yozmang.

### 4. ANIMAL — ABSTRACT CLASS VA ABSTRACT METHOD

`Animal` abstract classini yarating. Unda `Name` property, constructor va
abstract `MakeSound()` methodi bo‘lsin.

`Lion` va `Parrot` classlarini yarating:

- `Lion` uchun tovush `Arslon: Rov!`;
- `Parrot` uchun tovush `To‘tiqush: Help!`.

Yangi `Elephant` classini qo‘shing. Elephant uchun tovush
`Fil: Tup-tup!` bo‘lsin.

Abstract classga concrete `DisplayName()` va abstract `Move()` metodini
qo‘shing. Har bir voris class qaysi holda harakatlanishini o‘zicha chiqarsin:

- Lion — `Sulton yurgizib`;
- Parrot — `Kesha uchib`;
- Elephant — `Barno astoydil yurib`.

Ikkala objectni `Animal[]` massiviga qo‘shing. `foreach` ichida har bir
hayvonning nomi, tovushi va harakatini chiqaring.

Nomlar constructor orqali berilsin: `Lion("Sulton")`, `Parrot("Kesha")`.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Lion | `Sulton: Arslon: Rov!` |
| Parrot | `Kesha: To‘tiqush: Help!` |
| Elephant | `Barno: Fil: Tup-tup!` |
| Chaqiruv kodi | Bitta `foreach` ichida `Name` va `MakeSound()` chaqiriladi |
