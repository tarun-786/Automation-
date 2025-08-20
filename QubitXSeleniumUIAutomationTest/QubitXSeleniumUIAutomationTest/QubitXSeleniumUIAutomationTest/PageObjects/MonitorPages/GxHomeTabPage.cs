using NUnit.Framework.Internal;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxHomeTabPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxHomeTabPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By lstProductNames = By.XPath("//div[@class='name']");
        private By btnAdd = By.XPath("//div[@class='large primary']");
        private By txtCompanyName = By.XPath("//input[@class='text-input__input ng-untouched ng-pristine ng-valid']");
        private By lblAddCompany = By.XPath("//span[@class='p - dialog - title ng - tns - c662934324 - 9 ng - star - inserted']");
        private By msgCompanyCreated = By.XPath("//span[contains(@class,'p-dialog-')]");
        private By tabHome = By.XPath("//span[@class='p-menuitem-text ng-star-inserted'] | //div[@class='back-label']//i-tabler | (//div[@class='s73-icon'])[8] ");
        private String lblCommonDivText = "//div[contains(text(),'${text}')]";
        private String lblCommonH4Text = "//h4[contains(text(),'${text}')]";
        private String lblCommonH3Text = "//h3[contains(text(),'${text}')]";
        private String lblCommonH5Text = "//h5[contains(text(),'${text}')]";
        private String lblPerfectDivText = "//div[text()='${text}']";
        private String lblCommonPerfectDivText = "//div[text()='${text}']";
        private String lblCommonLabelText = "//label[contains(text(),'${text}')]";
        private String lblCommonParaText = "//p[contains(text(),'${text}')]";
        private String lblCommonButtonText = "//button[contains(text(),'${text}')]";
        private String lblCommonLiText = "//li[contains(text(),'${text}')]";
        private String lblCommonAnchorText = "//a[contains(text(),'${text}')]";
        //span[text()='Gross Profit']/../../following::td/div/span
        private String lblCommonSpanText = "//span[contains(text(),'${text}')]";
        private String lblCommonPerfectSpanText = "//span[contains(text(),'${text}')]";
        private By lstShortcuts = By.XPath("//div[@class='quick-actions-container']");
        private By lblRecentDocumentText = By.XPath("//div[@class='item-version']");
        private By drpFunds = By.XPath("//span[@class='p-element p-dropdown-label p-inputtext p-placeholder ng-star-inserted']");
        private By txtSearch = By.XPath("//input[@class='p-dropdown-filter p-inputtext p-component']");
        private By btnSearchedFund = By.XPath("//li[@class='p-ripple p-element p-dropdown-item']");
        private By txtFileUpload = By.XPath("//input[@type='file']");
        private By icnUpdatedData = By.XPath("//div[@class='log-table-wrapper ng-star-inserted']");
        private By icnClose = By.XPath("//img[contains(@src,'close_black')]");
        private By lblImportedDocument = By.XPath("//div[@class='text-overflow-manage']");
        private By txtSearchFunds = By.XPath("//input[@class='text-input__input ng-pristine ng-valid ng-touched']");
        private By lblSearchedFunds = By.XPath("//div[@class='fund-item ng-star-inserted']");
        private By btnExtract = By.XPath("//span[@class='ng-star-inserted']");
        private By lstCompanyNames = By.XPath("//div[@class='link']");
        private By btnPagination = By.XPath("//div[@class='small tertiary']");
        private By lblRecentCompanyText = By.XPath("//div[@class='company-security']");
        private By icnExpandLeftOptions = By.XPath("//div[@class='chevron']");
        private By icnGxSettings = By.XPath("//div[text()='73 Monitor']/../following::div");
        private By txtSearchCompany = By.XPath("//input[@class='text-input__input ng-untouched ng-pristine ng-valid']");
        private By btnRightArrow = By.XPath("//button[@class='p-ripple p-element p-tabview-nav-next p-tabview-nav-btn p-link ng-star-inserted']");

        public void clickOnRightArrow()
        {
            commonMethod.explicitWaitByVisibility(driver, btnRightArrow);
            commonMethod.clickElement(driver, btnRightArrow, "click on btnRightArrow ");
        }
        public void clickOnProductName()
        {
            commonMethod.clickElementsByMatchingText(driver, lstProductNames, "Gx", "Clicked product button");
        }
        public void clickOnExpandLeftpanel()
        {
            commonMethod.clickElement(driver, icnExpandLeftOptions, "Clicked clickOnExpandLeftpanel button");
        }
        public String enterCompanyName()
        {
            commonMethod.explicitWaitByVisibility(driver, txtCompanyName);
            Random rm = new Random();
            String companyName = "TestAutomation" + rm.Next(1, 100000);
            commonMethod.enterKeys(driver, txtCompanyName, companyName, "Entered company name");
            return companyName;
        }

        public void clickOnAddButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAdd);
            commonMethod.clickElement(driver, btnAdd, "Clicked Add button");
        }
        public void clickOnHomeTab()
        {
            commonMethod.explicitWaitByVisibility(driver, tabHome);
            commonMethod.clickElement(driver, tabHome, "Clicked Home tab");
        }

        public String getAddCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAddCompany);
            return commonMethod.getElementText(driver, lblAddCompany, "Get Add Company Text");
        }
        public String getCompanyCreatedSuccessToast()
        {
            //  commonMethod.fluentWaitByVisibility(driver, msgCompanyCreated);
            return commonMethod.getElementText(driver, msgCompanyCreated, "Get created Company Successfull Toast");
        }
        public Boolean isSuccessToast()
        {
            //  commonMethod.fluentWaitByVisibility(driver, msgCompanyCreated);
            driver.FindElement(By.XPath(lblCommonDivText.Replace("${text}", "Save"))).Click();
            Thread.Sleep(1000);
            Boolean ele = driver.FindElement(msgCompanyCreated).Displayed;
            NetLogger.Log(NetLogger.Severity.Information, "Element present********************" + ele);

            return ele;
        }

        public String getWelcomeText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Welcome back")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Welcome back")), "Get welcome Text");
        }

        public String getRecentWorkText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Recent Work")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Recent Work")), "Get Recent Work Text");
        }

        public String getShortcutsText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Shortcuts")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Shortcuts")), "Get Shortcuts Text");
        }

        public String getJumptoText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Jump to")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Jump to")), "Get welcome Text");
        }

        public String getImportDocumentsText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Import Documents")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", " Import Documents")), "Get  Import Documents  Text");
        }

        public String getAddAttributeText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Add Attribute")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Add Attribute")), "Get Add Attribute  Text");
        }

        public String getAddCompanyShortcutText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Add Company")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Company ")), "Get   Add Company   Text");
        }

        public String getAddFormulaText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Add Formula")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Formula")), "Get Add Formula Text");
        }

        public void clickOnImportDocumentShortcut()
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortcuts);
            commonMethod.clickElementsByIndex(driver, lstShortcuts, 0, "Clicked Import document button");
        }

        public void clickOnAddCompanyShortcut()
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortcuts);
            commonMethod.clickElementsByIndex(driver, lstShortcuts, 3, "Clicked Add company shortcut button");
        }

        public void clickOnAddAttributeShortcut()
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortcuts);
            commonMethod.clickElementsByIndex(driver, lstShortcuts, 1, "Clicked AddAttribute button");
        }

        public void clickOnAddFormulaShortcut()
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortcuts);
            commonMethod.clickElementsByIndex(driver, lstShortcuts, 2, "Clicked Add Formula button");
        }

        public String getRecentworkDocumentText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblRecentDocumentText);
            return commonMethod.getElementText(driver, lblRecentDocumentText, "Get  Recent Documents  Text");
        }
        public String getSelectEntityText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", "Select Entity")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonParaText.Replace("${text}", "Select Entity")), "Get Select Entity Text");
        }

        public String getImportDocumentHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", "Import Documents")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonParaText.Replace("${text}", "Import Documents")), "Get Import Documents Text");
        }
        public String getCommonLiText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonLiText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonLiText.Replace("${text}", text)), "Get Text");
        }
        public String getContinueText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Continue")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Continue")), "Get Continue Text");
        }
        public String getCancelText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Cancel")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", "Cancel")), "Get Cancel Text");
        }
        public String getCompanyNameText(String companyName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", companyName)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", companyName)), "Get Cancel Text");
        }
        /*public void ClickOnSelectedCompanyText(String companyName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", companyName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonDivText.Replace("${text}", companyName)), "click on company Text");
        }*/
        public void clickOnFundsDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFunds);
            commonMethod.clickElement(driver, drpFunds, "Clicked funds drop down");
        }
        public void enterFundNameInSearch(String fund)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearch);
            commonMethod.enterKeys(driver, txtSearch, fund, "Entered Fund name");

        }
        public void enterCompanyNameInSearch(String company)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchCompany);
            commonMethod.enterKeys(driver, txtSearchCompany, company, "Entered company name");

        }
        public void clickOnSelectedFund()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSearchedFund);
            commonMethod.clickElement(driver, btnSearchedFund, "Clicked selected fund");
        }

        public void selectFundFromDropdown(String fund)
        {
            try
            {
                clickOnFundsDropdown();
                enterFundNameInSearch(fund);
                clickOnSelectedFund();

            }
            catch (Exception e)
            {

            }
        }
        public void clickOnDivButton(String buttonName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblPerfectDivText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblPerfectDivText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");

        }
        public void clickOnAnchorButton(String buttonName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonAnchorText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonAnchorText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");

        }
        public void hoverOnDivButton(String buttonName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblPerfectDivText.Replace("${text}", buttonName)));
            commonMethod.mouseHover(driver, By.XPath(lblPerfectDivText.Replace("${text}", buttonName)));

        }
        public void hoverOnGxSettingButton()
        {

            commonMethod.explicitWaitByVisibility(driver, icnGxSettings);
            commonMethod.mouseHover(driver, icnGxSettings);

        }
        public Boolean isDivButtonDisabled(String buttonName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblPerfectDivText.Replace("${text}", buttonName)));
            return driver.FindElement(By.XPath(lblPerfectDivText.Replace("${text}", buttonName))).GetAttribute("class").Contains("disabled");
        }
        public void clickOnToastButton(String buttonName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", buttonName)));
            driver.FindElement(By.XPath(lblCommonDivText.Replace("${text}", buttonName))).Click();

        }
        public void clickOnButton(String buttonName)
        {
            if (buttonName.Contains("Gx Settings"))
            {
                commonMethod.explicitWaitByVisibility(driver, icnGxSettings);
                commonMethod.clickElement(driver, icnGxSettings, "click on " + buttonName + " Text");
            }
            else
            {
                commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", buttonName)));
                commonMethod.clickElement(driver, By.XPath(lblCommonDivText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
            }
        }
        public Boolean isGXSettingDisplayed()
        {
            try
            {
                Thread.Sleep(2000);
                return commonMethod.checkElementDisplayed(driver, icnGxSettings, "check GXsetting icon");
            }
            catch (Exception e) { return false; }
        }
        public void ClickOnSelectedFund(String fund)
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSearchedFunds);
            commonMethod.clickElement(driver, lblSearchedFunds, "click on fund Text");
        }

        public void ClickButton(String buttonName)
        {
            Thread.Sleep(4000);
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonButtonText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public void ClickSpanButton(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public void ClickPerfectSpanButton(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonPerfectSpanText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonPerfectSpanText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public void ClickParaButton(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonParaText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public Boolean isTextExpanded(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", buttonName)));
            return driver.FindElement(By.XPath(lblCommonParaText.Replace("${text}", buttonName))).GetAttribute("class").Contains("expand");
        }
        public void uploadFile(String file)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFileUpload);
            commonMethod.fileUpload(driver, txtFileUpload, file, "Upload parse file");

        }

        public String getExtractionHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", " Extraction ")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", " Extraction ")), "Get Extraction Text");
        }

        public String getMapAdjustHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Map & Adjust")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Map & Adjust")), "Get Map $ adjust Text");
        }

        public Boolean checkImportedSheetRange()
        {
            Thread.Sleep(5000);
            return commonMethod.checkElementDisplayed(driver, icnUpdatedData, "Get Updated sheet Text");
        }
        public void ClickOnClose()
        {
            commonMethod.explicitWaitByVisibility(driver, icnClose);
            commonMethod.clickElement(driver, icnClose, "click on close button");
        }
        public String getImportedDocumentText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblImportedDocument);
            return commonMethod.getElementText(driver, lblImportedDocument, "Get Imported document Text");
        }

        public String getFundsHeaderText()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Funds")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Funds")), "Get Funds Text");
        }
        public void enterFundNameInSearchBar(String fund)
        {

            //Thread.Sleep(5000);
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Funds")), "click on funds");
            commonMethod.enterKeys(driver, txtSearchFunds, fund, "Entered Fund name");
        }
        public String getAttibuteManagementText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Attribute Management")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Attribute Management")), "Get Attribute Management Text");
        }
        public String getFormulaManagementText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Formula Management")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", "Formula Management")), "Get Formula Management Text");
        }
        public String getAddAttributeButtonText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Attribute ")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Attribute ")), "Get  Add Attribute  Text");
        }
        public String getAddFormulaButtonText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Formula ")));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", " Add Formula ")), "Get Add Formula  Text");
        }
        public void clickOnExtract()
        {
            commonMethod.explicitWaitByVisibility(driver, btnExtract);
            commonMethod.clickElement(driver, btnExtract, "Clicked Extract button");
        }
        public String getDivText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getH5Text(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getH4Text(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonH4Text.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonH4Text.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getH3Text(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonH3Text.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonH3Text.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getPerfectDivText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonPerfectDivText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonPerfectDivText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getParaText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonParaText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getSpanText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getSpanToastMessage(String text)
        {
            commonMethod.fluentWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", text)));
            return driver.FindElement(By.XPath(lblCommonSpanText.Replace("${text}", text))).Text;
        }
        public Boolean isSpanToastMessage(String text)
        {
            return commonMethod.checkElementDisplayed(driver, By.XPath(lblCommonSpanText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getButtonText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonButtonText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public String getPerfectSpanText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonPerfectSpanText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonPerfectSpanText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public void ClickOnSelectedCompanyText(String companyName)
        {
            // commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", companyName)));
            IList<IWebElement> elements;

            elements = driver.FindElements(lstCompanyNames);
            foreach (IWebElement ele in elements)
            {
                if (ele.Text.Equals(companyName))
                {
                    NetLogger.Log(NetLogger.Severity.Information, "IfLoop-ClickOnSelectedCompanyText");
                    ele.Click();

                    break;
                }
            }



        }
        public String getRecentworkCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblRecentCompanyText);
            return commonMethod.getElementText(driver, lblRecentCompanyText, "Get  Recent Company  Text");
        }
        public void clickOnLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)), "Click on" + text + "Text");
        }
        public void ClickDivText(String strText)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", strText)));
            commonMethod.clickElement(driver, By.XPath(lblCommonDivText.Replace("${text}", strText)), "click on " + strText + " Text");
        }
    }
}
