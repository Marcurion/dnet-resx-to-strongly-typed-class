#!/usr/bin/env python3
import random
import os

base_names = ["Performance1", "Performance2", "Performance3"]
cultures = ["en", "de", "fr", "es", "it"]  
entries_per_file = 1000

words = {
    "en": ["hello", "world", "user", "welcome", "message", "application", "system", "data", "process", "interface", "button", "window", "dialog", "menu", "toolbar", "status", "error", "warning", "information", "success"],
    "de": ["hallo", "welt", "benutzer", "willkommen", "nachricht", "anwendung", "system", "daten", "prozess", "schnittstelle", "schaltfläche", "fenster", "dialog", "menü", "symbolleiste", "status", "fehler", "warnung", "information", "erfolg"],
    "fr": ["bonjour", "monde", "utilisateur", "bienvenue", "message", "application", "système", "données", "processus", "interface", "bouton", "fenêtre", "dialogue", "menu", "barre", "statut", "erreur", "avertissement", "information", "succès"],
    "es": ["hola", "mundo", "usuario", "bienvenido", "mensaje", "aplicación", "sistema", "datos", "proceso", "interfaz", "botón", "ventana", "diálogo", "menú", "barra", "estado", "error", "advertencia", "información", "éxito"],
    "it": ["ciao", "mondo", "utente", "benvenuto", "messaggio", "applicazione", "sistema", "dati", "processo", "interfaccia", "pulsante", "finestra", "dialogo", "menu", "barra", "stato", "errore", "avviso", "informazione", "successo"]
}

def generate_text(culture, param_count=0):
    """Generate sample text for a given culture with optional parameters."""
    lang_words = words.get(culture, words["en"])
    text_parts = random.sample(lang_words, min(random.randint(2, 6), len(lang_words)))
    text = " ".join(text_parts).capitalize()
    
    # Add parameters if requested
    if param_count > 0:
        for i in range(param_count):
            # Insert parameters at random positions
            if random.random() > 0.5:
                text += f" {{{i}}}"
            else:
                text = f"{{{i}}} " + text
    
    return text

def generate_resx_header():
    return '''<?xml version="1.0" encoding="utf-8"?>

<root>
    <xsd:schema id="root" xmlns="" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:msdata="urn:schemas-microsoft-com:xml-msdata">
        <xsd:element name="root" msdata:IsDataSet="true">
            
        </xsd:element>
    </xsd:schema>
    <resheader name="resmimetype">
        <value>text/microsoft-resx</value>
    </resheader>
    <resheader name="version">
        <value>1.3</value>
    </resheader>
    <resheader name="reader">
        <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
    </resheader>
    <resheader name="writer">
        <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
    </resheader>
'''

def generate_param_names(param_count):
    param_names = ["value", "name", "id", "count", "index", "text", "data", "item", "user", "message"]
    return ", ".join(param_names[:param_count])

def generate_resx_file(base_name, culture, is_neutral=False):
    filename = f"{base_name}.resx" if is_neutral else f"{base_name}.{culture}.resx"
    filepath = os.path.join("Demo.Domain", filename)
    
    print(f"Generating {filepath}...")
    
    with open(filepath, 'w', encoding='utf-8') as f:
        f.write(generate_resx_header())
        
        # Generate entries
        for i in range(1, entries_per_file + 1):
            entry_name = f"Entry{i:04d}"
            
            # Randomly decide if this entry should have parameters (20% chance)
            param_count = 0
            params_attr = ""
            if random.random() < 0.2:  # 20% of entries have parameters
                param_count = random.randint(1, 4)  # 1-4 parameters
                if is_neutral:  # Only add params attribute to neutral culture
                    param_names = generate_param_names(param_count)
                    params_attr = f' params="{param_names}"'
            
            # Generate text for this culture
            text = generate_text(culture, param_count)
            
            # Write the data entry
            f.write(f'    <data name="{entry_name}" xml:space="preserve"{params_attr}>\n')
            f.write(f'        <value>{text}</value>\n')
            f.write(f'    </data>\n')
        
        f.write('</root>\n')

def main():
    """Generate all test resource files."""
    print("Generating test resource files for performance testing...")
    
    os.makedirs("Demo.Domain", exist_ok=True)
    
    for base_name in base_names:
        print(f"\nGenerating {base_name} resource files:")
        
        # Generate neutral culture file (base)
        generate_resx_file(base_name, "en", is_neutral=True)
        
        # Generate culture-specific files
        for culture in cultures[1:]:  # Skip 'en' as it's the neutral one
            generate_resx_file(base_name, culture, is_neutral=False)
    
    print(f"\nGenerated {len(base_names)} base files with {len(cultures)} cultures each.")
    print(f"Total files: {len(base_names) * len(cultures)}")
    print(f"Total entries per file: {entries_per_file}")
    print(f"Total entries across all files: {len(base_names) * len(cultures) * entries_per_file}")

if __name__ == "__main__":
    main()