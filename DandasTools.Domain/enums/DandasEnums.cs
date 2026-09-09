using System;
using System.Collections.Generic;
using System.Text;

namespace DandasTools.Core.enums
{
    public enum KategoriAfloeb
    {
        Uoplyst = 0,
        Hovedledning = 1,
        AfskarendeLedning = 2,
        Detailledning = 3,
        Stikledning = 4,
        InterntLedningssystem = 6,
        VandlobKanal = 8,
        Andet = 50
    }

    public enum TypeAfloebKode
    {
        Ukendt = 0,
        Spildevand = 1,
        Regnvand = 2,
        Faelles = 3,
        Draen = 4,
        Perkolat = 5,
        Procesvand = 6,
        VandUdenRensekrav = 7,
        Andet = 50
    }

    public enum KnudeKode
    {
        Broend = 1,
        Bassin = 3,
        Pumpestation = 4,
        Renseanlaeg = 5,
        Udskiller = 6,
        Sandfang = 7,
        Overloeb = 8,
        Udloeb = 9,
        Reguleringsbygvaerk = 10,
        Maalerbygvaerk = 11,
        Fordelerbygvaerk = 12,
        Tryktaarn = 13,
        TilslutningAfStik = 15,
        FiktivKnude = 16,
        Nedsivningsanlaeg = 18,
        Tank = 19,
        Punkt = 20,
        Delledningsknude = 45,
        Andet = 50
    }

    public enum K_BR_Inspmetode
    {
        FraTerraen = 1,
        Nedstigning = 2,
        MedKamera = 3,
        Andet = 50
    }

    public enum K_BR_Broendmat
    {
        Uoplyst = 0,
        Beton = 1,
        Plast = 2,
        Murvaerk = 4,
        PVC = 8,
        Glassfiber = 10,
        Bloksten = 16,
        PP = 17,
        PE = 18,
        Andet = 50
    }

    public enum K_TVMaterialeType
    {
        Uoplyst = 0,
        Beton = 1,
        Plast = 2,
        Foring = 3,
        GlaseretLer = 4,
        Jern = 5,
        Mursten = 6,
        Andet = 50
    }

    public enum K_LedningMateriale
    {
        Uoplyst = 0,
        Beton = 1,
        Plast = 4,
        PVC = 5,
        Glasfiber = 8,
        Epoxy = 9,
        Polyester = 10,
        Jern = 12,
        Stoebejern = 13,
        Eternit = 14,
        Ler = 15,
        GlaseretLer = 16,
        Mursten = 17,
        PE80 = 18,
        PE100 = 19,
        PP = 20,
        PE63 = 21,
        PE = 24,
        Trae = 25,
        Monier = 26,
        Bona = 27,
        Andet = 50
    }
}
