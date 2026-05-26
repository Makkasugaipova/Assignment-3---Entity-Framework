//først deklarerer man delegaten
public delegate int NumHandler(int a, int b);

//Så lager man en variabel av delegaten:
public NumHandler calculator;

//kode metoder til delegaten;
calculator += sum;

//kjør delegaten:
calculator(5,7);
//bare metoder med samme signatur kan kobles til delegaten

//EVENT

/*et event er vanligvis basert på en delegate.
forskjellen: 
- delegate kan brukes direkte
- event beskytter funksjonalitet slik at bare eierklassen kan utløse eventet
altså:
- andre klasser kan abonnere
- men ikke fyre eventet

//OPPRETTE ET EVENT
lag delegate
*/
public delegate void del(object o, EventArgs e);

//lag event
public event del SomethingChanged;

//fyr eventet
SomethingChanged(this, e);


//3) SYSTEM EVENTS
/*i praksis bruker man ofte system events
eks: mouse events, keyboard events, button click
disse blir sendt til programmet når noe skjer i vinduet
når musen beveger seg over knappen - metoden kjøres.
*/

//4) FLERE METODER KAN HÅNDTERE SAMME EVENT
//et event kan ha flere subscribers (metoder)

b.mouseMove += method1;
b.mouseMove += method2;
//når event skjer -> begge metodene blir kjørt

//EN METODE KAN HÅNDTERE FLERE EVENTS
//en metode kan også brukes av flere objekter

void b_MouseMove(object sender, MouseEventArgs e)
//sender forteller hvilket objekt som startet eventet


