# Oflayn AI

**O'zbekcha** | [English](README.en.md) | [Русский](README.ru.md)

Katta til modelini (Qwen4, Gemma 4) o'z kompyuteringizda, internetsiz ishlatish uchun o'rnatuvchi va boshqaruv paneli. Windows, Linux va macOS uchun.

Dastur kompyuteringizni tekshiradi, mos modelni taklif qiladi, server va modelni yuklab o'rnatadi, keyin modelni yoqish, to'xtatish, pauza qilish va sozlash imkonini beradi. Model [llama.cpp](https://github.com/ggml-org/llama.cpp) serverida ishlaydi va OpenAI hamda Anthropic API ko'rinishida `http://127.0.0.1:1234` manzilida ochiladi.

Modelni yuklab olgandan keyin internet kerak emas. So'rovlaringiz kompyuterdan tashqariga chiqmaydi.

## Nimalar qila oladi

- Videokarta va xotirani aniqlab, mos modelni tavsiya qiladi
- Modelni yuklaydi: uzilsa davom ettiradi, har bir faylning SHA-256 xeshini tekshiradi
- Modelni fon xizmati sifatida ishlatadi, terminal oynasi ochiq turmaydi
- Yoqish, to'xtatish, qayta yoqish, vaqtli pauza (30 daqiqa, 1 soat, 2 soat)
- Ishlatilmasa, model uxlaydi va xotirani bo'shatadi; birinchi so'rovda o'zi uyg'onadi
- Kompyuter bilan birga avtomatik yonish
- Boshqa modelga o'tish (kerak bo'lsa, o'zi yuklaydi)
- Claude Code'ni shu lokal model bilan ochish
- Claude Code uchun brauzerni boshqarish vositasi (Playwright MCP)
- [Strata](https://github.com/Niko1221/Strata) dasturini o'rnatish
- Dastur uch tilda: o'zbekcha, inglizcha, ruscha

## Talablar

| | Eng kami | Tavsiya |
|---|---|---|
| Tizim | Windows 10/11 x64, Linux (systemd bilan) x64/ARM64 yoki macOS (Apple Silicon: M1 va undan yangi) | |
| RAM | 16 GB (kichik Gemma uchun) | 64 GB (Qwen4 35B Q4 uchun) |
| Videokarta | shart emas (protsessorda sekin ishlaydi) | NVIDIA, 12-16 GB va undan ko'p |
| Disk | 10 GB | 45 GB |

NVIDIA videokartalar CUDA orqali, AMD va boshqalar Vulkan orqali ishlaydi.

## Modellar

| Model | Hajmi | Kerakli xotira* | Izoh |
|---|---|---|---|
| Qwen4 35B Q4 | 36 GB | 25 GB | Eng yaxshi javob sifati |
| Qwen4 35B Q3 | 29 GB | 19 GB | Sifati biroz pastroq |
| Qwen4 35B Q2 | 23 GB | 14 GB | Kuchsizroq kompyuterlar uchun, xatosi ko'proq |
| Gemma 4 31B Q4 | 20 GB | 22 GB | Google modeli, eng kattasi |
| Gemma 4 26B-A4B Q4 | 18 GB | 20 GB | Google modeli, tez ishlaydigan turi |
| Gemma 4 12B Q4 | 7.6 GB | 10 GB | O'rtacha kompyuterlar uchun |
| Gemma 4 E4B Q4 | 6.3 GB | 7 GB | Eng yengili |

\* Taxminan: (RAM − 7 GB) + (videokarta xotirasi − 1.5 GB) shu sondan kam bo'lmasligi kerak.

Hamma model rasm ham o'qiy oladi (mmproj fayli birga yuklanadi).

## Windows'da o'rnatish

1. [Releases](../../releases/latest) sahifasidan `OflaynAIOrnatish.exe` faylini yuklab oling.
2. Faylni ishga tushiring. Dastur imzolanmagan, shuning uchun Windows "Windows protected your PC" deb ogohlantirishi mumkin: **More info → Run anyway**.
3. Modelni va papkani tanlang (odatda `C:\Users\SIZ\OflaynAI`), **O'rnatish**ni bosing.
4. Yuklash tugagach, panel ochiladi va model yonadi. Ish stolida **Oflayn AI** yorlig'i paydo bo'ladi.

Til: o'rnatish oynasining yuqori o'ng burchagidagi va panel pastidagi ro'yxatdan tanlanadi (O'zbekcha, English, Русский). Tanlangach, oyna shu tilda qayta ochiladi; modelga tegilmaydi.

Yangilash: yangi `OflaynAIOrnatish.exe` ni ishga tushiring. Model va sozlamalar saqlanadi, qayta yuklanmaydi.

O'chirish:
1. Panelda **To'xtatish**ni bosing va panelni yoping (soat yonidagi belgini o'ng tugma bilan bosib, **Dasturdan chiqish**).
2. Task Scheduler'da **Oflayn AI Server** va **Oflayn AI** vazifalarini o'chiring.
3. O'rnatilgan papkani (`OflaynAI`) va ish stolidagi yorliqni o'chiring.

## Linux va macOS'da o'rnatish

Ikkalasida bitta fayl ishlatiladi. Faqat Python 3.8+ kerak (Linux'da yana systemd), qo'shimcha paket o'rnatilmaydi.

```bash
curl -LO https://github.com/doston-usmonov/oflayn-ai/releases/latest/download/oflayn-ai
python3 oflayn-ai install
```

O'rnatuvchi model tanlatadi, hammasini `~/.local/share/oflayn-ai` papkasiga yuklaydi va `oflayn-ai` buyrug'ini `~/.local/bin` ga qo'yadi. Savolsiz o'rnatish: `python3 oflayn-ai install --model=7 --yes` (raqam yuqoridagi jadval tartibida).

Til o'rnatish boshida so'raladi; `--lang=uz`, `--lang=en` yoki `--lang=ru` bilan oldindan bersa ham bo'ladi. Keyin `oflayn-ai set lang ru` yoki panel pastidagi ro'yxat orqali almashtiriladi.

**macOS'ga xos jihatlar:**

- Faqat Apple Silicon (M1 va undan yangi); Intel Mac qo'llanmaydi. Model Metal orqali ishlaydi.
- `python3` birinchi marta chaqirilganda macOS "Command Line Tools"ni o'rnatishni taklif qilishi mumkin: rozi bo'ling, keyin buyruqni qayta bering.
- Fayllar `~/Library/Application Support/OflaynAI` papkasiga tushadi, model launchd xizmati sifatida ishlaydi, ish stolida panelga havola (**Oflayn AI**) paydo bo'ladi.
- Mac'da xotira umumiy, shuning uchun model butunlay RAM'ga sig'ishi kerak. Taxminan: 16 GB — Gemma 4 12B, 32 GB — Gemma 4 31B, 64 GB — Qwen4 35B Q4.
- Strata: `.dmg` fayli yuklanib ochiladi, Applications papkasiga o'zingiz tortasiz.

Boshqa papkaga o'rnatish: `OFLAYN_AI_HOME=/katta/disk/oflayn-ai python3 oflayn-ai install`

### Buyruqlar

| Buyruq | Vazifasi |
|---|---|
| `oflayn-ai status` | Holat, tezlik, xotira |
| `oflayn-ai start` / `stop` / `restart` | Yoqish, to'xtatish, qayta yoqish |
| `oflayn-ai pause 30` | 30 daqiqaga pauza, keyin o'zi yonadi |
| `oflayn-ai models` / `use 4` | Modellar ro'yxati, boshqasiga o'tish |
| `oflayn-ai set context 65536` | Kontekst hajmi |
| `oflayn-ai set sleep 30` | Necha daqiqadan keyin uxlasin (0 = hech qachon) |
| `oflayn-ai set thinking on` | Javobdan oldin o'ylash |
| `oflayn-ai set lang ru` | Dastur tili: `uz`, `en` yoki `ru` |
| `oflayn-ai autostart on` | Kompyuter bilan birga yonish |
| `oflayn-ai open` | Boshqaruv panelini brauzerda ochish |
| `oflayn-ai claude [papka]` | Claude Code'ni shu model bilan ochish |
| `oflayn-ai browser clean` | Brauzerni boshqarish vositasi (`off`, `clean`, `own`) |
| `oflayn-ai strata` | Strata'ni o'rnatish yoki ochish |
| `oflayn-ai log` | Server jurnali |
| `oflayn-ai uninstall [--purge]` | O'chirish (`--purge`: modellar bilan birga) |

Ish stoli yo'q serverda panelga SSH orqali kiriladi: `ssh -L 8765:127.0.0.1:8765 foydalanuvchi@server`, keyin o'z kompyuteringizda `http://127.0.0.1:8765/` ni oching.

Yangilash: yangi faylni yuklab, yana `python3 oflayn-ai install` bering. Server to'xtamaydi.

## Modelni ishlatish

**Brauzerda chat:** panelda "Brauzerda chat" tugmasi yoki `http://127.0.0.1:1234`.

**Claude Code bilan:** panelda "Claude Code'ni ochish" tugmasi (Windows) yoki `oflayn-ai claude` (Linux, macOS). Claude Code alohida o'rnatilgan bo'lishi kerak: <https://claude.com/claude-code>

**O'z dasturingizdan (OpenAI API):**

```bash
curl http://127.0.0.1:1234/v1/chat/completions -H "Content-Type: application/json" -d '{"messages":[{"role":"user","content":"Salom"}]}'
```

Anthropic API ham bor: `http://127.0.0.1:1234/v1/messages`. Kalit so'ralmaydi, istalgan qiymat yozsa bo'ladi. Model nomi: `qwen4-35b-a3b` yoki tanlangan Gemma uchun `gemma-4-e4b` kabi (panelda ko'rinadi).

Bir vaqtda 4 ta so'rovga javob bera oladi; kontekst ular orasida bo'linadi.

## Brauzerni boshqarish

Yoqilsa, Claude Code sayt ocha oladi, bosadi va o'qiydi. Chrome, Edge yoki Chromium o'rnatilgan bo'lishi kerak.

- **Alohida toza oyna** (tavsiya): yangi, bo'sh brauzer ochiladi, akkauntlaringizga kirilmaydi.
- **O'z brauzerim**: o'zingiz ishlatayotgan brauzerga ulanadi. Buning uchun brauzerga "Playwright Extension" kengaytmasini o'rnatasiz. Diqqat: bu rejimda model siz kirgan akkauntlar (pochta, bank) nomidan harakat qila oladi.

## Xavfsizlik

- Server faqat shu kompyuterdan (`127.0.0.1`) ochiq. Linux va macOS'da `oflayn-ai set host 0.0.0.0` qilsangiz, tarmoqdagi hammaga parolsiz ochiladi: faqat ishonchli tarmoqda ishlating.
- Yuklanadigan har bir fayl (server, modellar, Node.js, Playwright, Strata) manzili, hajmi va SHA-256 xeshi kodda qotirilgan; mos kelmasa, fayl o'chiriladi.
- Fayllar rasmiy manbalardan olinadi: GitHub (llama.cpp, Strata), Hugging Face (modellar), nodejs.org, npm.
- Linux va macOS'dagi brauzer paneli faqat lokal manzilda ishlaydi va buyruqlarni maxfiy belgi bilan qabul qiladi.
- Windows o'rnatuvchisi va Strata o'rnatuvchisi raqamli imzolanmagan.

## Tez-tez uchraydigan muammolar

- **"Port band"**: 1234-portni boshqa dastur (masalan, LM Studio) egallagan. Uni yoping yoki serverini o'chiring.
- **Model juda sekin**: model videokarta va RAM'ga sig'mayapti. Yengilroq modelni tanlang yoki kontekstni kamaytiring.
- **Birinchi javob kech keladi**: model uxlab qolgan, xotiraga qayta yuklanmoqda (10-30 soniya).
- **Linux, macOS: `oflayn-ai` topilmadi**: `~/.local/bin` PATH'da yo'q. Yangi terminal oching yoki to'liq yo'lini yozing.
- **Linux: kompyuter yonganda model yonmaydi**: `sudo loginctl enable-linger $USER`

## Koddan yig'ish

Windows (qo'shimcha dastur kerak emas, Windows ichidagi C# kompilyatori ishlatiladi):

```powershell
powershell -ExecutionPolicy Bypass -File windows\build.ps1
```

Natija: `windows\OflaynAI.exe`. O'rnatuvchi va panel bitta fayl; o'rnatilmagan kompyuterda o'rnatuvchi bo'lib ochiladi.

Linux va macOS versiyasi bitta Python fayl: `linux-macos/oflayn-ai`, yig'ish kerak emas.

## Tuzilishi

```
windows/   Lang.cs (tillar), Server.cs (xizmat va sozlamalar), Setup.cs (katalog, yuklash, o'rnatish oynasi),
           Panel.cs (boshqaruv oynasi), Browser.cs, Strata.cs, start-server.ps1
linux-macos/  oflayn-ai (o'rnatuvchi, buyruqlar va brauzer paneli)
```

## Sinovdan o'tgani

- Windows 11, RTX 5060 Ti 16 GB, 64 GB RAM: Qwen4 35B Q4 va Gemma 4 E4B.
- Linux: WSL Ubuntu 24.04'da Gemma 4 E4B. Haqiqiy Linux kompyuter, AMD videokarta va ARM'da hali sinalmagan.
- macOS: **haqiqiy Mac'da hali sinalmagan.** Kodning Mac qismi faqat soxta muhitda tekshirilgan. Sinab ko'rsangiz, natijasini Issues bo'limida yozing.

## Ishlatilgan loyihalar

[llama.cpp](https://github.com/ggml-org/llama.cpp), [Qwen4](https://huggingface.co/Qwen/Qwen4-35B-A3B), Gemma 4, [Playwright MCP](https://github.com/microsoft/playwright-mcp), [Strata](https://github.com/Niko1221/Strata). Modellarning o'z litsenziyalari bor.

## Litsenziya

[MIT](LICENSE). Yuklanadigan modellar va dasturlarning o'z litsenziyalari bor.
