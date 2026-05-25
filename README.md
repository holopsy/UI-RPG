UI RPG OOP Homework



Šis projekts ir vienkārša RPG spēle, kas darbojas caur UI. Spēlētājs var uzbrukt pretiniekam, dziedēt sevi un izvēlēties starp dažādiem ieročiem. Pēc spēlētāja gājiena pretinieks automātiski uzbrūk atpakaļ. Ja pretinieks nomirst, tiek parādīts jauns pretinieks. Ja spēlētājs nomirst, spēle beidzas un parādās restart poga.



Spēles gaita



Spēlētājam ir HP, izvēlētais ierocis un darbības pogas. Pretiniekam ir nosaukums, tips un HP. Spēlētājs var izvēlēties vienu no trim ieročiem un pēc tam uzbrukt. Pēc uzbrukuma pretinieks veic savu uzbrukumu. Cīņa turpinās, līdz spēlētājs nomirst.



OOP principu pielietojums



Mantošana



Projektā tiek izmantota bāzes klase `Character`. No šīs klases manto `Player` un `Enemy` klases. Tas ļauj abiem tēliem izmantot kopīgas īpašības, piemēram, vārdu, maksimālo dzīvību skaitu, pašreizējo dzīvību skaitu, uzbrukumu, dziedēšanu un pārbaudi, vai tēls ir miris.



Piemērs:

\- `Player : Character`

\- `Enemy : Character`

\- `Goblin : Enemy`



Enkapsulācija



Mainīgie, piemēram, `characterName`, `maxHealth` un `currentHealth`, ir paslēpti kā `private`. Lai piekļūtu šiem datiem, tiek izmantoti getter un setter.



Piemēram, `CurrentHealth` izmanto setter, lai neļautu dzīvībām nokrist zem 0 vai pārsniegt maksimālo vērtību.



\### Polimorfisms



Projektā tiek izmantots gan `override`, gan `overload`.



`override` tiek izmantots `Attack()` metodē. `Player`, `Enemy` un `Goblin` var izmantot savu uzbrukuma versiju. Piemēram, `Goblin` pārraksta uzbrukumu un pievieno papildus bojājumu.



`overload` tiek izmantots `GetHit()` metodē. Viena versija pieņem parastu damage skaitli, bet otra versija pieņem ieroci.



Piemērs:

\- `GetHit(int damage)`

\- `GetHit(Weapon weapon)`



Abstrakcija



Projektā ir abstrakta klase `Weapon`. Šai klasei ir parasta metode `Attack()` un abstrakta metode `ApplyEffect()`.



No `Weapon` klases manto:

\- `Sword`

\- `Bow`

\- `FireStaff`



Katrs ierocis savā veidā realizē `ApplyEffect()` metodi.



Papildus uzdevumi



Projektā tika realizēti vairāki papildus uzdevumi:



1\. Divi dažādi pretinieki:

&#x20;  - Slime

&#x20;  - Goblin



2\. Trīs ieroču tipi:

&#x20;  - Sword

&#x20;  - Bow

&#x20;  - Fire Staff



Goblin pretiniekam ir atšķirīgs uzbrukums, jo tas izmanto savu `Attack()` metodes versiju.



Vadība



\- Attack — uzbrūk pretiniekam

\- Heal — atjauno spēlētāja dzīvības

\- Sword / Bow / Fire Staff — izvēlas ieroci

\- Restart — restartē spēli pēc zaudējuma

