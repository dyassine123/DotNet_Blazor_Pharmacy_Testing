import os
import time
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC

class BasePage:
    def __init__(self, driver):
        self.driver = driver
        self.wait = WebDriverWait(driver, 10)

    def find(self, locator):
        return self.wait.until(EC.presence_of_element_located(locator))

    def click(self, locator):
        element = self.wait.until(EC.element_to_be_clickable(locator))
        element.click()
    
    def type(self, locator, text):
        element = self.wait.until(EC.visibility_of_element_located(locator))
        element.clear()
        element.send_keys(text)

    def get_text(self, locator):
        element = self.wait.until(EC.visibility_of_element_located(locator))
        return element.text

    def take_screenshot(self, name):
        """Captures a screenshot for traceability."""
        timestamp = time.strftime("%Y%m%d_%H%M%S")
        # Ensure path is relative to the project root (ProjetExamen)
        # Assuming we run from ProjetExamen.Tests.PythonE2E, go up once then into TestResults/Python
        trace_dir = os.path.join("..", "TestResults", "Python")
        
        if not os.path.exists(trace_dir):
            os.makedirs(trace_dir)
            
        filename = f"{name}_{timestamp}.png"
        path = os.path.join(trace_dir, filename)
        self.driver.save_screenshot(path)
        print(f"Screenshot saved: {path}")
