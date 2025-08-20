using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class RollOverPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public RollOverPage(IWebDriver driver) => this.driver = driver;


        private By txtLineItemField = By.XPath("//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-fields ng-star-inserted']");
        private By txtSecondChangeLineItem = By.XPath("//tbody/tr[2]/td[2]");

        private string lineItemLocator = "//tbody/tr[${row}]/td[${column}]";

        private string fxLineItemText = "//span[contains(text(),'${formula}')]/parent::div/descendant::span[text()='${lineItem}']";

        private By rollOverValuationDate = By.XPath("//h3[contains(text(),'Adding a Valuation Date')]/following::button");

        private By versionNameInput = By.XPath("//div[contains(text(),'Version Name')]/following::input[1]");

        private string lblFormSubmissionCompleted = "//span[contains(text(),'Form Submission Completed')]/following::span[contains(text(),'${rollOverVersionName}')]";

        private By bellIcon = By.XPath("//i[@class='far fa-bell']");

        private By projectedFinanceField = By.XPath("//div[contains(text(),'Calendar Year Format')]/following::input");

        private By hdrInvestmentSummary = By.XPath("//span[normalize-space()='Investment Summary']");

        private string icnCopy="//td[contains(text(),'${month} ${date}, ${year}')]/parent::tr/following-sibling::tr/descendant::td/i[@class='far fa-copy action-icon icon-active ng-star-inserted']";
        private By fldVersionName = By.XPath("//input[@placeholder='Version Name']");

        private By btnCreateVersion = By.XPath("//button[normalize-space()='Create Version']");

        public void getLineItemLocatorByRowAndColumn(string row, string column)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)));
            commonMethod.clickElement(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Clicked Line Item");

        }



        public string getFxLineItemText(string formula, string lineItem)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(fxLineItemText.Replace("${formula}", formula).Replace("${lineItem}", lineItem)));
            return commonMethod.getElementText(driver, By.XPath(fxLineItemText.Replace("${formula}", formula).Replace("${lineItem}", lineItem)), "Get Fx Line Item Text");

        }


        public void clickOnRollOverValuationDate(int index)
        {

            Thread.Sleep(2000);

            commonMethod.clickElementsByIndex(driver, rollOverValuationDate, index, "Clicked On Roll Over Valuation Date");

        }


        public void setVersionName(string versionName)
        {
            commonMethod.explicitWaitByVisibility(driver, versionNameInput);
            commonMethod.enterKeys3(driver, versionNameInput, versionName, "Entered Version name");

        }

        //public void validateFormSubmissionCompleted(String rollOverVersionName)
        //{


        //    //commonMethod.checkElementPresent2(driver, By.XPath(lblFormSubmissionCompleted.Replace("${rollOverVersionName}", rollOverVersionName)), "Is Form Submission Completed Present");

        //}

        public void clickOnBellIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, bellIcon);
            commonMethod.clickElement(driver, bellIcon, "Clicked on Bell Icon");

        }

        public void enterProjectedFinanceValue(int index, string value)
        {

            Thread.Sleep(2000);

            commonMethod.enterKeys4(driver, projectedFinanceField, index, value,"Entered Projected Finance Value");

        }
        public void clickOnInvestmentSummaryHeader()
        {
            commonMethod.explicitWaitByVisibility(driver, hdrInvestmentSummary);
            commonMethod.clickElement(driver, hdrInvestmentSummary, "CLicking on Investment summary header");
        }
        public void clickOnCopyIconForRolledOverDate(string year,string month,string date)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnCopy.Replace("${year}", year).Replace("${month}", month).Replace("${date}", date)));
            commonMethod.clickElement(driver, By.XPath(icnCopy.Replace("${year}", year).Replace("${month}", month).Replace("${date}", date)), "Clicking on 1st BinocularsIcon copy version");
        }
        public void enterVersionName(string name)
        {
            commonMethod.explicitWaitByVisibility(driver, fldVersionName);
            commonMethod.enterKeys2(driver, fldVersionName, name, "Filling version name");
        }
        public void clickOnCreateVersion()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCreateVersion);
            commonMethod.clickElement(driver, btnCreateVersion, "Clicking on create version button");
        }
    }
}


/*

 
while(true){

// click on bell icon

// validate fom submission completed is present - true false

if(true){



break;

}
else{

// click on bell icon

Thread.sleep(15000);


}

}

 
 */