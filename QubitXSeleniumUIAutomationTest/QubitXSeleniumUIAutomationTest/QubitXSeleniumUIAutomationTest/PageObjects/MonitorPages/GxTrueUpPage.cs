using Microsoft.Extensions.Logging.Console.Internal;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxTrueUpPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxTrueUpPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnTrueUp = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[7]");

        private By icnTrueUpValue = By.XPath("//div[text()='0']");

        private By icnTrueUpValueAfterUpload = By.XPath("//div[text()='3']");

        private By lstVariance = By.XPath("//td[@class='global-body-items variance-td number']//div//div//div");

        private By btnApplyTrueUp = By.XPath("//div[text()=' Apply True Up ']");

        private By btnUpdateFinancials = By.XPath("//div[text()=\" Update Financials \"]");

        private By lblTrueUpAnalysis = By.XPath("//span[text()=' True Up Analysis ']");

        private By lblTrueUpHistory = By.XPath("//span[text()=' True Up History ']");

        private By btnBackToData = By.XPath("//button[text()='Back to Data']");

        private By btnDiscard = By.XPath("//div[text()=' Discard ']");

        private By msgSuccesPopup = By.XPath("//span[text()='Saved Successfully']");

        private By btnTrueUpHistory = By.XPath("//mat-expansion-panel-header[@role='button']");

        private By lblCashFlowDate = By.XPath("//label[text()=' Cash Flow Date ']");

        private By lblConsolPeriod = By.XPath("//label[text()=' Consol Period ']");

        private By lblTrueUpPeriod = By.XPath("//label[text()=' True up Period ']");

        private By lblCurrency = By.XPath("//label[text()=' Currency ']");

        private By btnApply = By.XPath("//button[text()='Apply']");

        private By btnReset = By.XPath("//a[text()='Reset ']");

        private By table = By.XPath("//div[text()='Attributes']/following::tbody");

        private By lblPreTrueUp = By.XPath("(//div[text()='Pre True Up'])[1]");

        private By lblPostTrueUp = By.XPath("(//div[text()='Post True Up'])[1]");

        private By lblAnnualConsolTotal = By.XPath("(//span[text()=' Annual Consol Total '])[1]");

        private By lblTable = By.XPath("(//div[@class='trup-history-content']/div/mat-accordion)[1]");

        private By lblFirstAttribute = By.XPath("(//div[text()='EBITDA'])[1]");

        private By lblSecondAttribute = By.XPath("(//div[text()='Gross Profit*'])[1]");

        private By lblPreTrueUpValue = By.XPath("//div[text()='888.0']");

        private By lblPostTrueUpValue = By.XPath("//div[text()='867.1']");

        private By lblAnnualConsolTotalValue = By.XPath("(//div[text()='3,436.0'])[2]");

        public void clickOnTrueUpIcon()
        {
            commonMethod.clickElement(driver, icnTrueUp, "Clicked true up icon");
        }
        public Boolean isTrueUpIconDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, icnTrueUp, "Clicked true up icon");
        }
        public void clickOnVariance()
        {
            commonMethod.clickElement(driver, lstVariance, "Clicked Variance");
        }

        public void clickOnApplyTrueUp()
        {
            commonMethod.clickElement(driver, btnApplyTrueUp, "Clicked apply true up");
        }

        public void clickOnUpdateFinancials()
        {
            commonMethod.clickElement(driver, btnUpdateFinancials, "Clicked update Financials");
        }

        public String getTrueUpAnalysisText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTrueUpAnalysis);
            return commonMethod.getElementText(driver, lblTrueUpAnalysis, " in searchCompany");
        }
        public String getTrueUpHistoryText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTrueUpHistory);
            return commonMethod.getElementText(driver, lblTrueUpHistory, " in searchCompany");
        }
        public String getBackToDataText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnBackToData);
            return commonMethod.getElementText(driver, btnBackToData, " in searchCompany");
        }
        public Boolean isApplyTrueUpEnabled()
        {
            bool trueup = false;
            trueup = driver.FindElement(btnApplyTrueUp).Enabled;
            return trueup;
        }
        public String getDiscardText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDiscard);
            return commonMethod.getElementText(driver, btnDiscard, " in searchCompany");
        }
        public String getUpdateFinancialsText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnUpdateFinancials);
            return commonMethod.getElementText(driver, btnUpdateFinancials, " in searchCompany");
        }
        public String getSuccessPopupText()
        {
            commonMethod.explicitWaitByVisibility(driver, msgSuccesPopup);
            return commonMethod.getElementText(driver, msgSuccesPopup, " in searchCompany");
        }
        public void clickOnTrueUpHistory()
        {
            commonMethod.clickElement(driver, lblTrueUpHistory, "Clicked update Financials");
        }
        public String getCashFlowDateText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCashFlowDate);
            return commonMethod.getElementText(driver, lblCashFlowDate, " in searchCompany");
        }
        public String getConsolPeriodText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblConsolPeriod);
            return commonMethod.getElementText(driver, lblConsolPeriod, " in searchCompany");
        }
        public String getTrueUpPeriodText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTrueUpPeriod);
            return commonMethod.getElementText(driver, lblTrueUpPeriod, " in searchCompany");
        }
        public String getCurrencyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCurrency);
            return commonMethod.getElementText(driver, lblCurrency, " in searchCompany");
        }
        public String getApplyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCurrency);
            return commonMethod.getElementText(driver, lblCurrency, " in searchCompany");
        }
        public String getResetText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCurrency);
            return commonMethod.getElementText(driver, lblCurrency, " in searchCompany");
        }
        public void clickOnTrueUpHistoryButton()
        {
            commonMethod.clickElement(driver, btnTrueUpHistory, "Clicked update Financials");
        }
        public void clickOnBackToDataButton()
        {
            commonMethod.clickElement(driver, btnBackToData, "Clicked update Financials");
        }
        public Boolean isTableDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCurrency);
            return commonMethod.checkElementDisplayed(driver, table, " in searchCompany");
        }
        public String getPreTrueUpText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPreTrueUp);
            return commonMethod.getElementText(driver, lblPreTrueUp, " get PreTrueUp Text");
        }
        public String getPostTrueUpText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPostTrueUp);
            return commonMethod.getElementText(driver, lblPostTrueUp, " get PostTrueUp Text");
        }
        public String getAnnualConsolTotalText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAnnualConsolTotal);
            return commonMethod.getElementText(driver, lblAnnualConsolTotal, " get AnnualConsolTotal Text");
        }
        public void clickOnTableLabel()
        {
            commonMethod.clickElement(driver, lblTable, "Clicked Table label");
        }
        public String getFirstAttributeText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFirstAttribute);
            return commonMethod.getElementText(driver, lblFirstAttribute, " get FirstAttribute Text");
        }
        public String getSecondAttributeText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSecondAttribute);
            return commonMethod.getElementText(driver, lblSecondAttribute, " get SecondAttribute Text");
        }
        public String getPreTrueUpValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPreTrueUpValue);
            return commonMethod.getElementText(driver, lblPreTrueUpValue, " get PreTrueUpValue Text");
        }
        public String getPostTrueUpValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPostTrueUpValue);
            return commonMethod.getElementText(driver, lblPostTrueUpValue, " get PostTrueUpValue Text");
        }
        public String getAnnualConsolTotalValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAnnualConsolTotalValue);
            return commonMethod.getElementText(driver, lblAnnualConsolTotalValue, " get AnnualConsolTotalValue Text");
        }

    }
}