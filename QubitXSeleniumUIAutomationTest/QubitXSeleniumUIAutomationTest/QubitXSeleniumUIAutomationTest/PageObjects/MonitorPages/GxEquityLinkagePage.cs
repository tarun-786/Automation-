using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxEquityLinkagePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxEquityLinkagePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private String lblCommonDivText = "//div[contains(text(),'${text}')]";

        private String lblCommonLabelText = "//label[contains(text(),'${text}')]";

        private By imgDownload = By.XPath("//img[contains(@src,'/downloadicon')]");

        private By imgZoom = By.XPath("//img[contains(@src,'/zoom-check')]");

        private By imgEye = By.XPath("//img[contains(@src,'/eye-check.svg')]");

        private By imgHighlight = By.XPath("//img[@src='./imgs/highlight.svg']");

        private By imgPlus = By.XPath("//img[@src='./imgs/plus.svg']");

        private By imgSettings = By.XPath("//img[@src='./imgs/settings-2.svg']");

        private By imgTrueUp = By.XPath("//img[@src='./imgs/trueup.svg']");

        private By imgVersionsComaparision = By.XPath("//img[@src='./imgs/versions-cmparision.svg']");

        private By lblHomeTab = By.XPath("//li[@class='home-tab']");

        private By lblFundName = By.XPath("//p[text()='Automation']");

        private By icnFilter = By.XPath("(//th[@class='e-headercell e-fltr-icon e-mousepointer'])[4]/div/following-sibling::div[@class='e-filtermenudiv e-icons e-icon-filter']");

        private By txtFilterNameField = By.XPath("//input[@class='e-searchinput e-input']");

        private By icnEllipsis = By.XPath("//i[@class='fas fa-ellipsis-v ellipsis-icon']");

        private By icnEdit = By.XPath("//i[@class='fa fa-edit action-icon icon-active ng-star-inserted']");

        private By btnNext = By.XPath("//button[@class='btn next-btn grey-background grey-font-color ng-star-inserted']");

        private By btnEnabledNext = By.XPath("//button[@class='btn next-btn ng-star-inserted primary-bg-color white-font-color']");

        private By drpTemplate = By.XPath("//span[@class='e-input-group-icon e-ddl-icon e-search-icon']");

        private By btnAddData = By.XPath("//div[@class='large primary']");

        private By txtCompanyCode = By.XPath("//input[@placeholder='Company code']");

        private By txtShortDecripition = By.XPath("//span[text()='Short Description']/following::textarea");

        private By txtDecription = By.XPath("//span[text()='Description']/following::textarea");

        private By txtWebsite = By.XPath("//input[@placeholder='Website']");

        private By icnCalender = By.XPath("//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right']");

        private By icnYear = By.XPath("(//div[@class='small tertiary'])[2]");

        private By drpMonth = By.XPath("(//div[@class='small tertiary'])[1]");

        private By txtIndustry = By.XPath("//div[text()=' INDUSTRY ']/following-sibling::div/div/p-autocomplete/div/input");

        private By txtGeography = By.XPath("//div[text()=' GEOGRAPHY ']/parent::div/child::div[contains(@class,'topdropdown geography autocompleteDropdown')]/p-autocomplete/div/input");

        private By drpFiscalYearEnd = By.XPath("(//div[@class='topdropdown yearDropdown'])[1]");

        private By drpCurrency = By.XPath("(//div[@class='topdropdown yearDropdown'])[2]");

        private By drpUnits = By.XPath("//div[text()=' Select ']");

        private By drpInvestmentMonth = By.XPath("//span[text()=' December ']");

        private By btnOk = By.XPath("//div[@class='primary small']");

        private By btnPrtFolioOk = By.XPath("//button[@class='e-control e-btn e-lib e-primary e-flat']");

        private By btnFetchFromGx = By.XPath("//span[text()=' Fetch from Gx ']");

        private By btnPrevious = By.XPath("//button[@class='btn prev-btn primary-bg-color white-font-color']");

        private By lblHeader = By.XPath("//div[@class='question-header']");

        private By btnValuationNext = By.XPath("//button[@class='btn next-btn ng-star-inserted grey-background grey-font-color']");

        private By icnBell = By.XPath("//i[@class='far fa-bell']/parent::span");

        private By lblBar = By.CssSelector("tspan[class='highcharts-text-outline']");

        private By lblNavBar = By.CssSelector("g[class='highcharts-label highcharts-data-label highcharts-data-label-color-undefined']:nth-of-type(1)");

        private By lblAddingValuationDate = By.XPath("//h3[text()='Adding a Valuation Date']");

        private By txtVersion = By.XPath("//input[@id='mat-input-2']");

        private By txtRolloverVersion = By.XPath("(//input[@type='text'])[last()]");

        private By icnSatartDateCalender = By.XPath("(//button[@aria-label='Open calendar'])[2]");

        private By icnCalenderRow = By.XPath("//div[@class='mat-calendar-arrow']");

        private By icnLeft = By.XPath("//button[@class='mat-calendar-previous-button mat-icon-button mat-button-base']");

        private String lblCommonAText = "//a[contains(text(),'${text}')]";

        private By imgLock = By.XPath("//img[@class='lock-button ng-star-inserted']");

        private By lblForm = By.XPath("//a[text()=' Form ']");

        private String lblCommonPText = "//p[contains(text(),'${text}')]";

        private By icnMenu = By.XPath("//button[contains(@class,'mat-icon-button mat-button-base ng-star-inserted')]");

        private By lblEquity = By.XPath("//p[text()='Equity ']");
        private By lblDec = By.XPath("(//td[@class='mat-calendar-body-cell ng-star-inserted'])[last()]");
        private By lblDec31 = By.XPath("//td//div[contains(text(),'31')]");

        public String getDivText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public Boolean isDownloadIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgDownload);
            return commonMethod.checkElementDisplayed(driver, imgDownload, "Download Icon is displayed");
        }
        public Boolean isZoomIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgZoom);
            return commonMethod.checkElementDisplayed(driver, imgZoom, "Zoom Icon is displayed");
        }
        public Boolean isEyeIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgEye);
            return commonMethod.checkElementDisplayed(driver, imgEye, "Eye Icon is displayed");
        }
        public Boolean isHighlightIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgHighlight);
            return commonMethod.checkElementDisplayed(driver, imgHighlight, "Highlight Icon is displayed");
        }
        public Boolean isPlusIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgPlus);
            return commonMethod.checkElementDisplayed(driver, imgPlus, "Plus Icon is displayed");
        }
        public Boolean isSettingsIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgSettings);
            return commonMethod.checkElementDisplayed(driver, imgSettings, "Settings Icon is displayed");
        }
        public Boolean isTrueUpIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgTrueUp);
            return commonMethod.checkElementDisplayed(driver, imgTrueUp, "TrueUp Icon is displayed");
        }
        public Boolean isVersionsComaparisionIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgVersionsComaparision);
            return commonMethod.checkElementDisplayed(driver, imgVersionsComaparision, "VersionsComaparision Icon is displayed");
        }
        public String getLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonLabelText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public void clickOnHomeTab()
        {
            commonMethod.explicitWaitByVisibility(driver, lblHomeTab);
            commonMethod.clickElement(driver, lblHomeTab, "Clicked home tab");
        }
        public void clickOnFundName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFundName);
            commonMethod.clickElement(driver, lblFundName, "Clicked Fund name ");
        }
        public void clickOnFiltersIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnFilter);
            commonMethod.clickElement(driver, icnFilter, "Clicked Filter icon ");
        }
        public void enterSearchName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFilterNameField);
            commonMethod.enterKeys(driver, txtFilterNameField, text, "Entered search name");
        }
        public Boolean isEllipsisIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEllipsis);
            return commonMethod.checkElementDisplayed(driver, icnEllipsis, "Ellipsis Icon is displayed");
        }
        public void clickOnEllipsisIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEllipsis);
            commonMethod.clickElement(driver, icnEllipsis, "Clicked Ellipsis icon ");
        }
        public Boolean isEditIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEdit);
            return commonMethod.checkElementDisplayed(driver, icnEdit, "Edit Icon is displayed");
        }
        public void clickOnEditIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEdit);
            commonMethod.clickElement(driver, icnEdit, "Clicked Edit icon ");
        }
        public void clickOnNextButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnEnabledNext);
            commonMethod.clickElement(driver, btnEnabledNext, "Clicked Next button ");
        }
        public Boolean isNextButtonEnabled()
        {
            commonMethod.scrollToElement(driver, btnNext, "next button");
            commonMethod.explicitWaitByVisibility(driver, btnNext);
            return commonMethod.checkElementEnabled(driver, btnNext, "Next button is Enabled");
        }

        public Boolean isValuationNextButtonEnabled()
        {
            //commonMethod.scrollToElement(driver, btnNext, "next button");
            commonMethod.explicitWaitByVisibility(driver, btnValuationNext);
            return commonMethod.checkElementEnabled(driver, btnValuationNext, "Next button is Enabled");
        }

        public Boolean isValuationNextButtonDisabled()
        {
            //commonMethod.scrollToElement(driver, btnNext, "next button");
            commonMethod.explicitWaitByVisibility(driver, btnValuationNext);
            return commonMethod.checkElementEnabled(driver, btnValuationNext, "Next button is Enabled");
        }

        public Boolean isEnabledNextButtonEnabled()
        {
            commonMethod.scrollToElement(driver, btnEnabledNext, "next button");
            commonMethod.explicitWaitByVisibility(driver, btnEnabledNext);
            return commonMethod.checkElementEnabled(driver, btnEnabledNext, "Next button is Enabled");
        }
        public void clickOnTemplateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpTemplate);
            commonMethod.clickElement(driver, drpTemplate, "Clicked Template Dropdown ");
        }
        public void clickOnAddDataButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddData);
            commonMethod.clickElement(driver, btnAddData, "Clicked Add Data Button");
        }
        public void enterCompanyCode(String textCompanyCode)
        {
            commonMethod.explicitWaitByVisibility(driver, txtCompanyCode);
            commonMethod.enterKeys(driver, txtCompanyCode, textCompanyCode, "Entered Company Code");
        }
        public void enterShortDecripition(String textShortDecription)
        {
            commonMethod.explicitWaitByVisibility(driver, txtShortDecripition);
            commonMethod.enterKeys(driver, txtShortDecripition, textShortDecription, "Entered Short Decripition");
        }
        public void enterDecripition(String textDecription)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDecription);
            commonMethod.enterKeys(driver, txtDecription, textDecription, "Entered Decripition");
        }
        public void enterWebsite(String textWebsite)
        {
            commonMethod.explicitWaitByVisibility(driver, txtWebsite);
            commonMethod.enterKeys(driver, txtWebsite, textWebsite, "Entered Website");
        }
        public void clickOnCalenderIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCalender);
            commonMethod.clickElement(driver, icnCalender, "Clicked Calender Icon");
            commonMethod.clickElement(driver, icnYear, "Clicked Year");
        }
        public void clickOnMonthDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMonth);
            commonMethod.clickElement(driver, drpMonth, "Clicked Month dropdown");
        }
        public void enterIndustry(String textIndustry)
        {
            commonMethod.explicitWaitByVisibility(driver, txtIndustry);
            commonMethod.enterKeys(driver, txtIndustry, textIndustry, "Entered Industry");
        }
        public void enterGeography(String textGeography)
        {
            commonMethod.explicitWaitByVisibility(driver, txtGeography);
            commonMethod.enterKeys(driver, txtGeography, textGeography, "Entered Geography");
        }
        public void clickOnFiscalYearEndDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFiscalYearEnd);
            commonMethod.clickElement(driver, drpFiscalYearEnd, "Clicked Fiscal Year End dropdown");
        }
        public void clickOnCurrencyDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpCurrency);
            commonMethod.clickElement(driver, drpCurrency, "Clicked Currency dropdown");
        }
        public void clickOnUnitsDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpUnits);
            commonMethod.clickElement(driver, drpUnits, "Clicked Units dropdown");
        }

        public void selectInvestmentMonth()
        {
            commonMethod.scrollToBottom(driver, " December ");
            commonMethod.explicitWaitByVisibility(driver, drpInvestmentMonth);
            commonMethod.clickElement(driver, drpInvestmentMonth, "Clicked investment month");
        }

        public void clickOnOkButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnOk);
            commonMethod.clickElement(driver, btnOk, "Clicked Ok Button");
        }
        public void clickOnPortfolioOkButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnPrtFolioOk);
            commonMethod.clickElement(driver, btnPrtFolioOk, "Clicked Ok Button");
        }
        public void clickOnFetchFromGxButton()
        {
            commonMethod.scrollToElement(driver, btnFetchFromGx, "next button");
            commonMethod.scrollToElement(driver, lblHeader, "next button");
            //driver.Navigate().GoToUrl(btnFetchFromGx);
            /*var e = driver.FindElement(By.XPath("//span[text()=' Fetch from Gx ']"));
            ((IJavaScriptExecutor)driver)
            .ExecuteScript("arguments[0].scrollIntoView(true);", e);*/
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("window.scrollTo(0, 0)");
            var element = driver.FindElement(By.XPath("//span[text()=' Fetch from Gx ']"));
            Actions actions = new Actions(driver);
            actions.MoveToElement(element);
            actions.Perform();
            commonMethod.explicitWaitByVisibility(driver, btnFetchFromGx);

            commonMethod.clickElement(driver, btnFetchFromGx, "Next button is Enabled");
        }
        public Boolean isPreviousButtonDisplayed()
        {
            commonMethod.scrollToElement(driver, btnPrevious, "previous button");
            commonMethod.explicitWaitByVisibility(driver, btnPrevious);
            return commonMethod.checkElementEnabled(driver, btnPrevious, "previous button");
        }
        public void clickOnBellIcon()
        {
            commonMethod.clickElement(driver, icnBell, "Clicked bell icon ");
            //commonMethod.clickElement(driver, icnBell, "Clicked bell icon ");
        }
        public Boolean isNavigationBarDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBar);
            return commonMethod.checkElementEnabled(driver, lblBar, "Navigation bar displayed");
        }
        public Boolean isAddingValuationDateDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAddingValuationDate);
            return commonMethod.checkElementDisplayed(driver, lblAddingValuationDate, "Adding Valuation Date displayed");
        }
        public void enterVersion(String textWebsite)
        {
            //commonMethod.explicitWaitByVisibility(driver, txtVersion);
            commonMethod.clickElement(driver, txtVersion, "click vesion");
            commonMethod.clearText(driver, txtVersion, "clear vesion");
            commonMethod.enterKeys(driver, txtVersion, textWebsite, "Entered Version");
        }
        public void enterRolloverVersion(String textWebsite)
        {
            //commonMethod.explicitWaitByVisibility(driver, txtVersion);
            commonMethod.clickElement(driver, txtRolloverVersion, "click vesion");
            commonMethod.clearText(driver, txtRolloverVersion, "clear vesion");
            commonMethod.enterKeys(driver, txtRolloverVersion, textWebsite, "Entered Version");
        }
        public void clickOnCalender()
        {
            commonMethod.explicitWaitByVisibility(driver, icnSatartDateCalender);
            commonMethod.clickElement(driver, icnSatartDateCalender, "click Calender");
            commonMethod.clickElement(driver, icnCalenderRow, "click Calender row");
        }
        public void clickOnLeftIconCalender()
        {
            commonMethod.explicitWaitByVisibility(driver, icnLeft);
            commonMethod.clickElement(driver, icnLeft, "click left Calender");
        }
        public void clickOnNavBar()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBar);
            commonMethod.clickElement(driver, lblBar, "clicked Nav Bar");
        }
        public void clickOnRolloverNavBar()
        {
            commonMethod.explicitWaitByVisibility(driver, lblNavBar);
            commonMethod.clickElement(driver, lblNavBar, "clicked Nav Bar");
        }
        public String getAText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonAText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonAText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public void clickOnLockImage()
        {
            commonMethod.explicitWaitByVisibility(driver, imgLock);
            commonMethod.clickElement(driver, imgLock, "clicked Lock img");
        }
        public void clickOnFormTab()
        {
            commonMethod.explicitWaitByVisibility(driver, lblForm);
            commonMethod.clickElement(driver, lblForm, "clicked Form Tab");
        }
        public String getPText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonPText.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonPText.Replace("${text}", text)), "Get " + text + " Text");
        }
        public void clickOnMenu()
        {
            commonMethod.explicitWaitByVisibility(driver, icnMenu);
            commonMethod.clickElement(driver, icnMenu, "clicked Menu Icon");
        }
        public void clickOnEquityLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEquity);
            commonMethod.clickElement(driver, lblEquity, "clicked Equity Label");
        }
        public void clickOnDecLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDec);
            commonMethod.clickElement(driver, lblDec, "clicked clickOnDecLabel Label");
        }
        public void clickOnDec31Label()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDec31);
            commonMethod.clickElement(driver, lblDec31, "clicked clickOnDecLabel Label");
        }
    }
}
