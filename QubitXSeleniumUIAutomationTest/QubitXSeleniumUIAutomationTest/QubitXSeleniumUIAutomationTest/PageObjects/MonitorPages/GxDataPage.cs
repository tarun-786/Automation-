#region File Header
/*  ----------------------------------------------------------------------------
 *  QubitXSeleniumUIAutomation Automation : 73STrings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion

using System;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V124.Debugger;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using RazorEngine.Compilation.ImpromptuInterface;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GxDataPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxDataPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary

        private By gxMonitoringTab = By.XPath("//div[@class='product ng-star-inserted']");

        private By selectFund = By.XPath("//div[contains(text(),'PravardhiniFund')]");

        private By continueButton = By.XPath("//s73-button[//div[@id='container']][2]");

        private By selectCompany = By.XPath("//div[text()=' Sector ']/following::tbody/descendant::td[6]");

        private By dataImportTab = By.XPath("//span[contains(text(),'Data Import')]");

        private By checkForFile = By.XPath("//div[contains(text(),'LENOVO 1.pdf')]");

        private By editButton = By.XPath("(//i-tabler[@class='itabler-icon'])[24]");

        private By selectFile = By.XPath("//input[@type='file']");

        private By closeCopilot = By.XPath("//button[contains(text(),'Got it')]");

        private By iframe = By.XPath("(//iframe[@title='webviewer'])[1]");

        private By tabGX = By.XPath("//div[text()='Gx']");

        private By lblCompanyName = By.XPath("//div[text()=' Sector ']/following::tbody/descendant::td[1]");

        private By tabDataImport = By.XPath("//span[text()='Data Import']");

        private By btnImport = By.XPath("//input[@type='file']");

        private By tabData = By.XPath("//span[text()='Data']");

        private By startDate = By.XPath("id='start-date-id'");

        private By endDate = By.XPath("id='end-date-id'");

        private By ddBusinessUnit = By.XPath("(//label[text()=' Business Unit ']/following::div/mat-select)[1]");

        private By ddVersion = By.XPath("(//label[text()=' Version ']/following::div/mat-select)[1]");

        private By ddLstVersion = By.XPath("//span[text()=' Actual ']");

        private By ddPeriodType = By.XPath("(//label[text()=' Period Type ']/following::div/mat-select)[1]");

        private By ddLstPeriodType = By.XPath("//span[text()=' Quarterly ']");

        private By ddLstPeriodAnnualType = By.XPath("//span[text()=' Annual ']");

        private By uploadDate = By.XPath("id='upload-date-id'");

        private By btnApply = By.XPath("//button[text()='Apply ']");

        private By ddUnit = By.XPath("//button[text()='Apply ']//following::mat-select[1]");
        private By ddLstUnit = By.XPath("//span[text()=' USD - United States Dollar ']");
        
        private By ddCurrency = By.XPath("//button[text()='Apply ']//following::mat-select[2]");

        private By ddCurrencyList = By.XPath("//span[text()=' 1,000,000 (in Millions) ']");

        private By ddHundredCurrencyList = By.XPath("//span[text()=' 100 (in Hundreds) ']");

        private By icnDownload = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[1]");

        private By btnOk = By.XPath("//span[text()='Ok']");

        private By icnSearch = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[2]");

        private By btnDownloadCurrentFile = By.XPath("//button[text()=' Download current file ']");

        private By btnSubmitDownloadRequest = By.XPath("//button[text()=' Submit Download Request ']");

        private By lblSuccessPopup = By.XPath("//div[@class='file-upload-popup']/descendant::p");

        // private By extractButton = By.XPath("//mat-checkbox[@id='mat-checkbox-1']/following::span[1]");

        private By extractButton = By.XPath("//mat-checkbox[contains(@id,'mat-checkbox')]/following::span[1]");

        private By btnSubmit = By.XPath("//button[text()=' Submit ']");

        private By btnAutoDetectTable = By.XPath("//div[text()='Add Table']");

        private By msgErrorValidation = By.XPath("//button[text()='Back to Extraction ']/following::span[1]");

        private By icnCross = By.XPath("(//img[@class='ng-star-inserted'])[1]");

        private By lblCurrency = By.XPath("(//span[text()=' Currency '])[1]");

        private By currency = By.XPath("//tbody/tr[6]/td[1]/div[1]/span[1]");

        private By ddLstCurrency = By.XPath("//span[@class='mat-option-text']");

        private By cross = By.XPath("//div[@id='typedAttributeNameDisplayFirstCol5']//span[@class='attribute-close d-none ng-star-inserted']");

        private By ddTemplateAttribute = By.XPath("//tbody/tr[4]/td[1]/div[1]/span[1]");

        private By ddLstGrossProfit = By.XPath("(//span[text()=' GrossProfit 21 '])[3]");

        private By ddGrossProfit = By.XPath("(//span[text()=' GrossProfit 21 '])[2]");

        private By switchCompanyDropdown = By.XPath("//div[@class='active-entity-switcher-pop-up']");

        private By searchCompany = By.Id("undefined");

        private By leftSectionAdjustIcon = By.XPath("//div[@class='left-section-adjust']//span");

        private By headerPropertiesDropdown = By.XPath("(//span[@class='open-actionform mr-0'])[1]");

        private By ddVersionOne = By.XPath("//span[contains(text(),'Version')]/following::i-tabler[@class='itabler-icon'][4]");

        private By ddLstVersionReforecast = By.XPath("//span[text()=' Reforecast ']");

        private By ddVersionTwo = By.XPath("//span[contains(text(),'Version')]/following::i-tabler[@class='itabler-icon'][5]");

        private By ddLstVersionBudget = By.XPath("//span[text()=' Budget ']");

        private By lblFinancials = By.XPath("//span[text()='Financials']");

        private By lblQualitativeAnalysis = By.XPath("//span[text()='Qualitative Analysis']");

        private By lblCaptable = By.XPath("//span[text()='Captable']");

        private By lblTransactions = By.XPath("//span[text()='Transactions']");

        private By lblSecurities = By.XPath("//span[text()='Securities']");

        private By ddLstBusinessUnit = By.XPath("//span[text()='Consol ']");
        private By lblBusinessUnit = By.XPath("//span[text()='Consol']");
        private By lstVersion = By.XPath("//mat-option[@role='option']");

        private By table = By.XPath("//app-data-tab-table");

        private By ddSelectTemplate = By.XPath("(//label[text()='Select Template']//following::span/span)[1]");

        private By ddLstTemplate = By.XPath("//span[text()=' Validation check ']");

        private String lblCommonSpanText = "//span[contains(text(),'${text}')]";

        private By icnDelete = By.XPath("//div[text()='Delete']/following::tr/td[4]/div");

        private By lblDelete = By.XPath("//label[text()=' Delete ']");

        private By btnYes = By.XPath("//span[text()='Yes']");

        private By msgDeleteFilePopup = By.XPath("//span[text()='File deleted successfully']");

        private By lblFirstCellValue = By.XPath("(//span[contains(@class,'contant ')])[1]");

        private By lblSecondCellValue = By.XPath("(//span[contains(@class,'contant ')])[2]");

        private By lblThirdCellValue = By.XPath("(//span[contains(@class,'contant ')])[3]");

        private By lblFourthCellValue = By.XPath("(//span[contains(@class,'contant ')])[4]");

        private By txtAttribute = By.XPath("//input[@class='mat-autocomplete-trigger mat-input-element mat-form-field-autofill-control ng-pristine ng-invalid cdk-text-field-autofill-monitored ng-star-inserted ng-touched']");

        private By lblAttributeOption = By.XPath("(//span[text()='  Financial assets '])[last()]");

        private By lblAnnualValue = By.XPath("(//span[contains(@class,'contant ')])[1]");

        private By lstAttributes = By.XPath("//div[@class='align-items-center body-content d-flex systemSelectedColor']");

        private By lstTemplateAttributes = By.XPath("//div[@class='selected-attribute-div']");
        private String lblMappedAttribute = "//div[contains(@class,'align-items-center body-content d-flex')]//span[contains(text(),'${text}')]";
        private By lstCellTexts = By.XPath("//th[text()='Starting Cell']/following::input");
        private By attributecell = By.XPath("(//div[@class='align-items-center body-content d-flex systemSelectedColor'])[1]");
        private String requiredcell = "(//input[contains(@id,'mat-input')])[${text}]";
        private By closecell = By.XPath($"(//span[@class='attribute-close d-none ng-star-inserted']//img)[{1}]");
        private By icnCalender = By.XPath("//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right']");
        private By icnCalenderView = By.XPath("(//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right'])[last()]");
        private By icnEndDateCalender = By.XPath("//label[text()=' End Date ']//following::div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right']");
        private By icnYear = By.XPath("(//div[@class='small tertiary'])[2]");
        private By lblMonth = By.XPath("(//span[contains(text(),'July')])[2]");
        private By drpMonth = By.XPath("(//div[@class='small tertiary'])[1]");
        private By btnCalenderOk = By.XPath("//div[text()=' Ok']");
        public void clickOnCalenderOk()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCalenderOk);
            commonMethod.clickElement(driver, btnCalenderOk, "Clicked btnCalenderOk Icon");

        }
        public void clickOnCalenderIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCalender);
            commonMethod.clickElement(driver, icnCalender, "Clicked Calender Icon");
            commonMethod.clickElement(driver, icnYear, "Clicked Year");
        }
        public void clickOnCalender()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCalenderView);
            commonMethod.clickElement(driver, icnCalenderView, "Clicked Calender Icon");
            commonMethod.clickElement(driver, icnYear, "Clicked Year");
        }
        public void clickOnMonthDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMonth);
            commonMethod.clickElement(driver, drpMonth, "Clicked Month dropdown");
        }
        public void clickOnEndDateCalenderIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEndDateCalender);
            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked Calender Icon");
            commonMethod.clickElement(driver, icnYear, "Clicked Year");
        }
        public void clickOnSelectedMonth()
        {
            commonMethod.clickElement(driver, lblMonth, "Clicked GxMonitoringTab");
        }
        public void clickGxMonitoringTab()
        {
            commonMethod.clickElement(driver, gxMonitoringTab, "Clicked GxMonitoringTab");
        }

        public void clickSelectFund()
        {
            commonMethod.clickElement(driver, selectFund, "Clicked selectFund");
        }

        public void clickContinueButton()
        {
            commonMethod.clickElement(driver, continueButton, "Clicked continueButton");
        }

        public void clickSelectCompany()
        {
            commonMethod.clickElement(driver, selectCompany, "Clicked selectCompany");
        }

        public void clickDataImportTab()
        {
            commonMethod.clickElement(driver, dataImportTab, "Clicked dataImportTab");
        }

        public void checkForAlreadyImportedFile(String filePath)
        {

            bool isFileAlreadyImported = commonMethod.checkElementPresent(driver, checkForFile, "Checking for already imported file");

            NetLogger.Log(NetLogger.Severity.Information, "Checking for already imported file : " + isFileAlreadyImported);

            if (isFileAlreadyImported)
            {
                NetLogger.Log(NetLogger.Severity.Information, "File is already imported. So clicking on edit button");

                commonMethod.clickElement(driver, editButton, "Clicked editButton");
            }
            else
            {
                NetLogger.Log(NetLogger.Severity.Information, "File is not imported. So selecting file");

                commonMethod.enterKeys(driver, selectFile, filePath, "Selecting PDF file");
            }

        }

        public void clickCloseCopilot()
        {
            commonMethod.clickElementByExplicitWait(driver, closeCopilot, 25, "Clicked closeCopilot");
        }

        public void handleFileImportAndExtraction(String filePath)
        {
            NetLogger.Log(NetLogger.Severity.Information, "File is not imported. So selecting file");
            Thread.Sleep(8000);
            commonMethod.fileUpload(driver, selectFile, filePath, "Selecting PDF file");

            Thread.Sleep(5000);

            commonMethod.clickElementByExplicitWait(driver, btnAutoDetectTable, 20, "Clicked autoDetectionButton");

            Thread.Sleep(5000);

            commonMethod.clickElement(driver, extractButton, "Clicked extractButton");
            Thread.Sleep(8000);
            commonMethod.clickElement(driver, btnSubmit, "Clicked Submit");
            Thread.Sleep(8000);
            if (commonMethod.checkElementDisplayed(driver, msgErrorValidation, "text displayed") == true)
            {
                Thread.Sleep(8000);
                commonMethod.clickElement(driver, ddSelectTemplate, "Selected Period Type");
                Thread.Sleep(2000);
                commonMethod.clickElement(driver, ddLstTemplate, "Selected Period Type");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, currency, "Clicked currency");
                Thread.Sleep(2000);
                commonMethod.clickElement(driver, cross, "clicked cross icon");

                Thread.Sleep(5000);
                commonMethod.clickElement(driver, currency, "Click dropdown list");
                Actions actions = new Actions(driver);
                actions.SendKeys(Keys.ArrowDown).Perform();
                actions.SendKeys(Keys.Enter).Perform();
                Thread.Sleep(5000);
                commonMethod.clickElement(driver, btnSubmit, "Clicked Submit");
            }
            else
            {
                System.Console.WriteLine("File Uploaded");
            }
        }

        public void handleFileForVersionComparision(String filePath)
        {
            NetLogger.Log(NetLogger.Severity.Information, "File is not imported. So selecting file");

            Thread.Sleep(8000);
            commonMethod.fileUpload(driver, selectFile, filePath, "Selecting PDF file");

            Thread.Sleep(5000);

            commonMethod.clickElementByExplicitWait(driver, btnAutoDetectTable, 20, "Clicked autoDetectionButton");
            Thread.Sleep(2000);
            setCellPoints("d5", "l10");
            Thread.Sleep(5000);

            commonMethod.clickElement(driver, extractButton, "Clicked extractButton");

            Thread.Sleep(10000);
            commonMethod.clickElement(driver, btnSubmit, "Clicked Submit");

            Thread.Sleep(5000);

            if (commonMethod.checkElementDisplayed(driver, msgErrorValidation, "text displayed") == true)
            {

                Thread.Sleep(10000);
                commonMethod.clickElement(driver, ddSelectTemplate, "click template dropdown ");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, ddLstTemplate, "Select template Type");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, currency, "Clicked currency");

                Thread.Sleep(4000);
                commonMethod.clickElement(driver, cross, "clicked cross icon");

                commonMethod.clickElement(driver, currency, "Click dropdown list");

                commonMethod.clickElementByExplicitWait(driver, leftSectionAdjustIcon, 25, "Clicked leftSectionAdjustIcon");

                Thread.Sleep(8000);
                NetLogger.Log(NetLogger.Severity.Information, "left section clicked.");

                commonMethod.clickElement(driver, headerPropertiesDropdown, "Clicked headerPropertiesDropdown");

                Thread.Sleep(8000);
                commonMethod.clickElement(driver, ddVersionOne, "Clicked on the version dropdown ");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, ddLstVersionReforecast, "Clicked on the version dropdown ");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, ddVersionTwo, "Clicked on the version dropdown ");
                Thread.Sleep(4000);
                commonMethod.clickElement(driver, ddLstVersionBudget, "Clicked on the version dropdown ");
                Thread.Sleep(10000);

                commonMethod.explicitWaitByVisibility(driver, btnSubmit);
                commonMethod.clickElement(driver, btnSubmit, "Clicked Submit");
            }
            else
            {
                System.Console.WriteLine("File Uploaded");
            }
        }
        public void setCellPoints(string start, string end)
        {
            Thread.Sleep(3000);
            IList<IWebElement> elements = driver.FindElements(lstCellTexts);
            elements[0].Click();
            Thread.Sleep(2000);
            elements[0].Clear();
            Thread.Sleep(2000);
            elements[0].SendKeys(start);
            Thread.Sleep(5000);
            elements[1].Click();
            Thread.Sleep(2000);
            elements[1].Clear();
            Thread.Sleep(2000);
            elements[1].SendKeys(end);

        }

        //USED this method instead of above one
        public void handleFileForVersionComparision1(String filePath, String templateName, String attribute_one, String attribute_two)
        {
            NetLogger.Log(NetLogger.Severity.Information, "File is not imported. So selecting file");

            Thread.Sleep(8000);
            commonMethod.fileUpload(driver, selectFile, filePath, "Selecting PDF file");

            Thread.Sleep(5000);

            commonMethod.clickElementByExplicitWait(driver, btnAutoDetectTable, 20, "Clicked autoDetectionButton");
             Thread.Sleep(2000);
            setCellPoints("d5", "l12");
            Thread.Sleep(5000);

            commonMethod.clickElement(driver, extractButton, "Clicked extractButton");
            Thread.Sleep(15000);
            NetLogger.Log(NetLogger.Severity.Information, "**********.");

            Thread.Sleep(10000);
            commonMethod.clickElement(driver, ddSelectTemplate, "click template dropdown ");
            Thread.Sleep(5000);
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", templateName)), "click on " + templateName + " Text");
            Thread.Sleep(4000);
            removeAttributes();
            enterAttributeIntoCell(3, attribute_one + Keys.Enter);
            Thread.Sleep(4000);
            enterAttributeIntoCell(4, attribute_two + Keys.Enter);
            Thread.Sleep(4000);

            commonMethod.clickElementByExplicitWait(driver, leftSectionAdjustIcon, 25, "Clicked leftSectionAdjustIcon");

            Thread.Sleep(8000);
            NetLogger.Log(NetLogger.Severity.Information, "left section clicked.");

            commonMethod.clickElement(driver, headerPropertiesDropdown, "Clicked headerPropertiesDropdown");

            Thread.Sleep(8000);
            commonMethod.clickElement(driver, ddVersionOne, "Clicked on the version dropdown ");
            Thread.Sleep(4000);
            commonMethod.clickElement(driver, ddLstVersionReforecast, "Clicked on the version dropdown ");
            Thread.Sleep(4000);
            commonMethod.clickElement(driver, ddVersionTwo, "Clicked on the version dropdown ");
            Thread.Sleep(4000);
            commonMethod.clickElement(driver, ddLstVersionBudget, "Clicked on the version dropdown ");
            Thread.Sleep(10000);

            commonMethod.explicitWaitByVisibility(driver, btnSubmit);
            commonMethod.clickElement(driver, btnSubmit, "Clicked Submit");

        }
        public void removeAttributes()
        {
              List<String> Attributes = commonMethod.getListElements(driver, lstAttributes, "get");
            try
            {
                while (commonMethod.checkElementDisplayed(driver, attributecell, "check attribute close button"))
                {
                    try
                    {
                        NetLogger.Log(NetLogger.Severity.Information, "displayed removed");
                        commonMethod.mouseHover(driver, attributecell);
                        Thread.Sleep(2000);
                        commonMethod.clickElement(driver, closecell, "Clicked the text in require field");
                        Actions actions = new Actions(driver);
                        actions.MoveByOffset(200, 200).Click().Perform();
                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Error, "Exception occurred: " + e);
                        break; // Exit the loop if there's an exception
                    }

                }
            }

            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Information, "not displayed");

            }
        }

        //only mapping
        public void enterAttributeIntoCell(int index, String text)
        {
            By requiredcel = By.XPath(requiredcell.Replace("${text}", index.ToString()));
            //By requiredcel = By.XPath(("$(//input[contains(@id,'mat-input')])[{index}]"));
            NetLogger.Log(NetLogger.Severity.Information, "entering");
            commonMethod.mouseHover(driver, requiredcel);
            commonMethod.clickElement(driver, requiredcel, "Clicked the text in require field");
            commonMethod.enterKeys(driver, requiredcel, text, "enter the text in require field");
        }


       
        public void clickOnDataTab()
        {
            commonMethod.clickElementByExplicitWait(driver, tabData, 45, "Clicked Data Tab");
        }
        public void clickOnDownloadIcon()
        {
            commonMethod.clickElement(driver, icnDownload, "Clicked Download icon");
        }
        public void clickOnDownloadCurrentFileButton()
        {
            commonMethod.clickElement(driver, btnDownloadCurrentFile, "Clicked Download Current File");
        }
        public void clickOnOkButton()
        {
            commonMethod.clickElement(driver, btnOk, "Clicked Ok Button");
        }
        public void clickOnSubmitDownloadRequestButton()
        {
            commonMethod.clickElement(driver, btnSubmitDownloadRequest, "Clicked Submit Download request Button");
        }

        public void selectBusinessUnit()
        {
            commonMethod.clickElement(driver, ddBusinessUnit, "Selected Business Unit");
        }
        public void clickOnBusinessUnit()
        {
            commonMethod.clickElement(driver, ddLstBusinessUnit, "Selected Business Unit");
        }
        public void selectVersion()
        {
            commonMethod.clickElement(driver, ddVersion, "Selected Version");
        }
        public void selectBudgetVersion()
        {
            commonMethod.clickElement(driver, ddLstVersionBudget, "Clicked on the version dropdown ");
        }

        public void selectVersionOption()
        {
            commonMethod.clickElement(driver, ddLstVersion, "Selected Version");
        }
        public void selectPeriodType()
        {
            commonMethod.clickElement(driver, ddPeriodType, "Selected Period Type");
        }
        public void selectPeriod()
        {
            commonMethod.clickElement(driver, ddLstPeriodType, "Selected Period Type");
        }
        public void selectUnit()
        {
            commonMethod.clickElement(driver, ddUnit, "Selected Period Type");
        }
        public void selectUnitDropdown()
        {
            commonMethod.clickElement(driver, ddLstUnit, "Selected Period Type");
        }
        public void selectCurrency()
        {
            commonMethod.clickElement(driver, ddCurrency, "Selected Period Type");
        }
        public void selectCurrencyOption()
        {
            commonMethod.clickElement(driver, ddCurrencyList, "Selected Period Type");
        }
        public void selectHundredCurrency()
        {
            commonMethod.clickElement(driver, ddHundredCurrencyList, "Selected ddHundredCurrencyList Type");
        }

        public void clickOnApplyButton()
        {
            commonMethod.clickElement(driver, btnApply, "Selected Period Type");
        }
        public void clickOnDeleteIcon()
        {
            commonMethod.clickElement(driver, icnDelete, "Selected Period Type");
        }
        public void clickOnYesButton()
        {
            commonMethod.clickElement(driver, btnYes, "Selected Period Type");
        }
        public void clickSwitchCompanyDropdown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Switch company dropdown started");

            commonMethod.clickElementByExplicitWait(driver, switchCompanyDropdown, 40, "Clicked switchCompanyDropdown");
        }

        public void clickSearchCompany(String companyName)
        {
            commonMethod.enterKeys(driver, searchCompany, companyName, "Enter " + companyName + " in searchCompany");

            Thread.Sleep(2000);

        }
        public String getFinancialsText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFinancials);
            return commonMethod.getElementText(driver, lblFinancials, "Get created company");

        }
        public String getQualiitativeAnalysisText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblQualitativeAnalysis);
            return commonMethod.getElementText(driver, lblQualitativeAnalysis, " in searchCompany");

        }
        public String getCaptableText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCaptable);
            return commonMethod.getElementText(driver, lblCaptable, " in searchCompany");

        }
        public String getTransactionsText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTransactions);
            return commonMethod.getElementText(driver, lblTransactions, " in searchCompany");
        }
        public String getSecuritiesText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSecurities);
            return commonMethod.getElementText(driver, lblSecurities, " in searchCompany");
        }
        public String getSuccessPopupText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSuccessPopup);
            return commonMethod.getElementText(driver, lblSuccessPopup, " in searchCompany");
        }
        public String getBusinessUnitText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBusinessUnit);
            return commonMethod.getElementText(driver, lblBusinessUnit, " in searchCompany");
        }

        public List<String> getViewElements()
        {
            commonMethod.explicitWaitByVisibility(driver, lstVersion);
            return commonMethod.getListElements(driver, lstVersion, "Get view list elements");
        }

        public Boolean isListDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lstVersion);
            return commonMethod.checkElementDisplayed(driver, lstVersion, "Get view list elements");
        }
        public Boolean isTableDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, table);
            return commonMethod.checkElementDisplayed(driver, table, "Get view list elements");
        }
        public String getDeleteText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDelete);
            return commonMethod.getElementText(driver, lblDelete, "Get view list elements");
        }
        public String getDeleteFilePopupText()
        {
            commonMethod.explicitWaitByVisibility(driver, msgDeleteFilePopup);
            return commonMethod.getElementText(driver, msgDeleteFilePopup, "Get view list elements");
        }
        public void clickOnPeriodAnnualType()
        {
            commonMethod.clickElement(driver, ddLstPeriodAnnualType, "Selected Period Annual Type");
        }

        public String getFirstCellValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFirstCellValue);
            return commonMethod.getElementText(driver, lblFirstCellValue, "Get First Cell Value Text");
        }

        public String getSecondCellValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSecondCellValue);
            return commonMethod.getElementText(driver, lblSecondCellValue, "Get Second Cell Value Text");
        }

        public String getThirdCellValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblThirdCellValue);
            return commonMethod.getElementText(driver, lblThirdCellValue, "Get Third Cell Value Text");
        }

        public String getFourthCellValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFourthCellValue);
            return commonMethod.getElementText(driver, lblFourthCellValue, "Get Fourth Cell Value Text");
        }

        public void clickOnTemplateAttributes()
        {
            commonMethod.clickElement(driver, txtAttribute, "Selected Template Attribute");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, lblAttributeOption, "Selected Template Attribute option");
        }

        public String getAnnualValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAnnualValue);
            return commonMethod.getElementText(driver, lblAnnualValue, "Get Annual Cell Value Text");
        }

        public void clickOnAttribute(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)));
            commonMethod.mouseHover(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)));
            Thread.Sleep(10000);
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }

        public void selectAttribute(String strAttribute)
        {
            commonMethod.explicitWaitByVisibility(driver, lstTemplateAttributes);
            commonMethod.clickElementsByMatchingText(driver, lstTemplateAttributes, strAttribute, "click");
        }
        public string getMappedAttribute(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblMappedAttribute.Replace("${text}", buttonName)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)), "get " + buttonName + " Text");
        }
        
    }
}
