using System.ComponentModel.Design;
using System.Drawing;
using AventStack.ExtentReports.Model;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class SchedulePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public SchedulePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Attributes Table:-

        //updating xpath
      //  private By calanderButton1 = By.XPath("//label[text() = 'Start Date']/following-sibling:: p-calendar/span/button");
        private By calanderButton1 = By.XPath("//label[normalize-space() = 'Start Date']/parent::div/following-sibling:: p-calendar/span/button");

        /*        private By button = By.XPath("//div[@class = 'products']/a[@class = 'product ng-star-inserted']");
        private By fundCard = By.XPath("//p[text() = 'Manthan 17']");
        private By rCurrency = By.XPath("(//span[text() = 'Manthan Automation 1'])[1]");
        private By dotButton = By.XPath("//span[@id = 'toggleMenu']");
        private By valuationDatesButton = By.XPath("//button[@class = 'dropdown-item btn']");
        private By binocular = By.XPath("//i[@class = 'fas fa-binoculars action-icon icon-active ng-star-inserted']");
        private By lockImage1 = By.XPath("//img[@class = 'lock-button ng-star-inserted']");
        private By valuationTab = By.XPath("//a[text() = ' Valuation ']");
        private By DCFbutton = By.XPath("//button[@class = 'p-ripple p-element p-button p-component']");
        private By startTableButton = By.XPath("// button[@class= 'p-ripple p-element p-button p-component p-button-outlined p-button-secondary']");
        private By valuationDate = By.XPath("//p[@class = 'desc']");
        private By calanderButton2 = By.XPath("//label[text() = 'End Date']/following-sibling:: p-calendar/span/button");
        private By yearClick = By.XPath("//button[contains(@class, 'p-datepicker-year p-link')]");
        private By backButton = By.XPath("//button[@aria-label = 'Previous Decade']");
        private By nextButton = By.XPath("//button[@aria-label = 'Next Decade']");
        private By submitButton = By.XPath("//button[@class = 'p-ripple p-element p-button p-component submit-button']");
        ////button[@class = 'p-ripple p-element p-button p-component']
        private By headerText = By.XPath("//th[2]");
        private By mainElementClick = By.XPath("main");*/

        private By errorNotification = By.XPath("//div[text() = 'Start Date can only be a Fiscal Year Month End date']");

        private By clickOnAddButton = By.XPath("//button[contains(@class, 'p-button p-component add-line-item-btn' )]");
        private By inputBox = By.XPath("//input[contains(@class, 'p-inputtext p-component')]");
        private By SubmitButton = By.XPath("//button[text() = 'Create New']");
        private By hoverOnDiv = By.XPath("//tr[5]/descendant::p-celleditor/div");
        //updating
        //private By clickOnImage = By.XPath("//tr[5]/descendant::img[2]");
        private String clickOnImage = "//tr[${text}]/descendant::img[2]";
        //update
        // private By particularsName = By.XPath("//p[text() = 'date type 1']");
        private By particularsName = By.XPath("//p[text()='date type 1']");
        private By slideText = By.XPath("//h5[text() = 'Row Level Property']");
        private By Dropdown = By.XPath("//div[@id = 'BV']");
        //updating
        //private By saveButton = By.XPath("//button/span[text() = 'Save']");
        private By saveButton = By.XPath("//button/span[text() = 'Submit']");

        private By closeBuutton = By.XPath("//button[@data-pc-group-section = 'iconcontainer']");
        private By configureButton = By.XPath("//button/span[text() = 'Configure Cashflow']");
        private By checkboxButton = By.XPath("//div/div[@class = 'p-checkbox-box']");
        private By clickOnPhaseDropdownBox = By.XPath("(//span[@role = 'combobox'])[9]");
        //private By yearInfoReturn = By.XPath("//tr[6]/td[6]/p-celleditor/span[1]");
        private By tableModeChange = By.XPath("//label[text() = 'Finite']");
        //div[@id = 'pn_id_23']/div
        private By optionTableMode = By.XPath("//label[text() = 'Indefinite']");
        private By algorithamSelection = By.XPath("//label[text() = 'Select an Algorithm']/following::span");
        //updating
        // private By exitYear = By.XPath("//label[text() = 'Exit Year:' ]/following::span");
        private By exitYear = By.XPath("//label[text() = 'Exit Year:' ]");
        //changing
        //private By ltmDate = By.XPath("//label[text() = 'LTM Date']/following-sibling::input");
        private By ltmDate = By.XPath("//label[text() = 'LTM Date']");
        //update
        //private By ltmFinacialsof = By.XPath("//label[text() = 'LTM Financials as of']/following::span[1]");
        private By ltmFinacialsof = By.XPath("//label[text() = 'LTM Financials as of']");
        private By logoI = By.XPath("//i[@class = 'pi pi-info-circle']");
        private By toggleButtonChange = By.XPath("(//span[@class='p-inputswitch-slider'])[2]");
        //updating 
        //private By metricPeriodDropdownClick = By.XPath("//div[@id = 'pn_id_286']");
        private By metricPeriodDropdownClick = By.XPath("(//div[@aria-label='dropdown trigger'])[last()]");
        //updating
        //private By clickParticular = By.XPath("//div[@id = 'pn_id_67']");
        private By clickParticular = By.XPath("(//div[@aria-label='dropdown trigger'])[9]");
        private By exitMultiplesCheckbox = By.XPath("//div[@class = 'p-checkbox-box']");
        private By multipleInputBox = By.XPath("//input[@inputmode = 'numeric']");
        private By alretTextInfo = By.XPath("//h6[text() = 'Adding exit multiples not permitted']");
        //updating
      //  private By saveButtonInfo = By.XPath("//button[@disabled]/span[text() = 'Save Changes']");
        private By saveButtonInfo = By.XPath("//button/span[text() = 'Save Changes']");
        // private By saveButtonEnabled = By.XPath("//button[@class = 'p-ripple p-element p-button p-component modal_main_btn']/span[text() = 'Save Changes']");
        private By saveButtonEnabled = By.XPath("//button[@class = 'p-ripple p-element p-button p-component primary-btn']/span[text() = 'Save Changes']");
       // private By aggregatesCheckbox = By.XPath("//p-checkbox[@inputid = 'aggregate']/div");
        private By aggregatesCheckbox = By.XPath("//p-inputswitch[@inputid = 'agg_switch']/div");
        private By startPeriod = By.XPath("//p-dropdown/div/span[contains(text(), '2018')]");
        private By endPeriod = By.XPath("//p-dropdown/div/span[contains(text(), '2026')]");
        private By iIcon = By.XPath("//p[text() = 'All values are pre-filled from the attributes table']/preceding-sibling::img");
        private By dateSelection = By.XPath("(//tr/td/span[text() != '31' and text() != 30])[15]");
        //private By newAttributes = By.XPath("//tr/td[text() = 'Gx']/following-sibling::td[text() = 'Template testing for periodicity ']");

        private By newAttributes1 = By.XPath("//tr/td[text() = 'Gx']/following-sibling::td[text() = 'Administration Expenses ']");

        //private By dateSelection1 = By.XPath("//span[@data-date = '2017-12-31']");

        //private By textGenetration = By.XPath("//tr[5]/td[2]/p-celleditor/span");
        //private By icnAddData = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[5]");
        //private By ddAttribute = By.XPath("//label[text()='Attributes']//following::input[1]");

        //----- Shedule Section Test Case

        private By meatballsIcon = By.XPath("//ul/li/a/span/i");
        private By fiscalyearEndtext = By.XPath("//button[normalize-space(text()) = 'October']");
        private By PeriodInput = By.XPath("//label[text() = 'Period']/following-sibling::p-dropdown/div");
        private By sheduleName = By.XPath("//ul/li[3]/following-sibling::li[1]/a/span");
      //  private By nameOfSchedule = By.XPath("//label[text() = 'Name your Schedule']/following-sibling::input");
        private By nameOfSchedule = By.XPath("//label[text() = 'Name your Schedule']/parent::div/following-sibling::input");
        // private By symbolCheck = By.XPath("//tr[8]/td/p-celleditor/span[text() = ' 1,100.0 ']/following-sibling:: span[text() = ' % ']");
        private By symbolCheck = By.XPath("//tr[7]/td/p-celleditor/td[text() = '11,000.0']/following-sibling:: span[text() = '%']");
        private By inputTabInTable = By.XPath("//tr/td/p-celleditor/input");
        private By sheduleDateInfo = By.XPath("//span[text() = 'Period:']/following-sibling::span");
        private By elementAdd = By.XPath("//input[@placeholder = 'Search...']");
        private By lineItemValue = By.XPath("//td[text() = ' Financial assets ']");
        //private By inputTabInTable1 = By.XPath("//tr[9]/td/p-celleditor/input");
        //edited a lil bit
        private String spanXpath = "(//span[normalize-space()= '${text}'])[last()]";
        private String pXpath = "//p[normalize-space()= '${text}']";
        private String spanXpath1 = "//div/span[text()= '${text}']";
        private String spanXpath2 = "//tr[last()]/td/span[text() = '${text}']";
        private String listOfLabels = "//label[normalize-space() = '${text}']";
        private String divXpath = "//div/p[text() = '${text}']";
        //updating xpath
        //private String rowTextGeneration = "//tr[${text1}]/td[2]/p-celleditor/span[text()= '${text}']";
        private String rowTextGeneration = "//tr[${text1}]/td[2]/p-celleditor/td[text()= '${text}']";
        //adding 
        private String rowTextGeneration3 = "//tr[${text1}]/td[3]/p-celleditor/td[text()= '${text}']";

        //private String rowTextGeneration1 = "//tr[${text1}]/td[2]/div/span[text()= '${text}']";
        private String rowTextGeneration1 = "//tr[${text1}]/td[2]/div/div/span[text()= '${text}']";

        private String rowTextGeneration2 = "//tr[${text1}]/td/p-celleditor/span[text()= '${text}']";
        private String yearInfoReturn = "//tr[${text}]/td[${text1}]/p-celleditor/td[${span}]";
        private string newAttributes = "//tr/td[text() = 'Gx']/following-sibling::td[text() = '${text1}']";


        //adding 
        private String rowTextGenerationOfSymbol = "//tr[${text1}]/td[2]/p-celleditor/span[text()= '${text}']";

        //private String spanDate = "//span[@data-date = '2016-8-30']"


        //private String phaseInputBox = "(//input[@id = 'formula-inputtt'])[${text}]";
        private String phaseInputFields = "//th[contains(text(),'Phases')]/following::input[${index}]";


        private String selectAttribute = "//app-phase-formula-table/app-formula-context-menu/ul/li[${text}]/span[2]";
        private String selectSpecificYear = "//li[text() =  '${text}']";

        //adding
        private By spanStartDateCalendar = By.XPath("//label[normalize-space() = 'Start Date']/parent::div/following-sibling:: p-calendar/span");
        private By spanEndDateCalendar = By.XPath("//label[normalize-space() = 'End Date']/parent::div/following-sibling:: p-calendar/span");
        private By txtCreateNewScheduleText = By.XPath("//h5[normalize-space()='Create new Schedule']");
        private By hoverOnDivNext = By.XPath("//tr[7]/descendant::p-celleditor/div");
        private By scrollToDateType3 = By.XPath("//td[text()='date type 3']");
        private By StartDateText = By.XPath("(//span[contains(@class,'p-calendar-disabled')]/input)[1]");
        private By EndDateText = By.XPath("(//span[contains(@class,'p-calendar-disabled')]/input)[2]");
        private By nameSchedule2 = By.XPath("//ul/li[4]/following-sibling::li[1]/a/span");
        private By drpLifeOfProject = By.XPath("//p-dropdown[@class='p-element p-inputwrapper ng-untouched ng-pristine ng-valid p-inputwrapper-filled']");
        private By scheduleName = By.XPath("//input[@id='titleName']");
        private By btnYes = By.XPath("//span[normalize-space()='Yes']");
        private By hdrManagePeriod = By.XPath("//h5[normalize-space()='Manage Period']");
        private By iconClose = By.XPath("//button[@data-pc-section='closebutton']");
        private By hdrAllPeriods = By.XPath("//h3[normalize-space()='All Periods']");
        private By iconDeletePeriod = By.XPath("//img[@alt='delete icon']");
        private By iconPlus = By.XPath("//th[@id='all-periods-header']/img[@class='ng-star-inserted']");
        private By iconEditPeriod = By.XPath("//img[@class='edit_calender_icons']");
        private By drpSourceForDataCreation = By.XPath("(//div[@aria-label='dropdown trigger'])[5]/chevrondownicon");
        private By drpHistoricalVersion = By.XPath("//label[normalize-space()='Historical Version']/parent::div/p-dropdown");
        private By drpProjectedVersion = By.XPath("//label[normalize-space()='Projected Version']/parent::div/p-dropdown");
        
        private By popupHeader = By.XPath("//span[normalize-space()='Header']");
        private By drpFilterBy = By.XPath("(//div[@class='p-dropdown-trigger'])[last()]/chevrondownicon");
        private By btnCancel = By.XPath("//button[contains(@class,'p-dialog-header-icon p-dialog-header-close p-link p-button p-component ng-star-inserted')]/timesicon");
        private By firstLineItem = By.XPath("//div[@class='line-items ng-star-inserted']");
        private By btnGoBack = By.XPath("(//button[@class='p-ripple p-element p-button p-component sidebar_cancel_btn']/span[normalize-space()= 'Go back'])[last()]");
        private By drpItem73Value = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']/li[normalize-space()='73 Value']");
        private By drpItem73Monitor = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']/li[normalize-space()='73 Value']");
        private string gxLineItem = "//div[@class='line-details']/h4[normalize-space()='${text}']";
        private By btnNo = By.XPath("//span[normalize-space()='No']");
        private By icnKebab3 = By.XPath("(//div[@class='re-order-and-name-section']/img)[3]");
        private By icnKebab2= By.XPath("(//div[@class='re-order-and-name-section']/img)[2]");
        private By lineItem3 = By.XPath("//tr[3]/td[1]/descendant::td");
        private By lineItem2 = By.XPath("//tr[2]/td[1]/descendant::td");
        private By icnAlert = By.XPath("//img[@alt='Alert icon']");
        private By txtAlert = By.XPath("//h5[normalize-space()='This row contains data linked to other row items in this table.']");
        private By typePeriod = By.XPath("//div[@class='p-element period_type_section']/span[@class='line_item_prop_value']");
        private By hdrdrilldownNameColumn = By.XPath("//h5[normalize-space()='Drill Down : EBITDA* (Oct 31, 2016)']");
        private By hdrCompleteValue = By.XPath("//h6[normalize-space()='Complete value']");
        private By icnCross = By.XPath("//button[contains(@class,'p-ripple p-element p-sidebar-close p-sidebar-icon p-link')]/timesicon");
        public By notificationCheck()
        {
            return errorNotification;
        }
        public String notificationCheck1(string val)
        {
            return commonMethod.getElementText(driver, By.XPath(divXpath.Replace("${text}", val)), "Get " + "text" + " Text");
            //errorNotification
        }

        public void AddButtonClick()
        {
            commonMethod.clickElement(driver, clickOnAddButton, "Clicked On Add Button");
        }

        public void addInfoInInput(String data)
        {
            commonMethod.enterKeys2(driver, inputBox, data, "Part1 Added");
        }

        public void clickonCreateNew()
        {
            commonMethod.clickElement(driver, SubmitButton, "Click on Button");
        }

        public void hoverOnDivElement(string val = "")
        {
            //adding scroll here
            commonMethod.scrollToElement(driver, hoverOnDiv, "scrolling to hover On Div Element");
            commonMethod.mouseHover(driver, hoverOnDiv);
        }
        public void clickOnPropertiyIcon(string val = "")

        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(clickOnImage.Replace("${text}", val)));
            //  commonMethod.mouseHover(driver, clickOnImage);
            commonMethod.mouseHover(driver, By.XPath(clickOnImage.Replace("${text}", val)));
          //  commonMethod.clickElement(driver, clickOnImage, "clicked in Property Icon");
            commonMethod.clickElement(driver, By.XPath(clickOnImage.Replace("${text}", val)), "clicked in Property Icon");
        }

        public String particularsTextName()
        {
            return commonMethod.getElementText(driver, particularsName, "Text Extracted.");
        }
        public String slidesTextName()
        {
            return commonMethod.getElementText(driver, slideText, "Text Extracted.");
        }
        public void elementPresent()
        {
            commonMethod.checkElementPresent(driver, Dropdown, "Dropdown is Present");
            Thread.Sleep(100);
            commonMethod.checkElementPresent(driver, saveButton, "Save Button is Present");
            Thread.Sleep(100);
            commonMethod.checkElementPresent(driver, closeBuutton, "Close Button is Present");
        }
        public void dropdownClick()
        {
            commonMethod.clickElement(driver, Dropdown, "Clicked on Dropdown");
        }
        public void SpanClick(String val)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(spanXpath.Replace("${text}", val)));
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text}", val)), "Clicked on Dropdown");
        }

        public void saveButtonClick()
        {
            commonMethod.clickElement(driver, saveButton, "Clicked on save Button");
        }


        public void closeButtonClicked()
        {
            commonMethod.clickElement(driver, closeBuutton, "clicked on close Button");
        }

        public String columnData(String rowNumber, string number, string dataType)
        {
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration.Replace("${text}", number).Replace("${text1}", rowNumber)),"Scrolling to date type 1");
            string numbers = commonMethod.getElementsText(driver, By.XPath(rowTextGeneration.Replace("${text}", number).Replace("${text1}", rowNumber)));
            //changing xpath for this second method
            //string dataTypes = commonMethod.getElementsText(driver, By.XPath(rowTextGeneration.Replace("${text}", dataType).Replace("${text1}", rowNumber)));
            string dataTypes = commonMethod.getElementsText(driver, By.XPath(rowTextGenerationOfSymbol.Replace("${text}", dataType).Replace("${text1}", rowNumber)));

            return numbers + dataTypes;
            //return commonMethod.getElementsText(driver, textGenetration);
        }
        public String columnData1(String rowNumber, string number, string dataType)
        {
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration.Replace("${text}", number).Replace("${text1}", rowNumber)), "Scrolling to date type 1");
            string numbers = commonMethod.getElementsText(driver, By.XPath(rowTextGeneration.Replace("${text}", number).Replace("${text1}", rowNumber)));
            //changing xpath for this second method
            //string dataTypes = commonMethod.getElementsText(driver, By.XPath(rowTextGeneration.Replace("${text}", dataType).Replace("${text1}", rowNumber)));
            //string dataTypes = commonMethod.getElementsText(driver, By.XPath(rowTextGenerationOfSymbol.Replace("${text}", dataType).Replace("${text1}", rowNumber)));

            return numbers;
            //return commonMethod.getElementsText(driver, textGenetration);
        }


        public void phaseInputfields(String num, String key = "")
        {

            commonMethod.enterKeysFormula(driver, By.XPath(phaseInputFields.Replace("${index}", num)), key, "Data is Entered");
            //adding enter key after this 
            driver.FindElement(By.XPath(phaseInputFields.Replace("${index}", num))).SendKeys(Keys.Enter);

        }

        public void selectAttributes(string attribute)
        {
            commonMethod.clickElement(driver, By.XPath(selectAttribute.Replace("${text}", attribute)), "Attribute Selected");
        }
        public void selectYear()
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text}", "Current Year")), "Curremt Year is selected");
        }
        public String  rowDatavalidation()
        {
            //changing this
           return commonMethod.getElementText(driver, By.XPath(rowTextGeneration.Replace("${text1}", "7").
                                                                                 Replace("${text}", "100.1")), "");
           // return commonMethod.getElementText(driver, By.XPath(rowTextGeneration.Replace("${text1}", "7").
                                                                               //  Replace("${text}", "100.1")), "");
        }
        public void configureButtonClick()
        {
            commonMethod.clickElement(driver, configureButton, "configureButton Click");
        }

        public void settingsClick()
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text}", "Settings")), "clicked on Settings");
        }
        public void clickCheckbox()
        {
            commonMethod.clickElement(driver, checkboxButton, "clicked on Checkbox button");
        }
        public void clickOnSettingsDropdown()
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text1}", "Blank")), "Clicked Settings DropDown");
        }
        public String columnDataType(String rowNumber, string dataType)
        {
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration1.Replace("${text}", dataType).Replace("${text1}", rowNumber)), "Scrolling to the Required Line item");
            string dataTypes = commonMethod.getElementsText(driver, By.XPath(rowTextGeneration1.Replace("${text}", dataType).Replace("${text1}", rowNumber)));

            return dataTypes;
        }
        public void dropDownOptionClick1(String val)
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath1.Replace("${text}", val)), "Clicked on Dropdown");
        }
        public void clickOnPhaseDropdown()
        {
            commonMethod.clickElement(driver, clickOnPhaseDropdownBox, "Clicked On Phase DropDown");
        }
        public void enterPhase(string index, String keys)
        {
            //  commonMethod.enterKeys2(driver, By.XPath(phaseInputFields.Replace("${index}", index)), "keys", "Added value in phases");
            //updating
            commonMethod.enterKeys3(driver, By.XPath(phaseInputFields.Replace("${index}", index)), keys, "Added value in phases");
            //adding enter here
            driver.FindElement(By.XPath(phaseInputFields.Replace("${index}", index))).SendKeys(Keys.Enter);
        }
        public void selectSpecificYears(String index)
        {
            commonMethod.clickElement(driver, By.XPath(selectSpecificYear.Replace("${text}", index)), "Specific Year is Selected!");

        }
        public String yearRetures(string row, string column, string span)
        {
            //adding scroll\
            commonMethod.scrollToElement(driver, By.XPath(yearInfoReturn.Replace("${text}", row)
                                                                               .Replace("${text1}", column)
                                                                               .Replace("${span}", span)), "Scrolling to element");
            return commonMethod.getElementsText(driver, By.XPath(yearInfoReturn.Replace("${text}", row)
                                                                               .Replace("${text1}", column)
                                                                               .Replace("${span}", span)
                ));
        }
        public String yearRetures1(string row, string column, string span)
        {
            //return commonMethod.getElementsText(driver, yearInfoReturn1);
            return commonMethod.getElementsText(driver, By.XPath(yearInfoReturn.Replace("${text}", row)
                                                                              .Replace("${text1}", column)
                                                                              .Replace("${span}", span)
               ));
        }
        public void clickTableModeChange()
        {
            commonMethod.clickElement(driver, tableModeChange, "Clicked Table mode Change");
        }

        public void selectTableMode(string val)
        {
            commonMethod.clickElement(driver, By.XPath(listOfLabels.Replace("${text}", val)), "Option Selected");
        }
        //-----------------------------------------------------------------------------------
        public void clickAlgorithamSelectionTab()
        {
            commonMethod.clickElement(driver, algorithamSelection, "We have clicked Algoritham");
        }
        // span = "Exit Multiple"
        public By yearElementCheck()
        {
            return exitYear;
        }

        public By ltmDateElementCheck()
        {
            commonMethod.scrollToElement(driver, ltmDate, "Scrolling to ltmDate");
            return ltmDate;
        }

        public By ltmFinacialChecks()
        {
            commonMethod.scrollToElement(driver, ltmFinacialsof, "Scrolling to ltmFinancialsOf");
            return ltmFinacialsof;
        }
        public String rollForwardFactor()
        {
            commonMethod.scrollToElement(driver, By.XPath(listOfLabels.Replace("${text}", "Roll Forward Factor")), "Scrolling to roll forward factor");
            return commonMethod.getElementText(driver, By.XPath(listOfLabels.Replace("${text}", "Roll Forward Factor")), "label of 'Roll Forward Factor' available or not");
        }

        public By logoIpresent()
        {
            commonMethod.scrollToElement(driver, logoI, "Scroling to logoI");
            return logoI;
        }

        public string selectLineItempresent()
        {
            return "";
        }
        public String labelLineItemMetricExitMultiple(String val, String desc = "")
        {
            return commonMethod.getElementText(driver, By.XPath(listOfLabels.Replace("${text}", val)), desc);
        }
        public void toggleChangeInTerminal()
        {
            commonMethod.clickElement(driver, toggleButtonChange, "clicked on Toggle Button");
        }

        public void clickConfirm_Proceed()
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text}", "Confirm & Proceed")),
                                              "Clicked on 'Confirm & Proceed'.");
        }
        public void actionOnMetricPeriodDropdown()
        {
            commonMethod.clickElement(driver, metricPeriodDropdownClick, "clicked on Metric Period");
        }

        public String matricPeriodDropdownCheck(String val, String desc = "")
        {
            return commonMethod.getElementText(driver, By.XPath(spanXpath.Replace("${text}", val)), desc);
        }
        public void ActionOnDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, clickParticular);
            commonMethod.clickElement(driver, clickParticular, "'perticular' dropdown selected.");
        }

        public void ActionExitMultiplesCheckox()
        {
            commonMethod.clickElement(driver, exitMultiplesCheckbox, "Action On Checkbox");
        }

        public void weightsInExitMultiples()
        {
            commonMethod.enterKeys(driver, multipleInputBox, "100", "value is added");
        }

        public string alertText()
        {
            return commonMethod.getElementText(driver, alretTextInfo, "Text Extracted From ALERT");
        }
        public By buttonInfo()
        {
            return saveButtonInfo;
        }

        public By buttoninfoEnabled()
        {
            return saveButtonEnabled;
        }

        public void exitMultiplebuttonClick()
        {
            commonMethod.clickElement(driver, saveButtonEnabled, "click Save Button");
        }

        public By aggregatecheckboxAction()
        {
            return aggregatesCheckbox;
        }

        public By startPeriodElement()
        {
            return startPeriod;
        }

        public By endPeriodElement()
        {
            return endPeriod;
        }

        public By meatballPresent()
        {
            return meatballsIcon;
        }
        public void meatballAction()
        {
            commonMethod.clickElement(driver, meatballsIcon, "click on meatball icon");
        }
        public By blankScheduleOptionPresent(string val)
        {
            return By.XPath(spanXpath.Replace("${text}", val));
        }
        public void blankScheduleOptionClick(string val)
        {
            commonMethod.clickElement(driver, By.XPath(spanXpath.Replace("${text}", val)), "Blank_shedule_option click");
        }

        public string scheduleSlidePannelPresent_SpanTag(string val)
        {
            return commonMethod.getElementText(driver, By.XPath(spanXpath.Replace("${text}", val)), val + " is Present");
        }

        public string scheduleSlidePannelPresent_LabelTag(string val)
        {
            return commonMethod.getElementText(driver, By.XPath(listOfLabels.Replace("${text}", val)), val + " is Present");
        }
        public string scheduleSlidePannelPresent_PTag(string val)
        {
            return commonMethod.getElementText(driver, By.XPath(pXpath.Replace("${text}", val)), val + " is Present");
        }

        public By iIconPrsent()
        {
            return iIcon;
        }

        public void calanderIconClick()
        {
            commonMethod.clickElement(driver, calanderButton1, "Clicked on calander1");
            //NetLogger.Log(NetLogger.Severity.Information, "Clicked on Calander1 ");
            Thread.Sleep(2000);
        }
        public string fiscalYear()
        {
            return commonMethod.getElementText(driver, fiscalyearEndtext, "fiscal year October");
        }
        public By periodYearInfo()
        {
            return PeriodInput;
        }

        public string sheduleNamevalue()
        {
            return commonMethod.getElementText(driver, sheduleName,"getting text of this element");
        }

        public bool elementhideinfo()
        {
            return commonMethod.checkElementPresent(driver, By.XPath(spanXpath.Replace("${text}", "Valuation Date:")), "Elemet is Present!");
        }
        public void scheduleNameSetup(String scheduleName)
        {
            commonMethod.enterKeys2(driver, nameOfSchedule, scheduleName, "Name Provided");
        }
        public void selectSpecificAttribute(string val)
        {
            commonMethod.clickElement(driver, By.XPath(newAttributes.Replace("${text}", val)), "Attribute Selection");
        }

        public string symbol_tableRowReturned()
        {
            //adding scroll and adding one xpath also
            commonMethod.scrollToElement(driver, scrollToDateType3, "Checking this");
            return commonMethod.getElementText(driver, symbolCheck, "% Returned");
        }

        public string string_tableRowReturned()
        {
            // return commonMethod.getElementText(driver, By.XPath(rowTextGeneration2.Replace("${text1}", "8")
            //    .Replace("${text}", " 1,100.0 ")), "value Returned")
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                               .Replace("${text}", "11,000.0")), "Scrolling to this");
            return commonMethod.getElementText(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                               .Replace("${text}", "11,000.0")), "value Returned");
        }
        //adding
        public string string_tableRowReturnedAfterInput()
        {
            // return commonMethod.getElementText(driver, By.XPath(rowTextGeneration2.Replace("${text1}", "8")
            //    .Replace("${text}", " 1,100.0 ")), "value Returned")
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                               .Replace("${text}", "1,234.0")), "Scrolling to this");
            return commonMethod.getElementText(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                               .Replace("${text}", "1,234.0")), "value Returned");
        }
        public void string_tableRowclick()
        {

            commonMethod.ScrollIntoView(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                              .Replace("${text}", "10,010.0")));
            commonMethod.explicitWaitByVisibility(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                                 .Replace("${text}", "10,010.0")));
            commonMethod.clickOnElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "7")
                                                                                 .Replace("${text}", "10,010.0")), "value Returned");
        }

        public void enterTextInInputBox(string val)
        {
            commonMethod.enterKeys3(driver, inputTabInTable, val, "Value Entered");
        }

        public void pTag_click(string val)
        {
            commonMethod.clickElement(driver, By.XPath(pXpath.Replace("${text}", val)), "Clicked on Row(s)");
        }

        public string string_tableRowReturned1(string val1, string val2)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(rowTextGeneration3.Replace("${text1}", val1)
                                                                                  .Replace("${text}", val2)));
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", val1)
                                                                                  .Replace("${text}", val2)), "Scrolling to required field");
            return commonMethod.getElementText(driver, By.XPath(rowTextGeneration3.Replace("${text1}", val1)
                                                                                  .Replace("${text}", val2)), "value Returned");
        }

        public void string_tableRowclick1()
        {
            commonMethod.scrollToElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "9")
                                                                                 .Replace("${text}", "0.0")),"Scrolling to this element");
            commonMethod.clickElement(driver, By.XPath(rowTextGeneration3.Replace("${text1}", "9")
                                                                                 .Replace("${text}", "0.0")), "value Returned");
        }
        public string string_dateReturn()
        {
            return commonMethod.getElementText(driver, sheduleDateInfo, " Date string Returned ");
        }

        public void addLineItemText(String val)
        {
            commonMethod.enterKeys2(driver, elementAdd, val, "Added Close Line Iten in Attribute table");
        }
        public void divClick()
        {
            commonMethod.clickElement(driver, By.XPath(divXpath.Replace("${text}", "Line Item Created successfully")), "div Tag is clicked");
        }

        public void lineItemClick()
        {
            commonMethod.clickElement(driver, lineItemValue, "div Tag is clicked");
        }
        //adding 
        public By StartDateCalendar()
        {
            return spanStartDateCalendar;
        }
        public By EndDateCalendar()
        {
            return spanEndDateCalendar;
        }
        public String getCreateNewScheduleText()
        {
            return commonMethod.getElementText(driver, txtCreateNewScheduleText, "Getting text of Create A new Scheddule");
        }
        public void hoverOnDivElementOfNextLineItem(String val="")
        {
            commonMethod.scrollToElement(driver, hoverOnDivNext, "Hovering on date Type 3 line item ");
            commonMethod.mouseHover(driver, hoverOnDivNext);
        }
        public String getStartDateText()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            // 0 for first input (Start Date), 1 for second input (End Date)
            int inputIndex = 0; 

            // JavaScript to get text content from indexed shadow DOM input
            string startDate = (string)js.ExecuteScript($@"
                const inputs = document.querySelectorAll('input[placeholder=""Select date""]');
                if (inputs.length > {inputIndex}) {{
                const input = inputs[{inputIndex}];
                const shadow = input.shadowRoot;
                if (shadow) {{
                const div = shadow.querySelector('div');
                return div ? div.textContent : '';
                }} else {{
                return input.value || input.getAttribute('value') || '';
                }}
                }}
                return '';
                ");
            return startDate;
        }
        public String getEndDateText()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            // 0 for first input (Start Date), 1 for second input (End Date)
            int inputIndex = 1;

            // JavaScript to get text content from indexed shadow DOM input
            string endDate = (string)js.ExecuteScript($@"
                const inputs = document.querySelectorAll('input[placeholder=""Select date""]');
                if (inputs.length > {inputIndex}) {{
                const input = inputs[{inputIndex}];
                const shadow = input.shadowRoot;
                if (shadow) {{
                const div = shadow.querySelector('div');
                return div ? div.textContent : '';
                }} else {{
                return input.value || input.getAttribute('value') || '';
                }}
                }}
                return '';
                ");
            return endDate;
        }
        public String getScheduleName2()
        {
            return commonMethod.getElementText(driver, nameSchedule2, "getting name of 2nd schedule");
        }
        public bool checkLifeOfProjectDropdownPresent()
        {
            return commonMethod.checkElementPresent(driver, drpLifeOfProject, "Checking life of project dropdown present or not");
        }
        public void enterScheduleName(string name)
        {
            commonMethod.enterKeys3(driver, scheduleName, name, "entering name of schedule");
        }
        public void clickOnYesAddInconsistentPeriod()
        {
            
            commonMethod.clickElement(driver, btnYes, "Clicking on yes button of adding inconsistent period");
        }
        public bool checkManagePeriodHeaderPresent()
        {
           return  commonMethod.checkElementPresent(driver, hdrManagePeriod, "checking Manage period present or not");
        }
        public bool checkClosePannelIconPresent()
        {
            return commonMethod.checkElementPresent(driver, iconClose, "Checking close icon present or not");
        }
        public string getTextOfAllPeriods()
        {
            return commonMethod.getElementText(driver, hdrAllPeriods, "getting text of ALl periods text");
        }
        public bool checkPeriodDeleteIconPresent()
        {
            return commonMethod.checkElementPresent(driver, iconDeletePeriod, "Checking delete period icon present or not for any period");
        }
        public bool checkInsertCustomPeriodPlusIconPresent()
        {
            return commonMethod.checkElementPresent(driver, iconPlus, "Checking plus icon of insert custom period present or not");
        }
        public bool checkPeriodEditIconPresent()
        {
            return commonMethod.checkElementPresent(driver, iconEditPeriod, "Checking edit period icon present or not");
        }
        public void clickSelectSourceForDataCreationDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpSourceForDataCreation);
            commonMethod.clickElement(driver, drpSourceForDataCreation, "Clicking dropdown of source for data creation");

        }
        public void clickOnInsertCustomPeriodPlusIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, iconPlus);
            commonMethod.clickElement(driver, iconPlus, "Clicking plus icon of inserting custom period");
        }
        public bool checkHistoricalVersionDropdownPresent()
        {
            return commonMethod.checkElementPresent(driver, drpHistoricalVersion,"checking historical version  dropdown present or not");
        }
        public bool checkProjectedVersionDropdownPresent()
        {
            return commonMethod.checkElementPresent(driver, drpProjectedVersion, "checking projected version  dropdown present or not");
        }
        public void openPopUpOfLineItems()
        {
           Actions actions=new Actions(driver);
            actions.KeyDown(Keys.Shift).SendKeys("2").KeyUp(Keys.Shift).Perform();
        }
        public bool checkPopUpIsOpeningHavingHeader()
        {
            return commonMethod.checkElementPresent(driver, popupHeader, "Checking pop up opened after pressing shift +@");
        }
        public bool checkFilterByDropDownPresent()
        {
            return commonMethod.checkElementPresent(driver, drpFilterBy, "Checking Filter By DropDown Present or not");
        }
        public bool checkAttributePopupCancelButtonPresent()
        {
            return commonMethod.checkElementPresent(driver, btnCancel, "Checking attribute popup cancel button present or not");
        }
        public void clickOnAttributePopupCancelButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnCancel);
            commonMethod.clickElement(driver, btnCancel, "Clicking on attribute popup cancel button");
        }
        public void selectFirstLineItemFromPopup()
        {
            commonMethod.explicitWaitByVisibility(driver, firstLineItem);
            commonMethod.clickElement(driver, firstLineItem, "Selecting first line item from popup");
        }
        public void clickGoBackButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnGoBack);
            commonMethod.clickElement(driver, btnGoBack, "clicked go back button");
        }

        public string getGoBackButtonText()
        {
           return  commonMethod.getElementText(driver, btnGoBack, "Getting text of go back button");
        }
        public void clickOnFilterByDropdown()
        {
            commonMethod.WaitUntilElementClickable(driver, drpFilterBy);
            commonMethod.clickOnElement(driver, drpFilterBy, "Clicking on Filter By Dropdown");
        }
        public bool check73ValueLineItemsPresent()
        {
            return commonMethod.checkElementPresent(driver, drpItem73Value, "Checking 73 value line items present or not");
        }
        public bool check73MonitorLineItemsPresent()
        {
            return commonMethod.checkElementPresent(driver, drpItem73Monitor, "Checking 73 monitor line items present or not");
        }
        public void mouseHoverOverGxLineItem(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(gxLineItem.Replace("${text}", name)));
            commonMethod.mouseHover(driver, By.XPath(gxLineItem.Replace("${text}", name)));
        }
        public void selectGxLineItem(string name)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(gxLineItem.Replace("${text}", name)));
            commonMethod.clickElement(driver, By.XPath(gxLineItem.Replace("${text}", name)),"Selecting gx Line Item");
        }
        public void clickOnNoAddInconsistentPeriod()
        {
            commonMethod.explicitWaitByVisibility(driver, btnNo);
            commonMethod.clickElement(driver, btnNo, "Clicking on no button of not want to add inconsistent period");
        }
        public void reorderThirdLineItemToFirst()
        {
            commonMethod.explicitWaitByVisibility(driver, icnKebab3);
            commonMethod.dragAndDropElement(driver, icnKebab3, icnKebab2, "Dragging and dropping 3rd line item to 2nd position");
        }
        public string getTextOf3rdLineItem()
        {
            commonMethod.explicitWaitByVisibility(driver, lineItem3);
            return commonMethod.getElementText(driver, lineItem3, "Getting text of 3rd Line item");
        }
        public  string getTextOf2ndLineItem()
        {
            commonMethod.explicitWaitByVisibility(driver, lineItem2);
            return commonMethod.getElementText(driver, lineItem2, "Getting text of 2nd Line item");
        }
        public bool checkAlertIconPresent()
        {
            return commonMethod.checkElementPresent(driver, icnAlert, "Checking alert icon is present or not");
        }
        public string getAlertText()
        {
            return commonMethod.getElementText(driver, txtAlert, "getting alert text of delete row item popup");
        }
        public string getPeriodType()
        {
            return commonMethod.getElementText(driver, typePeriod, "getting period Type of schedule");
        }
        public string getDrilldownLineItemNameColumnHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, hdrdrilldownNameColumn);
            return commonMethod.getElementText(driver, hdrdrilldownNameColumn, "Getting text of drill downn item name column Header text");
        }
        public string getDrillDownCompleteValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, hdrCompleteValue);
            return commonMethod.getElementText(driver, hdrCompleteValue, "Getting text of drill downn item name column Header text");
        }
        public void clickOnCrossDrilldownIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCross);
            commonMethod.clickElement(driver, icnCross, "Clicking Cross icon for exiting drilldownpanel");
        }
    }
}
