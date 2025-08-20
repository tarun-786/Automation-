
using OpenQA.Selenium;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class ValueConclusionPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();



        public ValueConclusionPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //  private By rdoDCFName = By.XPath("(//div[@class='p-radiobutton-box'])[last()]");
        private By rdoDCFName = By.XPath("(//span[@class='p-inputswitch-slider'])[last()]/parent::div");
        private By btnRefresh = By.XPath("//button[text()='Refresh']");
        private By lblValuationSummary = By.XPath("//a[text()=' Valuation Summary ']");
        private By drpEnterpriseValueBasedSystem = By.XPath("(//div[@class='mat-form-field-flex'])[2]");
        private By valuationSummary = By.XPath("//a[contains(text(),'Valuation Summary')]");
        private By lblValue = By.XPath("(//div[@class='col rightAlign'])[2]/span");
        private By lblValuation = By.XPath("//a[text()=' Valuation ']");
        // private By iconDelete = By.XPath("(//i[@class='pi pi-trash'])[last()]");
        //ypdating this
        private By iconDelete = By.XPath("(//span[@class='icon ng-star-inserted']/i[@class='pi pi-ellipsis-v'])[last()]");
        private By iconEdit = By.XPath("(//i[@class='pi pi-pencil'])[last()]");

        private By lblDelete = By.XPath("//span[text()='Are you sure you want to delete row?']");

        private By deleteInputBox = By.XPath("//p[contains(text(),'This action cannot be reverted. Please proceed with caution.')]/following::input");

        private By btnYes = By.XPath("//button[contains(text(),'Yes, Delete')]");
        private By msgDeleted = By.XPath("//div[text()='Row deleted!']");
        private By btnCreateANewDcf = By.XPath("//button[@class='p-ripple p-element p-button p-component p-disabled']");
        private By iconDisabledDelete = By.XPath("(//span[@class='p-element icon disabled'])[1]");
        private By iconPencil = By.XPath("(//i[@class='pi pi-pencil']/parent::span)[1]");
        private By lblCreateDcfFiscalYear = By.XPath("//span[contains(text(),'Valuation Date')]/following::p[1]");
        private By drpPeriod = By.XPath("//label[contains(text(),'Period')]/following::div[@aria-label='dropdown trigger']");
        private By drpPeriodOption = By.XPath("//li[@aria-label='Monthly']");
        private By txtMonthlyPeriod = By.XPath("//span[contains(text(),'Monthly')]");
        private By txtAnnualPeriod = By.XPath("//span[contains(text(),'Annual')]");

        //private By drpLifeOfProject = By.XPath("//label[text()='Life of Project']/parent::div/p-dropdown/div/span/following-sibling::div");
        //changed xpath of drpLifeOfProject
        private By drpLifeOfProject = By.XPath("//span[@class='p-element p-dropdown-label p-inputtext ng-star-inserted'][@aria-label='[object Object]']");
        //private By lblfinite = By.XPath("//span[text()='Finite']/parent::li");
        //changed xpath becaue span tag is no more present
        private By lblfinite = By.XPath("//li[@class='p-ripple p-element p-dropdown-item p-highlight p-focus']");
        //private By lblIndefinite = By.XPath("//span[text()='Indefinite']/parent::li");
        //changed xpath because span tag does not exist anymore
        private By lblIndefinite = By.XPath("//li[@class='p-ripple p-element p-dropdown-item']");


        private By btnCreateDCF = By.XPath("//span[text()='Create DCF']");
        private By lblTitleSection = By.XPath("//div[@class='title_section']/h1");
        private By lblPeriod = By.XPath("//div[@class='p-element period_type_section']/span[@class='line_item_prop_value']");
        private By lblFiscalYear = By.XPath("(//span[@class='valuation-date ng-star-inserted'])[1]");
        private By lblSelectCell = By.XPath("//span[text()='Select a cell']");

        private By lblFX = By.XPath("//span[text()='Select a cell']/following::img");


        //updating xpath
       // private By iconChevron = By.XPath("//chevrondownicon[@class='p-element p-icon-wrapper ng-star-inserted']");
       private By iconChevron = By.XPath("(//chevrondownicon[@class='p-element p-icon-wrapper ng-star-inserted'])[2]");

        private By paginationRange = By.XPath("(//span[contains(text(),'50')])[last()]");

        private By lblEntries = By.XPath("(//span[@class='p-paginator-pages ng-star-inserted']/button)[last()]");

        private By lblLastPage = By.XPath("//button[@aria-label='Last Page']");

        private By checkPagination = By.XPath("//button[@aria-label='2']");

       // private By rdolast = By.XPath("(//div[@class='p-radiobutton-box'])[last()]");
        private By rdolast = By.XPath("(//div[@class='p-inputswitch p-component']/span)[last()]");
        private By msgRefresh = By.XPath("//div[@class='mat-dialog-content']/descendant::p");
        private By btnOk = By.XPath("//span[text()='Ok']");
        private By btnCreateAnewDcf = By.XPath("//span[text()='Create a new DCF']");

        //change xpath
        //private By dcfPageListTxt = By.XPath("//h2[text()='Discounted Cash Flow']");
        private By dcfPageListTxt = By.XPath("//h2[normalize-space()='Discounted Cashflows']");

        private By defaultPhaseSet = By.XPath("(//span[contains(text(),'Default Phase Set')])[3]");
        //adding
        private By btnOutsideTable = By.XPath("//h2[normalize-space()='Discounted Cashflows']");
        private By valuesPresent = By.XPath("//span[@class='p-element ng-star-inserted']");
        public void clickOnDCFNameRadioButton()
        {

            commonMethod.scrollToElement(driver, rdoDCFName, "scrolling to this button");
            commonMethod.explicitWaitByVisibility(driver, rdoDCFName);
            commonMethod.mouseHover(driver, rdoDCFName);
            commonMethod.clickElement(driver, rdoDCFName, "Clicked Custom Checkbox");
        }

        public void clickOnRefreshButton()
        {
            driver.SwitchTo().DefaultContent();
            commonMethod.explicitWaitByVisibility(driver, btnRefresh);
            commonMethod.clickElement(driver, btnRefresh, "Clicked Refresh Button");
        }

        public void clickOnValuationSummaryTab()
        {
            commonMethod.explicitWaitByVisibility(driver, lblValuationSummary);
            commonMethod.clickElement(driver, lblValuationSummary, "Clicked Valuation Summary tab");
        }

        public void clickOnValuationSummary()
        {
            commonMethod.explicitWaitByVisibility(driver, valuationSummary);
            commonMethod.clickElement(driver, valuationSummary, "Clicked valuation Summary tab");
        }

        public String getValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblValue);
            return commonMethod.getElementText(driver, lblValue, " get Value Text");
        }

        public void clickOnValuationTab()
        {
            commonMethod.explicitWaitByVisibility(driver, lblValuation);
            commonMethod.clickElement(driver, lblValuation, "Clicked Valuation tab");
        }

        public void clickOnThreeDotMoreOptions()
        {
            commonMethod.scrollToElement(driver, iconDelete,"Scroll to this element ");
            commonMethod.explicitWaitByVisibility(driver, iconDelete);
            commonMethod.clickOnElement(driver, iconDelete, "Clicked Delete Icon");
        }

        public void clickOnEditIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, iconEdit);
            commonMethod.clickElement(driver, iconEdit, "Clicked Edit Icon");
        }

        public String getDCFListPageText()
        {
            commonMethod.fluentWaitByVisibility(driver, dcfPageListTxt);
            return commonMethod.getElementText(driver, dcfPageListTxt, " get DCF List Page Text");
        }

        public Boolean isDeleteIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDelete);
            return commonMethod.checkElementEnabled(driver, lblDelete, "is Delete Icon Displayed");

        }

        public void clickOnYesButton()
        {


            commonMethod.explicitWaitByVisibility(driver, deleteInputBox);

            commonMethod.enterKeys(driver, deleteInputBox, "Confirm", "Entered Confirm in delete alert box");

            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, btnYes);
            commonMethod.clickElement(driver, btnYes, "Clicked Yes Button");
        }

        public String getDeletedToastText()
        {
            commonMethod.fluentWaitByVisibility(driver, msgDeleted);
            return commonMethod.getElementText(driver, msgDeleted, " get Deleted Toast Text");
        }

        public Boolean isCreateANewDcfDisabled()
        {


            commonMethod.explicitWaitByVisibility(driver, btnCreateANewDcf);

            return commonMethod.checkElementEnabled(driver, btnCreateANewDcf, "is Create A New Dcf Enabled");

        }

        public Boolean isPencilIconPresent()
        {
            //commonMethod.explicitWaitByVisibility(driver, iconPencil);

            return commonMethod.checkElementPresent(driver, iconPencil, "is Pencil Icon Enabled");

        }


        public void switchedToIframe()
        {

      
            driver.SwitchTo().Frame("iframe");


        }


        public void switchedToWindowByIndex(int index)
        {


            driver.SwitchTo().Window(driver.WindowHandles[index]);


        }


        public void switchedToDefaultContent()
        {


            driver.SwitchTo().DefaultContent();


        }

        public Boolean isDeleteIconPresent()
        {
            //commonMethod.explicitWaitByVisibility(driver, iconDisabledDelete);
            return commonMethod.checkElementPresent(driver, iconDisabledDelete, "is icon Disabled Delete Enabled");

        }

        public String getCreateDcfFiscalYearText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblCreateDcfFiscalYear);
            String fiscalYear = commonMethod.getElementText(driver, lblCreateDcfFiscalYear, " get Create Dcf Fiscal Year Text");
            String[] fisYear = fiscalYear.Split(' ');
            String year = fisYear[2];
            return year;
        }

        public void selectMonthlyPeriod()
        {
            commonMethod.explicitWaitByVisibility(driver, drpPeriod);
            commonMethod.clickElement(driver, drpPeriod, "Clicked period dropdown");
            commonMethod.clickElement(driver, drpPeriodOption, "Clicked Monthly period option");
        }

        public String getMonthlyPeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtMonthlyPeriod);
            return commonMethod.getElementText(driver, txtMonthlyPeriod, " get Monthly Period Text");
        }


        public String getAnnualPeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtAnnualPeriod);
            return commonMethod.getElementText(driver, txtAnnualPeriod, " get Annual Period Text");
        }

        public void clickOnLifeOfProject()
        {
            commonMethod.explicitWaitByVisibility(driver, drpLifeOfProject);
            commonMethod.clickElement(driver, drpLifeOfProject, "Clicked Life Of Project");
            Thread.Sleep(2000);

        }

        public bool validateIsfinitePresent()
        {

            return commonMethod.checkElementPresent(driver, lblfinite, "Is Finite Present");

        }

        public bool validateIsIndefinitePresent()
        {

            return commonMethod.checkElementPresent(driver, lblIndefinite, "Is Indefinite Present");

        }

        public void selectLifeOfProject()
        {

            commonMethod.clickElement(driver, lblfinite, "Clicked Finite");
        }

        public Boolean isCreateDCFEnabled()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCreateDCF);
            return commonMethod.checkElementEnabled(driver, btnCreateDCF, "is Create DCF button Enabled");

        }

        public String getTitleSectionText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblTitleSection);
            return commonMethod.getElementText(driver, lblTitleSection, " get Title Section Text");
        }

        public Boolean isMonthlyNameDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTitleSection);
            return commonMethod.checkElementDisplayed(driver, lblTitleSection, "is Company Name Displayed");
        }

        public String getPeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPeriod);
            return commonMethod.getElementText(driver, lblPeriod, " get Title Section Text");
        }

        public String getFiscalYearText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblFiscalYear);
            String fiscalYear = commonMethod.getElementText(driver, lblFiscalYear, " get Create Dcf Fiscal Year Text");
            string[] fisYear = fiscalYear.Split(' ');
            String year = fisYear[2];
            return year;
        }

        public void clickOnEntries()
        {

            commonMethod.explicitWaitByVisibility(driver, iconChevron);
            commonMethod.clickElement(driver, iconChevron, "Clicked iconChevron");

            commonMethod.scrollToElement(driver, paginationRange,"Scrolling to pagination range");
            commonMethod.explicitWaitByVisibility(driver, paginationRange);
            commonMethod.clickElement(driver, paginationRange, "Clicked Pagination Range");


            if (commonMethod.checkElementPresent(driver, checkPagination, "Is Pagination Present"))
            {

                commonMethod.clickElement(driver, lblLastPage, "Clicked Last Page");


            }
            else
            {
                commonMethod.explicitWaitByVisibility(driver, lblEntries);
                commonMethod.clickElement(driver, lblEntries, "Clicked Last Page");
            }

        }

        public void clickOnLastRadioButton()
        {
            commonMethod.scrollToElement(driver, rdolast,"Scrolling to the last dcf created");
            commonMethod.explicitWaitByVisibility(driver, rdolast);
            commonMethod.mouseHover(driver, rdolast);
            commonMethod.clickElement(driver, rdolast, "Clicked Last Radio Button");
        }

        public String getRefreshToastText()
        {
            commonMethod.fluentWaitByVisibility(driver, msgRefresh);
            return commonMethod.getElementText(driver, msgRefresh, " get Refresh Toast Text");
        }

        public void clickOnOkButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnOk);
            commonMethod.clickElement(driver, btnOk, "Clicked Ok Button");
            driver.SwitchTo().Frame("iframe");
        }

        public Boolean isCreateAnewDcfButtonDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCreateAnewDcf);
            return commonMethod.checkElementEnabled(driver, btnCreateAnewDcf, "is Create A new Dcf Button Displayed");

        }

        public void clickOnDefaultPhaseSet()
        {
            commonMethod.clickElement(driver, defaultPhaseSet, "Clicked Defualt Phase Set");
        }
        //adding 
        public void clickOutsideTheTable()
        {
            commonMethod.clickElement(driver, btnOutsideTable, "Clicking outside the table for canceluing delete optiob");
        }
        public void checkValuesPresentBeforeRefreshing()
        {
            commonMethod.explicitWaitByVisibility(driver, valuesPresent);
        }
        public void waitForEntriesToBeVisible()
        {
            commonMethod.fluentWaitByVisibility(driver, iconChevron);
         
        }

    }

}
