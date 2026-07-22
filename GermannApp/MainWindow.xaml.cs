using System;
using System.Collections.Generic;
using System.IO;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace GermannApp
{
    public class FlashCard
    {
        // Додали = ""; щоб прибрати жовті попередження CS8618
        public string German { get; set; } = "";
        public string Ukrainian { get; set; } = "";
        public string ImageName { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        private List<FlashCard> cards = new List<FlashCard>();
        private int currentIndex = 0;
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            DisplayCard(currentIndex);
        }

        private void LoadData()
        {
            cards.Add(new FlashCard { German = "Guten Morgen", 
                Ukrainian = "Доброго ранку", 
                ImageName = "1.jpg" });
            cards.Add(new FlashCard { German = "Wie geht es dir?",
                Ukrainian = "Як справи?", ImageName = "2.jpg" });
            cards.Add(new FlashCard { German = "Ich lerne Deutsch", 
                Ukrainian = "Я вчу німецьку", ImageName = "3.jpg" });
            cards.Add(new FlashCard
            {
                German = "Ja",
                Ukrainian = "Так",
                ImageName = "4.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nein",
                Ukrainian = "Ні",
                ImageName = "5.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bitte",
                Ukrainian = "Будь ласка",
                ImageName = "6.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Danke",
                Ukrainian = "Дякую",
                ImageName = "7.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Vielen Dank",
                Ukrainian = "Щиро дякую",
                ImageName = "8.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Herzlichen Dank",
                Ukrainian = "Сердечно дякую",
                ImageName = "9.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bitte schön",
                Ukrainian = "Будь ласка",
                ImageName = "10.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Gerne",
                Ukrainian = "Із задоволенням",
                ImageName = "11.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Kein Problem",
                Ukrainian = "Без проблем",
                ImageName = "12.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Entschuldigung",
                Ukrainian = "Вибачте",
                ImageName = "13.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es tut mir leid",
                Ukrainian = "Мені шкода",
                ImageName = "14.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Verzeihung",
                Ukrainian = "Пробачте",
                ImageName = "15.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Alles klar",
                Ukrainian = "Все ясно/ Все добре",
                ImageName = "16.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie bitte?",
                Ukrainian = "Що, пробачте?",
                ImageName = "17.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ein bisschen",
                Ukrainian = "Трохи",
                ImageName = "18.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Viel Glück!",
                Ukrainian = "Удачі!",
                ImageName = "19.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Herzlichen Glückwunsch!",
                Ukrainian = "Вітаю! (зі святом, днем народження)",
                ImageName = "20.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Gesundheit!",
                Ukrainian = "Будьте здорові! (при чханні)",
                ImageName = "21.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Prost!",
                Ukrainian = "Будьмо! (тост при питті)",
                ImageName = "22.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Guten Appetit!",
                Ukrainian = "Смачного!",
                ImageName = "23.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Willkommen!",
                Ukrainian = "Ласкаво просимо!",
                ImageName = "24.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Natürlich",
                Ukrainian = "Звичайно",
                ImageName = "25.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Vielleicht",
                Ukrainian = "Можливо",
                ImageName = "26.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Genau",
                Ukrainian = "Точно / Саме так",
                ImageName = "27.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Einverstanden",
                Ukrainian = "Згоден / Домовилися",
                ImageName = "28.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sicher",
                Ukrainian = "Впевнено / Напевно",
                ImageName = "29.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nicht",
                Ukrainian = "Не (заперечення)",
                ImageName = "30.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nichts",
                Ukrainian = "Нічого",
                ImageName = "31.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Niemand",
                Ukrainian = "Ніхто",
                ImageName = "32.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Immer",
                Ukrainian = "Завжди",
                ImageName = "33.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nie",
                Ukrainian = "Ніколи",
                ImageName = "34.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Manchmal",
                Ukrainian = "Іноді",
                ImageName = "35.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Oft",
                Ukrainian = "Часто",
                ImageName = "36.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Jetzt",
                Ukrainian = "Зараз",
                ImageName = "37.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Später",
                Ukrainian = "Пізніше",
                ImageName = "38.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Hallo!",
                Ukrainian = "Привіт!",
                ImageName = "39.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Guten Morgen!",
                Ukrainian = "Доброго ранку!",
                ImageName = "40.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Guten Tag!",
                Ukrainian = "Доброго дня!",
                ImageName = "41.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Guten Abend!",
                Ukrainian = "Доброго вечора!",
                ImageName = "42.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Gute Nacht!",
                Ukrainian = "Надобраніч!",
                ImageName = "43.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Grüß Gott!",
                Ukrainian = "Вітаю! (вживається на півдні Німеччини та в Австрії)",
                ImageName = "44.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Moin!",
                Ukrainian = "Привіт! (вживається на півночі Німеччини)",
                ImageName = "45.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Tschüss!",
                Ukrainian = "Бувай!",
                ImageName = "46.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Auf Wiedersehen!",
                Ukrainian = "До побачення!",
                ImageName = "47.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bis bald!",
                Ukrainian = "До швидкого!",
                ImageName = "48.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bis später!",
                Ukrainian = "До зустрічі пізніше!",
                ImageName = "49.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bis morgen!",
                Ukrainian = "До завтра!",
                ImageName = "50.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Schönen Tag noch!",
                Ukrainian = "Гарного дня! (на прощання)",
                ImageName = "51.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Schönes Wochenende!",
                Ukrainian = "Гарних вихідних!",
                ImageName = "52.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mach's gut!",
                Ukrainian = "Щасти!",
                ImageName = "53.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie heißen Sie?",
                Ukrainian = "Як вас звати? (ввічливо)",
                ImageName = "54.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie heißt du?",
                Ukrainian = "Як тебе звати?",
                ImageName = "55.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich heiße...",
                Ukrainian = "Мене звати...",
                ImageName = "56.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mein Name ist...",
                Ukrainian = "Моє ім'я...",
                ImageName = "57.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wer bist du?",
                Ukrainian = "Хто ти?",
                ImageName = "58.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Freut mich",
                Ukrainian = "Радий знайомству",
                ImageName = "59.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Angenehm",
                Ukrainian = "Приємно (познайомитися)",
                ImageName = "60.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie geht es Ihnen?",
                Ukrainian = "Як ваші справи? (ввічливо)",
                ImageName = "61.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie geht's?",
                Ukrainian = "Як справи? (розмовно)",
                ImageName = "62.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mir geht es gut",
                Ukrainian = "У мене все добре",
                ImageName = "63.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sehr gut",
                Ukrainian = "Дуже добре",
                ImageName = "64.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Gut, danke",
                Ukrainian = "Добре, дякую",
                ImageName = "65.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es geht so",
                Ukrainian = "Так собі / Потихесеньку",
                ImageName = "66.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nicht so gut",
                Ukrainian = "Не дуже добре",
                ImageName = "67.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Schlecht",
                Ukrainian = "Погано",
                ImageName = "68.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Und Ihnen?",
                Ukrainian = "А у Вас?",
                ImageName = "69.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Und dir?",
                Ukrainian = "А у тебе?",
                ImageName = "70.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Freunde",
                Ukrainian = "Друзі",
                ImageName = "71.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Zum Wohl!",
                Ukrainian = "На здоров'я!  За ваше благополуччя! (тост)",
                ImageName = "72.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Woher kommen Sie?",
                Ukrainian = "Звідки Ви?",
                ImageName = "73.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Woher kommst du?",
                Ukrainian = "Звідки ти?",
                ImageName = "74.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich komme aus der Ukraine",
                Ukrainian = "Я з України",
                ImageName = "75.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo wohnen Sie?",
                Ukrainian = "Де Ви живете?",
                ImageName = "76.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo wohnst du?",
                Ukrainian = "Де ти живеш?",
                ImageName = "77.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich wohne in...",
                Ukrainian = "Я живу в...",
                ImageName = "78.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie alt sind Sie?",
                Ukrainian = "Скільки Вам років?",
                ImageName = "79.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie alt bist du?",
                Ukrainian = "Скільки тобі років?",
                ImageName = "80.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin ... Jahre alt",
                Ukrainian = "Мені ... років",
                ImageName = "81.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was sind Sie von Beruf?",
                Ukrainian = "Хто Ви за професією?",
                ImageName = "82.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich arbeite als...",
                Ukrainian = "Я працюю (кимсь)",
                ImageName = "83.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin Student",
                Ukrainian = "Я студент",
                ImageName = "84.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin verheiratet",
                Ukrainian = "Я одружений / заміжня",
                ImageName = "85.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin ledig",
                Ukrainian = "Я неодружений / незаміжня",
                ImageName = "86.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe Kinder",
                Ukrainian = "У мене є діти",
                ImageName = "87.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe keine Kinder",
                Ukrainian = "У мене немає дітей",
                ImageName = "88.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Haben Sie Hobbys?",
                Ukrainian = "Чи є у Вас хобі?",
                ImageName = "89.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Meine Hobbys sind...",
                Ukrainian = "Мої хобі це...",
                ImageName = "90.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich mag...",
                Ukrainian = "Мені подобається...",
                ImageName = "91.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich liebe...",
                Ukrainian = "Я люблю...",
                ImageName = "92.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich reise gerne",
                Ukrainian = "Я люблю подорожувати",
                ImageName = "93.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich spreche Ukrainisch",
                Ukrainian = "Я говорю українською",
                ImageName = "94.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich spreche kein Deutsch",
                Ukrainian = "Я не говорю німецькою",
                ImageName = "95.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sprechen Sie Englisch?",
                Ukrainian = "Ви говорите англійською?",
                ImageName = "96.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sprichst du Ukrainisch?",
                Ukrainian = "Ти говориш українською?",
                ImageName = "97.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich lerne Deutsch",
                Ukrainian = "Я вчу німецьку",
                ImageName = "98.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mein Deutsch ist schlecht",
                Ukrainian = "Моя німецька погана",
                ImageName = "99.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich verstehe ein bisschen",
                Ukrainian = "Я трохи розумію",
                ImageName = "100.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das ist mein Freund",
                Ukrainian = "Це мій друг",
                ImageName = "101.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das ist meine Frau",
                Ukrainian = "Це моя дружина",
                ImageName = "102.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das ist mein Mann",
                Ukrainian = "Це мій чоловік",
                ImageName = "103.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie ist dein Nachname?",
                Ukrainian = "Яке твоє прізвище?",
                ImageName = "104.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie ist Ihre Telefonnummer?",
                Ukrainian = "Який Ваш номер телефону?",
                ImageName = "105.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin einverstanden",
                Ukrainian = "Я згоден",
                ImageName = "106.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe eine Frage",
                Ukrainian = "У мене є питання",
                ImageName = "107.jpg"
            });
            //21.07.
            cards.Add(new FlashCard
            {
                German = "Ich verstehe nicht",
                Ukrainian = "Я не розумію",
                ImageName = "108.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich verstehe",
                Ukrainian = "Я розумію",
                ImageName = "109.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Verstehen Sie mich?",
                Ukrainian = "Ви мене розумієте?",
                ImageName = "110.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Können Sie das bitte wiederholen?",
                Ukrainian = "Не могли б Ви це повторити?",
                ImageName = "111.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Bitte sprechen Sie langsamer",
                Ukrainian = "Будь ласка, говоріть повільніше",
                ImageName = "112.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Schreiben Sie das bitte auf",
                Ukrainian = "Запишіть це, будь ласка",
                ImageName = "113.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was bedeutet das?",
                Ukrainian = "Що це означає?",
                ImageName = "114.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie sagt man ... auf Deutsch?",
                Ukrainian = "Як кажуть ... німецькою?",
                ImageName = "115.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie schreibt man das?",
                Ukrainian = "Як це пишеться?",
                ImageName = "116.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich weiß nicht",
                Ukrainian = "Я не знаю",
                ImageName = "117.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe keine Ahnung",
                Ukrainian = "Я уяви не маю",
                ImageName = "118.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin mir nicht sicher",
                Ukrainian = "Я не впевнений",
                ImageName = "119.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich glaube schon",
                Ukrainian = "Думаю, що так",
                ImageName = "120.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich glaube nicht",
                Ukrainian = "Думаю, що ні",
                ImageName = "121.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das stimmt",
                Ukrainian = "Це правда / Правильно",
                ImageName = "122.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das stimmt nicht",
                Ukrainian = "Це неправда / Неправильно",
                ImageName = "123.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sie haben recht",
                Ukrainian = "Ви маєте рацію",
                ImageName = "124.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich denke, dass...",
                Ukrainian = "Я думаю, що...",
                ImageName = "125.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was meinen Sie?",
                Ukrainian = "Що Ви маєте на увазі? / Яка Ваша думка?",
                ImageName = "126.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Warten Sie einen Moment",
                Ukrainian = "Почекайте хвилинку",
                ImageName = "127.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Einen Moment, bitte",
                Ukrainian = "Хвилинку, будь ласка",
                ImageName = "128.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Eine Sekunde",
                Ukrainian = "Секунду",
                ImageName = "129.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich brauche...",
                Ukrainian = "Мені потрібно...",
                ImageName = "130.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Helfen Sie mir bitte",
                Ukrainian = "Допоможіть мені, будь ласка",
                ImageName = "131.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist die Toilette?",
                Ukrainian = "Де тут туалет?",
                ImageName = "132.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich suche...",
                Ukrainian = "Я шукаю...",
                ImageName = "133.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo befindet sich...?",
                Ukrainian = "Де знаходиться...?",
                ImageName = "134.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie komme ich zu...?",
                Ukrainian = "Як мені дійти до...?",
                ImageName = "135.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ist es weit?",
                Ukrainian = "Це далеко?",
                ImageName = "136.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ist es in der Nähe?",
                Ukrainian = "Це близько / поблизу?",
                ImageName = "137.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nach rechts",
                Ukrainian = "Направо",
                ImageName = "138.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nach links",
                Ukrainian = "Наліво",
                ImageName = "139.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Geradeaus",
                Ukrainian = "Прямо",
                ImageName = "140.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Halten Sie hier bitte",
                Ukrainian = "Зупиніться тут, будь ласка",
                ImageName = "141.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was kostet das?",
                Ukrainian = "Скільки це коштує?",
                ImageName = "142.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie viel macht das?",
                Ukrainian = "Скільки з мене? (усього)",
                ImageName = "143.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Rechnung, bitte",
                Ukrainian = "Рахунок, будь ласка",
                ImageName = "144.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich möchte bezahlen",
                Ukrainian = "Я хотів би заплатити",
                ImageName = "145.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Zusammen oder getrennt?",
                Ukrainian = "Разом чи окремо?",
                ImageName = "146.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Getrennt, bitte",
                Ukrainian = "Окремо, будь ласка",
                ImageName = "147.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Zusammen, bitte",
                Ukrainian = "Разом, будь ласка",
                ImageName = "148.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Stimmt so",
                Ukrainian = "Решти не треба (оплата з чайовими)",
                ImageName = "149.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Kann ich mit Karte bezahlen?",
                Ukrainian = "Чи можна оплатити карткою?",
                ImageName = "150.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nur Bargeld",
                Ukrainian = "Тільки готівка",
                ImageName = "151.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist der nächste Geldautomat?",
                Ukrainian = "Де найближчий банкомат?",
                ImageName = "152.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich brauche den Beleg",
                Ukrainian = "Мені потрібен чек",
                ImageName = "153.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Brauchen Sie eine Tüte?",
                Ukrainian = "Вам потрібен пакет?",
                ImageName = "154.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich schaue nur",
                Ukrainian = "Я просто дивлюся (у магазині)",
                ImageName = "155.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist die Kasse?",
                Ukrainian = "Де каса?",
                ImageName = "156.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das ist zu teuer",
                Ukrainian = "Це занадто дорого",
                ImageName = "157.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das ist billig",
                Ukrainian = "Це дешево",
                ImageName = "158.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Haben Sie das in einer anderen Größe?",
                Ukrainian = "Чи є у вас це іншого розміру?",
                ImageName = "159.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das gefällt mir",
                Ukrainian = "Мені це подобається",
                ImageName = "160.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das gefällt mir nicht",
                Ukrainian = "Мені це не подобається",
                ImageName = "161.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist der Bahnhof?",
                Ukrainian = "Де залізничний вокзал?",
                ImageName = "162.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist die Bushaltestelle?",
                Ukrainian = "Де зупинка автобуса?",
                ImageName = "163.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wann fährt der Zug ab?",
                Ukrainian = "Коли відправляється поїзд?",
                ImageName = "164.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wann kommt der Bus an?",
                Ukrainian = "Коли прибуває автобус?",
                ImageName = "165.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich brauche eine Fahrkarte nach...",
                Ukrainian = "Мені потрібен квиток до...",
                ImageName = "166.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo kann ich eine Fahrkarte kaufen?",
                Ukrainian = "Де я можу купити квиток?",
                ImageName = "167.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Muss ich umsteigen?",
                Ukrainian = "Чи потрібно мені пересідати?",
                ImageName = "168.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Nächste Haltestelle",
                Ukrainian = "Наступна зупинка",
                ImageName = "169.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Vorsicht, die Türen schließen",
                Ukrainian = "Обережно, двері зачиняються",
                ImageName = "170.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Zug hat Verspätung",
                Ukrainian = "Поїзд запізнюється",
                ImageName = "171.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo kann ich ein Taxi nehmen?",
                Ukrainian = "Де я можу взяти таксі?",
                ImageName = "172.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Zu dieser Adresse, bitte",
                Ukrainian = "Будь ласка, за цією адресою",
                ImageName = "173.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was kostet es bis zum Flughafen?",
                Ukrainian = "Скільки коштує доїхати до аеропорту?",
                ImageName = "174.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich muss hier aussteigen",
                Ukrainian = "Мені тут виходити",
                ImageName = "175.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Eingang",
                Ukrainian = "Вхід",
                ImageName = "176.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ausgang",
                Ukrainian = "Вихід",
                ImageName = "177.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Geschlossen",
                Ukrainian = "Зачинено",
                ImageName = "178.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Offen / Geöffnet",
                Ukrainian = "Відчинено",
                ImageName = "179.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Drücken",
                Ukrainian = "Штовхати (на дверях)",
                ImageName = "180.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ziehen",
                Ukrainian = "Тягнути (на дверях)",
                ImageName = "181.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Verboten",
                Ukrainian = "Заборонено",
                ImageName = "182.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Frei",
                Ukrainian = "Вільно",
                ImageName = "183.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Besetzt",
                Ukrainian = "Зайнято",
                ImageName = "184.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Kostenlos / Gratis",
                Ukrainian = "Безкоштовно",
                ImageName = "185.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Rabatt",
                Ukrainian = "Знижка",
                ImageName = "186.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Ausverkauf",
                Ukrainian = "Розпродаж",
                ImageName = "187.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Entschuldigung, darf ich mal vorbei?",
                Ukrainian = "Вибачте, можна пройти?",
                ImageName = "188.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe mich verirrt",
                Ukrainian = "Я заблукав",
                ImageName = "189.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wo ist eine Apotheke?",
                Ukrainian = "Де аптека?",
                ImageName = "190.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Kaufhaus",
                Ukrainian = "Торговий центр",
                ImageName = "191.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Supermarkt",
                Ukrainian = "Супермаркет",
                ImageName = "192.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe eine Reservierung",
                Ukrainian = "У мене заброньовано номер / столик",
                ImageName = "193.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Haben Sie freie Zimmer?",
                Ukrainian = "Чи є у вас вільні номери?",
                ImageName = "194.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich möchte ein Zimmer buchen",
                Ukrainian = "Я хотів би забронювати номер",
                ImageName = "195.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Für eine Nacht",
                Ukrainian = "На одну ніч",
                ImageName = "196.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ist das Frühstück inklusive?",
                Ukrainian = "Сніданок включено?",
                ImageName = "197.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie ist das WLAN-Passwort?",
                Ukrainian = "Який пароль від Wi-Fi?",
                ImageName = "198.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wann ist der Check-out?",
                Ukrainian = "О котрій годині виселення?",
                ImageName = "199.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Den Schlüssel, bitte",
                Ukrainian = "Ключ, будь ласка",
                ImageName = "200.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Einen Tisch für zwei, bitte",
                Ukrainian = "Столик на двох, будь ласка",
                ImageName = "201.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Kann ich die Speisekarte sehen?",
                Ukrainian = "Чи можна подивитися меню?",
                ImageName = "202.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Was empfehlen Sie?",
                Ukrainian = "Що ви рекомендуєте?",
                ImageName = "203.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich nehme das",
                Ukrainian = "Я візьму це",
                ImageName = "204.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin Vegetarier",
                Ukrainian = "Я вегетаріанець",
                ImageName = "205.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wasser, bitte",
                Ukrainian = "Води, будь ласка",
                ImageName = "206.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ein Bier, bitte",
                Ukrainian = "Одне пиво, будь ласка",
                ImageName = "207.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ein Glas Wein",
                Ukrainian = "Келих вина",
                ImageName = "208.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Noch eins, bitte",
                Ukrainian = "Ще одне (один), будь ласка",
                ImageName = "209.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Einen Kaffee mit Milch, bitte",
                Ukrainian = "Каву з молоком, будь ласка",
                ImageName = "210.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Tee mit Zitrone",
                Ukrainian = "Чай з лимоном",
                ImageName = "211.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das war sehr lecker",
                Ukrainian = "Це було дуже смачно",
                ImageName = "212.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Salz und Pfeffer",
                Ukrainian = "Сіль та перець",
                ImageName = "213.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mir fehlt eine Gabel",
                Ukrainian = "Мені не вистачає виделки",
                ImageName = "214.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Messer",
                Ukrainian = "Ніж",
                ImageName = "215.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Löffel",
                Ukrainian = "Ложка",
                ImageName = "216.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Serviette",
                Ukrainian = "Серветка",
                ImageName = "217.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Frühstück",
                Ukrainian = "Сніданок",
                ImageName = "218.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Mittagessen",
                Ukrainian = "Обід",
                ImageName = "219.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Abendessen",
                Ukrainian = "Вечеря",
                ImageName = "220.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Brot",
                Ukrainian = "Хліб",
                ImageName = "221.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Fleisch",
                Ukrainian = "М'ясо",
                ImageName = "222.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie spät ist es? / Wie viel Uhr ist es?",
                Ukrainian = "Котра година?",
                ImageName = "223.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist fünf Uhr",
                Ukrainian = "Зараз п'ята година",
                ImageName = "224.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Heute",
                Ukrainian = "Сьогодні",
                ImageName = "225.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Gestern",
                Ukrainian = "Вчора",
                ImageName = "226.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Morgen",
                Ukrainian = "Завтра",
                ImageName = "227.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Übermorgen",
                Ukrainian = "Післязавтра",
                ImageName = "228.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Montag",
                Ukrainian = "Понеділок",
                ImageName = "229.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Dienstag",
                Ukrainian = "Вівторок",
                ImageName = "230.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mittwoch",
                Ukrainian = "Середа",
                ImageName = "231.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Donnerstag",
                Ukrainian = "Четвер",
                ImageName = "232.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Freitag",
                Ukrainian = "П'ятниця",
                ImageName = "233.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Samstag",
                Ukrainian = "Субота",
                ImageName = "234.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Sonntag",
                Ukrainian = "Неділя",
                ImageName = "235.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Wochenende",
                Ukrainian = "Вихідні",
                ImageName = "236.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie ist das Wetter heute?",
                Ukrainian = "Яка сьогодні погода?",
                ImageName = "237.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Sonne scheint",
                Ukrainian = "Світить сонце",
                ImageName = "238.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es regnet",
                Ukrainian = "Йде дощ",
                ImageName = "239.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist kalt",
                Ukrainian = "Холодно",
                ImageName = "240.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist warm",
                Ukrainian = "Тепло",
                ImageName = "241.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist heiß",
                Ukrainian = "Спекотно",
                ImageName = "242.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Hilfe!",
                Ukrainian = "Допоможіть!",
                ImageName = "243.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Rufen Sie einen Arzt!",
                Ukrainian = "Викличте лікаря!",
                ImageName = "244.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Rufen Sie die Polizei!",
                Ukrainian = "Викличте поліцію!",
                ImageName = "245.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe Kopfschmerzen",
                Ukrainian = "У мене болить голова",
                ImageName = "246.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mir ist schlecht",
                Ukrainian = "Мені погано",
                ImageName = "247.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich brauche ein Medikament gegen...",
                Ukrainian = "Мені потрібні ліки від...",
                ImageName = "248.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Machen Sie sich keine Sorgen",
                Ukrainian = "Не хвилюйтеся",
                ImageName = "249.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin müde",
                Ukrainian = "Я втомлений",
                ImageName = "250.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich habe Hunger",
                Ukrainian = "Я голодний",
                ImageName = "251.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Alles Gute!",
                Ukrainian = "На все добре! / Усього найкращого!",
                ImageName = "252.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Mehr als 250 Wörter und Ausdrücke auf Deutsch",
                Ukrainian = "Більше ніж 250 слів і виразів німецькою мовою /" +
                "Bogelman Dmitry 2026 bogelma30081983@gmail.com",
                ImageName = "253.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "vo",
                Ukrainian = "без / до (дослівно: перед)",
                ImageName = "254.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "nach",
                Ukrainian = "по / на (дослівно: після)",
                ImageName = "255.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Viertel",
                Ukrainian = "чверть (15 хвилин)",
                ImageName = "256.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "halb",
                Ukrainian = "пів / опів на...",
                ImageName = "257.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wie spät ist es? / Wie viel Uhr ist es?",
                Ukrainian = "Котра зараз година?",
                ImageName = "258.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist ein Uhr (Es ist eins)",
                Ukrainian = "Зараз перша година",
                ImageName = "259.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist Punkt drei Uhr",
                Ukrainian = "Зараз рівно третя година",
                ImageName = "260.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist halb eins",
                Ukrainian = "Зараз опів на першу",
                ImageName = "261.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist halb drei",
                Ukrainian = "Зараз опів на третю",
                ImageName = "262.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist Viertel vor drei",
                Ukrainian = "Зараз без п'ятнадцяти три (без чверті три)",
                ImageName = "263.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist Viertel nach drei",
                Ukrainian = "Зараз п'ятнадцять хвилин на четверту (чверть по третій)",
                ImageName = "264.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist fünf nach zehn",
                Ukrainian = "Зараз п'ять хвилин на одинадцяту (п'ять хвилин по десятій)",
                ImageName = "265.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist zehn vor acht",
                Ukrainian = "Зараз без десяти вісім",
                ImageName = "266.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist fünf vor halb drei",
                Ukrainian = "Зараз за п'ять хвилин опів на третю (25 хвилин на третю)",
                ImageName = "267.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist fünf nach halb drei",
                Ukrainian = "Зараз п'ять хвилин по пів на третю " +
                "(35 хвилин на третю)(02:35)",
                ImageName = "268.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist kurz vor vier",
                Ukrainian = "Зараз майже четверта (майже чотири)",
                ImageName = "269.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist gleich fünf Uhr",
                Ukrainian = "Зараз ось-ось буде п'ята година (~04:55)",
                ImageName = "270.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist Mittag",
                Ukrainian = "Зараз полудень",
                ImageName = "271.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist kurz nach vier",
                Ukrainian = "Зараз трохи по четвертій (~04:02)",
                ImageName = "272.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist Mitternacht",
                Ukrainian = "Зараз північ",
                ImageName = "273.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Es ist vierzehn Uhr dreißig",
                Ukrainian = "Чотирнадцята година тридцять хвилин",
                ImageName = "274.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Um wie viel Uhr? — Um drei Uhr",
                Ukrainian = "О котрій годині? — О третій годині",
                ImageName = "275.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "elf",
                Ukrainian = "11",
                ImageName = "276.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "zwölf",
                Ukrainian = "12",
                ImageName = "277.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "dreizehn",
                Ukrainian = "13",
                ImageName = "278.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "fünfzehn",
                Ukrainian = "15",
                ImageName = "279.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "siebzehn",
                Ukrainian = "17",
                ImageName = "280.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "zwanzig",
                Ukrainian = "20",
                ImageName = "281.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "einundzwanzig",
                Ukrainian = "21",
                ImageName = "282.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "vierundzwanzig",
                Ukrainian = "24",
                ImageName = "283.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "dreißig",
                Ukrainian = "30",
                ImageName = "284.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "fünfunddreißig",
                Ukrainian = "35",
                ImageName = "285.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "zweiundvierzig",
                Ukrainian = "42",
                ImageName = "286.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "neunundvierzig",
                Ukrainian = "49",
                ImageName = "287.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "siebenundfünfzig",
                Ukrainian = "57",
                ImageName = "288.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "dreiundsechzig",
                Ukrainian = "63",
                ImageName = "289.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "sechsundsechzig",
                Ukrainian = "66",
                ImageName = "290.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "einundsiebzig",
                Ukrainian = "71",
                ImageName = "291.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "einundachtzig",
                Ukrainian = "81",
                ImageName = "292.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "achtundachtzig",
                Ukrainian = "88",
                ImageName = "293.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "(ein)hundert",
                Ukrainian = "100",
                ImageName = "294.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das Jahr 1998",
                Ukrainian = "1998 рік",
                ImageName = "295.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Dieses Fahrrad kostet 2000 Euro",
                Ukrainian = "Цей велосипед коштує 2000 євро",
                ImageName = "296.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Jetzt ist das Jahr 2026",
                Ukrainian = "Зараз 2026 рік",
                ImageName = "297.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Eines Tages kommt das Jahr 2030",
                Ukrainian = "Колись прийде рік 2030",
                ImageName = "298.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wir werden bis zum Jahr 2068 leben!",
                Ukrainian = "Ми доживемо аж до 2068 року!",
                ImageName = "299.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das macht 17 Euro und 22 Cent",
                Ukrainian = "З вас 17 євро 22 центи",
                ImageName = "300.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das kostet 521 Euro und 46 Cent",
                Ukrainian = "Це коштує 521 євро 46 центів",
                ImageName = "301.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Fahrkarte kostet 15 Euro 50 Cent",
                Ukrainian = "Квиток коштує 15 євро 50 центів",
                ImageName = "302.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Ich bin 1983 geboren",
                Ukrainian = "Я народився у 1983 році",
                ImageName = "303.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das kostet 99 Euro 99 Cent",
                Ukrainian = "Це коштує 99 євро 99 центів",
                ImageName = "304.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das macht 3 Euro 80 Cent",
                Ukrainian = "З вас 3 євро 80 центів",
                ImageName = "305.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Miete kostet 1250 Euro pro Monat",
                Ukrainian = "Оренда коштує 1250 євро на місяць",
                ImageName = "306.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Im Jahr 2024 sind wir viel gereist",
                Ukrainian = "У 2024 році ми багато подорожували",
                ImageName = "307.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Laptop kostet 899 Euro",
                Ukrainian = "Ноутбук коштує 899 євро",
                ImageName = "308.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Der Kaffee kostet 2 Euro 70 Cent",
                Ukrainian = "Кава коштує 2 євро 70 центів",
                ImageName = "309.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das macht 45 Euro 10 Cent",
                Ukrainian = "З вас 45 євро 10 центів",
                ImageName = "310.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Dieses Auto kostet 18.500 Euro",
                Ukrainian = "Це авто коштує 18 500 євро",
                ImageName = "311.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Wir sehen uns im Jahr 2027!",
                Ukrainian = "Зустрінемося у 2027 році!",
                ImageName = "312.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Die Pizza kostet 8 Euro 90 Cent",
                Ukrainian = "Піца коштує 8 євро 90 центів",
                ImageName = "313.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das macht 112 Euro 30 Cent",
                Ukrainian = "З вас 112 євро 30 центів",
                ImageName = "314.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Im Jahr 2050 wird alles anders sein",
                Ukrainian = "У 2050 році все буде інакше",
                ImageName = "315.jpg"
            });
            cards.Add(new FlashCard
            {
                German = "Das kostet 14 Euro 15 Cent",
                Ukrainian = "Це коштує 14 євро 15 центів",
                ImageName = "316.jpg"
            });


        }

        
        private void DisplayCard(int index)
        {
            if (cards.Count == 0) return;

            var card = cards[index];
            GermanText.Text = card.German;
            UkrainianText.Text = card.Ukrainian;

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", card.ImageName);

            // ДІАГНОСТИКА: Якщо файлу немає, програма покаже вікно з точним шляхом
            if (!File.Exists(imagePath))
            {
                MessageBox.Show($"Файл не знайдено!\nПрограма шукає його тут:\n\n{imagePath}");
                CardImage.Source = null;
                return;
            }

            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                CardImage.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження картинки: {ex.Message}");
                CardImage.Source = null;
            }
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (cards.Count == 0) return;

            string germanPhrase = cards[currentIndex].German;
            string ukrainianPhrase = cards[currentIndex].Ukrainian;

            Task.Run(() =>
            {
                try
                {
                    // 1. Озвучуємо німецьку (повільно)
                    using (SpeechSynthesizer synthDe = new SpeechSynthesizer())
                    {
                        synthDe.Rate = -3;
                        try
                        {
                            // ЗАМІНИЛИ НА VoiceAge.Adult — це прибере червоні помилки
                            synthDe.SelectVoiceByHints(VoiceGender.Neutral, VoiceAge.Adult, 0, new System.Globalization.CultureInfo("de-DE"));
                        }
                        catch { }
                        synthDe.Speak(germanPhrase);
                    }

                    //System.Threading.Thread.Sleep(600);

                    //// 2. Озвучуємо український переклад
                    //using (SpeechSynthesizer synthUk = new SpeechSynthesizer())
                    //{
                    //    synthUk.Rate = -1;
                    //    try
                    //    {
                    //        // ЗАМІНИЛИ НА VoiceAge.Adult — це прибере червоні помилки
                    //        synthUk.SelectVoiceByHints(VoiceGender.Neutral, VoiceAge.Adult, 0, new System.Globalization.CultureInfo("uk-UA"));
                    //    }
                    //    catch { }
                    //    synthUk.Speak(ukrainianPhrase);
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка відтворення голосу: " + ex.Message);
                }
            });
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (cards.Count == 0) return;
            currentIndex = (currentIndex + 1) % cards.Count;
            DisplayCard(currentIndex);
        }

        private void BtnRandom_Click(object sender, RoutedEventArgs e)
        {
            if (cards.Count <= 1) return;
            int newIndex;
            do
            {
                newIndex = random.Next(cards.Count);
            } while (newIndex == currentIndex);

            currentIndex = newIndex;
            DisplayCard(currentIndex);
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (cards.Count == 0) return;

            currentIndex--;

            // Якщо зайшли за ліву межу (менше нуля), перестрибуємо на кінець списку
            if (currentIndex < 0)
            {
                currentIndex = cards.Count - 1;
            }

            DisplayCard(currentIndex);
        }
    }
}