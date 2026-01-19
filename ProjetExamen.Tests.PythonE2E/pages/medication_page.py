from selenium.webdriver.common.by import By
from pages.base_page import BasePage
import time

class MedicationPage(BasePage):
    # Selectors from MedicationList.razor
    ADD_BUTTON = (By.XPATH, "//button[contains(text(), '+ Ajouter')]")
    SEARCH_INPUT = (By.XPATH, "//input[contains(@placeholder, 'Rechercher par nom')]")
    
    # Form fields from MedicationForm.razor (target by label)
    INPUT_NOM = (By.XPATH, "//label[contains(text(), 'Nom *')]/following-sibling::input")
    INPUT_GENERIC = (By.XPATH, "//label[contains(text(), 'Nom Générique *')]/following-sibling::input")
    INPUT_FABRICANT = (By.XPATH, "//label[contains(text(), 'Fabricant')]/following-sibling::input")
    INPUT_FORME = (By.XPATH, "//label[contains(text(), 'Forme *')]/following-sibling::input")
    INPUT_DOSAGE = (By.XPATH, "//label[contains(text(), 'Dosage *')]/following-sibling::input")
    INPUT_UNIT = (By.XPATH, "//label[contains(text(), 'Unité Dosage')]/following-sibling::input")
    # Validated Selectors
    INPUT_STOCK = (By.XPATH, "//label[contains(text(), 'Stock')]/following-sibling::input")
    INPUT_EXP = (By.CSS_SELECTOR, "input[type='date']") # Unique date field
    INPUT_DESC = (By.TAG_NAME, "textarea") # Unique textarea
    
    SUBMIT_BTN = (By.CSS_SELECTOR, "button[type='submit'].btn-success")
    
    def ROW_BY_NAME(self, name):
         return (By.XPATH, f"//td[contains(text(), '{name}')]")
    
    def DELETE_BTN_BY_NAME(self, name):
        return (By.XPATH, f"//td[contains(text(), '{name}')]/..//button[contains(text(), 'Delete')]")

    def __init__(self, driver):
        super().__init__(driver)
        self.url = "http://localhost:5220/medications"

    def navigate(self):
        self.driver.get(self.url)
        # Verify page is loaded
        self.find((By.XPATH, "//h5[contains(text(), 'Liste des Médicaments')]"))

    INPUT_UNITE = (By.XPATH, "//label[contains(text(), 'Unité')]/following-sibling::input")
    INPUT_CLASSE = (By.XPATH, "//label[contains(text(), 'Classe')]/following-sibling::input")

    def create_medication(self, name, generic, stock, dosage="100", forme="Tablet", 
                          expiration=None, fabricant=None, unite="mg", classe="General", description="Test Med"):
        self.click(self.ADD_BUTTON)
        time.sleep(1)
        
        self.type(self.INPUT_NOM, name)
        self.type(self.INPUT_GENERIC, generic)
        if fabricant:
            self.type(self.INPUT_FABRICANT, fabricant)
            
        self.type(self.INPUT_FORME, forme)
        self.type(self.INPUT_DOSAGE, dosage)
        self.type(self.INPUT_UNITE, unite)
        self.type(self.INPUT_STOCK, str(stock))
        
        if expiration:
            # Use JS to set date value directly to avoid "02/02/61231" input mask issues
            date_input = self.find(self.INPUT_EXP)
            self.driver.execute_script("arguments[0].value = arguments[1];", date_input, expiration)
            
        self.type(self.INPUT_CLASSE, classe)
        self.type(self.INPUT_DESC, description)
        
        self.take_screenshot("Medication_Form_Filled")
        
        # Scroll to submit button to ensure visibility
        submit_btn = self.find(self.SUBMIT_BTN)
        self.driver.execute_script("arguments[0].scrollIntoView(true);", submit_btn)
        time.sleep(0.5)
        
        try:
            submit_btn.click()
        except:
             # Fallback to JS click if intercepted
            self.driver.execute_script("arguments[0].click();", submit_btn)
            
        time.sleep(2)

    def verify_medication_exists(self, name):
        try:
            # Type in search box to filter (handles pagination)
            self.type(self.SEARCH_INPUT, name)
            time.sleep(1) # Wait for debounce/filter
            
            self.find(self.ROW_BY_NAME(name))
            return True
        except:
            return False

    def delete_medication(self, name):
        self.click(self.DELETE_BTN_BY_NAME(name))
        time.sleep(1)
        try:
            alert = self.driver.switch_to.alert
            alert.accept()
        except:
            pass
        time.sleep(1)
