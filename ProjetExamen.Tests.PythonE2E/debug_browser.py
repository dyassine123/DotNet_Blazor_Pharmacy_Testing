from selenium import webdriver
from selenium.webdriver.chrome.service import Service as ChromeService
from webdriver_manager.chrome import ChromeDriverManager
import time

print("Starting driver...")
options = webdriver.ChromeOptions()
options.add_argument("--disable-gpu")
options.add_argument("--no-sandbox")
options.add_argument("--ignore-certificate-errors")

# Explicitly NOT headless
# options.add_argument("--headless") 

try:
    print("Installing manager...")
    service = ChromeService(ChromeDriverManager().install())
    print("Initializing Chrome...")
    driver = webdriver.Chrome(service=service, options=options)
    print("Driver initialized. Navigating...")
    
    driver.get("http://localhost:5220")
    print(f"Title: {driver.title}")
    
    time.sleep(5)
    print("Closing...")
    driver.quit()
    print("Success.")
except Exception as e:
    print(f"Error: {e}")
