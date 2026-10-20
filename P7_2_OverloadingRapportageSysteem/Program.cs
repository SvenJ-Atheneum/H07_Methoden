// P7.2 - Overloading - rapportage-systeem  [PRO]
//
// Bouw een rapportage-systeem met overloaded methoden en demonstreer de betterness rule.
// Vereisten:
//   - Voorzie een ToonRapport(string naam): de basisversie, die enkel de naam toont.
//   - Voorzie een ToonRapport(string naam, int score): toont de naam samen met de score.
//   - Voorzie een ToonRapport(string naam, int score, string opmerking): toont naam, score en een
//     bijkomende opmerking.
//   - Voorzie een ToonRapport(string naam, int score, string opmerking, ConsoleColor kleur): toont
//     naam, score en opmerking in de opgegeven console-kleur.
//   - Voeg een methode BerekenCijfer(int punten, int max) toe die een double teruggeeft met het
//     percentage.
//   - Voeg een methode GeefLetterCijfer(double pct) toe die een string teruggeeft met de letterscore
//     (A/B/C/D/F).
//   - Demonstreer de “betterness rule”: roep de methoden aan met double-waarden als argument terwijl
//     er ook een int-overload bestaat, en toon zo welke overload C# effectief kiest.

namespace P7_2_OverloadingRapportageSysteem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: schrijf hier je code
        }
    }
}
