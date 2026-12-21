// Генератор паспорта проекта «Кампус-Шеринг» (PowerPoint).
// Запуск: NODE_PATH=<папка с node_modules: pptxgenjs, sharp> node build_passport.js
// Результат: Паспорт_проекта_Кампус-Шеринг.pptx рядом со скриптом.
const path = require("path");
const pptxgen = require("pptxgenjs");
const sharp = require("sharp");

const OUT = path.join(__dirname, "Паспорт_проекта_Кампус-Шеринг.pptx");
const APPLY_THEME = process.env.APPLY_THEME; // путь к apply_theme.js (необязательно)
const PROTOTYPE_URL = "https://claude.ai/artifact/ET6WLgd9DVFeHBDL3eyFeQ";

const THEME = {
  name: "Campus Share",
  headFontFace: "Arial",
  bodyFontFace: "Calibri",
  colors: {
    dk1: "1E1E24", lt1: "FFFFFF", dk2: "6B6670", lt2: "FFF3EC",
    accent1: "EE5A24", accent2: "C4441A", accent3: "1C7ED6",
    accent4: "2F9E44", accent5: "F59F00", accent6: "D6336C",
    hlink: "C4441A", folHlink: "6B6670",
  },
};
const HEX = THEME.colors;

// ---------- Иллюстрации: те же глифы, что в приложении и прототипе ----------
const GLYPH = {
  tools: ["F08C00", '<g transform="rotate(45 50 50)"><rect x="44" y="34" width="12" height="50" rx="6"/><circle cx="50" cy="30" r="17"/><rect x="45" y="8" width="10" height="20" fill="BG"/></g>'],
  clothes: ["D6336C", '<path d="M36 22 50 30 64 22 82 34 74 48 66 44 66 80 34 80 34 44 26 48 18 34Z"/>'],
  books: ["1C7ED6", '<rect x="26" y="20" width="48" height="60" rx="5"/><rect x="34" y="20" width="4" height="60" fill="BG"/><rect x="44" y="32" width="22" height="4" rx="2" fill="BG"/><rect x="44" y="42" width="16" height="4" rx="2" fill="BG"/>'],
  tech: ["5F3DC4", '<rect x="16" y="36" width="68" height="32" rx="7"/><circle cx="64" cy="52" r="11" fill="BG"/><circle cx="64" cy="52" r="6"/><rect x="24" y="68" width="6" height="8" rx="2"/><rect x="70" y="68" width="6" height="8" rx="2"/><rect x="24" y="44" width="22" height="4" rx="2" fill="BG"/>'],
  sport: ["2F9E44", '<circle cx="50" cy="50" r="30"/><path d="M22 42Q50 54 78 42M24 62Q50 48 76 62M50 20Q38 50 50 80" stroke="BG" stroke-width="4" fill="none"/>'],
  home: ["0C8599", '<path d="M50 18 84 46 75 46 75 80 25 80 25 46 16 46Z"/><rect x="43" y="56" width="14" height="24" rx="2" fill="BG"/>'],
  box: ["EE5A24", '<rect x="20" y="30" width="60" height="48" rx="5"/><rect x="16" y="24" width="68" height="14" rx="4"/><rect x="44" y="24" width="12" height="54" fill="BG" opacity=".35"/>'],
};
// Иконки функций (контур), рисуются белым на цветной плитке
const S = 'fill="none" stroke="#FFFFFF" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"';
const ICON = {
  photo: `<g ${S}><rect x="18" y="30" width="64" height="46" rx="8"/><circle cx="50" cy="53" r="12"/><path d="M38 30l5-9h14l5 9"/></g>`,
  search: `<g ${S}><circle cx="44" cy="44" r="20"/><path d="M59 59l20 20"/></g>`,
  pin: `<g ${S}><path d="M50 82s-24-24-24-42a24 24 0 0 1 48 0c0 18-24 42-24 42z"/><circle cx="50" cy="40" r="8"/></g>`,
  chat: `<g ${S}><path d="M18 24h64v40H40l-22 16z"/></g>`,
  star: `<g ${S}><path d="M50 18l9 20 22 2-17 15 5 22-19-12-19 12 5-22-17-15 22-2z"/></g>`,
  lock: `<g ${S}><rect x="26" y="44" width="48" height="36" rx="7"/><path d="M36 44V34a14 14 0 0 1 28 0v10"/></g>`,
  user: `<g ${S}><circle cx="50" cy="36" r="15"/><path d="M22 82c4-16 15-24 28-24s24 8 28 24"/></g>`,
  calendar: `<g ${S}><rect x="20" y="26" width="60" height="54" rx="8"/><path d="M20 42h60M36 18v14M64 18v14"/></g>`,
  wave: `<g ${S}><path d="M22 74l18-18 14 14 26-34"/><path d="M62 36h18v18"/></g>`,
};

async function tile(svgInner, bg, rounded = 22) {
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="300" height="300" viewBox="0 0 100 100">
    <rect width="100" height="100" rx="${rounded}" fill="#${bg}"/><g fill="#FFFFFF">${svgInner.replaceAll("BG", "#" + bg)}</g></svg>`;
  const buf = await sharp(Buffer.from(svg)).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}
const glyph = (id) => tile(GLYPH[id][1], GLYPH[id][0]);
const icon = (id, bg = HEX.accent1) => tile(ICON[id], bg);

// ---------- Колода ----------
async function build() {
  const pres = new pptxgen();
  pres.layout = "LAYOUT_16x9"; // 10 × 5.625 in
  pres.theme = { headFontFace: THEME.headFontFace, bodyFontFace: THEME.bodyFontFace };
  pres.title = "Кампус-Шеринг — паспорт проекта";
  pres.subject = "Паспорт итогового проекта";
  const C = pres.SchemeColor;

  // Макеты (layouts)
  pres.defineSlideMaster({
    title: "TITLE_ORANGE",
    background: { color: C.accent1 },
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 0.6, y: 1.35, w: 5.4, h: 1.0, fontSize: 44, bold: true, color: C.background1, fontFace: THEME.headFontFace, valign: "bottom", margin: 0 }, text: "" } },
      { placeholder: { options: { name: "body", type: "body", x: 0.6, y: 2.45, w: 5.2, h: 1.0, fontSize: 20, color: C.background1, valign: "top", margin: 0 }, text: "" } },
    ],
  });
  pres.defineSlideMaster({
    title: "CONTENT",
    background: { color: C.background1 },
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 0.5, y: 0.3, w: 9.0, h: 0.75, fontSize: 28, bold: true, color: C.text1, fontFace: THEME.headFontFace, valign: "middle", margin: 0 }, text: "" } },
    ],
    slideNumber: { x: 9.2, y: 5.2, w: 0.4, h: 0.25, fontSize: 10, color: C.text2, align: "right" },
  });

  const shadow = () => ({ type: "outer", color: "000000", opacity: 0.08, blur: 6, offset: 2, angle: 90 });
  const card = (s, x, y, w, h, name, fill = C.background1) =>
    s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: 0.12, fill: { color: fill }, line: { color: "ECE4DE", width: 0.75 }, shadow: shadow(), objectName: name });
  const text = (s, t, o) => s.addText(t, { isTextBox: true, margin: 0, valign: "top", ...o });

  // 1. Титульный
  pres.addSection({ title: "О проекте" });
  let s = pres.addSlide({ masterName: "TITLE_ORANGE", sectionTitle: "О проекте" });
  s.addText("Кампус-Шеринг", { placeholder: "title", align: "left", fontSize: 44 });
  s.addText("Обмен вещами между студентами одного вуза и общежития", { placeholder: "body", align: "left" });
  text(s, "Паспорт проекта · Android-приложение на .NET MAUI", { x: 0.6, y: 3.55, w: 5.4, h: 0.35, fontSize: 14, color: C.background2 });
  text(s, "Автор: Джамалов Эльдар Шамильевич", { x: 0.6, y: 3.95, w: 5.4, h: 0.35, fontSize: 14, color: C.background2 });
  const four = ["tools", "clothes", "books", "tech"];
  for (let i = 0; i < 4; i++) {
    const x = 6.35 + (i % 2) * 1.55, y = 1.15 + Math.floor(i / 2) * 1.55;
    s.addImage({ data: await glyph(four[i]), x, y, w: 1.35, h: 1.35, objectName: `Плитка ${four[i]}` });
  }
  text(s, "дрель · костюм · учебник · проектор", { x: 6.35, y: 4.3, w: 2.9, h: 0.3, fontSize: 12, color: C.background1, align: "center" });
  s.addNotes("Кампус-Шеринг — приложение, где студенты одного вуза и общежития дают друг другу вещи на время, продают или отдают их.");

  // 2. Команда и вклад: один участник выполняет все роли
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "О проекте" });
  s.addText("Команда и вклад", { placeholder: "title", align: "left", fontSize: 28 });
  card(s, 0.5, 1.25, 9.0, 0.9, "Карточка участника");
  s.addImage({ data: await icon("user"), x: 0.75, y: 1.4, w: 0.6, h: 0.6 });
  text(s, "Джамалов Эльдар Шамильевич", { x: 1.6, y: 1.25, w: 7.6, h: 0.9, valign: "middle", fontSize: 20, bold: true, color: C.text1 });
  const roles = [
    ["search", "Аналитик", "Постановка задачи, проблема и аудитория, сценарии, паспорт проекта"],
    ["photo", "UI/UX-дизайнер", "Экраны и навигация, кликабельный прототип, состояния ошибок и пустых экранов"],
    ["wave", "Разработчик", "Приложение на .NET MAUI, фейковые сервисы и данные, репозиторий"],
  ];
  for (let i = 0; i < roles.length; i++) {
    const y = 2.4 + i * 0.95;
    card(s, 0.5, y, 9.0, 0.8, `Карточка роли ${i + 1}`);
    s.addImage({ data: await icon(roles[i][0]), x: 0.75, y: y + 0.15, w: 0.5, h: 0.5 });
    text(s, roles[i][1], { x: 1.6, y: y + 0.22, w: 2.8, h: 0.36, fontSize: 16, bold: true, color: C.text1 });
    text(s, roles[i][2], { x: 4.5, y: y + 0.08, w: 4.8, h: 0.64, fontSize: 14, color: C.text1, valign: "middle" });
  }
  s.addNotes("Джамалов Эльдар Шамильевич: анализ, дизайн и прототип, разработка приложения.");

  // 3. Проблема
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "О проекте" });
  s.addText("Купили на один раз — лежит годами", { placeholder: "title", align: "left", fontSize: 28 });
  const items = [
    ["tools", "Дрель", "повесить полку"],
    ["clothes", "Костюм", "защита, собеседование"],
    ["books", "Учебник", "один семестр"],
    ["tech", "Проектор", "одна презентация"],
  ];
  for (let i = 0; i < 4; i++) {
    const x = 0.5 + i * 2.3;
    card(s, x, 1.3, 2.1, 2.0, `Вещь ${items[i][1]}`);
    s.addImage({ data: await glyph(items[i][0]), x: x + 0.65, y: 1.5, w: 0.8, h: 0.8 });
    text(s, items[i][1], { x: x + 0.1, y: 2.45, w: 1.9, h: 0.35, fontSize: 16, bold: true, align: "center", color: C.text1 });
    text(s, items[i][2], { x: x + 0.1, y: 2.8, w: 1.9, h: 0.35, fontSize: 13, align: "center", color: C.text2 });
  }
  text(s, [
    { text: "Покупка ради одного раза — лишние траты для студенческого бюджета", options: { bullet: true, breakLine: true } },
    { text: "Потом вещь лежит в тесной комнате мёртвым грузом", options: { bullet: true, breakLine: true } },
    { text: "Соседи не знают, у кого что есть: объявления тонут в общих чатах", options: { bullet: true } },
  ], { x: 0.5, y: 3.6, w: 9.0, h: 1.3, fontSize: 15, color: C.text1, paraSpaceAfter: 6 });

  // 4. Аудитория
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "О проекте" });
  s.addText("Аудитория: студенты вуза и общежития", { placeholder: "title", align: "left", fontSize: 28 });
  const personas = [
    ["home", "Живёт в общежитии", "Нужно на час: утюг, отвёртка, удлинитель — сосед через этаж может дать"],
    ["clothes", "Готовится к событию", "Костюм на защиту, проектор на выступление, калькулятор на экзамен"],
    ["books", "Освобождает комнату", "Выпускник продаёт или отдаёт учебники и вещи тем, кто остаётся"],
  ];
  for (let i = 0; i < 3; i++) {
    const x = 0.5 + i * 3.08;
    card(s, x, 1.3, 2.84, 2.55, `Персона ${i + 1}`);
    s.addImage({ data: await glyph(personas[i][0]), x: x + 0.25, y: 1.5, w: 0.7, h: 0.7 });
    text(s, personas[i][1], { x: x + 0.25, y: 2.35, w: 2.4, h: 0.4, fontSize: 16, bold: true, color: C.text1 });
    text(s, personas[i][2], { x: x + 0.25, y: 2.8, w: 2.4, h: 0.95, fontSize: 13, color: C.text2 });
  }
  s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.5, y: 4.1, w: 9.0, h: 0.8, rectRadius: 0.12, fill: { color: C.background2 }, line: { type: "none" }, objectName: "Плашка доверия" });
  s.addImage({ data: await icon("lock"), x: 0.7, y: 4.2, w: 0.6, h: 0.6 });
  text(s, "Закрытое сообщество: вход только по почте вуза, у каждого рейтинг — доверия больше, чем на общих досках объявлений", { x: 1.5, y: 4.15, w: 7.8, h: 0.7, fontSize: 14, color: C.text1, valign: "middle" });

  // 5. Сценарии
  pres.addSection({ title: "Продукт" });
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Продукт" });
  s.addText("Основные сценарии", { placeholder: "title", align: "left", fontSize: 28 });
  const scen = [
    ["Взять вещь на время", ["Лента: категория и корпус", "Карточка вещи и рейтинг владельца", "«Написать владельцу»", "Договориться в чате"]],
    ["Разместить объявление", ["Фото, название, категория", "Тип сделки, цена, срок", "«Показать результат» проверяет поля", "Объявление в ленте и профиле"]],
    ["Вернуть и оценить", ["Вещь вернули владельцу", "В чате — кнопка «Отзыв»", "1–5 звёзд и комментарий", "Рейтинг обновился в профиле"]],
  ];
  for (let c = 0; c < 3; c++) {
    const x = 0.5 + c * 3.08;
    card(s, x, 1.25, 2.84, 3.75, `Сценарий ${c + 1}`);
    text(s, scen[c][0], { x: x + 0.2, y: 1.4, w: 2.5, h: 0.4, fontSize: 16, bold: true, color: C.accent2 });
    scen[c][1].forEach((st, i) => {
      const y = 1.95 + i * 0.75;
      s.addShape(pres.shapes.OVAL, { x: x + 0.2, y: y + 0.03, w: 0.38, h: 0.38, fill: { color: C.accent1 }, line: { type: "none" } });
      text(s, String(i + 1), { x: x + 0.2, y: y + 0.03, w: 0.38, h: 0.38, fontSize: 13, bold: true, color: C.background1, align: "center", valign: "middle" });
      text(s, st, { x: x + 0.7, y, w: 1.98, h: 0.6, fontSize: 13, color: C.text1 });
    });
  }

  // 6. Функции
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Продукт" });
  s.addText("Функции приложения", { placeholder: "title", align: "left", fontSize: 28 });
  const feats = [
    ["photo", "Объявления с фото", "Отдам на время, продам или отдам бесплатно; цена, срок, залог"],
    ["search", "Поиск и категории", "7 категорий и поиск по названию и описанию"],
    ["pin", "Фильтр по месту", "3 корпуса и 3 общежития — вещь рядом"],
    ["chat", "Встроенный чат", "Договориться о встрече, не раскрывая телефон"],
    ["star", "Рейтинг и отзывы", "Оценка после сделки, чтобы вещи возвращали"],
    ["lock", "Вход по почте вуза", "Только студенты своего университета"],
  ];
  for (let i = 0; i < 6; i++) {
    const x = 0.5 + (i % 3) * 3.08, y = 1.25 + Math.floor(i / 3) * 1.95;
    card(s, x, y, 2.84, 1.75, `Функция ${i + 1}`);
    s.addImage({ data: await icon(feats[i][0]), x: x + 0.22, y: y + 0.22, w: 0.6, h: 0.6 });
    text(s, feats[i][1], { x: x + 0.95, y: y + 0.3, w: 1.8, h: 0.45, fontSize: 15, bold: true, color: C.text1, valign: "middle" });
    text(s, feats[i][2], { x: x + 0.22, y: y + 0.95, w: 2.45, h: 0.7, fontSize: 13, color: C.text2 });
  }

  // 7. Экраны и навигация
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Продукт" });
  s.addText("Экраны и навигация", { placeholder: "title", align: "left", fontSize: 28 });
  const node = (label, x, y, w, kind) => {
    const fill = kind === "tab" ? C.accent1 : kind === "start" ? C.text1 : C.background2;
    const col = kind === "screen" ? C.text1 : C.background1;
    s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h: 0.5, rectRadius: 0.1, fill: { color: fill }, line: { type: "none" }, objectName: `Экран ${label}` });
    text(s, label, { x, y, w, h: 0.5, fontSize: 13, bold: kind !== "screen", color: col, align: "center", valign: "middle" });
  };
  const line = (x1, y1, x2, y2) => s.addShape(pres.shapes.LINE, { x: Math.min(x1, x2), y: Math.min(y1, y2), w: Math.abs(x2 - x1) || 0.001, h: Math.abs(y2 - y1) || 0.001, flipH: x2 < x1, line: { color: "B3AAA4", width: 1.25, endArrowType: "triangle" } });
  // ряд 0 — вход, ряд 1 — вкладки, ряды 2–3 — экраны поверх вкладок
  node("Вход", 4.1, 1.2, 1.8, "start");
  const tabsX = [0.5, 2.85, 5.2, 7.55];
  ["Лента", "Добавить", "Чаты", "Профиль"].forEach((t, i) => node(t, tabsX[i], 2.15, 1.95, "tab"));
  line(5.0, 1.7, 5.0, 2.1);
  node("Карточка вещи", 0.5, 3.1, 1.95, "screen");
  node("Опубликовано", 2.85, 3.1, 1.95, "screen");
  node("Чат", 5.2, 3.1, 1.95, "screen");
  node("Мои вещи и отзывы", 7.55, 3.1, 1.95, "screen");
  node("Профиль владельца", 0.5, 4.05, 1.95, "screen");
  node("Отзыв", 5.2, 4.05, 1.95, "screen");
  [0.5, 2.85, 5.2, 7.55].forEach((x) => line(x + 0.975, 2.65, x + 0.975, 3.05));
  line(1.475, 3.6, 1.475, 4.0);
  line(6.175, 3.6, 6.175, 4.0);
  text(s, "Из карточки — в чат («Написать владельцу»), после отзыва — в профиль владельца", { x: 2.85, y: 4.0, w: 2.2, h: 0.9, fontSize: 11, color: C.text2 });
  text(s, "10 экранов · 4 вкладки внизу · назад — системной кнопкой или стрелкой в шапке", { x: 7.55, y: 4.0, w: 1.95, h: 0.9, fontSize: 11, color: C.text2 });

  // 8. Состояния
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Продукт" });
  s.addText("Ошибки и пустые состояния", { placeholder: "title", align: "left", fontSize: 28 });
  const rows = [
    ["Чужая почта при входе", "«Нужна почта вуза: …@campus.edu» под полем"],
    ["Форма без обязательных полей", "Поля подсвечены, «Опубликовать» недоступна"],
    ["По фильтрам ничего нет", "«Ничего не нашлось» и «Сбросить фильтры»"],
    ["Нет соединения", "«Нет соединения» и кнопка «Повторить»"],
    ["Ещё нет диалогов", "«Пока нет диалогов» и «Перейти в ленту»"],
    ["Отзыв без оценки", "«Поставьте оценку от 1 до 5»"],
  ];
  const hdr = (t) => ({ text: t, options: { bold: true, color: C.background1, fill: { color: C.accent1 } } });
  s.addTable([[hdr("Ситуация"), hdr("Что видит пользователь")], ...rows.map((r) => [r[0], r[1]])], {
    x: 0.5, y: 1.25, w: 9.0, colW: [3.6, 5.4], fontSize: 13, color: C.text1, rowH: 0.48,
    border: { type: "solid", color: "ECE4DE", pt: 0.75 }, valign: "middle", margin: [0, 0.12, 0, 0.12],
  });
  text(s, "В приложении сбой сети и «новый аккаунт» включаются в Профиль → Режим демонстрации", { x: 0.5, y: 4.85, w: 8.6, h: 0.3, fontSize: 12, italic: true, color: C.text2 });

  // 9. Технологии
  pres.addSection({ title: "Реализация" });
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Реализация" });
  s.addText("Технологии", { placeholder: "title", align: "left", fontSize: 28 });
  const tech = [
    ["wave", ".NET 8 и .NET MAUI", "C#, XAML, одна кодовая база; сборка под Android 6.0+"],
    ["pin", "Shell-навигация", "Вкладки и маршруты с параметрами: listing?id=…"],
    ["user", "Внедрение зависимостей", "Сервисы и экраны регистрируются в MauiProgram"],
    ["photo", "MediaPicker", "Выбор фото вещи из галереи телефона"],
  ];
  for (let i = 0; i < tech.length; i++) {
    const y = 1.25 + i * 0.92;
    s.addImage({ data: await icon(tech[i][0]), x: 0.5, y, w: 0.6, h: 0.6 });
    text(s, tech[i][1], { x: 1.3, y: y - 0.02, w: 3.6, h: 0.32, fontSize: 15, bold: true, color: C.text1 });
    text(s, tech[i][2], { x: 1.3, y: y + 0.3, w: 3.6, h: 0.45, fontSize: 13, color: C.text2 });
  }
  card(s, 5.3, 1.25, 4.2, 3.6, "Фейки", C.background2);
  text(s, "Фейки вместо сервера", { x: 5.55, y: 1.42, w: 3.8, h: 0.4, fontSize: 16, bold: true, color: C.accent2 });
  text(s, [
    { text: "Интерфейсы IAuthService, IListingService, IChatService, IReviewService, IUserService", options: { bullet: true, breakLine: true } },
    { text: "Реализации Fake* хранят данные в памяти и отвечают с задержкой 0,2–0,8 с", options: { bullet: true, breakLine: true } },
    { text: "Собеседник в чате «отвечает» сам через 1,5 с", options: { bullet: true, breakLine: true } },
    { text: "Для настоящего сервера меняются только реализации", options: { bullet: true } },
  ], { x: 5.55, y: 1.9, w: 3.75, h: 2.8, fontSize: 13, color: C.text1, paraSpaceAfter: 6 });

  // 10. Данные
  s = pres.addSlide({ masterName: "CONTENT", sectionTitle: "Реализация" });
  s.addText("Данные", { placeholder: "title", align: "left", fontSize: 28 });
  const ent = [
    ["Пользователь", ["Id, имя, группа", "Корпус или общежитие", "Рейтинг — из отзывов"], 0.5, 1.25],
    ["Объявление", ["Название, описание, фото", "Категория, тип сделки, цена", "Место, срок, залог, «доступно до»", "Владелец → Пользователь"], 3.55, 1.25],
    ["Чат и сообщения", ["Объявление, собеседник", "Сообщения: автор, текст, время"], 6.6, 1.25],
    ["Отзыв", ["Автор и кому → Пользователь", "Объявление", "Звёзды 1–5, текст, дата"], 3.55, 3.45],
  ];
  for (const [name, fields, x, y] of ent) {
    const h = 0.55 + fields.length * 0.33;
    card(s, x, y, 2.9, h, `Сущность ${name}`);
    s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: 2.9, h: 0.45, rectRadius: 0.12, fill: { color: C.accent1 }, line: { type: "none" } });
    text(s, name, { x: x + 0.15, y, w: 2.6, h: 0.45, fontSize: 15, bold: true, color: C.background1, valign: "middle" });
    text(s, fields.map((f, i) => ({ text: f, options: { breakLine: i < fields.length - 1 } })), { x: x + 0.15, y: y + 0.55, w: 2.65, h: fields.length * 0.33, fontSize: 12, color: C.text1 });
  }
  const conn = (x1, y1, x2, y2) => s.addShape(pres.shapes.LINE, { x: Math.min(x1, x2), y: Math.min(y1, y2), w: Math.abs(x2 - x1) || 0.001, h: Math.abs(y2 - y1) || 0.001, flipH: x2 < x1, line: { color: "B3AAA4", width: 1.25, dashType: "dash" } });
  conn(3.4, 1.7, 3.55, 1.7);
  conn(6.45, 1.7, 6.6, 1.7);
  conn(5.0, 3.07, 5.0, 3.45);
  text(s, "Хранение — в памяти приложения (FakeDatabase); при выходе из аккаунта данные возвращаются к исходным", { x: 6.6, y: 3.45, w: 2.9, h: 1.3, fontSize: 12, italic: true, color: C.text2 });
  text(s, "Справочники: 7 категорий, 6 корпусов и общежитий", { x: 0.5, y: 3.45, w: 2.9, h: 0.8, fontSize: 12, italic: true, color: C.text2 });

  // 11. Итог
  s = pres.addSlide({ masterName: "TITLE_ORANGE", sectionTitle: "Реализация" });
  s.addText("Что сдаём", { placeholder: "title", align: "left", fontSize: 44 });
  s.addText("Паспорт, прототип и приложение на фейках в одном репозитории", { placeholder: "body", align: "left" });
  const deliver = [
    ["Паспорт проекта", "docs/passport — эта презентация"],
    ["Кликабельный прототип", "docs/prototype, ссылка ниже"],
    ["Приложение на фейках", "app/CampusShare — .NET MAUI, Android"],
  ];
  deliver.forEach(([h, d], i) => {
    const y = 1.2 + i * 1.0;
    s.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 6.1, y, w: 3.4, h: 0.85, rectRadius: 0.12, fill: { color: C.background1 }, line: { type: "none" }, objectName: `Итог ${i + 1}` });
    text(s, h, { x: 6.3, y: y + 0.1, w: 3.1, h: 0.35, fontSize: 15, bold: true, color: C.accent2 });
    text(s, d, { x: 6.3, y: y + 0.45, w: 3.1, h: 0.3, fontSize: 12, color: C.text1 });
  });
  text(s, [{ text: "Прототип: " }, { text: PROTOTYPE_URL, options: { hyperlink: { url: PROTOTYPE_URL } } }], { x: 0.6, y: 3.75, w: 5.3, h: 0.3, fontSize: 12, color: C.background1 });
  text(s, "Репозиторий: ссылка на GitHub / GitLab", { x: 0.6, y: 4.1, w: 5.3, h: 0.3, fontSize: 12, italic: true, color: C.background2 });
  text(s, "Дальше: настоящий сервер и БД, push-уведомления, бронирование вещи по датам", { x: 0.6, y: 4.55, w: 5.3, h: 0.5, fontSize: 12, color: C.background1 });

  await pres.writeFile({ fileName: OUT });
  if (APPLY_THEME) await require(APPLY_THEME).applyTheme(OUT, THEME);
  console.log("OK", OUT);
}

build().catch((e) => { console.error(e); process.exit(1); });
