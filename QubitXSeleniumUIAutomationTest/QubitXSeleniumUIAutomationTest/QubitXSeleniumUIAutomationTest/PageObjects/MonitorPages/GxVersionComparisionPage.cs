using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxVersionComparisionPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxVersionComparisionPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnVersionComparison = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[8]");



        private By btnV1 = By.XPath("//span[text()=' v1 ']");



        private By btnReforecast = By.XPath("//label[text()=' Reforecast ']");



        private By btnActual = By.XPath("//span[text()=' Actual ']");

        private By icnSelectVersions = By.XPath("//div[@class='s73-icon s73-icon--secondary-square']");

        private By btnApplyVersion = By.XPath("//div[text()=' Apply ']");



        private By ddPeriodTypeVersion = By.XPath("//label[contains(text(),' Period')]/following::div");



        private By ddLstPeriodType = By.XPath("//span[text()=' Quarterly ']");



        private By ddLstPeriodMonthlyType = By.XPath("//span[text()=' Monthly ']");



        private By btnBack = By.XPath("//button[text()='Back']");

        private By btnFinancials = By.XPath("//a[text()='Financials']");

        private By btnBudget = By.XPath("//label[text()=' Budget ']");



        private By btnVersion = By.XPath("(//label[contains(text(),'Version')]/following::span)[1]");



        private By btnVM18 = By.XPath("(//label[contains(text(),'Version')]/following::span)[2]");



        private By btnReset = By.XPath("//a[text()='Reset']");



        private By lstAdjustment = By.XPath("(//ul[@role='tablist'])[2]/li[@role='presentation']");



        private By ddLstCurrency = By.XPath("//label[contains(text(),' Currency')]/following::div");



        private By ddLstCurrencyOption = By.XPath("//span[text()=' NA - Not Applicable ']");



        private By ddLstUnit = By.XPath("//label[contains(text(),'Unit')]/following::div");



        private By ddLstUnitOption = By.XPath("(//span[text()=' Actual '])[last()]");



        //private By lblBudgetVarianceValue = By.XPath("//div[text()='(86.0)']"); 



        private By lblBudgetVarianceValue = By.XPath("//tr[@class='table-row-body-custom ng-star-inserted']//td[4]//div");



        private By lblBudgetVarianceValuePercentage = By.XPath("//div[text()='(58.9)%']");



        public void clickOnVersionComparisionIcon()

        {

            commonMethod.clickElement(driver, icnVersionComparison, "Clicked on Version Comparision icon");

        }

        public void clickOnSelectVersionsIcon()

        {

            commonMethod.clickElement(driver, icnSelectVersions, "Clicked on Version Comparision icon");

        }

        public void clickOnReforecastButton()

        {

            commonMethod.clickElement(driver, btnReforecast, "Clicked on Reforecast");

        }
        public void clickOnActualButton()
        {
            commonMethod.clickElement(driver, btnActual, "Clicked on Actual");
        }
        public void clickOnVMButton()
        {
            commonMethod.clickElement(driver, btnVM18, "Clicked on V1");
        }
        public void clickOnBudgetButton()
        {
            commonMethod.clickElement(driver, btnBudget, "Clicked on V1");
        }
        public void clickOnVersionButton()
        {
            commonMethod.clickElement(driver, btnVersion, "Clicked on V1");
        }
        public void clickOnPeriodTypeDropdown()
        {
            commonMethod.clickElement(driver, ddPeriodTypeVersion, "Clicked on  Period type ");
        }
        public void clickOnPeriodType()
        {
            commonMethod.clickElement(driver, ddLstPeriodType, "Clicked on Period");
        }
        public void clickOnApplyVersion()
        {
            
                commonMethod.clickElement(driver, btnApplyVersion, "Clicked on Apply version");

        }
        public void clickOnBackButton()
        {
            commonMethod.clickElement(driver, btnBack, "Clicked on Back button");
        }
        public void clickOnFinancial()
        {
            commonMethod.clickElement(driver, btnFinancials, "Clicked on Back button");
        }
        public String getApplyText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnApplyVersion);
            return commonMethod.getElementText(driver, btnApplyVersion, " in searchCompany");
        }
        public String getBackText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnBack);
            return commonMethod.getElementText(driver, btnBack, " in searchCompany");
        }
        public String getResetText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnReset);
            return commonMethod.getElementText(driver, btnReset, " in searchCompany");
        }
        public List<String> getAdjustmentsElements()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAdjustment);
            return commonMethod.getListElements(driver, lstAdjustment, "Get view list elements");
        }
        public void clickOnPeriodMonthlyType()
        {
            commonMethod.clickElement(driver, ddLstPeriodMonthlyType, "Clicked on Period Monthly");
        }
        public void clickOnCurrencyDropdown()
        {
            commonMethod.clickElement(driver, ddLstCurrency, "Clicked on Currency dropdown");
        }
        public void clickOnCurrencyOption()
        {
            commonMethod.clickElement(driver, ddLstCurrencyOption, "Clicked on currency oprtion");
        }
        public void clickOnUnitDropdown()
        {
            commonMethod.clickElement(driver, ddLstUnit, "Clicked on Unit dropdown");
        }
        public void clickOnUnitOption()
        {
            commonMethod.clickElement(driver, ddLstUnitOption, "Clicked on Unit oprtion");
        }
        public String getBudgetVarianceValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBudgetVarianceValue);
            return commonMethod.getElementText(driver, lblBudgetVarianceValue, " get Budget Variance Value Text");
        }

        public Boolean checkBudgetVarianceValuePercentageText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBudgetVarianceValuePercentage);
            return commonMethod.checkElementDisplayed(driver, lblBudgetVarianceValuePercentage, " check Budget Variance percentage Text");
        }


    }
}