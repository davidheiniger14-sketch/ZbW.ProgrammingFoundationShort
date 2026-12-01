namespace ZbW.ProgrammingFoundationShort.Lessons.Module05.Auftrag2_WoerterbuchApp;

// ============================================================
// AUFTRAG 2 – WoerterbuchApp (⭐⭐ Mittel | ~30 Min.)
//
// Übersetzungs-App mit Dictionary<string,string>.
//
// Anforderungen:
//   - 5 Wörter vorausfüllen (Deutsch → Englisch)
//   - TxtSuche + CmdNachschlagen: TryGetValue für Übersetzung
//   - TxtKeyNeu + TxtValueNeu + CmdHinzufuegen: ContainsKey-Prüfung
//   - LstEintraege: alle Einträge anzeigen
// ============================================================

public partial class WoerterbuchAppForm : Form
{
  // TODO 1: private Dictionary<string, string> _woerterbuch = new();
  private Dictionary<string, string> _woerterbuch = new();

  public WoerterbuchAppForm()
  {
    InitializeComponent();
    // TODO 2: 5 Wörter vorab einfügen (z.B. Hund → Dog, Katze → Cat...)
    // TODO 3: AktualisiereListBox() aufrufen
    _woerterbuch.Add("Hund", "Dog");
    _woerterbuch.Add("Katze", "Cat");
    _woerterbuch.Add("Vogel", "Bird");
    _woerterbuch.Add("Fisch", "Fish");
    _woerterbuch.Add("Pferd", "Horse");
    AktualisiereListBox();
  }

  private void CmdNachschlagen_Click(object sender, EventArgs e)
  {
    // TODO 4: TryGetValue für TxtSuche.Text
    //         Gefunden: LblErgebnis anzeigen
    //         Nicht gefunden: "Kein Eintrag für..."
    if (_woerterbuch.TryGetValue(TxtSuche.Text, out string value))
    {
      LblErgebnis.Text = value;
    }
    else
    {
      LblErgebnis.Text = $"Kein Eintrag für '{TxtSuche.Text}'";
    }
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    // TODO 5: Leere Felder prüfen
    // TODO 6: ContainsKey-Prüfung → Überschreiben bestätigen
    // TODO 7: _woerterbuch[key] = value;
    // TODO 8: AktualisiereListBox()
    if (string.IsNullOrWhiteSpace(TxtKeyNeu.Text) || string.IsNullOrWhiteSpace(TxtValueNeu.Text))
    {
      MessageBox.Show("Bitte geben Sie sowohl einen Schlüssel als auch einen Wert ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }

    if (_woerterbuch.ContainsKey(TxtKeyNeu.Text))
    {
      var result = MessageBox.Show($"Der Schlüssel '{TxtKeyNeu.Text}' existiert bereits. Möchten Sie ihn überschreiben?", "Bestätigung", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
      if (result == DialogResult.No)
      {
        return;
      }
    }

    _woerterbuch[TxtKeyNeu.Text] = TxtValueNeu.Text;
    AktualisiereListBox();
  }

  private void AktualisiereListBox()
  {
    // TODO 9: LstEintraege befüllen aus _woerterbuch
    LstEintraege.Items.Clear();
    foreach (var kvp in _woerterbuch)
    {
      LstEintraege.Items.Add($"{kvp.Key} → {kvp.Value}");
    }
  }
}
