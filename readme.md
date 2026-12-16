
    Vad var den viktigaste feedbacken du fick?

    - Jag nämnde till Jesper, som jag också fick som feedback sedan, att hans och min AuthService inte helt följer single responsibility. Vi både hashar lösenord för storage och autensierar inlogg med lösen. 
    
    Och tanken var att min AuthService skulle ligga i Infrastructure så som det ser ut I Jespers kod, men jag själv fick circular dependency error som jag bara kunde lösa genom att ha det i Core. Det bör ligga i Infrastructure om man vill 
    enklare kunna byta ut t.ex. Bcrypt till annan typ av hasning/tredje parts bibliotek etc.
    
    --------------------------------------------------------------------------
    Vad såg du i den andras kod som du vill ta med dig?

    - Jag har brutit ner mina olika filer i mappar, men Jesper hade brutit ner det ännu mer. Jag gillar struktur och 
    "proper" klassificering, så kommer ta med mig den mer utförliga strukturen. 

    Jag såg också efter Jesper nämnt detta, att han har en privat tom konstruktor som Dapper använder för sina Entities, 
    och en public konstruktor för resten. Om jag hinner till punkten där jag vill förbättra säkerheten i min kod(så som 
    private set t.ex.) så vill jag ta med mig detta. 
    
    Men för lite kontext så har gag och Jesper har redan jobbat ihop på flertalet övningar, så vi plockar av 
    varandra hela tiden och blir därför svårt att pinpointa något mer specifikt från just denna uppgiften. 

    --------------------------------------------------------------------------
    Vad var svårt med att granska någon annans kod?

    - Det var egentligen inte svårt att granska koden i sig då jag gjort det i arbetslivet redan, men den det var lite 
    jobbigare att koppla bort den erfarenheten och köra code review på det vis som bads om i uppgiften. Då det var 
    utförligt och detaljerat om hur vi skulle köra code review, så var det också svårt att inte se det som att det handlade 
    om att bocka av delar i uppgiften kontra faktiskt code review. 

    Sen är det ju så att man lätt ser det man själv gjort som "kärt barn"(gäller både mig och Jesper). Och sedan behöver man tänka på vart gränsen går för att ge feedback, och när man har börjat "hacka" på koden vilket kan vara svårt.

    Och avslutningvis och svårast så som jag nämnt i tidigare frågor, så har jag och Jesper jobbat på många uppgifter ihop, reviewat kod tillsammans och plockat från varandra. Så det var riktigt svårt att utföra review på det viset som stod 
    i uppgiften då vi redan har haft en slags continuous code review under nästan hela kursen. Jag är också orolig att just pga detta så kommer det vara svårt för er lärare att se om vi, och vad vi faktiskt lärt oss av uppgiften. Jag hoppas att man kan ha våran situation i åtanke när man bedömmer oss enskilt.

    --------------------------------------------------------------------------
    Vad skulle du ändra först i ditt eget projekt, och varför?

    - Först och främst dela upp saker i mer mappar för bättre och klarare struktur så som jag nämner i fråga två. 
    
    Sedan lite extra baserat feedback som jag inte fick av Jesper utan av Krister, så funderar jag på att byta ut mycket av hanteringen av returdata från databasen från koden somden är nu och Dapper, till mer användning av Records.

    --------------------------------------------------------------------------
    Vad har varit svårast med projektet och vad har du lärt dig?

    -Att gå vidare när man snöat in sig, eller den så kallade klassikern: Släpp taget om perfektionisten!

    Jag hoppas kunna visa på att jag lärt mig mycket, men en kortare lista som inte täcker allt: 
    Interfaces, hur man delar upp och strukturerar projekt, hur man kan koda hashning/encrypt/decrypt av lösenord, hur man 
    gör stabila databasdiagram/hur man designar stabila databaser, mer kring Dapper, solution filer, mer om git(oh my god vad 
    man lär sig mycket om git när något går fel i ens repo xD), 

    --------------------------------------------------------------------------

Avsluta med att skriva ner en eller två saker du kommer ändra i ditt projekt.

1. Jag kommer att lyfta ur min hashning till en egen klass. 
2. Jag kommer att implementera mer användning av Records i Infrastructure för hantering av databas returdata istället för med 
    Dapper.