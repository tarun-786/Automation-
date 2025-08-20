using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RazorEngine.Templating;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxTemplatePage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxTemplatePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By lstAttributeNames = By.XPath("//div[@class='selected-attribute-div']");
        private By btnCross = By.XPath("//i[@class='fas fa-times close-icon']");
        private By txtTemplateName = By.XPath("//input[contains(@class,'mat-input-element mat-form-field-autofill-control ng-tns')]");
        private By lblCreatedTemplateName = By.XPath("//div[@class='text-overflow-manage ng-star-inserted']");
        private By lblCreatedTemplateInDraft = By.XPath("//p[@class='text-overflow-manage']");
        private By lstTemplateButtons = By.XPath("//div[@class='large secondary' or @class='large tertiary']");
        private By btnDeleteImportFileButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[1]//i-tabler)[9]");
        private By btnEditImportFileButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[1]//i-tabler)[8]");
        private By lstFiles = By.XPath("//tr[contains(@class,'hover-effect ng-star-inserted')]");

        private By icnDraft = By.XPath("(//li[@class='tag ng-star-inserted'])[2]");
        private String lblCommonButtonText = "//button[text()='${text}']";
        private String lblCommonSpanText = "//span[text()='${text}']";
        private By lblFileDownloadedText = By.XPath("//div[@class='mat-dialog-content']/p");
        private By lstUnableButton = By.XPath("//div[@class='image-and-title ng-star-inserted']");
        private By chkEnableDisable = By.XPath("//div[contains(@class,'p-inputswitch p-component')]");
        private By btnEntitySwitcher = By.XPath("//div[@class='active-entity-switcher-pop-up']");
        private By txtSearch = By.XPath("//input[contains(@class,'text-input__input ng')]");
        private By txtSearchedEntity = By.XPath("//span[@class='icon-text']");
        private By btnSelectTemplate = By.XPath("//span[@class='e-input-group-icon e-ddl-icon e-search-icon']");
        private By drpSelectTemplate = By.XPath("//select[@id='mapTemplate_hidden']");
        private By btnDeleteEntity = By.XPath("//span[@class='trashIcon']//span[@class='ng-star-inserted']");
        private By lstDeleteCompanyCheckboxes = By.XPath("//span[@class='mat-checkbox-inner-container']");
        private By btnCrossTemplate = By.XPath("//i[@class='fas fa-times']");
        private By btnSaveAsDreaft = By.XPath("//span[text()='Save as Draft']");
        private By btnSave = By.XPath("//span[text()='Save']");
        private By btnDiscard = By.XPath("//span[text()='Discard']");
        private By lstAttributeSearch = By.XPath("//div[contains(text(),'List of Attributes')]//following::input");
        private By lstSelectedAttribute = By.XPath("//span[contains(@class,'selected-attribute-text')]");
        private By lstSelectedAttributeIcon = By.XPath("//i[@class='fas fa-bars']");
        private By txtSynonyms = By.XPath("(//input[contains(@id,'mat-input')])[3]");
        private By btnAddSynonyms = By.XPath("(//input[contains(@id,'mat-input')])[3]//following::button");
        private By lblDraft = By.XPath("//li[contains(text(),'DRAFT')]");
        private By lblDelete = By.XPath("//label[contains(text(),'Delete')]");
        private String btnTemplateEdit = "//p[text()=' ${text} ']/following::td[4]";
        private String btnTemplateDelete = "//p[text()=' ${text} ']/following::td[5]";
        private By btnDisableDelete = By.XPath("//div[@class='disabled large']");
        private By btnCrossInDelete = By.XPath("//label[text()=' Delete ']//following::i");
        private By txtExraxtedAttribute = By.XPath("//tbody/tr[6]/td[1]/div[1]/span[1]");
        private By lblSelectedTemplate = By.XPath("//select[@id='mapTemplate_hidden']/following::input");
        private String lblCommonSpanLocator = "//span[contains(text(),'${text}')]";
        private By lblCompletedTag = By.XPath("//tbody//li[text()!=' New ']");
        private By chkEnableTemplateSetting = By.XPath("//p[contains(text(),'Enable / Disable Template')]/following::label/span/../..");
        private By btnEnableInSetting = By.XPath("//p[contains(text(),'Enable / Disable Template')]/following::label/span");
        private By lblDownload = By.XPath("//div[text()=' Download ']");
        private By txtSearchAttribute = By.XPath("(//input[contains(@class,'popup-search-input')])[1]");
        public void SelectAttributes()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeNames);
            commonMethod.clickElementsByIndex(driver, lstAttributeNames, 0, "Click on  Attribute");
            Thread.Sleep(2000);
            commonMethod.clickElementsByIndex(driver, lstAttributeNames, 2, "Click on  Attribute");
        }
        public void clickOnCrossButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCross);
            commonMethod.clickElement(driver, btnCross, "Click on Cross button");
        }
        public String enterTemplateName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtTemplateName);
            Random rm = new Random();
            String name = text + rm.Next(1, 100000);
            commonMethod.fileUpload(driver, txtTemplateName, name, "Entered Template name");
            return name;
        }
        public String editTemplateName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtTemplateName);
            Random rm = new Random();
            String name = text + rm.Next(1, 100000);
            commonMethod.enterKeys(driver, txtTemplateName, name, "Entered Template name");
            return name;
        }
        public void DeleteAllParsedFiles()
        {
            try
            {
                Thread.Sleep(3000);
                int size = driver.FindElements(lstFiles).Count();
                for (int i = 0; i < size; i++)
                {
                    Thread.Sleep(3000);
                    driver.Navigate().Refresh();
                    Thread.Sleep(5000);

                    commonMethod.explicitWaitByVisibility(driver, btnDeleteImportFileButton);
                    commonMethod.clickElement(driver, btnDeleteImportFileButton, "Click on Delete button");
                    Thread.Sleep(3000);
                    driver.FindElement(By.XPath("//span[contains(text(),'Yes')]")).Click();
                    Thread.Sleep(10000);
                }
            }
            catch (Exception e) { }
        }
        public String getCreatedTempate()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedTemplateName);
            return commonMethod.getElementText(driver, lblCreatedTemplateName, "Get Tempalate");

        }
        public String getCreatedTempateInDraft()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedTemplateInDraft);
            return commonMethod.getElementText(driver, lblCreatedTemplateInDraft, "Get Tempalate");

        }
        public void clickOnEditImportedFileButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnEditImportFileButton);
            commonMethod.clickElement(driver, btnEditImportFileButton, "Click on Edit button");
        }
        public void clickOnDeleteImportedFileButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDeleteImportFileButton);
            commonMethod.clickElement(driver, btnDeleteImportFileButton, "Click on Delete button");
        }
        public void clickOnEditButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 0, "Click on Edit button");
        }
        public void clickOnDeleteButton()
        {
            Thread.Sleep(3000);
            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 1, "Click on Delete button");
        }
        public void clickOnDownloadButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 2, "Click on Edit button");
        }
        public void ClickButton(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonButtonText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public void clickOnSpanButton(String buttonName)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", buttonName)), "click on " + buttonName + " Text");
        }
        public String getFileDownloaded()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFileDownloadedText);
            return commonMethod.getElementText(driver, lblFileDownloadedText, "Get Downloaded");

        }
        public void clickEnableDisableButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstUnableButton);
            commonMethod.clickElementsByIndex(driver, lstUnableButton, 0, "Click on unable button");
        }
        public void clickEnableTemplateButton()
        {
            if (!isEnable())
            {
                commonMethod.explicitWaitByVisibility(driver, lstUnableButton);
                commonMethod.clickElementsByIndex(driver, lstUnableButton, 0, "Click on unable button");
            }
        }
        public void clickDisableTemplateButton()
        {
            if (isEnable())
            {
                commonMethod.explicitWaitByVisibility(driver, lstUnableButton);
                commonMethod.clickElementsByIndex(driver, lstUnableButton, 0, "Click on unable button");
            }
        }
        public void clickEntitySwitcherButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnEntitySwitcher);
            commonMethod.clickElement(driver, btnEntitySwitcher, "Click on btnEntitySwitcher button");
        }
        public void enterSearchEntityName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearch);
            commonMethod.enterKeys(driver, txtSearch, text, "Entered Entity name");

        }
        public void clickOnSearchedEntity()
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchedEntity);
            commonMethod.clickElements(driver, txtSearchedEntity, "Click on txtSearchedEntity button");
        }
        public void clickOnSelectTemplateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSelectTemplate);
            commonMethod.clickElements(driver, btnSelectTemplate, "Click on btnSelectTemplate button");
        }
        public Boolean checkTemplateVisible(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, drpSelectTemplate);
            return commonMethod.checkSelectListItem(driver, btnSelectTemplate, text, "Click on checkTemplateVisible button");
        }
        public void clickOnDeleteEntity()
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchedEntity);
            Thread.Sleep(2000);
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(txtSearchedEntity));
            actions.Build().Perform();
            Thread.Sleep(3000);
            commonMethod.explicitWaitByVisibility(driver, btnDeleteEntity);
            commonMethod.clickElement(driver, btnDeleteEntity, "Click on btnDeleteEntity button");
        }
        public void SelectDeleteCheckboxes()
        {
            commonMethod.explicitWaitByVisibility(driver, lstDeleteCompanyCheckboxes);
            commonMethod.clickElementsByIndex(driver, lstDeleteCompanyCheckboxes, 0, "Click on  Delete checkboxes");
            Thread.Sleep(1000);
            commonMethod.clickElementsByIndex(driver, lstDeleteCompanyCheckboxes, 1, "Click on  Delete checkboxes");
        }
        public void clickCrossTemplateButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCrossTemplate);
            commonMethod.clickElement(driver, btnCrossTemplate, "Click on btnCrossTemplate button");
        }
        public void clickOnSaveButton()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Click on  Save");
        }
        public void clickOnSaveDraftButton()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, btnSaveAsDreaft);
            commonMethod.clickElement(driver, btnSaveAsDreaft, "click on save draft");
        }
        public void clickOnDiscardButton()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, btnDiscard);
            commonMethod.clickElement(driver, btnDiscard, "click on save draft");
        }
        public Boolean getCreatedTempatevisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedTemplateName);
            return commonMethod.checkElementPresent(driver, lblCreatedTemplateName, "Get Tempalate");

        }
        public Boolean isAttributevisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeNames);
            return commonMethod.checkElementPresent(driver, lstAttributeNames, "Get lstAttributeNames");

        }
        public Boolean isAttributeSearch()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeSearch);
            return commonMethod.checkElementPresent(driver, lstAttributeSearch, "Get lstAttributeSearch");

        }
        public Boolean isCrossButtonVisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCross);
            return commonMethod.checkElementPresent(driver, btnCross, "Get btnCross");

        }
        public Boolean isSelectedArrtibute()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSelectedAttribute);
            return commonMethod.checkElementPresent(driver, lstSelectedAttribute, "Get lstSelectedAttribute");

        }
        public void moveSelectedAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSelectedAttribute);
            //commonMethod.elementDragAndDrop(driver, lstSelectedAttribute);
            IList<IWebElement> ele = driver.FindElements(lstSelectedAttribute);
            IList<IWebElement> search = driver.FindElements(lstSelectedAttribute);
            Actions actions = new Actions(driver);
            actions.ClickAndHold(ele[1]);
            actions.MoveToElement(search[1]);
            actions.Release(ele[0]);
            actions.Build().Perform();

        }
        public String getSelectedFirstArrtibute()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSelectedAttribute);
            IList<IWebElement> ele = driver.FindElements(lstSelectedAttribute);
            return ele[0].Text;
            // return commonMethod.getElementText(driver, lstSelectedAttribute, "Get lstSelectedAttribute");

        }
        public void enterSynonymsName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSynonyms);
            commonMethod.enterKeys(driver, txtSynonyms, text, "Entered txtSynonyms name");

        }
        public void clickAddSynonymsButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddSynonyms);
            commonMethod.clickElement(driver, btnAddSynonyms, "Click on btnAddSynonyms button");
        }
        public Boolean isDrafTemplateVisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDraft);
            return commonMethod.checkElementPresent(driver, lblDraft, "Get lblDraft");

        }
        public void clickDeleteTemplateButton(String template)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(btnTemplateDelete.Replace("${text}", template)));
            commonMethod.clickElement(driver, By.XPath(btnTemplateDelete.Replace("${text}", template)), "Click on delete button");
        }
        public void clickEditTemplateButton(String template)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(btnTemplateEdit.Replace("${text}", template)));
            commonMethod.clickElement(driver, By.XPath(btnTemplateEdit.Replace("${text}", template)), "Click on Edit button");
        }
        public String getDeleteText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDelete);
            return commonMethod.getElementText(driver, lblDelete, "Get Tempalate");

        }
        public String getDiscardText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDiscard);
            return commonMethod.getElementText(driver, btnDiscard, "Get btnDiscard");

        }
        public String getSaveText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            return commonMethod.getElementText(driver, btnSave, "Get btnSave");

        }
        public String getSaveAsDraftText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSaveAsDreaft);
            return commonMethod.getElementText(driver, btnSaveAsDreaft, "Get btnSaveAsDreaft");

        }
        public Boolean isDeleteTextVisibility()
        {
            try
            {
                return commonMethod.checkElementPresent(driver, lblDelete, "Get delete");
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public Boolean isDeleteButtonDisable()
        {
            return commonMethod.checkElementPresent(driver, btnDisableDelete, "Get btnDisableDelete");
        }
        public void mouseHoverOnDelete()
        {
            commonMethod.mouseHover(driver, btnDisableDelete);
        }
        public void hoveronDisableDelete()
        {
            commonMethod.mouseHover(driver, btnDisableDelete);
        }
        public Boolean isCrossButtonInDeleteVisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCrossInDelete);
            return commonMethod.checkElementPresent(driver, btnCrossInDelete, "Get btnCross");

        }
        public void selectCreatedTemplate(String template)
        {
            commonMethod.explicitWaitByVisibility(driver, drpSelectTemplate);
            commonMethod.clickOnSelectListItem(driver, drpSelectTemplate, template, "Get isSelectCreatedTemplate");

        }
        public String selectedTemplatedInDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectedTemplate);
            /* SelectElement selectElement = new SelectElement(driver.FindElement(drpSelectTemplate));
             SelectElement select = new SelectElement(driver.FindElement(drpSelectTemplate));

             IWebElement selectedOption = select.SelectedOption;
             return selectedOption.Text;*/
            //return commonMethod.selectListItem(driver, drpSelectTemplate, template, "Get isSelectCreatedTemplate");

            return commonMethod.getElementText(driver, lblSelectedTemplate, "Get SelectCreatedTemplate");

        }
        public void clickOnExtractedAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, txtExraxtedAttribute);
            commonMethod.clickElement(driver, txtExraxtedAttribute, "Click on Extracted button");
        }
        public Boolean checkTemplateDisplayed(String text)
        {
            try
            {
                return commonMethod.checkElementDisplayed(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)), "");

            }
            catch (Exception e)
            {
                return false;
            }
        }
        public Boolean isEnable()
        {
            commonMethod.explicitWaitByVisibility(driver, chkEnableDisable);
            return driver.FindElement(chkEnableDisable).GetAttribute("class").Contains("checked");
        }
        public String getCompletedLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompletedTag);
            return commonMethod.getElementText(driver, lblCompletedTag, "Get lblCompletedTag");

        }
        public String getCompletedLabel(int index)
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompletedTag);
            List<String> l = commonMethod.getListElementsText(driver, lblCompletedTag, "Get lblCompletedTag");
            return l[index];
        }
        public Boolean isDisableTemplatesInSetting()
        {
            commonMethod.explicitWaitByVisibility(driver, chkEnableTemplateSetting);
            return driver.FindElement(chkEnableTemplateSetting).GetAttribute("class").Contains("checked");
        }
        public void clickEnableDisableAllTemplateButtonOn()
        {
            if (!isDisableTemplatesInSetting())
            {
                commonMethod.explicitWaitByVisibility(driver, btnEnableInSetting);
                commonMethod.clickElement(driver, btnEnableInSetting, "Click on unable button");
            }
        }
        public void clickEnableDisableAllTemplateButtonOff()
        {
            if (isDisableTemplatesInSetting())
            {
                commonMethod.explicitWaitByVisibility(driver, btnEnableInSetting);
                commonMethod.clickElement(driver, btnEnableInSetting, "Click on unable button");
            }
        }
        public String getDownloadText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDownload);
            return commonMethod.getElementText(driver, lblDownload, "Get Downloaded");

        }
        public void enterSearchAttribute(String strAttributeName)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchAttribute);
            commonMethod.enterKeys(driver, txtSearchAttribute, strAttributeName, "Entered Entity name");
        }

    }
}
