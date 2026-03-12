using TMPro;
using UnityEngine;

public class ClaudioCola : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text txtScore;
    public TMP_Text txtTimerGame;
    public float currentScore;
    public float timerGame;

    [Header("Clicker Settings")]
    public float hitPower;
    public float scoreIncressedPerSecond;
    public float x;

    [Header("Storage Upgrades")]
    public GameObject imgStorageUpgradeBackground;
    public TMP_Text txtStorageCounterUpgrade;
    public int storageCountUpgrade;

    [Header("Tips")]
    public GameObject imgTipsBackground;

    [Header("Storage Itens")]
    public int storageBatata;
    public TMP_Text txtBatataLvl;
    public int storageRepolho;
    public TMP_Text txtRepolhoLvl;
    public int storageTomate;
    public TMP_Text txtTomateLvl;
    public int storageMorango;
    public TMP_Text txtMorangoLvl;
    public int storageCenoura;
    public TMP_Text txtCenouraLvl;
    public int storageCebola;
    public TMP_Text txtCebolaLvl;
    public int storageTrigo;
    public TMP_Text txtTrigoLvl;
    public int storageAlface;
    public TMP_Text txtAlfaceLvl;
    public int storageMilho;
    public TMP_Text txtMilhoLvl;
    public int storageBrocolis;
    public TMP_Text txtBrocolisLvl;
    public int storagePepino;
    public TMP_Text txtPepinoLvl;
    public int storageArroz;
    public TMP_Text txtArrozLvl;

    [Header("Fritas Settings")]
    public GameObject btnFritas;
    public TMP_Text txtFritasShop;
    public TMP_Text txtFritasAmount;
    public float shopFritasPrice;
    public int amountFritas;
    public float amountFritasProfit;

    [Header("Gelato Settings")]
    public GameObject btnGelato;
    public TMP_Text txtGelatoShop;
    public TMP_Text txtGelatoAmount;
    public float shopGelatoPrice;
    public int amountGelato;
    public float amountGelatoProfit;

    [Header("Salada Settings")]
    public GameObject btnSalada;
    public TMP_Text txtSaladaShop;
    public TMP_Text txtSaladaAmount;
    public float shopSaladaPrice;
    public int amountSalada;
    public float amountSaladaProfit;

    [Header("Sopa Settings")]
    public GameObject btnSopa;
    public TMP_Text txtSopaShop;
    public TMP_Text txtSopaAmount;
    public float shopSopaPrice;
    public int amountSopa;
    public float amountSopaProfit;

    [Header("Sanduiche Settings")]
    public GameObject btnSanduiche;
    public TMP_Text txtSanduicheShop;
    public TMP_Text txtSanduicheAmount;
    public float shopSanduichePrice;
    public int amountSanduiche;
    public float amountSanduicheProfit;

    [Header("Pizza Settings")]
    public GameObject btnPizza;
    public TMP_Text txtPizzaShop;
    public TMP_Text txtPizzaAmount;
    public float shopPizzaPrice;
    public int amountPizza;
    public float amountPizzaProfit;

    //------------------------------------------------------------------------------
    //------------------------------------------------------------------------------

    public void Awake()
    {
        Application.targetFrameRate = 30;
    }

    //------------------------------------------------------------------------------

    // Start is called before the first frame update
    public void Start()
    {
        //clicker
        currentScore = 0f;
        hitPower = 1f;
        scoreIncressedPerSecond = 1f;
        x = 0f;

        //Storage
        imgStorageUpgradeBackground.gameObject.SetActive(false);
        storageCountUpgrade = 0;

        storageAlface = 0;
        storageArroz = 0;
        storageBatata = 0;
        storageBrocolis = 0;
        storageCebola = 0;
        storageCenoura = 0;
        storageMilho = 0;
        storageMorango = 0;
        storagePepino = 0;
        storageRepolho = 0;
        storageTomate = 0;
        storageTrigo = 0;

        btnFritas.SetActive(false);
        btnGelato.SetActive(false);
        btnPizza.SetActive(false);
        btnSalada.SetActive(false);
        btnSanduiche.SetActive(false);
        btnSopa.SetActive(false);
    }

    //------------------------------------------------------------------------------

    // Update is called once per frame
    public void Update()
    {
        //timer Game
        txtTimerGame.text = "" + (int)timerGame;
        timerGame += 1 * Time.deltaTime;

        //clicker
        txtScore.text = "" + (int)currentScore;
        scoreIncressedPerSecond = x * Time.deltaTime;
        currentScore = currentScore + scoreIncressedPerSecond;

        //Fritas
        if (storageBatata >= 1)
        {
            btnFritas.SetActive(true);
            txtFritasShop.text = "$" + (int)shopFritasPrice;
            txtFritasAmount.text = amountFritasProfit + "";
            if (amountFritas >= 10)
            {
                txtFritasShop.text = "MAX";
            }
        }

        //Gelato
        if (storageMorango >= 1 && storageTrigo >= 1)
        {
            btnGelato.SetActive(true);
            txtGelatoShop.text = "$" + (int)shopGelatoPrice;
            txtGelatoAmount.text = amountGelatoProfit + "";
            if (amountGelato >= 10)
            {
                txtGelatoShop.text = "MAX";
            }
        }

        //Salada
        if (storageAlface >= 1 && storageRepolho >= 1 && storageTomate >= 1)
        {
            btnSalada.SetActive(true);
            txtSaladaShop.text = "$" + (int)shopSaladaPrice;
            txtSaladaAmount.text = amountSaladaProfit + "";
            if (amountSalada >= 10)
            {
                txtSaladaShop.text = "MAX";
            }
        }

        //Sopa
        if (storageBrocolis >= 1 && storagePepino >= 1 && storageCebola >= 1)
        {
            btnSopa.SetActive(true);
            txtSopaShop.text = "$" + (int)shopSopaPrice;
            txtSopaAmount.text = amountSopaProfit + "";
            if (amountSopa >= 10)
            {
                txtSopaShop.text = "MAX";
            }
        }

        //Sanduiche
        if (storageArroz >= 1 && storageAlface >= 1 && storageTomate >= 1)
        {
            btnSanduiche.SetActive(true);
            txtSanduicheShop.text = "$" + (int)shopSanduichePrice;
            txtSanduicheAmount.text = amountSanduicheProfit + "";
            if (amountSanduiche >= 10)
            {
                txtSanduicheShop.text = "MAX";
            }
        }

        //Pizza
        if (storageTrigo >= 1 && storageMilho >= 1 && storageTomate >= 1)
        {
            btnPizza.SetActive(true);
            txtPizzaShop.text = "$" + (int)shopPizzaPrice;
            txtPizzaAmount.text = amountPizzaProfit + "";
            if (amountPizza >= 10)
            {
                txtPizzaShop.text = "MAX";
            }
        }
    }

    //------------------------------------------------------------------------------

    //click button
    public void BtnClickMe()
    {
        currentScore += hitPower;
    }

    //------------------------------------------------------------------------------

    public void BtnStorageUpgrade()
    {
        if (!imgStorageUpgradeBackground.activeSelf)
        {
            imgStorageUpgradeBackground.gameObject.SetActive(true);
        }
        else if (imgStorageUpgradeBackground.activeSelf)
        {
            imgStorageUpgradeBackground.gameObject.SetActive(false);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnExitGame()
    {
        if (!imgStorageUpgradeBackground.activeSelf)
        {
            Application.Quit();
        }
    }

    //------------------------------------------------------------------------------

    public void BtnTipsGame()
    {
        if (!imgTipsBackground.activeSelf)
        {
            imgTipsBackground.gameObject.SetActive(true);
        }
        else if (imgTipsBackground.activeSelf)
        {
            imgTipsBackground.gameObject.SetActive(false);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnFritas()
    {
        if (storageBatata >= 1 && currentScore >= shopFritasPrice && amountFritas <= 9)
        {
            currentScore -= shopFritasPrice;
            amountFritas += 1;
            amountFritasProfit += 1f;
            x += 1f;
            shopFritasPrice += 25f + ((shopFritasPrice / 100) * 5);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnGelato()
    {
        if (storageMorango >= 1 && storageTrigo >= 1 && currentScore >= shopGelatoPrice && amountGelato <= 9)
        {
            currentScore -= shopGelatoPrice;
            amountGelato += 1;
            amountGelatoProfit += 3f;
            x += 3f;
            shopGelatoPrice += 60f + ((shopGelatoPrice / 100) * 5);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnSalada()
    {
        if (storageTomate >= 1 && storageAlface >= 1 && storageRepolho >= 1 && currentScore >= shopSaladaPrice && amountSalada <= 9)
        {
            currentScore -= shopSaladaPrice;
            amountSalada += 1;
            amountSaladaProfit += 6f;
            x += 6f;
            shopSaladaPrice += 105f + ((shopSaladaPrice / 100) * 10);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnSopa()
    {
        if (storageBrocolis >= 1 && storageCebola >= 1 && storagePepino >= 1 && currentScore >= shopSopaPrice && amountSopa <= 9)
        {
            currentScore -= shopSopaPrice;
            amountSopa += 1;
            amountSopaProfit += 12;
            x += 12f;
            shopSopaPrice += 185f + ((shopSopaPrice / 100) * 10);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnSanduiche()
    {
        if (storageArroz >= 1 && storageAlface >= 1 && storageTomate >= 1 && currentScore >= shopSanduichePrice && amountSanduiche <= 9)
        {
            currentScore -= shopSanduichePrice;
            amountSanduiche += 1;
            amountSanduicheProfit += 29;
            x += 29f;
            shopSanduichePrice += 400f + ((shopSanduichePrice / 100) * 10);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnPizza()
    {
        if (storageTrigo >= 1 && storageMilho >= 1 && storageTomate >= 1 && currentScore >= shopPizzaPrice && amountPizza <= 9)
        {
            currentScore -= shopPizzaPrice;
            amountPizza += 1;
            amountPizzaProfit += 55;
            x += 55f;
            shopPizzaPrice += 735f + ((shopPizzaPrice / 100) * 10);
        }
    }

    //------------------------------------------------------------------------------

    public void BtnStorageAlface()
    {
        if (storageAlface <= 0 && currentScore >= 60)
        {
            storageAlface++;
            currentScore -= 60;
            txtAlfaceLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageArroz()
    {
        if (storageArroz <= 0 && currentScore >= 160)
        {
            storageArroz++;
            currentScore -= 160;
            txtArrozLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageBatata()
    {
        if (storageBatata <= 0 && currentScore >= 80)
        {
            storageBatata++;
            currentScore -= 80;
            txtBatataLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageBrocolis()
    {
        if (storageBrocolis <= 0 && currentScore >= 190)
        {
            storageBrocolis++;
            currentScore -= 190;
            txtBrocolisLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageCenoura()
    {
        if (storageCenoura <= 0 && currentScore >= 230)
        {
            storageCenoura++;
            currentScore -= 230;
            txtCenouraLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageCebola()
    {
        if (storageCebola <= 0 && currentScore >= 380)
        {
            storageCebola++;
            currentScore -= 380;
            txtCebolaLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageMilho()
    {
        if (storageMilho <= 0 && currentScore >= 440)
        {
            storageMilho++;
            currentScore -= 440;
            txtMilhoLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageMorango()
    {
        if (storageMorango <= 0 && currentScore >= 250)
        {
            storageMorango++;
            currentScore -= 250;
            txtMorangoLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStoragePepino()
    {
        if (storagePepino <= 0 && currentScore >= 170)
        {
            storagePepino++;
            currentScore -= 170;
            txtPepinoLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageRepolho()
    {
        if (storageRepolho <= 0 && currentScore >= 50)
        {
            storageRepolho++;
            currentScore -= 50;
            txtRepolhoLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageTomate()
    {
        if (storageTomate <= 0 && currentScore >= 310)
        {
            storageTomate++;
            currentScore -= 310;
            txtTomateLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }

    public void BtnStorageTrigo()
    {
        if (storageTrigo <= 0 && currentScore >= 120)
        {
            storageTrigo++;
            currentScore -= 120;
            txtTrigoLvl.text = "OK";
            storageCountUpgrade++;
            txtStorageCounterUpgrade.text = "" + storageCountUpgrade;
        }
    }
}
