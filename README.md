-Szükséges egy WPF/MAUI kliens
-Ebben tallózunk egy képet -> helyben a kliensben megjelenik
-A kliensben van egy gomb, hogy "szürkeárnyalatosítás"
-Ha ezt megnyomjuk, akkor a kép elmegy a szerverre, ott egy aszinkron jobban megtörténik a képfeldolgozás (library v. chatgpt könnyen ad erre egy algoritmust)
-Hogyha a szerver elkészült, akkor visszaküldi SignalR-el a képet, ami a kliensen újrarajzolódik
+ a képfeldolgozás előrehaladásának %-os mértékét a SignalR küldje le a kliensnek, ami egy progressbaron jelenítse meg
