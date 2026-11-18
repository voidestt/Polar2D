using UnityEngine;
using UnityEngine.UI;

public class ButtonClickManager : MonoBehaviour
{
    private const float VISIBLE_ALPHA = 0.45f; 

    private Image buttonImage;
    private Color invisibleColor;
    private Color visibleColor;

    private bool  ButAAonClick = false;
    private bool  ButABonClick = false;
    private bool  ButAConClick = false;
    private bool  ButADonClick = false;
    private bool  ButAEonClick = false;
    private bool  ButAFonClick = false;
    private bool  ButAGonClick = false;
    private bool  ButAHonClick = false;

    private bool  ButBAonClick = false;
    private bool  ButBBonClick = false;
    private bool  ButBConClick = false;
    private bool  ButBDonClick = false;
    private bool  ButBEonClick = false;
    private bool  ButBFonClick = false;
    private bool  ButBGonClick = false;
    private bool  ButBHonClick = false;

    private bool  ButCAonClick = false;
    private bool  ButCBonClick = false;
    private bool  ButCConClick = false;
    private bool  ButCDonClick = false;
    private bool  ButCEonClick = false;
    private bool  ButCFonClick = false;
    private bool  ButCGonClick = false;
    private bool  ButCHonClick = false;

    private bool  ButDAonClick = false;
    private bool  ButDBonClick = false;
    private bool  ButDConClick = false;
    private bool  ButDDonClick = false;
    private bool  ButDEonClick = false;
    private bool  ButDFonClick = false;
    private bool  ButDGonClick = false;
    private bool  ButDHonClick = false;

    private bool  ButEAonClick = false;
    private bool  ButEBonClick = false;
    private bool  ButEConClick = false;
    private bool  ButEDonClick = false;
    private bool  ButEEonClick = false;
    private bool  ButEFonClick = false;
    private bool  ButEGonClick = false;
    private bool  ButEHonClick = false;

    private bool  ButFAonClick = false;
    private bool  ButFBonClick = false;
    private bool  ButFConClick = false;
    private bool  ButFDonClick = false;
    private bool  ButFEonClick = false;
    private bool  ButFFonClick = false;
    private bool  ButFGonClick = false;
    private bool  ButFHonClick = false;

    private bool  ButGAonClick = false;
    private bool  ButGBonClick = false;
    private bool  ButGConClick = false;
    private bool  ButGDonClick = false;
    private bool  ButGEonClick = false;
    private bool  ButGFonClick = false;
    private bool  ButGGonClick = false;
    private bool  ButGHonClick = false;

    private bool  ButHAonClick = false;
    private bool  ButHBonClick = false;
    private bool  ButHConClick = false;
    private bool  ButHDonClick = false;
    private bool  ButHEonClick = false;
    private bool  ButHFonClick = false;
    private bool  ButHGonClick = false;
    private bool  ButHHonClick = false;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
        Color c = buttonImage.color;
        invisibleColor = new Color(c.r, c.g, c.b, 0f);
        visibleColor   = new Color(c.r, c.g, c.b, VISIBLE_ALPHA);
    }

    public void ClickOnAA()
    {
        Debug.Log("нажал на AA");
        if(ButAAonClick)
        {
            ButAAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAB()
    {
        Debug.Log("нажал на AB");
        if(ButABonClick)
        {
            ButABonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButABonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAC()
    {
        Debug.Log("нажал на AC");
        if(ButAConClick)
        {
            ButAConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAD()
    {
        Debug.Log("нажал на AD");
        if(ButADonClick)
        {
            ButADonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButADonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAE()
    {
        Debug.Log("нажал на AE");
        if(ButAEonClick)
        {
            ButAEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAF()
    {
        Debug.Log("нажал на AF");
        if(ButAFonClick)
        {
            ButAFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAG()
    {
        Debug.Log("нажал на AG");
        if(ButAGonClick)
        {
            ButAGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnAH()
    {
        Debug.Log("нажал на AH");
        if(ButAHonClick)
        {
            ButAHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButAHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnBA()
    {
        Debug.Log("нажал на BA");
        if(ButBAonClick)
        {
            ButBAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBB()
    {
        Debug.Log("нажал на BB");
        if(ButBBonClick)
        {
            ButBBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBC()
    {
        Debug.Log("нажал на BC");
        if(ButBConClick)
        {
            ButBConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBD()
    {
        Debug.Log("нажал на BD");
        if(ButBDonClick)
        {
            ButBDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBE()
    {
        Debug.Log("нажал на BE");
        if(ButBEonClick)
        {
            ButBEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBF()
    {
        Debug.Log("нажал на BF");
        if(ButBFonClick)
        {
            ButBFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBG()
    {
        Debug.Log("нажал на BG");
        if(ButBGonClick)
        {
            ButBGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnBH()
    {
        Debug.Log("нажал на BH");
        if(ButBHonClick)
        {
            ButBHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButBHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnCA()
    {
        Debug.Log("нажал на CA");
        if(ButCAonClick)
        {
            ButCAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCB()
    {
        Debug.Log("нажал на CB");
        if(ButCBonClick)
        {
            ButCBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCC()
    {
        Debug.Log("нажал на CC");
        if(ButCConClick)
        {
            ButCConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCD()
    {
        Debug.Log("нажал на CD");
        if(ButCDonClick)
        {
            ButCDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCE()
    {
        Debug.Log("нажал на CE");
        if(ButCEonClick)
        {
            ButCEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCF()
    {
        Debug.Log("нажал на CF");
        if(ButCFonClick)
        {
            ButCFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCG()
    {
        Debug.Log("нажал на CG");
        if(ButCGonClick)
        {
            ButCGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnCH()
    {
        Debug.Log("нажал на CH");
        if(ButCHonClick)
        {
            ButCHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButCHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnDA()
    {
        Debug.Log("нажал на DA");
        if(ButDAonClick)
        {
            ButDAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDB()
    {
        Debug.Log("нажал на DB");
        if(ButDBonClick)
        {
            ButDBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDC()
    {
        Debug.Log("нажал на DC");
        if(ButDConClick)
        {
            ButDConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDD()
    {
        Debug.Log("нажал на DD");
        if(ButDDonClick)
        {
            ButDDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDE()
    {
        Debug.Log("нажал на DE");
        if(ButDEonClick)
        {
            ButDEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDF()
    {
        Debug.Log("нажал на DF");
        if(ButDFonClick)
        {
            ButDFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDG()
    {
        Debug.Log("нажал на DG");
        if(ButDGonClick)
        {
            ButDGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnDH()
    {
        Debug.Log("нажал на DH");
        if(ButDHonClick)
        {
            ButDHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButDHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnEA()
    {
        Debug.Log("нажал на EA");
        if(ButEAonClick)
        {
            ButEAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEB()
    {
        Debug.Log("нажал на EB");
        if(ButEBonClick)
        {
            ButEBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEC()
    {
        Debug.Log("нажал на EC");
        if(ButEConClick)
        {
            ButEConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnED()
    {
        Debug.Log("нажал на ED");
        if(ButEDonClick)
        {
            ButEDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEE()
    {
        Debug.Log("нажал на EE");
        if(ButEEonClick)
        {
            ButEEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEF()
    {
        Debug.Log("нажал на EF");
        if(ButEFonClick)
        {
            ButEFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEG()
    {
        Debug.Log("нажал на EG");
        if(ButEGonClick)
        {
            ButEGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnEH()
    {
        Debug.Log("нажал на EH");
        if(ButEHonClick)
        {
            ButEHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButEHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnFA()
    {
        Debug.Log("нажал на FA");
        if(ButFAonClick)
        {
            ButFAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFB()
    {
        Debug.Log("нажал на FB");
        if(ButFBonClick)
        {
            ButFBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFC()
    {
        Debug.Log("нажал на FC");
        if(ButFConClick)
        {
            ButFConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFD()
    {
        Debug.Log("нажал на FD");
        if(ButFDonClick)
        {
            ButFDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFE()
    {
        Debug.Log("нажал на FE");
        if(ButFEonClick)
        {
            ButFEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFF()
    {
        Debug.Log("нажал на FF");
        if(ButFFonClick)
        {
            ButFFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFG()
    {
        Debug.Log("нажал на FG");
        if(ButFGonClick)
        {
            ButFGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnFH()
    {
        Debug.Log("нажал на FH");
        if(ButFHonClick)
        {
            ButFHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButFHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnGA()
    {
        Debug.Log("нажал на GA");
        if(ButGAonClick)
        {
            ButGAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGB()
    {
        Debug.Log("нажал на GB");
        if(ButGBonClick)
        {
            ButGBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGC()
    {
        Debug.Log("нажал на GC");
        if(ButGConClick)
        {
            ButGConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGD()
    {
        Debug.Log("нажал на GD");
        if(ButGDonClick)
        {
            ButGDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGE()
    {
        Debug.Log("нажал на GE");
        if(ButGEonClick)
        {
            ButGEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGF()
    {
        Debug.Log("нажал на GF");
        if(ButGFonClick)
        {
            ButGFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGG()
    {
        Debug.Log("нажал на GG");
        if(ButGGonClick)
        {
            ButGGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnGH()
    {
        Debug.Log("нажал на GH");
        if(ButGHonClick)
        {
            ButGHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButGHonClick = true;
            buttonImage.color = visibleColor;
        }
    }

    public void ClickOnHA()
    {
        Debug.Log("нажал на HA");
        if(ButHAonClick)
        {
            ButHAonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHAonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHB()
    {
        Debug.Log("нажал на HB");
        if(ButHBonClick)
        {
            ButHBonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHBonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHC()
    {
        Debug.Log("нажал на HC");
        if(ButHConClick)
        {
            ButHConClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHConClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHD()
    {
        Debug.Log("нажал на HD");
        if(ButHDonClick)
        {
            ButHDonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHDonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHE()
    {
        Debug.Log("нажал на HE");
        if(ButHEonClick)
        {
            ButHEonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHEonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHF()
    {
        Debug.Log("нажал на HF");
        if(ButHFonClick)
        {
            ButHFonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHFonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHG()
    {
        Debug.Log("нажал на HG");
        if(ButHGonClick)
        {
            ButHGonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHGonClick = true;
            buttonImage.color = visibleColor;
        }
    }
    public void ClickOnHH()
    {
        Debug.Log("нажал на HH");
        if(ButHHonClick)
        {
            ButHHonClick = false;
            buttonImage.color = invisibleColor;
        }
        else
        {
            ButHHonClick = true;
            buttonImage.color = visibleColor;
        }
    }


}