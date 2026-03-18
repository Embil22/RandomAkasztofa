using System;
using System.Collections.Generic;
using System.Linq;
// Véletlen szó generátor osztálya
public class RandomWordGenerator
{
    private static readonly Random random = new Random();
    private static readonly string[] wordList = new string[]
    {
        // A magyar szavak listája, manuálisan bővíthető
        "ablak","ágy","ajtó","alma","asztal","autó","baba","banán","bárány","busz","cica","cukor","csésze","csirke","dal","december","dió","ebéd","ég","éjszaka","ék","él","élet","én","erdő","eső","étel","év","fa","falu","fecske","fej","fény","fiú","fog","föld","gép","gomb","gombóc","gyerek","gyors","haj","hajó","hal","ház","héj","hét","hid","hold","hó","hús","igen","íj","ike","iskola","íz","izzó","január","jég","jó","kacsa","kád","kályha","kár","kék","kép","kert","kés","kő","kutya","láb","lámpa","lé","leves","ló","lány","macska","madár","mag","május","méz","méz","nap","nyár","nyél","nyúl","óra","ősz","pad","papír","pénz","piros","pont","rák","repülő","róka","rózsa","sál","sárga","sín","só","süt","száj","szék","szél","szép","sziget","szív","tál","tánc","tél","tér","toll","tó","tűz","úr","új","utca","üdítő","űr","vaj","vár","vas","váz","vége","víz","zöld","zsír","zsák","almafa","árok","béka","búza","cékla","cseresznye","csiga","csont","daru","dél","ebédlő","édes","égbolt","éhes","elő","első","épít","ér","érik","észak","fal","fecske","fedél","fénykép","festék","fiatal","folyó","fürdő","gyomor","gyöngy","hajnal","halacska","harang","hegy","hideg","hinta","holló","homok","horgász","hűtő","igaz","ikebana","indul","ipart","izzad","játszik","jégcsap","jóga","kacag","kaland","kályha","kapa","kar","karácsony","kártya","kása","kávé","kecske","kékfestő","kémény","kendő","kenyér","képkeret","késő","kesztyű","ketrec","kifli","kincs","kinyit","kis","kocsi","körte","körút","kötél","könyv","köz","kréta","kukorica","kutacska","láda","lágy","lakás","lecke","legény","leveseskanál","liba","lift","lila","liliom","lovag","lufi","macih","magas","makk","mályva","másik","medve","meggy","méh","mély","menny","mérleg","mézes","mosdó","mozdony","múzeum","nád","nagy","nappali","narancs","nedves","négy","néni","nyak","nyárfa","nyereg","nyit","nyolc","nyom","nyuszi","ócska","óraüveg","ördög","őszibarack","őz","padlás","pajta","pala","palacsinta","pálma","pálya","papucs","párna","pék","pénztárca","péntek","perec","pete","petrezselyem","pékáru","picsa","pille","pince","pipa","pirospaprika","piszok","pohár","pók","póni","posta","pötty","puli","pulcs","puna","púp","rádió","rákfélék","reggel","retek","rigó","rohan","róka","rózsa","ruha","sajt","sál","sál","sampon","sár","sárkány","sátor","seb","seprű","séta","sín","síp","só","sólyom","sör","sörény","sütemény","szabad","szalámi","szalma","szamár","szán","szappan","szárny","szatyor","száz","szeder","szeg","szék","szekrény","szél","szem","széna","szent","szer","szesz","szigony","szilva","szín","színes","szív","szó","szódás","szoknya","szőlő","szőnyeg","szúnyog","szürke","tág","táj","talál","tálal","tálca","tánc","tányér","táska","táska","tavasz","tégla","téglalap","tehén","tekercs","tél","téli","tenger","tény","tép","tér","terem","terv","tészta","tető","tiszta","tó","tojás","toll","tolvaj","tompa","tónus","torony","tót","tök","tölt","tömeg","törpe","török","tört","törzs","túró","tű","tüdő","tükör","tűz","tűzhely","udvar","új","újság","úr","után","utca","üdítő","ügy","ügyes","ügyvéd","ügyelet","üreg","ürge","ürü","üst","üveg","vacsora","vad","vadász","vaj","vajúdik","vak","vakablak","vakarcs","vakolat","válasz","válik","változik","vályú","vám","vámos","vampír","van","vár","varázs","varázslat","varázsol","város","varr","vas","vasal","vasárnap","vásár","vászon","vécé","véd","vég","vége","véget","vékony","vén","vér","ver","veranda","veréb","verekedik","verem","veres","veri","veríték","verni","verő","vers","verseny","vérzik","vese","vesz","veszély","veszélyes","veszít","veszt","vet","vetél","vetélkedik","vetemény","vetés","vétkezik","vétkes","vétó","vibrál","vicc","vicces","vidám","vidék","vidd","vihog","vihar","viharban","viharlámpa","vihogás","vihogó","vijjog","vijjogás","viktória","villa","villám","villamos","villany","villi","vin","vinnyog","viola","virág","virágágyás","virágcserép","virágos","virrad","virradat","virtuális","virul","virulens","vírus","visít","visítás","visító","vissza","visszahív","visszajön","visszamegy","visszanéz","visszaszól","visszatér","visz","viszket","viszkóz","vita","vitamin","vitatkozik","vitorla","vitorlás","víz","vízben","vízcsap","vízelvezető","vízforraló","vízhatlan","víziló","vízimalom","víziszony","vízkő","vízköpő","vízmelegítő","vízóra","vízpart","vízpermet","vízszintes","víztiszta","víztorony","víztükör","vízvezeték","vízvezeték-szerelő","vízvezetékcső","vízzáró","vízzel","vízzel teli","vízzel tölt","vízzel töltekezik","vízzel való","vízzel való ellátás","vízzel való feltöltés","vízzel való locsolás","vízzel való öntözés","vízzel való töltés","vízzel való visszatöltés","vízzel való visszatöltődés","vízzel való visszatöltődés","vízzel való visszatöltődés","vízzel való visszatöltődés","vízzel való visszatöltődés","vízzel való visszatöltődés"
    };

    public static string GenerateRandomWord()
    {
        int index = random.Next(wordList.Length);
        return wordList[index];
    }

    public static string[] GenerateMultipleWords(int count)
    {
        return Enumerable.Range(0, count)
                        .Select(_ => GenerateRandomWord())
                        .ToArray();
    }
}

// A fő program, amely a játékot futtatja
class Program
{
    static void Main()
    {
        string word = RandomWordGenerator.GenerateRandomWord();
        List<char> guessedletters = new List<char>();
        int hp = 10;
        bool win = false;
        while (hp > 0)
        {
            Console.WriteLine($"Szó:: {string.Join(" ", word.Select(c => guessedletters.Contains(c) ? c : '_'))}");
            Console.WriteLine($"HP: {hp}");
            Console.Write("Gondolj egy betűre: ");
            char guess = Console.ReadLine()[0];

            if (guessedletters.Contains(guess))
            {
                Console.WriteLine("Már kitaláltad ezt a betűt!");
                continue;
            }

            guessedletters.Add(guess);

            if (word.Contains(guess))
            {
                Console.WriteLine("Helyes!");
                if (word.All(c => guessedletters.Contains(c)))
                {
                    Console.WriteLine(word);
                    win = true;
                    break;
                }
            }
            else
            {
                Console.WriteLine("Hibás betű!");
                hp--;
            }
        }
        if (win)
        {
            Console.WriteLine("Gratulálok, nyertél!");
        }
        else
        {
            Console.WriteLine($"Sajnos vesztettél! A szó: {word}");
        }
    }
}